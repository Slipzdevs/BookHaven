export type LowStockBook = {
  id: string
  title: string
  author: string
  stock: number
  reorderLevel: number
}

export const sampleLowStockBooks: LowStockBook[] = [
  {
    id: 'b1',
    title: 'Tales of the Mekong',
    author: 'Dara Vong',
    stock: 2,
    reorderLevel: 10,
  },
  {
    id: 'b2',
    title: 'The Silent River',
    author: 'Maly Keo',
    stock: 0,
    reorderLevel: 8,
  },
  {
    id: 'b3',
    title: 'Basic Khmer Grammar',
    author: 'Vannak Ros',
    stock: 4,
    reorderLevel: 12,
  },
  {
    id: 'b4',
    title: 'Modern Web Design',
    author: 'Chenda Meas',
    stock: 6,
    reorderLevel: 10,
  },
  {
    id: 'b5',
    title: 'Garden of Lanterns',
    author: 'Rithy Oum',
    stock: 7,
    reorderLevel: 10,
  },
]
