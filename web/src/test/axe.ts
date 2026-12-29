import axe from 'axe-core'

// Runs axe on a rendered component and returns one readable line per problem.
// Colour contrast needs a real browser (checked with Lighthouse instead), and a lone
// component has no page landmarks around it, so those two rules are off here.
export async function accessibilityProblems(container: HTMLElement): Promise<string[]> {
  const results = await axe.run(container, {
    rules: {
      'color-contrast': { enabled: false },
      region: { enabled: false },
    },
  })

  return results.violations.map(
    (v) => `${v.id}: ${v.help} (${v.nodes.map((n) => n.target.join(' ')).join(', ')})`,
  )
}
