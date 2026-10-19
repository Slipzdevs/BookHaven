import AppLayout from './components/layout/AppLayout'
import InventoryPanel from './components/dashboard/InventoryPanel'
import KpiCard from './components/dashboard/KpiCard'
import RecentSalesTable from './components/dashboard/RecentSalesTable'
import SalesChart from './components/dashboard/SalesChart'
import { sampleKpis } from './data/sampleKpis'
import { useLanguage } from './i18n/LanguageContext'
import { useFormatters } from './i18n/useFormatters'

export default function App() {
  const { t } = useLanguage()
  const fmt = useFormatters()

  return (
    <AppLayout>
      <div className="flex flex-wrap items-center gap-3">
        <h1 className="text-2xl font-semibold text-slate-900">
          {t('dashboard.title')}
        </h1>
        <span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-xs font-medium text-amber-800">
          {t('dashboard.sampleBadge')}
        </span>
      </div>
      <p className="mt-1 text-sm text-slate-500">{t('dashboard.subtitle')}</p>

      <div className="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {sampleKpis.map((kpi) => (
          <KpiCard
            key={kpi.id}
            title={t(kpi.titleKey)}
            value={
              kpi.format === 'currency'
                ? fmt.currency.format(kpi.value)
                : fmt.number.format(kpi.value)
            }
            icon={kpi.icon}
            tone={kpi.tone}
            changePercent={kpi.changePercent}
            changeLabel={t('kpi.vsLastMonth')}
          />
        ))}
      </div>

      <div className="mt-6 grid gap-6 xl:grid-cols-5">
        <div className="min-w-0 xl:col-span-3">
          <SalesChart />
        </div>
        <div className="min-w-0 xl:col-span-2">
          <InventoryPanel />
        </div>
      </div>

      <div className="mt-6">
        <RecentSalesTable />
      </div>
    </AppLayout>
  )
}
