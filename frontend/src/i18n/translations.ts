const en = {
  'app.name': 'BookHaven',

  'nav.main': 'Main navigation',
  'nav.open': 'Open navigation menu',
  'nav.close': 'Close navigation menu',
  'nav.dashboard': 'Dashboard',
  'nav.books': 'Books',
  'nav.inventory': 'Inventory',
  'nav.purchases': 'Purchases',
  'nav.sales': 'Sales',
  'nav.customers': 'Customers',
  'nav.reports': 'Reports',
  'nav.settings': 'Settings',

  'header.search': 'Search books, customers...',
  'header.notifications': 'Notifications',
  'language.label': 'Language',

  'user.name': 'Admin',
  'user.note': 'Sample user (placeholder)',

  'dashboard.title': 'Dashboard',
  'dashboard.subtitle': 'Overview of your bookstore',
  'dashboard.sampleBadge': 'Sample data',

  'kpi.totalSales': 'Total sales',
  'kpi.orders': 'Orders',
  'kpi.booksInStock': 'Books in stock',
  'kpi.lowStock': 'Low stock items',
  'kpi.vsLastMonth': 'vs last month',

  'chart.salesTitle': 'Sales overview',
  'chart.salesSubtitle': 'Last 7 days',
  'chart.salesAria': 'Bar chart of daily sales for the last 7 days',

  'sales.recentTitle': 'Recent sales',
  'sales.col.order': 'Order',
  'sales.col.customer': 'Customer',
  'sales.col.date': 'Date',
  'sales.col.total': 'Total',
  'sales.col.status': 'Status',

  'status.completed': 'Completed',
  'status.pending': 'Pending',
  'status.refunded': 'Refunded',

  'inventory.title': 'Low stock books',
  'inventory.subtitle': 'Books below their reorder level',
  'inventory.legend': 'Stock on hand / reorder level',
  'inventory.status.out': 'Out of stock',
  'inventory.status.critical': 'Critical',
  'inventory.status.low': 'Low',
}

export type Language = 'en' | 'km'
export type TranslationKey = keyof typeof en

// Typing km as Record<TranslationKey, string> makes TypeScript report an
// error if a key is ever missing from the Khmer list.
const km: Record<TranslationKey, string> = {
  'app.name': 'BookHaven',

  'nav.main': 'ម៉ឺនុយមេ',
  'nav.open': 'បើកម៉ឺនុយ',
  'nav.close': 'បិទម៉ឺនុយ',
  'nav.dashboard': 'ផ្ទាំងគ្រប់គ្រង',
  'nav.books': 'សៀវភៅ',
  'nav.inventory': 'ស្តុក',
  'nav.purchases': 'ការទិញចូល',
  'nav.sales': 'ការលក់',
  'nav.customers': 'អតិថិជន',
  'nav.reports': 'របាយការណ៍',
  'nav.settings': 'ការកំណត់',

  'header.search': 'ស្វែងរកសៀវភៅ អតិថិជន...',
  'header.notifications': 'ការជូនដំណឹង',
  'language.label': 'ភាសា',

  'user.name': 'អ្នកគ្រប់គ្រង',
  'user.note': 'អ្នកប្រើគំរូ',

  'dashboard.title': 'ផ្ទាំងគ្រប់គ្រង',
  'dashboard.subtitle': 'ទិដ្ឋភាពទូទៅនៃហាងលក់សៀវភៅរបស់អ្នក',
  'dashboard.sampleBadge': 'ទិន្នន័យគំរូ',

  'kpi.totalSales': 'ការលក់សរុប',
  'kpi.orders': 'ការបញ្ជាទិញ',
  'kpi.booksInStock': 'សៀវភៅក្នុងស្តុក',
  'kpi.lowStock': 'ទំនិញជិតអស់ស្តុក',
  'kpi.vsLastMonth': 'បើធៀបនឹងខែមុន',

  'chart.salesTitle': 'ទិដ្ឋភាពទូទៅនៃការលក់',
  'chart.salesSubtitle': '៧ ថ្ងៃចុងក្រោយ',
  'chart.salesAria': 'ក្រាហ្វិកជួរឈរនៃការលក់ប្រចាំថ្ងៃក្នុងរយៈពេល ៧ ថ្ងៃចុងក្រោយ',

  'sales.recentTitle': 'ការលក់ថ្មីៗ',
  'sales.col.order': 'លេខបញ្ជាទិញ',
  'sales.col.customer': 'អតិថិជន',
  'sales.col.date': 'កាលបរិច្ឆេទ',
  'sales.col.total': 'សរុប',
  'sales.col.status': 'ស្ថានភាព',

  'status.completed': 'បានបញ្ចប់',
  'status.pending': 'កំពុងរង់ចាំ',
  'status.refunded': 'បានសងប្រាក់វិញ',

  'inventory.title': 'សៀវភៅជិតអស់ស្តុក',
  'inventory.subtitle': 'សៀវភៅដែលមានចំនួនក្រោមកម្រិតបញ្ជាទិញបន្ថែម',
  'inventory.legend': 'ស្តុកដែលមាន / កម្រិតបញ្ជាទិញបន្ថែម',
  'inventory.status.out': 'អស់ស្តុក',
  'inventory.status.critical': 'ជិតអស់ខ្លាំង',
  'inventory.status.low': 'ស្តុកទាប',
}

export const translations: Record<Language, Record<TranslationKey, string>> = {
  en,
  km,
}