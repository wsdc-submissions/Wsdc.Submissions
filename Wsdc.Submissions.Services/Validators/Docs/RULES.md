# WSDC Contest Results Submission API

This document is a high-level plan for how events will submit contest results to the World Swing Dance Council (WSDC). It is presented for board review and approval.

It covers three things:

- **What every event must submit**: event and venue details, the divisions held, and the competitors, judges, and results for each contest.
- **The standards that information must meet**: so submissions are complete, consistent, and accurate.
- **What the WSDC does with it**: how each submission is checked and recorded in the official points registry.

A final section lists possible future enhancements that are not part of this initial plan.


### Data Model

The diagram below shows the information an event submits and how the pieces relate: an event has staff and divisions, each division has rounds, each round has competitors, and each competitor has its participants and judges. The table that follows describes every field in detail.

![WSDC Submissions API Data Model v1.0](./model.png)

### Field Validation Rules

The table below lists every piece of information an event must provide and the format each piece must follow. The **Required** column shows what must be included for a submission to be accepted; everything else is optional. The **Type** and **Rule** columns are technical details for the teams building and connecting to the system.

| Entity | Field | Type | Rule | Required | Description |
|---|---|---|---|---|---|
| Event | Id | string | "Event key" format `[UUID]_[YYYYMM]` | Yes | [UUID] is issued by the WSDC to the event and [YYYYMM] is the year and month the results are being submitted.|
| Event | EventName | string(255) | Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Yes | The event name|
| Event | EventStartDate | string(10) | ISO 8601 date `YYYY-MM-DD` | Yes | The start date of the event.|
| Event | EventEndDate | string(10) | ISO 8601 date `YYYY-MM-DD` | Yes | The end date of the event.|
| Event | VenueName | string(255) | Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Yes | Name of the venue/facility hosting the event. |
| Event | VenueAddress1 | string(255) | Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$`| Yes | Primary street address of the event venue. |
| Event | VenueAddress2 | string(255) |Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Optional | Secondary address line (suite, building, room) for the venue. |
| Event | VenueCity | string(100) | Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$`| Yes | City in which the venue is located. |
| Event | VenueStateOrProvince | string(100) |Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Optional (see open question) | State or province of the venue; optional depending on country. |
| Event | VenuePostalCode | string(100) |Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Yes | Postal/ZIP code of the venue. |
| Event | VenueCountry | string(2) | ISO 3166-1 alpha-2 | Yes | Country of the venue as an ISO 3166-1 alpha-2 code. |
| Event | Staff | Staff[] | `3..*` entries (see cardinality rules) | Yes | The contest management team working the event (chief judge, judges, scorers, etc.). |
| Event | DivisionsRegistry | Division[] | `2..9` entries (see cardinality rules) | Yes | WSDC-sanctioned divisions whose results count toward dancers' official WSDC points registry. |
| Event | DivisionsNonRegistry | string(100)[] | `0..*` entries; each label allowed chars `^[\p{L}\p{N} .'\-]+$` | Optional | Names of Non-registry divisions (e.g. age-based or local-only) that do not award WSDC points. |
| Staff | WsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The staff member's WSDC number, when they have one. |
| Staff | Type | string | One of (`StaffType`): `Director`, `ChiefJudge`, `ChiefJudgeSecondary`, `RawScoreJudge`, `Scorer` | Yes | Role/category of the staff member. Allowed values: Director (1), ChiefJudge (2), ChiefJudgeSecondary (3), RawScoreJudge (4), Scorer (5). |
| Staff | Name | string(100) | Allowed chars `^[\p{L}\p{N}\p{P}\p{S}\p{Z}]+$` | Yes | Full name of the staff member. Unlike participant and judge names, this permits digits. |
| Staff | Email | string(254) | Valid email (RFC 5322); supports internationalized addresses | Optional | Contact email address of the staff member. |
| Staff | Phone | string(20) | E.164 international format `^\+?[0-9]{7,20}$` | Optional | Contact phone number of the staff member. |
| Staff | CorrelationId | string(50) | Format `^[\x20-\x7E\xA0-\xFF]+$` | Optional | A way to correlate staff entries. Ideally a scoring system generated UUID/GUID to disambiguate the case where you have two different staff members that have the same name but no wsdc identifier. |
| Division | Type | string | One of (`DivisionType`): `Newcomer`, `Novice`, `Intermediate`, `Advanced`, `AllStar`, `Champions`, `Masters`, `Juniors`, `Sophisticated` | Yes | The WSDC division/skill level. Allowed values: Newcomer (1), Novice (2), Intermediate (3), Advanced (4), AllStar (5), Champions (6), Masters (7), Juniors (8), Sophisticated (9). |
| Division | Rounds | Round[] | `1..4` entries (see cardinality rules) | Yes | The ordered set of competition rounds (Prelims, Quarters, Semis, Finals) held within the division. |
| Round | Type | string | One of (`RoundType`): `Prelims`, `Quarters`, `Semis`, `Finals` | Yes | The round stage. Allowed values: Prelims (1), Quarters (2), Semis (3), Finals (4). |
| Round | Competitors | Competitor[] | `1..*` entries (see cardinality rules) | Yes | The competitor entries dancing in this round. |
| Round | ScoreCaptureType | string | One of (`ScoreCaptureType`): `Paper`, `Digital` | Yes | How scores were captured for the round. Allowed values: Paper (1), Digital (2). |
| Competitor | Callback | string(20) | One of: `p`, `P`, `PROMOTED`, `y`, `Y`, `yes`, `YES` (promoted); `n`, `N`, `no`, `NO` (not promoted); or `A1`, `A2`, `A3` (alternate). Regex `^(p\|P\|PROMOTED\|y\|Y\|yes\|YES\|n\|N\|no\|NO\|A[1-3])$` | Optional | The competitor's callback designation: promoted to the next round, not promoted, or an alternate ranking (`A1`, `A2`, `A3`). |
| Competitor | Participants | Participant[] | `1..2` entries (see cardinality rules) | Yes | The dancer(s) making up the entry: one (solo) or two (leader & follower) for a Jack & Jill couple. |
| Competitor | ScoringEntries | ScoringEntry[] | `4..20` entries (see cardinality rules) | Yes | The judges who evaluated and scored this competitor in the round. |
| Competitor | Rank | int | Positive integer ≥ 1 `^[1-9][0-9]*$` | Yes | The competitor's final placement/position in the round based on their scores. |
| Participant | WsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The dancer's WSDC number, when they have one. |
| Participant | Type | string | One of (`ParticipantType`): `Leader`, `Follower` | Yes | The dancer's role in the partnership. Allowed values: Leader (1), Follower (2). |
| Participant | Name | string(100) | Unicode letters allowed `^[\p{L}\p{M} .'\-]+$` | Yes | Full name of the dancer. Note that digits are **not** permitted. |
| Participant | CorrelationId | string(50) | Format `^[\x20-\x7E\xA0-\xFF]+$` | Optional | A way to correlate competitor entries. Ideally a scoring system generated UUID/GUID to disambiguate the case where you have two different competitors that have the same name but no wsdc identifier. |
| ScoringEntry | JudgeWsdcId | string(6) | Numeric `^[0-9]{1,6}$` | Optional| The judge's WSDC number, when they have one. |
| ScoringEntry | JudgeName | string(100) | Unicode letters allowed `^[\p{L}\p{M} .'\-]+$` | Yes | Full name of the judge. |
| ScoringEntry | JudgeType | string | One of (`JudgeType`): `Judge`, `ChiefJudge`, `RawScoreJudge` | Yes | The judging type. Allowed values: Judge (1), ChiefJudge (2), RawScoreJudge (3). |
| ScoringEntry | Score | string(20) | Depends on the round type; see **Scoring Entry - Score** under the model rules below. Prelims `^(10\|4\.5\|4\.3\|4\.2\|0)$`, finals `^[1-9]\d*$` | Yes | The score or placement the judge awarded to the competitor. |
| ScoringEntry | Violation | string(255) | Free text | Optional | Any rule violation the judge noted against the competitor (e.g. lift or timing infractions). Reporting purposes only. |
| ScoringEntry | CorrelationId | string(50) | Format `^[\x20-\x7E\xA0-\xFF]+$` | Optional | A way to correlate judge entries. Ideally a scoring system generated UUID/GUID to disambiguate the case where you have two different judges that have the same name but no wsdc identifier. |

