# Saves

Future persistence owns multiple saved games, with one safely replaceable,
independent snapshot per game. No snapshot history is approved. Snapshot data
must be captured consistently and remain independent of ongoing active-state
changes. A snapshot is not a map screenshot. Formats, paths and capture/storage
APIs require separate design; no implementation is provided here.
See [architecture](../architecture.MD). Simulation belongs to engine/.
