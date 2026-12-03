module.exports = function (config) {
  config.set({
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-route/angular-route.js',
      'node_modules/angular-mocks/angular-mocks.js',
      '../../src/StudentRecords.Api/wwwroot/js/app.module.js',
      '../../src/StudentRecords.Api/wwwroot/js/services/auth.service.js',
      '../../src/StudentRecords.Api/wwwroot/js/services/api.service.js',
      '../../src/StudentRecords.Api/wwwroot/js/services/student.service.js',
      '../../src/StudentRecords.Api/wwwroot/js/services/auth.interceptor.js',
      '../../src/StudentRecords.Api/wwwroot/js/services/notification.service.js',
      '../../src/StudentRecords.Api/wwwroot/js/controllers/auth.controller.js',
      '../../src/StudentRecords.Api/wwwroot/js/controllers/teacher.controller.js',
      '../../src/StudentRecords.Api/wwwroot/js/controllers/student.controller.js',
      'spec/**/*.spec.js'
    ],
    browsers: ['ChromeHeadless'],
    singleRun: true,
    reporters: ['progress', 'junit'],
    junitReporter: { outputDir: '../TestResults/frontend', outputFile: 'karma-results.xml', useBrowserName: false },
    client: { jasmine: { random: false } }
  });
};
