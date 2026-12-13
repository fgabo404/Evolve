# Active state

Represent exactly one active game in memory. No WorldState implementation or
state-promotion API exists yet. GenerationContext is a temporary Laboratory/world
draft, not a playable state. A future authorized integration consumes a complete
immutable WorldGenerationResult; engine owns rules, not state-file persistence.
See [architecture](../architecture.MD). Save files and snapshot replacement belong
to saves/, not this module. No speculative source or additional project is created.
