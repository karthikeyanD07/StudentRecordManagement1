(function(){
 'use strict';
 angular.module('srmsApp')
 .controller('TeacherController',['$scope','StudentService','NotificationService','$window',function($scope,students,notify,$window){
  $scope.search='';$scope.result={items:[],page:1,pageSize:20,totalPages:0,totalCount:0};$scope.loading=true;
  $scope.load=function(page){$scope.loading=true;students.list(page||1,20,$scope.search).then(function(r){$scope.result=r.data;},function(e){$scope.error=notify.message(e);}).finally(function(){$scope.loading=false;});};
  var timer; $scope.searchChanged=function(){if(timer)$window.clearTimeout(timer);timer=$window.setTimeout(function(){$scope.$apply(function(){$scope.load(1);});},250);};
  $scope.remove=function(r){if($scope.deletingId)return;if(!$window.confirm('Delete the StudentRecord for '+r.name+'? The linked Student account will remain.'))return;$scope.deletingId=r.studentRecordId;students.remove(r.studentRecordId).then(function(){$scope.message='Student record deleted. Student account retained.';$scope.load($scope.result.page);},function(e){$scope.error=notify.message(e);}).finally(function(){$scope.deletingId=null;});};
  $scope.load(1);
 }])
 .controller('TeacherFormController',['$scope','$routeParams','StudentService','NotificationService','$location',function($scope,$routeParams,students,notify,$location){
  $scope.isEdit=!!$routeParams.id;$scope.busy=false;$scope.form={yearOfStudy:1};$scope.eligible={items:[]};
  if($scope.isEdit){$scope.reloadRecord=function(){students.get($routeParams.id).then(function(r){var x=r.data;$scope.form={enrollmentNumber:x.enrollmentNumber,department:x.department,yearOfStudy:x.yearOfStudy,rowVersion:x.rowVersion};$scope.conflict=false;$scope.error=null;},function(e){$scope.error=notify.message(e);});};$scope.reloadRecord();}
  else {$scope.eligibleSearch='';$scope.loadEligible=function(page){students.eligible(page,20,$scope.eligibleSearch).then(function(r){$scope.eligible=r.data;},function(e){$scope.error=notify.message(e);});};$scope.loadEligible(1);}
  $scope.submit=function(){if($scope.busy||$scope.recordForm.$invalid)return;$scope.busy=true;$scope.error=null;
   var action=$scope.isEdit?students.update($routeParams.id,$scope.form):students.create($scope.form);
   action.then(function(r){$scope.message='Student record saved.';$location.path('/teacher/students/'+(r.data.studentRecordId||$routeParams.id));},function(e){$scope.error=notify.message(e);if(e.status===409){$scope.conflict=true;$scope.error+=' Reload the latest record before retrying.';}}).finally(function(){$scope.busy=false;});
  };
 }])
 .controller('TeacherDetailController',['$scope','$routeParams','StudentService','NotificationService','$location','$window',function($scope,$routeParams,students,notify,$location,$window){
  students.get($routeParams.id).then(function(r){$scope.record=r.data;},function(e){$scope.error=notify.message(e);});
  $scope.remove=function(){if($scope.deleting||!$window.confirm('Delete this StudentRecord only? The Student account remains.'))return;$scope.deleting=true;students.remove($routeParams.id).then(function(){$location.path('/teacher/students');},function(e){$scope.error=notify.message(e);}).finally(function(){$scope.deleting=false;});};
 }]);
})();
