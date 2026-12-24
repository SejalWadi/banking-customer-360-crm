# banking-customer-360-crm

## Customer Profile API

`CustomerProfile.Api` exposes customer profile endpoints at `/api/customers` and a demo login at `/api/auth/login`. The development configuration uses LocalDB and demo credentials (`demo` / `ChangeMe123!`); the development JWT signing key and credentials are for local testing only. Configure `ConnectionStrings__CustomerDb`, `Jwt__SigningKey`, `DemoCredentials__Username`, and `DemoCredentials__Password` through a secure configuration provider before running outside Development. The signing key must be at least 32 UTF-8 bytes.

Customer endpoints require `Authorization: Bearer <token>`. Customer schema and sample records are configured in EF Core; apply an EF Core migration to create/update the SQL Server database.
