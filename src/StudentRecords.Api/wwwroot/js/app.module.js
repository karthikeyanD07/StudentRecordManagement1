(function(){
 'use strict';
 angular.module('srmsApp',['ngRoute'])
 .config(['$httpProvider',function($httpProvider){$httpProvider.interceptors.push('authInterceptor');}])
 .run(['$rootScope','AuthService',function($rootScope,AuthService){$rootScope.auth=AuthService.state;}])
 .controller('ShellController',['$scope','AuthService','$location',function($scope,AuthService,$location){$scope.auth=AuthService.state;$scope.logout=function(){AuthService.logout();$location.path('/login');};}]);
})();
