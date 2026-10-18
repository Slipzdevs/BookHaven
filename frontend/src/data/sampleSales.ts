export type DailySales = {
  date: string
  amount: number
}

export type SaleStatus = 'completed' | 'pending' | 'refunded'

export type RecentSale = {
  id: string
  orderNo: string
  customer: string
  date: string
  total: number
  status: SaleStatus
}

export const sampleDailySales: DailySales[] = [
  { date: '2026-10-13T00:00:00Z', amount: 1320.4 },
  { date: '2026-10-14T00:00:00Z', amount: 1585.75 },
  { date: '2026-10-15T00:00:00Z', amount: 1210 },
  { date: '2026-10-16T00:00:00Z', amount: 1842.3 },
  { date: '2026-10-17T00:00:00Z', amount: 2105.9 },
  { date: '2026-10-18T00:00:00Z', amount: 2380.2 },
  { date: '2026-10-19T00:00:00Z', amount: 2035.95 },
]

export const sampleRecentSales: RecentSale[] = [
  {
    id: 's1',
    orderNo: 'BH-1048',
    customer: 'Sophea Chan',
    date: '2026-10-19T00:00:00Z',
    total: 48.5,
    status: 'completed',
  },
  {
    id: 's2',
    orderNo: 'BH-1047',
    customer: 'Dara Kim',
    date: '2026-10-19T00:00:00Z',
    total: 126,
    status: 'pending',
  },
  {
    id: 's3',
    orderNo: 'BH-1046',
    customer: 'Maly Sok',
    date: '2026-10-18T00:00:00Z',
    total: 32.75,
    status: 'completed',
  },
  {
    id: 's4',
    orderNo: 'BH-1045',
    customer: 'Vannak Heng',
    date: '2026-10-18T00:00:00Z',
    total: 89.9,
    status: 'completed',
  },
  {
    id: 's5',
    orderNo: 'BH-1044',
    customer: 'Srey Neang Lim',
    date: '2026-10-17T00:00:00Z',
    total: 54.2,
    status: 'refunded',
  },
  {
    id: 's6',
    orderNo: 'BH-1043',
    customer: 'Rithy Pich',
    date: '2026-10-17T00:00:00Z',
    total: 210.4,
    status: 'completed',
  },
]
