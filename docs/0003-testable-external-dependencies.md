# 3. Testable External Dependencies via Interface Extraction

## Status
Accepted — 2026-07-10

## Context
GameWatcher's core polling loop depends on a live, real-world data source
(balldontlie.io) that is entirely outside this project's control:

- **Availability is not guaranteed on demand.** NBA games only run on a
  schedule (evenings, in-season), and during development/testing there is
  often no live game at all to poll — this was hit directly while building
  MomentDetector, where there was no real game data available to verify
  the consumer and rule-evaluation logic end-to-end.
- **Real API calls are slow and rate-limited relative to test iteration
  speed.** Hitting the live API on every test run is both unnecessary
  (the diffing/detection logic doesn't care where the data came from) and
  risks hitting balldontlie's free-tier rate limits during rapid iteration.
- **The polling loop's behavior (`Worker.ExecuteAsync`) is otherwise
  untestable without something to intercept the data source.** Without a
  seam, `Worker` is hard-wired to `BallDontLieClient`, and there is no way
  to feed it a scripted sequence of game states to exercise the diffing
  logic under controlled conditions (a score change, then a lead change,
  then a game ending).

## Decision
Extract an `IBallDontLieClient` interface with a single method,
`GetGamesForDateAsync(DateOnly date)`. `BallDontLieClient` implements this
against the real API. A second implementation, `SimulatedBallDontLieClient`,
returns a scripted, in-memory queue of `BallDontLieGame` snapshots — each
call to `GetGamesForDateAsync` dequeues the next snapshot, so successive
polls simulate a game progressing through score changes, a quarter
transition, and a lead change, without any network call.

`Worker` depends only on `IBallDontLieClient`, injected via DI. Which
implementation is registered in `Program.cs` is a one-line swap, allowing
development and manual end-to-end verification (RabbitMQ → MomentDetector)
to proceed independently of whether a real NBA game happens to be live.

## Consequences

**Gains:**
- Development and testing are no longer blocked by NBA game scheduling —
  the full pipeline (GameWatcher → RabbitMQ → MomentDetector) can be
  exercised on demand, at any time of day, regardless of season.
- The polling loop's timing behavior can also be verified quickly by
  shortening the poll interval while using the simulated client, without
  touching the real API integration at