# Evaluator walkthrough

Use synthetic accounts and synthetic data only. Deliver Teacher invitation and evaluator credentials through a safe, separate channel; never include them in the public repository.

1. Open the verified public URL and register a Student without an invitation.
2. Attempt Teacher registration without an invitation and show rejection.
3. Use an operator-generated one-time invitation to register a Teacher.
4. Log in as Teacher and create a StudentRecord for the registered Student.
5. Demonstrate Teacher list, read, update and delete.
6. Log in as Student and show the read-only own-record view.
7. Call a Teacher-only API operation as Student and show 403.
8. Attempt another Student's record and show no data disclosure.
9. Demonstrate logout and token expiry.
10. Delete the StudentRecord as Teacher and show the Student account remains and displays the not-yet-assigned state.
