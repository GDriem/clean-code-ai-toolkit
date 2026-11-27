# Frontend performance

Open this file when there is a measured problem, a performance budget, or a regression in Core
Web Vitals. Without a measurement, prefer clear code over optimization.

## 1. Measure first

- **Field data** (real users): Core Web Vitals — LCP (loading), INP (responsiveness), CLS (visual
  stability). Use the project's RUM tool or the `web-vitals` library if already present.
- **Lab data**: browser DevTools Performance panel, Lighthouse, the framework's profiler (React
  Profiler, Angular DevTools, Vue DevTools).
- Profile on realistic hardware and network (CPU and network throttling); developer laptops hide
  problems.
- Write down the hypothesis, the metric and the baseline before changing code; re-measure after.
  Keep the change only if it measurably helps.

## 2. Typical root causes and fixes (in order of usual impact)

### Network and loading (LCP)

- Ship less JavaScript: remove unused dependencies, prefer smaller libraries, avoid importing a
  whole library for one function; check the bundle analyzer.
- Split code by route; lazy-load heavy, rarely used widgets (editors, charts, maps).
- Optimize images: correct dimensions, modern formats, `srcset`/`sizes`, lazy-load below the fold,
  but do **not** lazy-load the LCP image; consider `fetchpriority="high"` for it.
- Serve static assets with long cache lifetimes and content hashes; compress (Brotli/gzip).
- Avoid request waterfalls: fetch data in parallel, start fetching at route level, use
  SSR/streaming where the framework supports it.
- Self-host or preconnect critical fonts; use `font-display` to avoid invisible text.

### Responsiveness (INP)

- Keep event handlers short; move heavy work off the main thread (web workers) or split it into
  chunks that yield.
- Avoid unnecessary re-renders of large subtrees: lift expensive children out, colocate state,
  pass stable children. Profile to confirm re-renders are the cost.
- Virtualize long lists (hundreds to thousands of rows) **after** confirming DOM size is the
  problem.
- Debounce/throttle high-frequency inputs (search, resize, scroll) where results need not be
  instant.

### Visual stability (CLS)

- Reserve space for images, ads, embeds and async content (width/height, aspect-ratio,
  skeletons with fixed size).
- Avoid inserting content above existing content after load.

## 3. Memoization — only with evidence

- Memoization (`memo`, `useMemo`, `useCallback`, `computed`, pure pipes, `OnPush`) trades memory
  and complexity for skipped work. Add it when the profiler shows a component or computation is
  expensive **and** re-runs with the same inputs.
- Do not memoize cheap computations or components that always receive new props.
- Follow framework guidance: some compilers/runtimes memoize automatically (check the version and
  the `react`/`angular`/`vue` skill when available) — manual memoization may then be redundant.

## 4. Budgets

- If the project has budgets (bundle size, LCP, INP), enforce them in CI. If not, propose one
  only when performance is a stated requirement.

## 5. Anti-patterns

- Premature virtualization, memoization or web workers without a profile.
- Micro-optimizing render code while shipping megabytes of unused JavaScript.
- Measuring only on desktop with fast network.
- "Optimizations" that break accessibility (e.g. virtualized lists without proper semantics, lazy
  content invisible to screen readers).
