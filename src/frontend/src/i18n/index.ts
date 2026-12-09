import i18n from 'i18next'
import LanguageDetector from 'i18next-browser-languagedetector'
import { initReactI18next } from 'react-i18next'

import en from './locales/en.json'
import ru from './locales/ru.json'

export const languages = [
  { code: 'en', name: 'English' },
  { code: 'ru', name: 'Русский' },
] as const

const resources = {
  en: { translation: en },
  ru: { translation: ru },
} satisfies Record<(typeof languages)[number]['code'], { translation: typeof en }>

const syncDocumentLanguage = () => {
  document.documentElement.lang = i18n.resolvedLanguage ?? 'en'
  document.title = i18n.t('header.documentTitle')
}

i18n.on('languageChanged', syncDocumentLanguage)

void i18n
  .use(LanguageDetector)
  .use(initReactI18next)
  .init({
    resources,
    supportedLngs: languages.map(({ code }) => code),
    fallbackLng: 'en',
    load: 'languageOnly',
    initAsync: false,
    detection: {
      order: ['localStorage', 'navigator'],
      lookupLocalStorage: 'telemetry-language',
      caches: ['localStorage'],
    },
    interpolation: { escapeValue: false },
  })

export default i18n
