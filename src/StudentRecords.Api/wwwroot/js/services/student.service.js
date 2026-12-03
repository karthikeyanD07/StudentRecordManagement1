(function(){'use strict';angular.module('srmsApp').factory('StudentService',['ApiService',function(api){return {
 list:function(page,pageSize,search){return api.get('/api/students',{page:page,pageSize:pageSize,search:search||''});},
 eligible:function(page,pageSize,search){return api.get('/api/students/eligible-accounts',{page:page||1,pageSize:pageSize||20,search:search||''});},
 get:function(id){return api.get('/api/students/'+id);},mine:function(){return api.get('/api/students/me');},
 create:function(data){return api.post('/api/students',data);},update:function(id,data){return api.put('/api/students/'+id,data);},remove:function(id){return api.remove('/api/students/'+id);}
};}]);})();
