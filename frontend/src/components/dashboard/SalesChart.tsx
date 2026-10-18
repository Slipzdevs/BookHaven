import { sampleDailySales } from '../../data/sampleSales'
import { useLanguage } from '../../i18n/LanguageContext'
import { useFormatters } from '../../i18n/useFormatters'

export default function SalesChart() {
  const { t } = useLanguage()
  const fmt = useFormatters()
  const maxAmount = Math.max(...sampleDailySales.map((point) => point.amount))

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-2">
        <div>
          <h2 className="text-base font-semibold text-slate-900">
            {t('chart.salesTitle')}
          </h2>
          <p className="text-sm text-slate-500">{t('chart.salesSubtitle')}</p>
        </div>
        <span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-xs font-medium text-amber-800">
          {t('dashboard.sampleBadge')}
        </span>
      </div>

      <div
        role="img"
        aria-label={t('chart.salesAria')}
        className="mt-6 flex gap-2 sm:gap-4"
      >
        {sampleDailySales.map((point) => {
          const heightPercent = (point.amount / maxAmount) * 100
          const isHighest = point.amount === maxAmount

          return (
            <div
              key={point.date}
              className="flex min-w-0 flex-1 flex-col items-center gap-1"
            >
              <span className="text-[10px] font-medium text-slate-500 sm:text-xs">
                {fmt.currencyWhole.format(point.amount)}
              </span>
              <div className="flex h-40 w-full items-end justify-center">
                <div
                  className={`w-full max-w-10 rounded-t-md ${
                    isHighest ? 'bg-amber-500' : 'bg-navy-700'
                  }`}
                  style={{ height: `${heightPercent}%` }}
                  title={fmt.currency.format(point.amount)}
                />
              </div>
              <span className="text-xs text-slate-500">
                {fmt.weekday.format(new Date(point.date))}
              </span>
            </div>
          )
        })}
      </div>
    </section>
  )
}
