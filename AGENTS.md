# LTRData Library agent instructions

Read [ARCHITECTURE.md](ARCHITECTURE.md), [BUILD.md](BUILD.md) and [CONTRIBUTING.md](CONTRIBUTING.md). This repository contains independently versioned reusable libraries, not one monolithic application.

- Inspect the affected project, shared MSBuild properties, conditional compilation and project references before editing. Preserve existing frameworks, public APIs and dependency direction unless a deliberate change is approved.
- Keep general utilities independent of domain-specific, platform-specific and rendering packages. Avoid introducing broad dependencies for convenience; justify new package boundaries by actual consumer needs.
- Retain compatibility paths for older runtimes. Use modern span/memory and async APIs where appropriate without gratuitous allocations or changes in ownership, cancellation or error behavior.
- For interop, verify platform API contracts, pointer sizes, resource lifetimes and fallback behavior. For numerical or parsing changes, verify precision, culture, edge cases and independently derived expected results. Consult authoritative specifications where applicable rather than relying on recalled behavior.
- Keep legacy math APIs compatible; consult [math expression architecture](docs/math-expression-redesign/architecture.md) and [implemented rendering notes](docs/math-expression-redesign/rendering-slice.md) for that subsystem.
- Add focused regression tests and exercise affected consumers/targets. State which commands ran and what could not be verified. Do not weaken tests to make CI pass.
- Do not change package versions, publishing, signing or merge PRs without explicit authorization. Keep work scoped.
