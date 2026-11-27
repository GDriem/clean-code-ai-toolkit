# Accessibility checklist (WCAG 2.2 AA)

Open this file when building or reviewing interactive UI. It summarizes practical checks; the
normative source is WCAG 2.2 and the WAI-ARIA Authoring Practices Guide (APG). Automated tools
catch only part of these issues — test with a keyboard and at least one screen reader for
important flows.

## 1. Structure and semantics

- [ ] One `<h1>` per page/view; headings do not skip levels for styling reasons.
- [ ] Landmarks: `<header>`, `<nav>`, `<main>` (one), `<footer>`, `<aside>` where meaningful.
- [ ] Lists use `<ul>/<ol>`; tables with data use `<table>`, `<th scope>` and a caption.
- [ ] Actions are `<button type="button|submit">`; navigation is `<a href>`. No clickable `div`s.
- [ ] Page has a descriptive `<title>` that changes on route change; `lang` attribute is set.
- [ ] Skip link to main content on pages with repeated navigation.

## 2. Keyboard

- [ ] Every interactive element is reachable with Tab and operable with Enter/Space (and arrows
      where the widget pattern says so).
- [ ] Tab order follows visual/reading order; no positive `tabindex`.
- [ ] No keyboard traps (except intentional modal focus traps with Escape to close).
- [ ] Focus indicator is clearly visible and not hidden behind sticky headers/footers
      (WCAG 2.2 "Focus Not Obscured").
- [ ] Single-key shortcuts can be turned off or remapped.

## 3. Focus management

- [ ] On client-side route change, move focus to the main heading or container and announce
      the new page.
- [ ] Dialogs: focus moves inside on open, is trapped while open, returns to the trigger on close;
      background is inert.
- [ ] After deleting an item, focus moves to a sensible neighbour, not to `<body>`.
- [ ] After form submission errors, focus moves to the error summary or first invalid field.

## 4. Forms

- [ ] Every input has a programmatic label (`<label for>`, wrapping label, or `aria-labelledby`).
      Placeholder is not a label.
- [ ] Required fields are indicated in text, not only by color or asterisk without explanation.
- [ ] Errors are text, linked via `aria-describedby`, and the field has `aria-invalid="true"`.
- [ ] Inputs use correct `type` and `autocomplete` attributes (helps autofill and cognition).
- [ ] Users are not forced to re-enter information already given in the same process
      (WCAG 2.2 "Redundant Entry").
- [ ] Authentication does not rely on cognitive tests without an alternative (allow paste,
      password managers) (WCAG 2.2 "Accessible Authentication").

## 5. Visual design

- [ ] Text contrast ≥ 4.5:1; large text (≥ 24px, or ≥ 18.66px bold) ≥ 3:1.
- [ ] Non-text contrast (input borders, icons conveying meaning, focus rings) ≥ 3:1.
- [ ] Information is not conveyed by color alone (add icons, text, patterns).
- [ ] Content reflows at 320 CSS px width without horizontal scrolling (except data tables/maps).
- [ ] Text can be resized to 200% and text spacing increased without loss of content.
- [ ] Pointer targets are at least 24×24 CSS px or have sufficient spacing (WCAG 2.2 "Target Size
      (Minimum)").
- [ ] Drag-only interactions have a single-pointer alternative (WCAG 2.2 "Dragging Movements").
- [ ] Motion respects `prefers-reduced-motion`; nothing flashes more than 3 times per second.

## 6. Images and media

- [ ] Informative images have meaningful `alt`; decorative images have `alt=""`.
- [ ] Icon-only buttons have an accessible name (visually hidden text or `aria-label`).
- [ ] Video has captions; audio-only content has transcripts; no autoplaying audio.

## 7. Dynamic content

- [ ] Status messages (saved, N results, errors from async actions) use a polite live region
      (`role="status"`) or `role="alert"` for urgent errors — sparingly.
- [ ] Loading states are announced for long operations; spinners have accessible text.
- [ ] Timeouts can be extended or are long enough; users are warned before session expiry.
- [ ] Help mechanisms appear in a consistent place across pages (WCAG 2.2 "Consistent Help").

## 8. ARIA — only when needed

- First rule: if a native element provides the semantics and behaviour, use it.
- When building custom widgets (combobox, tabs, menu, tree, disclosure), follow the APG pattern
  exactly: roles, states (`aria-expanded`, `aria-selected`, `aria-controls`) and keyboard model.
- Do not add `role="button"` to a `<button>`, `aria-label` that contradicts visible text, or
  `aria-hidden="true"` on focusable elements.
- Prefer a well-tested accessible component library over hand-rolled complex widgets.

## 9. Testing

- Automated: lint rules for a11y, axe-style checks in component/E2E tests. Treat violations like
  failing tests.
- Manual: keyboard-only walkthrough of key flows; screen reader smoke test (e.g. NVDA/JAWS on
  Windows, VoiceOver on macOS/iOS, TalkBack on Android); 200% zoom and 320px width check.
- Query elements in tests by role and accessible name; if a test cannot find an element by role,
  users of assistive tech probably cannot either.

## When not to over-apply

- Do not add ARIA to "be safe"; redundant or wrong ARIA breaks assistive tech.
- Do not announce every UI change via live regions; it creates noise.
- Internal tools still need AA — employees use assistive technology too — but prioritize the most
  used flows first when retro-fitting.
