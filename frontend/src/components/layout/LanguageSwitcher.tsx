import { Globe } from 'lucide-react'
import { useLanguage } from '../../i18n/LanguageContext'
import type { Language } from '../../i18n/translations'

const options: { code: Language; label: string }[] = [
  { code: 'en', label: 'EN' },
  { code: 'km', label: 'ខ្មែរ' },
]

export default function LanguageSwitcher() {
  const { language, setLanguage, t } = useLanguage()

  return (
    <div
      role="group"
      aria-label={t('language.label')}
      className="flex items-center gap-1 rounded-lg border border-slate-200 bg-slate-50 p-1"
    >
      <Globe className="ml-1.5 h-4 w-4 text-slate-400" aria-hidden="true" />
      {options.map(({ code, label }) => (
        <button
          key={code}
          type="button"
          onClick={() => setLanguage(code)}
          aria-pressed={language === code}
          className={`rounded-md px-2.5 py-1 text-xs font-semibold transition-colors ${
            language === code
              ? 'bg-navy-900 text-white'
              : 'text-slate-600 hover:bg-slate-200'
          }`}
        >
          {label}
        </button>
      ))}
    </div>
  )
}