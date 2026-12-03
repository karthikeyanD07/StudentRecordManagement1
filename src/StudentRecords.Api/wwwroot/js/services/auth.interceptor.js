(function(){
 'use strict';
 angular.module('srmsApp').factory('authInterceptor',['$q','$injector',function($q,$injector){
  var redirecting=false;
  return {request:function(config){var token=$injector.get('AuthService').token();if(token&&config.url.indexOf('/api/')===0){config.headers=config.headers||{};config.headers.Authorization='Bearer '+token;}return config;},
   responseError:function(rejection){var auth=$injector.get('AuthService');if(rejection.status===401&&!redirecting){redirecting=true;auth.logout();$injector.get('$location').path('/login');$injector.get('$rootScope').$evalAsync(function(){redirecting=false;});}return $q.reject(rejection);}};
 }]);
})();
