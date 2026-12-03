(function(){
 'use strict';
 angular.module('srmsApp').config(['$routeProvider','$locationProvider',function($routeProvider,$locationProvider){
  function roleGuard(role){return ['AuthService','$q','$location',function(AuthService,$q,$location){return AuthService.ensure().then(function(user){if(role&&user.designation!==role){$location.path('/forbidden');return $q.reject('forbidden');}return user;},function(){$location.path('/login');return $q.reject('unauthorized');});}];}
  $locationProvider.hashPrefix('');
  $routeProvider
   .when('/login',{templateUrl:'/views/login.html',publicOnly:true})
   .when('/register',{templateUrl:'/views/register.html',publicOnly:true})
   .when('/teacher/students',{templateUrl:'/views/teacher-list.html',resolve:{auth:roleGuard('Teacher')}})
   .when('/teacher/students/new',{templateUrl:'/views/teacher-form.html',resolve:{auth:roleGuard('Teacher')}})
   .when('/teacher/students/:id',{templateUrl:'/views/teacher-detail.html',resolve:{auth:roleGuard('Teacher')}})
   .when('/teacher/students/:id/edit',{templateUrl:'/views/teacher-form.html',resolve:{auth:roleGuard('Teacher')}})
   .when('/student/record',{templateUrl:'/views/student-record.html',resolve:{auth:roleGuard('Student')}})
   .when('/forbidden',{templateUrl:'/views/forbidden.html'})
   .when('/not-found',{templateUrl:'/views/not-found.html'})
   .when('/',{redirectTo:'/login'})
   .otherwise({redirectTo:'/not-found'});
 }]).run(['$rootScope','$location','AuthService',function($rootScope,$location,AuthService){
  $rootScope.$on('$routeChangeStart',function(e,next){if(next&&next.publicOnly&&AuthService.state.user){$location.path(AuthService.state.user.designation==='Teacher'?'/teacher/students':'/student/record');}});
 }]);
})();
