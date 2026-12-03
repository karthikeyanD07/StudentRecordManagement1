(function(){
 'use strict';
 angular.module('srmsApp')
 .controller('LoginController',['$scope','AuthService','$location','NotificationService',function($scope,auth,$location,notify){
  $scope.form={};$scope.busy=false;$scope.error=null;
  $scope.submit=function(){if($scope.busy||$scope.loginForm.$invalid)return;$scope.busy=true;$scope.error=null;auth.login($scope.form).then(function(u){$location.path(u.designation==='Teacher'?'/teacher/students':'/student/record');},function(e){$scope.error=notify.message(e);$scope.form.password='';}).finally(function(){$scope.busy=false;});};
 }])
 .controller('RegisterController',['$scope','AuthService','$location','NotificationService',function($scope,auth,$location,notify){
  $scope.roles=['Student','Teacher'];$scope.form={designation:'Student'};$scope.busy=false;$scope.maxDob=new Date().toISOString().slice(0,10);
  $scope.submit=function(){if($scope.busy||$scope.registerForm.$invalid)return;if($scope.form.password!==$scope.form.confirmPassword){$scope.error='Passwords do not match.';return;}
   var payload={name:$scope.form.name,dateOfBirth:[$scope.form.dateOfBirth.getFullYear(),String($scope.form.dateOfBirth.getMonth()+1).padStart(2,'0'),String($scope.form.dateOfBirth.getDate()).padStart(2,'0')].join('-'),designation:$scope.form.designation,email:$scope.form.email,password:$scope.form.password};
   if(payload.designation==='Teacher')payload.invitationCode=$scope.form.invitationCode;
   $scope.busy=true;$scope.error=null;$scope.success=null;
   auth.register(payload).then(function(){$scope.success='Account created. Please sign in.';$scope.form.password='';$scope.form.confirmPassword='';},function(e){$scope.error=notify.message(e);$scope.form.password='';$scope.form.confirmPassword='';}).finally(function(){$scope.busy=false;});
  };
 }]);
})();