### API Model Validation Rules

These checks are applied at the moment results are submitted. A submission must pass all of them before it is accepted, which keeps the data complete and consistent.

- The event end date must fall on or after the event start date. Both are compared as calendar dates, so a time component cannot make a same-day event look inverted.
- WSDC number is **not required** when the division is an age division or a skill level lower than Intermediate.
    - WSDC number is required for skill level divisions starting at intermediate through Champion
- Submitted event details must match the existing entry.
    - If the submission does not match the WSDC information then a flag is raised for further investigation. This is a **warning**: it does not prevent submission, because the registry record may be the stale side.
    - *Implementation status:* wired up behind `IWsdcRegistryRepository`, but currently inert. No registry source is connected yet, so every lookup misses and no comparison is made.
- An **Event** must include at least one of each of the following staff roles:
    - Director
    - ChiefJudge
    - Scorer
    - This is what is enforced. It also guarantees the `3..*` staff cardinality, since three distinct roles cannot be filled by fewer than three people. A bare count check is deliberately *not* applied, because three staff holding none of the required roles would satisfy it.
- An **Event** must have **between 2 and 9** Divisions (`2..9`).
    - Minimum number of points divisions is 2
- A **Division** must have **between 1 and 4** Rounds (`1..4`).
- A **Round** must have **10 or more** Competitors (`10..*`).
    - A preliminary round (prelim, quarter, semi) carries one competitor entry per *dancer*, so 10 entries is 5 leaders plus 5 followers. A final round carries one entry per *couple*.
    - Final rounds must have a minimum of 5 competitors (i.e. 5 couples).
    - Prelim rounds must have a minimum of 5 competitors in *each* role, leaders and followers.
