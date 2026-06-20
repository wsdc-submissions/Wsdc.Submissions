# WSDC Contest Results Submission API

This document is a high-level plan for how events will submit contest results to the World Swing Dance Council (WSDC). It is presented for board review and approval.

It covers three things:

- **What every event must submit** — event and venue details, the divisions held, and the competitors, judges, and results for each contest.
- **The standards that information must meet** — so submissions are complete, consistent, and accurate.
- **What the WSDC does with it** — how each submission is checked and recorded in the official points registry.

A final section lists possible future enhancements that are not part of this initial plan.


### Data Model

The diagram below shows the information an event submits and how the pieces relate — an event has staff and divisions, each division has rounds, each round has competitors, and each competitor has its participants and judges. The table that follows describes every field in detail.

![WSDC Submissions API Data Model v1.0](./model.png)

### Field Validation Rules

The table below lists every piece of information an event must provide and the format each piece must follow. The **Required** column shows what must be included for a submission to be accepted; everything else is optional. The **Type** and **Rule** columns are technical details for the teams building and connecting to the system.

| Entity | Field | Type | Rule | Required | Description |
|---|---|---|---|---|---|
| Event | Id | string | "Event key" format `[UUID]_[YYYYMM]` | Yes | [UUID] is issued by the WSDC to the event and [YYYYMM] is the year and month the results are being submitted.|
| Event | EventName | string(255) | Allowed chars `^[A-Za-z0-9 ]+$` | Yes | The event name|
| Event | EventStartDate | string(10) | ISO 8601 date `YYYY-MM-DD` | Yes | The start date of the event.|
| Event | EventEndDate | string(10) | ISO 8601 date `YYYY-MM-DD` | Yes | The end date of the event.|
| Event | VenueName | string(255) | Allowed chars `^[A-Za-z0-9 ]+$` | Yes | Name of the venue/facility hosting the event. |
| Event | VenueAddress1 | string(255) | | Yes | Primary street address of the event venue. |
| Event | VenueAddress2 | string(255) | | Optional | Secondary address line (suite, building, room) for the venue. |
| Event | VenueCity | string(100) | | Yes | City in which the venue is located. |
| Event | VenueStateOrProvince | string(100) | | Optional (see open question) | State or province of the venue; optional depending on country. |
| Event | VenuePostalCode | string(100) | | Yes | Postal/ZIP code of the venue. |
| Event | VenueCountry | string(2) | ISO 3166-1 alpha-2 | Yes | Country of the venue as an ISO 3166-1 alpha-2 code. |
| Event | Staff | Staff[] | `1..*` entries (see cardinality rules) | Yes | The contest management team working the event (chief judge, judges, scorers, etc.). |
| Event | DivisionsRegistry | Division[] | `2..9` entries (see cardinality rules) | Yes | WSDC-sanctioned divisions whose results count toward dancers' official WSDC points registry. |
| Event | DivisionsNonRegistry | string(100)[] | `0..*` entries; each label allowed chars `^[\p{L}\p{N} .'\-]+$` | Optional | Names of Non-registry divisions (e.g. age-based or local-only) that do not award WSDC points. |
| Staff | WsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The staff member's WSDC number, when they have one. |
| Staff | Type | string | One of (`StaffType`): `Director`, `ChiefJudge`, `ChiefJudgeSecondary`, `RawScoreJudge`, `Scorer` | Yes | Role/category of the staff member. Allowed values: Director (1), ChiefJudge (2), ChiefJudgeSecondary (3), RawScoreJudge (4), Scorer (5). |
| Staff | Name | string(100) | Unicode letters allowed `^[\p{L}\p{M} .'\-]+$` | Yes | Full name of the staff member. |
| Staff | Email | string(254) | Valid email (RFC 5322); supports internationalized addresses | Optional | Contact email address of the staff member. |
| Staff | Phone | string(16) | E.164 international format `^\+?[0-9]{7,15}$` | Optional | Contact phone number of the staff member. |
| Division | Type | string | One of (`DivisionType`): `Newcomer`, `Novice`, `Intermediate`, `Advanced`, `AllStar`, `Champions`, `Masters`, `Juniors`, `Sophisticated` | Yes | The WSDC division/skill level. Allowed values: Newcomer (1), Novice (2), Intermediate (3), Advanced (4), AllStar (5), Champions (6), Masters (7), Juniors (8), Sophisticated (9). |
| Division | Rounds | Round[] | `1..4` entries (see cardinality rules) | Yes | The ordered set of competition rounds (Prelims, Semis, Finals) held within the division. |
| Round | Type | string | One of (`RoundType`): `Prelims`, `Quarters`, `Semis`, `Finals` | Yes | The round stage. Allowed values: Prelims (1), Quarters (2), Semis (3), Finals (4). |
| Round | Competitors | Competitor[] | `1..*` entries (see cardinality rules) | Yes | The competitor entries dancing in this round. |
| Round | ScoreCaptureType | string | One of (`ScoreCaptureType`): `Paper`, `Digital` | Yes | How scores were captured for the round. Allowed values: Paper (1), Digital (2). |
| Competitor | Callback | string(20) | One of: `p`, `P`, `PROMOTED`, `y`, `Y`, `yes`, `YES` (promoted); `n`, `N`, `no`, `NO` (not promoted); or `A1..An` (alternate). Regex `^(p\|P\|PROMOTED\|y\|Y\|yes\|YES\|n\|N\|no\|NO\|A[1-9][0-9]*)$` | Optional | The competitor's callback designation: promoted to the next round, not promoted, or an alternate ranking (`A1`, `A2`, …). |
| Competitor | Participants | Participant[] | `1..2` entries (see cardinality rules) | Yes | The dancer(s) making up the entry — one (solo) or two (leader & follower) for a Jack & Jill couple. |
| Competitor | Judges | Judge[] | `5..20` entries (see cardinality rules) | Yes | The judges who evaluated and scored this competitor in the round. |
| Competitor | Rank | int | Positive integer ≥ 1 `^[1-9][0-9]*$` | Yes | The competitor's final placement/position in the round based on their scores. |
| Participant | WsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The dancer's WSDC number, when they have one. |
| Participant | Type | string | One of (`ParticipantType`): `Leader`, `Follower` | Yes | The dancer's role in the partnership. Allowed values: Leader (1), Follower (2). |
| Participant | Name | string(100) | Unicode letters allowed `^[\p{L}\p{M} .'\-]+$` | Yes | Full name of the dancer. |
| Judge | WsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The judge's WSDC number, when they have one. |
| Judge | Name | string(100) | Unicode letters allowed `^[\p{L}\p{M} .'\-]+$` | Yes | Full name of the judge. |
| Judge | Type | string | One of (`JudgeType`): `Judge`, `ChiefJudge`, `RawScoreJudge` | Yes | The judging role. Allowed values: Judge (1), ChiefJudge (2), RawScoreJudge (3). |
| Judge | Score | string(20) | Numeric or ranking value `^[A-Za-z0-9 .\-]+$` | Yes | The score or placement the judge awarded the competitor. |
| Judge | Violation | string(255) | Free text | Optional | Any rule violation the judge noted against the competitor (e.g. lift or timing infractions). |

