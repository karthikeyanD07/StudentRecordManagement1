# Jasmine/Karma frontend tests and runtime assets

From `tests/frontend`:

1. Restore the pinned Node.js LTS version recorded by the repository.
2. Run `npm ci` to restore the exact dependency tree from `package-lock.json`.
3. Run `npm run vendor` to copy AngularJS 1.8.3 and angular-route 1.8.3 into `src/StudentRecords.Api/wwwroot/lib`.
4. Run `npm test` to execute Jasmine/Karma in ChromeHeadless.

The API serves these local files from `wwwroot/lib`; it does not use a public CDN. The ASP.NET Core Release publish target also runs the vendor step before computing publish files. A fresh clone therefore requires Node.js/npm and a valid committed lockfile before `dotnet publish`.

The checked-in lockfile in the supplied baseline was incomplete (it contained no resolved package records). It could not be regenerated in this execution environment because the npm registry was unreachable and the npm cache was empty. Do not treat `npm ci` or frontend tests as verified until a complete lockfile has been generated in a network-enabled environment and committed.
