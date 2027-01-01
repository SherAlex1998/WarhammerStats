const ADDRESS = /(https?:\/\/[^\s]+)/
// A full stop or a bracket after an address belongs to the sentence.
const SENTENCE_END = /[.,;:!?)»"]+$/

// Makes the addresses in a text clickable, for example a link to an album with photos.
export function TextWithLinks({ text }: { text: string }) {
  return text.split(ADDRESS).map((part, index) => {
    if (!ADDRESS.test(part)) return part
    const end = part.match(SENTENCE_END)?.[0] ?? ''
    const address = part.slice(0, part.length - end.length)
    return (
      <span key={index}>
        <a href={address} target="_blank" rel="noopener noreferrer" className="wrap-anywhere text-accent underline underline-offset-4">
          {address}
        </a>
        {end}
      </span>
    )
  })
}
