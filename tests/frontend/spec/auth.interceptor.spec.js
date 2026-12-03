function jwtWithExp(exp) {
  var payload = btoa(JSON.stringify({ exp: exp })).replace(/=/g, '').replace(/\+/g, '-').replace(/\//g, '_');
  return 'header.' + payload + '.signature';
}

describe('AuthService token lifecycle', function () {
  beforeEach(module('srmsApp'));

  it('returns a valid token before its expiry', inject(function (AuthService) {
    var token = jwtWithExp(Math.floor(Date.now() / 1000) + 120);
    AuthService.state.token = token;
    expect(AuthService.token()).toBe(token);
  }));

  it('clears an expired token and session', inject(function (AuthService, $window) {
    $window.sessionStorage.setItem('srms.accessToken', jwtWithExp(Math.floor(Date.now() / 1000) - 1));
    expect(AuthService.token()).toBeNull();
    expect($window.sessionStorage.getItem('srms.accessToken')).toBeNull();
  }));

  it('returns null when no token exists', inject(function (AuthService) {
    expect(AuthService.token()).toBeNull();
  }));

  it('handles malformed JWTs without throwing and clears them', inject(function (AuthService, $window) {
    $window.sessionStorage.setItem('srms.accessToken', 'not.a.valid.jwt');
    expect(function () { AuthService.token(); }).not.toThrow();
    expect(AuthService.token()).toBeNull();
  }));

  it('rejects tokens without an exp claim', inject(function (AuthService) {
    var payload = btoa(JSON.stringify({ sub: '1' })).replace(/=/g, '').replace(/\+/g, '-').replace(/\//g, '_');
    AuthService.state.token = 'header.' + payload + '.signature';
    expect(AuthService.token()).toBeNull();
  }));

  it('restores a valid session from sessionStorage using /api/auth/me', inject(function (AuthService, $window, $httpBackend, $rootScope) {
    var token = jwtWithExp(Math.floor(Date.now() / 1000) + 120);
    $window.sessionStorage.setItem('srms.accessToken', token);
    $httpBackend.expectGET('/api/auth/me').respond(200, { userId: 4, designation: 'Student' });
    var restored;
    AuthService.restore().then(function (user) { restored = user; });
    $httpBackend.flush();
    $rootScope.$digest();
    expect(restored.userId).toBe(4);
    expect(AuthService.state.token).toBe(token);
  }));

  it('clears session data on logout', inject(function (AuthService, $window) {
    $window.sessionStorage.setItem('srms.accessToken', 'some-token');
    AuthService.state.user = { userId: 1 };
    AuthService.logout();
    expect($window.sessionStorage.getItem('srms.accessToken')).toBeNull();
    expect(AuthService.state.user).toBeNull();
  }));
});

describe('StudentService and role controllers', function () {
  beforeEach(module('srmsApp'));

  it('retrieves only the authenticated student own-record endpoint', inject(function ($controller, $rootScope, $httpBackend) {
    var scope = $rootScope.$new();
    $httpBackend.expectGET('/api/students/me').respond(200, { hasRecord: false, record: null });
    $controller('StudentController', { $scope: scope });
    $httpBackend.flush();
    scope.$digest();
    expect(scope.data.hasRecord).toBe(false);
    expect(scope.loading).toBe(false);
  }));

  it('uses the expected HTTP method, path and payload for StudentRecord CRUD', inject(function (StudentService, $httpBackend) {
    var body = { studentUserId: 7, enrollmentNumber: 'E-007', department: 'CSE', yearOfStudy: 2 };
    $httpBackend.expectPOST('/api/students', body).respond(201, { studentRecordId: 9 });
    StudentService.create(body);
    $httpBackend.flush();
    $httpBackend.expectPUT('/api/students/9', body).respond(200, { studentRecordId: 9 });
    StudentService.update(9, body);
    $httpBackend.flush();
    $httpBackend.expectDELETE('/api/students/9').respond(204);
    StudentService.remove(9);
    $httpBackend.flush();
  }));
});


describe('Registration and TeacherController workflows', function () {
  beforeEach(module('srmsApp'));

  it('sends Student registration without an invitation code', inject(function ($controller, $rootScope, $q) {
    var scope = $rootScope.$new();
    var register = jasmine.createSpy('register').and.returnValue($q.when({}));
    $controller('RegisterController', {
      $scope: scope,
      AuthService: { register: register },
      $location: { path: jasmine.createSpy('path') },
      NotificationService: { message: function () { return 'registration failed'; } }
    });
    scope.registerForm = { $invalid: false };
    scope.form = {
      name: 'Student Example', dateOfBirth: new Date(2002, 0, 2),
      designation: 'Student', email: 'student@example.test',
      password: 'a-long-test-password', confirmPassword: 'a-long-test-password'
    };
    scope.submit();
    scope.$digest();
    expect(register).toHaveBeenCalled();
    expect(register.calls.mostRecent().args[0].designation).toBe('Student');
    expect(register.calls.mostRecent().args[0].invitationCode).toBeUndefined();
  }));

  it('includes an invitation code for Teacher registration', inject(function ($controller, $rootScope, $q) {
    var scope = $rootScope.$new();
    var register = jasmine.createSpy('register').and.returnValue($q.when({}));
    $controller('RegisterController', {
      $scope: scope,
      AuthService: { register: register },
      $location: { path: jasmine.createSpy('path') },
      NotificationService: { message: function () { return 'registration failed'; } }
    });
    scope.registerForm = { $invalid: false };
    scope.form = {
      name: 'Teacher Example', dateOfBirth: new Date(1990, 0, 2),
      designation: 'Teacher', email: 'teacher@example.test',
      password: 'a-long-test-password', confirmPassword: 'a-long-test-password',
      invitationCode: 'one-time-invite-code'
    };
    scope.submit();
    scope.$digest();
    expect(register.calls.mostRecent().args[0].designation).toBe('Teacher');
    expect(register.calls.mostRecent().args[0].invitationCode).toBe('one-time-invite-code');
  }));

  it('loads Teacher registry through the list service and clears loading state', inject(function ($controller, $rootScope, $q) {
    var scope = $rootScope.$new();
    var list = jasmine.createSpy('list').and.returnValue(
  $q.when({
    data: {
      items: [{ studentRecordId: 3 }],
      page: 1,
      pageSize: 20,
      totalPages: 1,
      totalCount: 1
    }
  })
);
    $controller('TeacherController', {
      $scope: scope,
      StudentService: { list: list },
      NotificationService: { message: function () { return 'request failed'; } },
      $window: { setTimeout: function () { return 1; }, clearTimeout: function () {} }
    });
    scope.$digest();
    expect(list).toHaveBeenCalledWith(1, 20, '');
    expect(scope.result.items.length).toBe(1);
    expect(scope.loading).toBe(false);
  }));
});


describe('Authentication interceptor and login controller', function () {
  beforeEach(module('srmsApp'));

  it('adds bearer tokens only to same-origin API requests', inject(function (authInterceptor, AuthService) {
    var token = jwtWithExp(Math.floor(Date.now() / 1000) + 120);
    AuthService.state.token = token;
    var api = authInterceptor.request({ url: '/api/students', headers: {} });
    var external = authInterceptor.request({ url: 'https://example.test/api/students', headers: {} });
    expect(api.headers.Authorization).toBe('Bearer ' + token);
    expect(external.headers.Authorization).toBeUndefined();
  }));

  it('routes a successful Student login to the own-record page', inject(function ($controller, $rootScope, $q) {
    var scope = $rootScope.$new();
    var deferred = $q.defer();
    var path = jasmine.createSpy('path');
    $controller('LoginController', {
      $scope: scope,
      AuthService: { login: function () { return deferred.promise; } },
      $location: { path: path },
      NotificationService: { message: function () { return 'login failed'; } }
    });
    scope.loginForm = { $invalid: false };
    scope.form = { email: 'student@example.test', password: 'valid-password' };
    scope.submit();
    deferred.resolve({ designation: 'Student' });
    scope.$digest();
    expect(path).toHaveBeenCalledWith('/student/record');
  }));
});

