# BookHaven

Bookstore management system (admin dashboard), built as a learning project.

## Current status

- Frontend: React + TypeScript + Vite + Tailwind CSS. The dashboard layout, English/Khmer switcher, KPI cards, sales chart, recent sales table, and inventory panel exist. **All dashboard data is sample data**, not real.
- Backend (ASP.NET Core Web API) and database (MySQL): **not created yet**.
- Khmer translations have not yet been reviewed by a Khmer speaker.

## Run the frontend

```powershell
cd frontend
npm install
npm run dev
```

Then open the address Vite prints (usually http://localhost:5173/).

## Checks

```powershell
cd frontend
npm run lint
npm run build
```
