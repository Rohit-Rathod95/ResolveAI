# ResolveAI frontend

ResolveAI is a role-aware customer support workspace built with React, TypeScript, Vite, Tailwind CSS, React Router, Axios, TanStack Query, React Hook Form, and Zod.

## Development

```sh
npm install
npm run dev
npm run build
npm run lint
```

The Vite development server proxies `/api` requests to `http://localhost:5070`. Set `VITE_API_BASE_URL` to override the API base URL when needed.

## Integrated backend capabilities

- Authentication: `POST /api/auth/login`, `POST /api/auth/register`, and `GET /api/auth/me`
- Tickets: `GET` and `POST /api/tickets`, plus ticket detail, assignment, status, and priority endpoints
- Conversations: paged `GET` and `POST /api/tickets/{ticketId}/messages`
- Organization members: admin-authorized list/create, role change, activate, and deactivate endpoints under `/api/members`
- Organization details: `GET /api/organizations/{id}` for the signed-in user's organization

The UI follows the API's role checks, paged ticket query contract, numeric enum request bodies, message visibility rules, and ticket status transition rules. Organization and profile editing, password changes, uploads, realtime updates, and AI features are not exposed because the current backend has no corresponding endpoints.
