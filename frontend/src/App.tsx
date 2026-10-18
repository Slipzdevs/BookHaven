import AppLayout from './components/layout/AppLayout'
import KpiCard from './components/dashboard/KpiCard'
import { sampleKpis } from './data/sampleKpis'
import { useLanguage } from './i18n/LanguageContext'

export default function App() {
  const { language, t } = useLanguage()

  const locale = language === 'km' ? 'km-KH' : 'en-US'
  const currencyFormat = new Intl.NumberFormat(locale, {
    style: 'currency',
    currency: 'USD',
  })
  const numberFormat = new Intl.NumberFormat(locale)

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
                ? currencyFormat.format(kpi.value)
                : numberFormat.format(kpi.value)
            }
            icon={kpi.icon}
            tone={kpi.tone}
            changePercent={kpi.changePercent}
            changeLabel={t('kpi.vsLastMonth')}
          />
        ))}
      </div>
    </AppLayout>
  )
}
