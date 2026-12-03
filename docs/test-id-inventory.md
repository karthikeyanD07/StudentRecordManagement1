# Stable test-ID inventory

IDs are deterministic, unique in the rendered page and independent of CSS/copy. Dynamic row actions append the record ID.

| Screen / element | data-testid |
|---|---|
| Login email | `login-email` |
| Login password | `login-password` |
| Login submit | `login-submit` |
| Login error | `login-error` |
| Registration name | `register-name` |
| Registration DOB | `register-date-of-birth` |
| Registration designation | `register-designation` |
| Registration email | `register-email` |
| Registration password | `register-password` |
| Teacher invitation input | `register-invitation-code` |
| Registration submit | `register-submit` |
| Teacher student list | `teacher-student-list` |
| Teacher search | `teacher-student-search` |
| Teacher create action | `teacher-student-create` |
| Eligible Student selector | `student-record-user-select` |
| Enrollment number | `student-record-enrollment` |
| Department | `student-record-department` |
| Year of study | `student-record-year` |
| Record save | `student-record-save` |
| Record cancel | `student-record-cancel` |
| Delete confirmation trigger | `student-record-delete-confirm-{studentRecordId}` |
| Student own-record view | `student-own-record` |
| Student no-record state | `student-no-record` |
| Logout | `app-logout` |

For record-specific actions use `student-record-view-{studentRecordId}`, `student-record-edit-{studentRecordId}`, and `student-record-delete-{studentRecordId}`. Never use row position or random values.
