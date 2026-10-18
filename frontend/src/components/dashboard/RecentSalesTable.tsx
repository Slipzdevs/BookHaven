import { sampleRecentSales } from '../../data/sampleSales'
import type { SaleStatus } from '../../data/sampleSales'
import { useLanguage } from '../../i18n/LanguageContext'
import { useFormatters } from '../../i18n/useFormatters'
import type { TranslationKey } from '../../i18n/translations'

const statusKeys: Record<SaleStatus, TranslationKey> = {
  completed: 'status.completed',
  pending: 'status.pending',
  refunded: 'status.refunded',
}

const statusClasses: Record<SaleStatus, string> = {
  completed: 'bg-emerald-100 text-emerald-700',
  pending: 'bg-amber-100 text-amber-800',
  refunded: 'bg-slate-200 text-slate-700',
}

export default function RecentSalesTable() {
  const { t } = useLanguage()
  const fmt = useFormatters()

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-2">
        <h2 className="text-base font-semibold text-slate-900">
          {t('sales.recentTitle')}
        </h2>
        <span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-xs font-medium text-amber-800">
          {t('dashboard.sampleBadge')}
        </span>
      </div>

      <div className="mt-4 overflow-x-auto">
        <table className="w-full min-w-[32rem] text-left text-sm">
          <thead>
            <tr className="border-b border-slate-200 text-xs text-slate-500">
              <th scope="col" className="py-2 pr-4 font-medium">
                {t('sales.col.order')}
              </th>
              <th scope="col" className="py-2 pr-4 font-medium">
                {t('sales.col.customer')}
              </th>
              <th scope="col" className="py-2 pr-4 font-medium">
                {t('sales.col.date')}
              </th>
              <th scope="col" className="py-2 pr-4 text-right font-medium">
                {t('sales.col.total')}
              </th>
              <th scope="col" className="py-2 font-medium">
                {t('sales.col.status')}
              </th>
            </tr>
          </thead>
          <tbody>
            {sampleRecentSales.map((sale) => (
              <tr key={sale.id} className="border-b border-slate-100 last:border-0">
                <td className="py-3 pr-4 font-medium text-slate-900">
                  {sale.orderNo}
                </td>
                <td className="py-3 pr-4 text-slate-700">{sale.customer}</td>
                <td className="py-3 pr-4 text-slate-500">
                  {fmt.date.format(new Date(sale.date))}
                </td>
                <td className="py-3 pr-4 text-right font-medium text-slate-900">
                  {fmt.currency.format(sale.total)}
                </td>
                <td className="py-3">
                  <span
                    className={`rounded-full px-2.5 py-0.5 text-xs font-medium ${statusClasses[sale.status]}`}
                  >
                    {t(statusKeys[sale.status])}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  )
}
