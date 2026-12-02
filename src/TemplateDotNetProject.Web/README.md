# TemplateDotNetProject.Web

Typed React client for the universal authentication template.

```bash
npm install
npm run dev      # http://localhost:5173, proxies /api to the LinuxLocal HTTP endpoint at http://localhost:5000
npm run build    # type-check + production bundle
npm run lint
```

Configuration:

- `VITE_API_URL` — API base URL. Defaults to `/api` (the Vite proxy or nginx
  handles forwarding).

The client includes:

- Login, registration and email-verification screens.
- Access-token persistence with a single-flight Axios refresh queue.
- Zustand stores for the session and effective permissions.
- Protected routes and a permission-guarded administration example.

See the repository root [`readme.md`](../../readme.md) for the full setup,
environment variables, API contract and deployment notes.
