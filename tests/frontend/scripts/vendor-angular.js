const fs=require('fs'),path=require('path');
const root=path.resolve(__dirname,'../../..');
const dest=path.join(root,'src/StudentRecords.Api/wwwroot/lib');
fs.mkdirSync(dest,{recursive:true});
for(const [src,out] of [
 ['angular/angular.min.js','angular.min.js'],
 ['angular-route/angular-route.min.js','angular-route.min.js']
]){
 const file=path.join(__dirname,'../node_modules',src);
 if(!fs.existsSync(file)){console.error('Missing '+src+'; run npm ci first.');process.exitCode=1;continue;}
 fs.copyFileSync(file,path.join(dest,out));
}
