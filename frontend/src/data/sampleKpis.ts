import { BookOpen, DollarSign, ShoppingBag, TriangleAlert } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import type { TranslationKey } from '../i18n/translations'

// ------------------------------------------------------------------
// SAMPLE DATA ONLY. These numbers are made up for the design preview.
// They will be replaced by real data from the backend API later.
// ------------------------------------------------------------------

export type KpiTone = 'amber' | 'blue' | 'emerald' | 'rose'

export type SampleKpi = {
  id: string
  titleKey: TranslationKey
  value: number
  format: 'currency' | 'number'
  changePercent?: number
  icon: LucideIcon
  tone: KpiTone
}

export const sampleKpis: SampleKpi[] = [
  {
    id: 'total-sales',
    titleKey: 'kpi.totalSales',
    value: 12480.5,
    format: 'currency',
    changePercent: 8.2,
    icon: DollarSign,
    tone: 'emerald',
  },
  {
    id: 'orders',
    titleKey: 'kpi.orders',
    value: 342,
    format: 'number',
    changePercent: 3.5,
    icon: ShoppingBag,
    tone: 'blue',
  },
  {
    id: 'books-in-stock',
    titleKey: 'kpi.booksInStock',
    value: 4820,
    format: 'number',
    changePercent: -1.4,
    icon: BookOpen,
    tone: 'amber',
  },
  {
    id: 'low-stock',
    titleKey: 'kpi.lowStock',
    value: 17,
    format: 'number',
    icon: TriangleAlert,
    tone: 'rose',
  },
]