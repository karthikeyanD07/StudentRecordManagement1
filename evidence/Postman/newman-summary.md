# Postman API Verification — Sanitized Summary

Execution environment: Local IIS Express
Base URL: http://localhost:5187
Execution method: Newman

## Results

- Requests executed: 16
- Requests failed: 0
- Assertions: 26
- Assertions failed: 0
- Newman exit code: 0

## Verified workflows

| Workflow | Expected result |
|---|---:|
| Student registration | 201 |
| Student login | 200 |
| Student initially has no record | 200 |
| Teacher registration without invitation | 400 |
| Teacher registration with invitation | 201 |
| Teacher login | 200 |
| Eligible student accounts | 200 |
| Teacher creates student record | 201 |
| Teacher retrieves student record | 200 |
| Teacher updates student record | 200 |
| Stale rowVersion update | 409 |
| Student views own record | 200 |
| Student cannot list all records | 403 |
| Student cannot create records | 403 |
| Teacher deletes student record | 204 |
| Student record absent after deletion | 200 |

No passwords, access tokens, invitation codes, or authentication response bodies are included in this summary.
