# 2. Polling & State-Diffing Strategy for Game Event Detection

## Status
Accepted — 2026-07-08

## Context
GameWatcher needs to detect meaningful in-game changes (score changes, lead
changes, quarter transitions) from balldontlie.io, which is a plain REST API
with no webhook, subscription, or delta/changefeed mechanism — every request
returns the *current* full state of each game, not what changed since the
last call.

Relevant characteristics of this workload:
- **No push mechanism available.** Polling is the only option; the design
  question is how to detect "what changed" from consecutive full snapshots.
- **Single GameWatcher instance.** Per ADR 0001, this is a portfolio-scale,
  single-maintainer project — no requirement (yet) for GameWatcher to run
  as multiple horizontally-scaled instances.
- **Freshness vs API courtesy.** balldontlie's free tier has rate limits;
  polling needs to be frequent enough to catch scoring runs and lead changes
  promptly, but not so frequent it risks throttling.
- **State only matters while a game is live.** Once a game ends, its state
  no longer needs to be tracked in memory.

## Decision
Poll all in-progress games on a fixed interval (20s, within the 15–30s
range set out in ADR 0001), and diff each game's current response against
an **in-memory `Dictionary<int, BallDontLieGame>` keyed by game ID**
holding the last-seen state. On each poll:
- A game ID not yet in the dictionary is treated as newly started
  (`GameStart` event).
- Score differences between the stored and current snapshot produce a
  `ScoreChange` event.
- A sign change in `(home score - away score)` between snapshots produces
  a `LeadChange` event.
- A change in `Period` produces a `QuarterEnd` event.
- The dictionary entry is updated to the current snapshot regardless of
  whether an event fired.

## Consequences

**Gains:**
- Simple to reason about and test in isolation — the diffing logic is pure
  functions over two snapshots, no external state store needed.
- No additional infrastructure (no Redis, no database *this may change when scaling*) required to hold
  poll-to-poll state, keeping the single-maintainer ops footprint low.
- Directly reuses the DTOs already being deserialized from the API
  response, avoiding a second internal "game state" model.

**Trade-offs / what we give up:**
- **State lives only in process memory.** If GameWatcher restarts mid-game,
  the dictionary is empty, and the next poll will treat every in-progress
  game as newly started rather than correctly detecting it as already in
  progress — this could fire a spurious `GameStart` or miss the true
  in-game context (e.g. the actual prior score) for one polling cycle.
- **Does not support horizontal scaling.** If GameWatcher ever ran as
  multiple instances (e.g. for availability), each instance would hold its
  own independent state and could publish duplicate or conflicting events.
  This would require moving state to a shared store (Redis, or a
  database-backed table) and likely adding idempotency/deduplication
  downstream.
- **Coarse change detection.** Comparing only whole-game snapshots means
  any change *within* the 20s poll window between two updates (e.g. a
  score change immediately followed by a lead change) is not observed as
  two discrete events — only the net difference between polls is seen.

**Revisit if:** GameWatcher needs to run as more than one instance, needs
to survive restarts without losing in-progress game context, or needs
finer-grained event detection than a fixed poll interval can provide (at
which point a push-based data source, e.g. the NBA.com live endpoints
mentioned as a stretch goal, would be a better fit).