### API Model Validation Rules

These checks are applied at the moment results are submitted. A submission must pass all of them before it is accepted, which keeps the data complete and consistent.

- Event start and end dates must not overlap.
- Submitted event details must match the existing entry.
    - Should this be a gate on submission since the caller will be providing an event id + date?
    - Should event and venue address info be the responsibility of the scoring system?
- WSDC number is **not required** when the division is an age division or a skill level lower than Intermediate.
- An **Event** must have **1 or more** Staff (`1..*`).
- An **Event** must have **between 2 and 9** Divisions (`2..9`).
    - Minimum number of points divisions is 2
- A **Division** must have **between 1 and 4** Rounds (`1..4`).
- A **Round** must have **1 or more** Competitors (`5..*`).
    - Final rounds must have a minimum of 5 competitors
    - Prelim rounds must have a minimum of 5 competitors in either role, leaders or followers
- A **Competitor** must have **1 or 2** Participants (`1..2`).
    - For preliminary rounds each competitor must have only 1 participant with the role leader or follower
    - For final rounds each competitor must have exactly 2 participants, 1 leader and 1 follwer
- A **Competitor** must have **between 5 and 20** Judges (`5..20`).
- ???

### Backend Validation Pipeline Rules

Once a submission is accepted, the WSDC performs these steps to verify the results and record them in the official points registry.

- Treat judge WSDC numbers the same as competitor WSDC numbers: if a judge is submitted without a WSDC number, one is assigned by the WSDC.
- Perform contest results validation.
  - Check for duplicate names for entites with blank wsdc id's and flag those in a report for a human to review.
- Validate each diviison and assign points to competitors based on current WSDC rules.
- Insert results into points registry model.
- Generate a summary and email to WSDC board.

### Open Questions

Items still to be decided before the plan is finalized.

- What is the process for validating WSDC numbers against a name?
- Will all judges be required to have a WSDC number?
- How do we determine when `VenueStateOrProvince` is required vs. optional?
- ???

### API Features

Additional capabilities the system will offer to make submitting easier.

- A "dry run" option that lets an event test its results and see any errors before submitting them for real.

---

## Future Roadmap Items

Ideas for future phases. These are not part of this initial plan and are listed here for awareness.

- **Contest entry validation service:** The WSDC should provide an API service to validate competitor eligibility.  Given a list of WSDC contest entries that contain level and role the API should return whether what they signed up for is valid and provide clear reasoning that ties directly to the crrent rules.
- **Winner qualification:** Validate the list of winners to confirm they were qualified for that division.  This would require the WSDC to also provide a contest entry validation service. (i.e. The organization that writes and enforces the rules should also provide services that allow scoring systems to validate their competitor data to ensure its compliant.)
- **Competitor lookup endpoint:** An API endpoint accepting name, WSDC number, country, province/state, email, etc. to look up competitor WSDC numbers to avoid scraping existing UI based services.
- **Eligibility endpoint:** An endpoint for eligibility checks on registration and during the event, based on WSDC number.
  - Constraint: the WSDC database does not currently hold the personal information needed for this.
- These endpoint(s) are separate from the Contest Submission API endpoint under discussion.