- A **Competitor** must have **1 or 2** Participants (`1..2`).
    - For preliminary rounds (prelim, quarter, semi) each competitor must have only 1 participant with the role leader or follower
    - For final rounds each competitor must have exactly 2 participants, 1 leader and 1 follwer
    - For preliminary rounds  (prelim, quarter, semi)  the number of alternates must be **at most** 3 per role. Repeated alternate ranks are permitted: per WSDC Section 5 the Chief Judge may ask for two or more Alt 1s.
- **ScoringEntry** constraints:
    - Scoring entries per competitor (`4..20`)
    - Exactly one (`1`) of those entries must supply the raw score, from either the Chief Judge or a Raw Score Judge
        - If no Raws Score Judge is being used
            - Chief judge is required to submit score or both leaders and followers
        - If a Raw Score Judge is used
            - The Chief judge is required to only submit scores for 1 role either leaders or followers 
            - The Raw Score Judges is required to only submit scores for 1 role either leaders or followers
            - Chief judge and Raw Score judge can not submit scores for the same role
- **Competitor Rank** constraints:
    - Positive integer ≥ 1 `^[1-9][0-9]*$`
    - For prelims (prelim, quarter, semi) each competitor must have a unique rank **within its role**. Leaders and followers are ranked as separate contests, so both roles start at rank 1.
    - For finals (final) each competitor must have a rank unique across the whole round, since a final round entry is a couple.
- Number of prelim rounds required - Tier - chart 6
    - Registry Events may waive a competition round if the maximum number of competitors in any single role (Leaders or Followers) is 10% or less over the previous Tier’s maximum number of competitors in any single role. For example, a Tier 4 contest with 43 Followers (and fewer than 39 Leaders) could run prelims and finals only. This provides stability for contest planning.
        - The threshold is **rounded**, not truncated: the previous Tier's maximum is 39, and 39 × 1.10 = 42.9, which rounds to 43 to match the worked example above.
    - Prelims
        - 5-10 competitors (5-10 leaders and 5-10 followers)
            - if leader = follower count
               - Prelim is prohibited
               - Quarters is prohibited
               - Semis is prohibited
               - Final is required 
            - if leader != follower count
               - Final is required
               - Prelim is optional
               - Quarters is prohibited
               - Semis is prohibited
        - 11-19 competitors (11-19 leaders and 11-19 followers)
            - Prelim is optional
            - Final is required
            - Quarters is prohibited
            - Semis is prohibited
        - 20-39 competitors (20-39 leaders and 20-39 followers)
            - Prelim is required
            - Semi is optional
            - Quarters is prohibited
            - Final is required
        - 40-79 competitors (40-79 leaders and 40-79 followers)
            - Prelim is required
            - Quarters is optional
            - Semis is required
            - Final is required
        - 80-129 competitors (80-129 leaders and 80-129 followers)
            - Prelim is required
            - Quarters is optional
            - Semis is required
            - Final is required
        - 130+ competitors (130+ leaders and 130+ followers)
            - Prelim is required
            - Quarters is optional
            - Semis is required
            - Final is required
        

	- determine if a prelim was required or not and how many prelims
    - volations here will be flagged but this will not prevent submission of the results
