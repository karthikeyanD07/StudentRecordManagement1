# Third-party notices

## Runtime
- AngularJS 1.8.3 — MIT license.
- angular-route 1.8.3 — MIT license; distributed with AngularJS.
- Runtime files are installed from the pinned npm packages and copied into `src/StudentRecords.Api/wwwroot/lib` by `tests/frontend/scripts/vendor-angular.js`. No runtime CDN is used. Preserve the package license files/notices when distributing vendored runtime files.

## Test/development dependencies
- Jasmine, Karma, karma-jasmine, karma-chrome-launcher and karma-junit-reporter are development/test-only npm dependencies. Their licenses are included in their npm package distributions.
- Microsoft.Data.SqlClient, ASP.NET Core/JWT packages, xUnit and Moq are declared in project files and retain their respective upstream licenses.

This project does not include commercial UI kits, icon packs, hosted analytics, email services, external identity providers or paid SDKs.
