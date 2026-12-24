# Northstar 360 — Relationship Desk

Angular customer relationship workspace targeting the API gateway at `http://localhost:5095`.

## Run locally

Start the API services and gateway, then run `npm install --legacy-peer-deps` and `npm start` in this directory. Open `http://localhost:4200/login`. Local demo credentials: `demo` / `ChangeMe123!`. Change `src/environments/environment.ts` when using a different gateway URL.

The gateway CORS policy allows this frontend origin.

## Screens

- `/login` signs in through `POST /api/auth/login` and stores the access token in local storage.
- `/customers` searches profiles through `GET /api/customers?q=...`.
- `/customers/:id` loads profile, accounts, complaints, service requests, and communications concurrently; ledger activity is loaded for each returned account. Pending service requests enforce maker-checker behavior through the API.

## Build and tests

```bash
npm run build
npm test -- --watch=false
```
