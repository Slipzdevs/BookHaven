import { TrendingDown, TrendingUp } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import type { KpiTone } from '../../data/sampleKpis'

const toneClasses: Record<KpiTone, string> = {
  amber: 'bg-amber-100 text-amber-700',
  blue: 'bg-blue-100 text-blue-700',
  emerald: 'bg-emerald-100 text-emerald-700',
  rose: 'bg-rose-100 text-rose-700',
}

type KpiCardProps = {
  title: string
  value: string
  icon: LucideIcon
  tone: KpiTone
  changePercent?: number
  changeLabel: string
}

export default function KpiCard({
  title,
  value,
  icon: Icon,
  tone,
  changePercent,
  changeLabel,
}: KpiCardProps) {
  const positive = (changePercent ?? 0) >= 0

  return (
    <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex items-start justify-between gap-3">
        <p className="text-sm font-medium text-slate-500">{title}</p>
        <div
          className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-lg ${toneClasses[tone]}`}
        >
          <Icon className="h-5 w-5" aria-hidden="true" />
        </div>
      </div>

      <p className="mt-2 text-3xl font-semibold text-slate-900">{value}</p>

      {changePercent !== undefined && (
        <p
          className={`mt-2 flex items-center gap-1 text-xs font-medium ${
            positive ? 'text-emerald-600' : 'text-rose-600'
          }`}
        >
          {positive ? (
            <TrendingUp className="h-4 w-4" aria-hidden="true" />
          ) : (
            <TrendingDown className="h-4 w-4" aria-hidden="true" />
          )}
          {`${positive ? '+' : '-'}${Math.abs(changePercent)}%`}
          <span className="font-normal text-slate-400">{changeLabel}</span>
        </p>
      )}
    </div>
  )
}