import { useMemo } from 'react'
import { useLanguage } from './LanguageContext'

const khmerDigits = ['០', '១', '២', '៣', '៤', '៥', '៦', '៧', '៨', '៩']
const khmerMonths = [
  'មករា',
  'កុម្ភៈ',
  'មីនា',
  'មេសា',
  'ឧសភា',
  'មិថុនា',
  'កក្កដា',
  'សីហា',
  'កញ្ញា',
  'តុលា',
  'វិច្ឆិកា',
  'ធ្នូ',
]
const khmerWeekdays = ['អា', 'ច', 'អ', 'ពុ', 'ព្រ', 'សុ', 'សៅ']

function formatKhmerDate(date: Date): string {
  const day = String(date.getUTCDate()).replace(/\d/g, (digit) => khmerDigits[Number(digit)])
  const year = String(date.getUTCFullYear()).replace(
    /\d/g,
    (digit) => khmerDigits[Number(digit)],
  )

  return `${day} ${khmerMonths[date.getUTCMonth()]} ${year}`
}

export function useFormatters() {
  const { language } = useLanguage()

  return useMemo(() => {
    const locale = language === 'km' ? 'km-KH' : 'en-US'
    const dateFormat = new Intl.DateTimeFormat(locale, {
      dateStyle: 'medium',
      timeZone: 'UTC',
    })
    const weekdayFormat = new Intl.DateTimeFormat(locale, {
      weekday: 'short',
      timeZone: 'UTC',
    })

    return {
      currency: new Intl.NumberFormat(locale, {
        style: 'currency',
        currency: 'USD',
      }),
      currencyWhole: new Intl.NumberFormat(locale, {
        style: 'currency',
        currency: 'USD',
        minimumFractionDigits: 0,
        maximumFractionDigits: 0,
      }),
      number: new Intl.NumberFormat(locale),
      date: {
        format: (date: Date) =>
          language === 'km' ? formatKhmerDate(date) : dateFormat.format(date),
      },
      weekday: {
        format: (date: Date) =>
          language === 'km' ? khmerWeekdays[date.getUTCDay()] : weekdayFormat.format(date),
      },
    }
  }, [language])
}
