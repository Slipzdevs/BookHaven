import { sampleLowStockBooks } from '../../data/sampleInventory'
import type { LowStockBook } from '../../data/sampleInventory'
import { useLanguage } from '../../i18n/LanguageContext'
import { useFormatters } from '../../i18n/useFormatters'
import type { TranslationKey } from '../../i18n/translations'

type StockStatus = 'out' | 'critical' | 'low'

const statusKeys: Record<StockStatus, TranslationKey> = {
  out: 'inventory.status.out',
  critical: 'inventory.status.critical',
  low: 'inventory.status.low',
}

const badgeClasses: Record<StockStatus, string> = {
  out: 'bg-rose-600 text-white',
  critical: 'bg-rose-100 text-rose-700',
  low: 'bg-amber-100 text-amber-800',
}

const barClasses: Record<StockStatus, string> = {
  out: 'bg-rose-500',
  critical: 'bg-rose-500',
  low: 'bg-amber-500',
}

function getStockStatus(book: LowStockBook): StockStatus {
  if (book.stock <= 0) return 'out'
  if (book.reorderLevel > 0 && book.stock / book.reorderLevel <= 0.5) {
    return 'critical'
  }
  return 'low'
}

export default function InventoryPanel() {
  const { t } = useLanguage()
  const fmt = useFormatters()

  return (
    <section className="min-w-0 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-2">
        <div>
          <h2 className="text-base font-semibold text-slate-900">
            {t('inventory.title')}
          </h2>
          <p className="text-sm text-slate-500">{t('inventory.subtitle')}</p>
        </div>
        <span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-xs font-medium text-amber-800">
          {t('dashboard.sampleBadge')}
        </span>
      </div>

      <ul className="mt-4 divide-y divide-slate-100">
        {sampleLowStockBooks.map((book) => {
          const status = getStockStatus(book)
          const percent =
            book.reorderLevel > 0
              ? Math.min(100, (book.stock / book.reorderLevel) * 100)
              : 0

          return (
            <li key={book.id} className="py-3">
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="truncate text-sm font-medium text-slate-900">
                    {book.title}
                  </p>
                  <p className="truncate text-xs text-slate-500">{book.author}</p>
                </div>
                <span
                  className={`shrink-0 whitespace-nowrap rounded-full px-2.5 py-0.5 text-xs font-medium ${badgeClasses[status]}`}
                >
                  {t(statusKeys[status])}
                </span>
              </div>

              <div className="mt-2 flex items-center gap-3">
                <div
                  role="progressbar"
                  aria-label={book.title}
                  aria-valuemin={0}
                  aria-valuemax={book.reorderLevel}
                  aria-valuenow={book.stock}
                  className="h-2 flex-1 overflow-hidden rounded-full bg-slate-100"
                >
                  <div
                    className={`h-full rounded-full ${barClasses[status]}`}
                    style={{ width: `${percent}%` }}
                  />
                </div>
                <span className="shrink-0 text-xs font-medium text-slate-600">
                  {fmt.number.format(book.stock)} /{' '}
                  {fmt.number.format(book.reorderLevel)}
                </span>
              </div>
            </li>
          )
        })}
      </ul>

      <p className="mt-3 text-xs text-slate-400">{t('inventory.legend')}</p>
    </section>
  )
}
