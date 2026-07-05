# 1. Messaging Technology for Game Event Streaming

## Status
Accepted — 2026-07-05

## Context
Hoops Pulse needs a message broker to move `GameEvent`s from GameWatcher
(the producer) to MomentDetector and NotifierService (the consumers).

Relevant characteristics of this workload:
- **Low, bursty volume.** GameWatcher polls balldontlie.io every 15–30s during
  live games and emits an event only on a meaningful state change (score
  change, quarter end, lead change). This is a handful of messages per
  minute per game, not a high-throughput stream.
- **No replay requirement.** Moments are detected live, once, as events
  arrive. Consumers do not need to rewind and reprocess historical events.
- **Routing matters more than throughput.** Different event types will
  likely need to go to different places — e.g. `lead_change` events to
  MomentDetector *and* possibly a Discord webhook, while `quarter_end`
  events might only need MomentDetector. Selective, type-based routing is
  a bigger concern than raw ingest rate.
- **Single-person project, portfolio-scale ops budget.** Simpler
  infrastructure to run, monitor, and reason about is a real advantage —
  this needs to run affordably and reliably with one person maintaining it.
- **Prior experience:** I have production experience with Kafka already,
  so this decision is not being made out of unfamiliarity with the
  alternative — it's a merits-based choice for this specific workload.

## Decision
Use **RabbitMQ**, with a topic exchange keyed on event type
(`score_change`, `lead_change`, `quarter_end`, `moment_detected`), so each
consumer can bind only to the routing keys it cares about.

## Consequences

**Gains:**
- Simpler operational footprint than Kafka (no ZooKeeper/KRaft, lower
  memory overhead) — appropriate for a single-maintainer portfolio project
  running on a modest Azure budget.
- Native topic-exchange routing maps directly onto the "different event
  types go to different consumers" requirement, without building custom
  routing logic on top of a dumber transport.
- Lower learning-curve overhead for anyone reading the code, since the
  producer/consumer model is more straightforward to trace than Kafka's
  partition/consumer-group model.

**Trade-offs / what we give up:**
- No built-in replay: if we ever want to reprocess historical GameEvents
  (e.g. to backfill a new consumer, or recompute moments with an improved
  detection algorithm), we would need to build our own event log/archive —
  Kafka gives this for free.
- Lower ceiling on throughput and horizontal consumer scaling if the
  project ever grew to track many concurrent games at high frequency.
- Forgoes an opportunity to demonstrate Kafka specifically in this project
  (mitigated by prior production experience already establishing that
  skill elsewhere).

**Revisit if:** the project scales to needing historical event replay, or
to tracking a high volume of concurrent games where RabbitMQ's throughput
ceiling becomes a real constraint — at that point, re-evaluate Kafka.