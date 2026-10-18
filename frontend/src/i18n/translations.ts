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
}

export const translations: Record<Language, Record<TranslationKey, string>> = {
  en,
  km,
}