- **Scoring Entry - Score** constraints: 
    - Prelim type rounds
        -  ^(10|4\.5|4\.3|4\.2|0)$  
    - Final type round
        - ^[1-9]\d*$ 
  
- Perform contest results validation:
  - Check for duplicate names across participants in the same round
    - Same participant name more than once in the same round where each participant has no distinct wsdc id and no distict correlation id to disambiguate them.
        -  If this case if found then we will prevent submission of the results and send back a details error with instructions on how to fix.
        - Message may ask to add a correlation id to disambiguate the competitors or update the duplicate name
  - Validate scoring algorithms *(not implemented: deferred to a later phase)*
    - Prelims
        - Apply the wsdc prelim scoring algorithm (yes, no, alt) to the sumbitted reults for each prelim round.  The goal is to validate that the submitted competitor rank matches the calculated competitor rank.
            - If there is a error here then this will be flagged as a warning to wsdc and will required follow up to rectify.
    - Finals
        - Apply the wsdc finals scoring algorithm (relative placement) to the sumbitted reults for each final round.  The goal is to validate that the submitted competitor rank matches the calculated competitor rank.
            - If there is a error here then this will be flagged as a warning to wsdc and will required follow up to rectify.  


### Backend Processing

Once a submission is accepted, the WSDC performs these steps to verify the results and record them in the official points registry.

- Treat judge WSDC numbers the same as competitor WSDC numbers: if a judge is submitted without a WSDC number, one is assigned by the WSDC.
- Validate each diviison and assign points to competitors based on current WSDC rules.
- Insert results into points registry model.
- Generate a summary and email to WSDC board.
- We cases to we need to flag for human in the loop review
    - If the wsdc id indicates that a competitor is dancing in the wrong level
- add additional competitor validation endpoint 
    - support level checks, petitions etc.

### Open Questions

Items still to be decided before the plan is finalized.

- What is the process for validating WSDC numbers against a name?
- Will all judges be required to have a WSDC number?
- How do we determine when `VenueStateOrProvince` is required vs. optional?
- ???

### API Features

Additional capabilities the system will offer to make submitting easier.

- A "dry run" option that lets an event test its results and see any errors before submitting them for real. We should add a query string parameter that allows the caller to perform a "dryrun to the requrest.
- We need to introduce a mechanisim to allow invalid results to be submitted. Exception or Override code.  We should add a query string parameter that allows the caller to add a "overridecode" to the requrest.

---

## Future Roadmap Items

Ideas for future phases. These are not part of this initial plan and are listed here for awareness.

- **Contest entry validation service:** The WSDC should provide an API service to validate competitor eligibility.  Given a list of WSDC contest entries that contain level and role the API should return whether what they signed up for is valid and provide clear reasoning that ties directly to the crrent rules.
- **Winner qualification:** Validate the list of winners to confirm they were qualified for that division.  This would require the WSDC to also provide a contest entry validation service. (i.e. The organization that writes and enforces the rules should also provide services that allow scoring systems to validate their competitor data to ensure its compliant.)
- **Competitor lookup endpoint:** An API endpoint accepting name, WSDC number, country, province/state, email, etc. to look up competitor WSDC numbers to avoid scraping existing UI based services.
- **Eligibility endpoint:** An endpoint for eligibility checks on registration and during the event, based on WSDC number.
  - Constraint: the WSDC database does not currently hold the personal information needed for this.
- These endpoint(s) are separate from the Contest Submission API endpoint under discussion.
