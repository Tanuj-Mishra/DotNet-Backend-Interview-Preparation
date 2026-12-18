# Learning Strategy: Cycle 1 (Breadth-First, Accelerated)

Reference document for how we work through topics. Cycle 1 covers the whole map quickly. Cycle 2 goes deep.

---

## Core Goals (per topic)

- Know **what** it is
- Know **when and why** to use it (and when not to)
- Be able to write **basic code** independently
- Give a **minimum viable interview answer**

---

## Speed Adjustment

| Original | Accelerated | Impact |
|----------|-------------|--------|
| 2 - 2.5 hrs / topic | **1.25 - 1.75 hrs / topic** | Faster progress through Phase 1 |
| More explanation | Tighter, focused explanation | Slightly less hand-holding |
| 2-4 exercises | **2 solid exercises** max | Still builds coding ability |
| Detailed notes | Lightweight notes + key decision rules | Less writing overhead |

**Trade-off:** We move faster and cover the whole map sooner. The cost is less reinforcement per topic. This is acceptable because Cycle 2 is designed for depth and strengthening.

---

## Per-Topic Flow (Cycle 1)

| # | Step | Time | Notes |
|---|------|------|-------|
| 1 | **What** | 10-12 min | Definition, place in the bigger picture |
| 2 | **When & Why** | 15-18 min | Decision rules are the priority |
| 3 | **Basic How + Core APIs** | 15-20 min | Minimum syntax needed to be useful |
| 4 | **2 Practical Exercises** | 30-40 min | See exercise rules below |
| 5 | **Quick Interview Check** | 10-12 min | Answer aloud or from memory first |
| 6 | **Status + Gaps for Cycle 2** | 5 min | Update the tracker |

**Total:** about 85-107 min. **Target:** most topics finish in about 1.5 hours.

**If a topic overruns:** shorten step 3 or 5 and log the gap for Cycle 2. Do not skip the exercises.

---

## Topic Notes Format

- One notes file per topic, named `NN-topic-slug.md` (for example `01-csharp-types-value-reference-nullable.md`).
- Written in **Q&A format** and delivered **in one go** (What, When & Why, Basic How, Interview Check, Exercises, Gaps).
- Cover the answers and try to say them aloud before reading.
- Decision rules in "When & Why" are the priority section.

---

## Exercise Rules

1. **Exercise 1:** write from scratch, with no copying and no looking at references until stuck.
2. **Exercise 2:** a variation of Exercise 1's concept (different data, constraint, or twist), so the pattern is reinforced rather than memorized.
3. **Stretch (optional):** one extra exercise, skipped if time is tight.

## Exercise Delivery Plan

Every exercise in a topic notes file has the same shape:

| Part | Purpose |
|------|---------|
| **Task** | What to build, in a few lines |
| **Constraints** | Rules such as "no copying" or "use only X" |
| **Expected output** | Acceptance check, so "done" is objective |
| **Check yourself** | One or two "explain why" questions |

Workflow:

1. **Attempt:** time box of 15-20 min per exercise, written locally (`dotnet new console`) or in dotnetfiddle.
2. **Hints on request only**, in tiers: (1) nudge, (2) approach, (3) code skeleton. Ask for Hint 1 after 5 min stuck.
3. **Review:** paste your code and I review it against the expected output and the "check yourself" questions.
4. **Reference solution** is shown only after an honest attempt.
5. **Log the result:** anything you could not do independently goes into "Gaps for Cycle 2".

---

## Interview Check Rules

- Answer **out loud** (or write from memory) before looking at any notes.
- Recognition is not recall. If you cannot produce the answer cold, mark it as a gap.
- Minimum viable answer: definition, one use case, one trade-off.

---

## Definition of "Completed" (Cycle 1)

A topic is marked **Completed** only if all of these are true:

- [ ] I can explain it in about 60 seconds without notes
- [ ] I can name 2 situations to use it and 1 to avoid it
- [ ] I can write the basic version without references
- [ ] I gave a minimum viable interview answer out loud

If any box is unchecked, the topic stays "In progress" or is completed with a logged gap.

---

## Review Routine

- **Start of each session:** 10-minute recap of the previous 2-3 topics (explain aloud, no notes).
- **Weekly:** one short review pass over everything completed that week.

This protects against early topics fading before Phase 1 ends.

---

## Status Tracking

Each topic carries one of:

- `Cycle1 - Completed (Breadth)`
- `Cycle2 - Depth pending`

Each topic also gets a short **"Gaps for Cycle 2"** note.

### Tracker Template

| Topic | Cycle 1 Status | Date | Gaps for Cycle 2 |
|-------|----------------|------|------------------|
| Phase 1: C# types, value/reference semantics, nullable types | In progress (notes done, exercises and interview check pending) | 2026-12-18 | See Part 6 of `01-csharp-types-value-reference-nullable.md` |
| _Topic name_ | _Not started / In progress / Completed (Breadth)_ | _YYYY-MM-DD_ | _Short note_ |

### Per-Topic Note Template

```
## <Topic>
- What:
- When to use / when not to:
- Basic code pattern:
- Interview answer (60 sec):
- Gaps for Cycle 2:
```
