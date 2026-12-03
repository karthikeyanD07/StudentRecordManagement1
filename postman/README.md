# Postman API Acceptance

## Prerequisites
- Start the StudentRecords API through 64-bit IIS Express on port 5187.
- Ensure the API uses the dedicated `SRMS_TestOnly` database.
- Import the collection and local environment JSON files into Postman.

## Before running
1. Select the `Student Records Management - Local` environment.
2. Generate a fresh Teacher invitation using the local TeacherInviteTool.
3. Set the `teacherInvitationCode` environment variable locally in Postman. Do not export or commit its value.
4. Run the collection in Collection Runner, in the listed order.
5. Use a fresh invitation for each complete run. Teacher invitations are single-use.

## Safety
- Uses synthetic test identities and data only.
- Do not use real student information.
- Do not point this collection at a public or production database.
- Do not share an environment export containing the invitation code.
- Login is rate limited. Avoid repeatedly rerunning failed login requests.

## Expected coverage
Student registration/login, no-record state, invitation-protected Teacher registration, Teacher login, eligible accounts, record create/read/update, stale rowVersion conflict, Student ownership, forbidden Teacher operations, delete and account retention.

## Notes
The collection does not replace the automated xUnit/Moq, SQL integration or Jasmine/Karma test suites. It exercises the running HTTP API.
