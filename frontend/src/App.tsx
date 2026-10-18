import AppLayout from './components/layout/AppLayout'

// PLACEHOLDER content: real dashboard widgets and data come in later tasks.
const placeholderCards = ['Total sales', 'Books in stock', 'Low stock items']

export default function App() {
  return (
    <AppLayout>
      <h1 className="text-2xl font-semibold text-slate-900">Dashboard</h1>
      <p className="mt-1 text-sm text-slate-500">
        Layout shell only. The cards below are placeholders.
      </p>

      <div className="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {placeholderCards.map((title) => (
          <div
            key={title}
            className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm"
          >
            <p className="text-sm font-medium text-slate-500">{title}</p>
            <p className="mt-2 text-3xl font-semibold text-slate-900">&mdash;</p>
            <p className="mt-1 text-xs text-slate-400">Placeholder</p>
          </div>
        ))}
      </div>
    </AppLayout>
  )
}
