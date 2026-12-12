# Game Icon Unity Package

Generate and assign platform icons from a square image using **OneUp → Game Icon**.

## Design and test plan
Use an Editor-only assembly. Read the source before overwriting numeric outputs. Use Unity's supported slots and mirror the edges around the central 72/108 viewport for Android. Both adaptive layers use the same texture.

- 🔴 GI01 checks output sizes, layer assignments, opacity, reflected edges, repeat generation, stable GUIDs and unrelated settings.
- 🔴 GI02 rejects a non-square source before writing.
- 🔴 GI03 checks selective generation.
- 🔴 GI04 checks loading an external PNG and a non-readable Unity texture through the window.
