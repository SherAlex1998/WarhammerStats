const rules = new Intl.PluralRules('ru-RU')

type WordForms = [one: string, few: string, many: string]

// pluralWord(5, ['стол', 'стола', 'столов']) → "столов"
export function pluralWord(count: number, [one, few, many]: WordForms): string {
  const rule = rules.select(count)
  return rule === 'one' ? one : rule === 'few' ? few : many
}

// plural(5, ['стол', 'стола', 'столов']) → "5 столов"
export function plural(count: number, forms: WordForms): string {
  return `${count.toLocaleString('ru-RU')} ${pluralWord(count, forms)}`
}
