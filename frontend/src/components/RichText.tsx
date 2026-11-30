import type { ReactNode } from 'react'

/**
 * Renders owner-edited plain text with a tiny, safe markup subset:
 *   blank line = new paragraph, "## " / "### " = headings, "- " = bullet list,
 *   a paragraph wrapped in [square brackets] = highlighted placeholder note for the owner.
 * Everything is rendered as React text nodes, so no HTML from the database is ever injected.
 */
export function RichText({ text, className = 'prose' }: { text: string | null | undefined; className?: string }) {
  if (!text) return null
  const blocks = text.replace(/\r\n/g, '\n').split(/\n{2,}/)
  const out: ReactNode[] = []
  blocks.forEach((block, i) => {
    const lines = block.split('\n').filter((l) => l.trim() !== '')
    if (lines.length === 0) return
    // A block can start with a heading followed by more lines.
    let rest = lines
    const first = lines[0].trim()
    if (first.startsWith('### ')) {
      out.push(<h3 key={`h${i}`}>{first.slice(4)}</h3>)
      rest = lines.slice(1)
    } else if (first.startsWith('## ')) {
      out.push(<h2 key={`h${i}`}>{first.slice(3)}</h2>)
      rest = lines.slice(1)
    }
    if (rest.length === 0) return
    if (rest.every((l) => l.trim().startsWith('- '))) {
      out.push(
        <ul key={`l${i}`}>
          {rest.map((l, j) => (
            <li key={j}>{l.trim().slice(2)}</li>
          ))}
        </ul>,
      )
      return
    }
    const para = rest.join(' ').trim()
    const isNote = para.startsWith('[') && para.endsWith(']')
    out.push(
      <p key={`p${i}`} className={isNote ? 'placeholder-note' : undefined}>
        {para}
      </p>,
    )
  })
  return <div className={className}>{out}</div>
}
