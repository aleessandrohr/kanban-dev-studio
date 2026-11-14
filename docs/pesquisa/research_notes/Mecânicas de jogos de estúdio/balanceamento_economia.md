# Economy design and balancing patterns for tycoon/management games (reference for a software-studio management game)

Scope: faucets/sinks, cost/reward curves, payback, snowball and death-spiral control, contract risk tiers and EV, loans, staff progression economics, balancing tools. Researched 2026-11-14. Wherever a number is marked "Inference", it is my own worked example built from the cited formulas, not a figure from a source.

## 1. Faucets and sinks; recurring expenses vs one-time upgrades; keeping money meaningful mid/late game

### Takeaway
Model the economy as sources (faucets) feeding sinks. Match each source's growth "power" with a sink of equal or higher power, and keep the chain slightly "taut" (sinks a bit larger than sources). Otherwise money pools up and loses meaning late game. One-time (fixed) sinks get swamped in long games. Recurring and scaling sinks such as salaries, licenses, subscriptions and seat upkeep are what keep cash meaningful.

### Cited Findings
- Faucets are where currency enters and sinks are where it leaves. Too many faucets cause inflation and devalue currency, and too few sinks cause hoarding. — [Machinations: What is game economy design](https://machinations.io/articles/what-is-game-economy-design); [mwm.ai glossary](https://mwm.ai/glossary/game-economy)
- Goal: players earn enough to spend, but not so much that they "don't need to purchase anything". Economies need ongoing rebalancing as content is added. — [Machinations: What is game economy design](https://machinations.io/articles/what-is-game-economy-design)
- As a game ages, late-game players accumulate more currency than they spend, so designers add new sinks. — [Machinations article via search summary](https://machinations.io/articles/what-is-game-economy-design); [Medium 1kx: Sinks & Faucets](https://medium.com/1kxnetwork/sinks-faucets-lessons-on-designing-effective-virtual-game-economies-c8daf6b88d05)
- Daniel Cook's value-chain method:
  - A chain of nodes (action, inputs, outputs) ends in an "anchor", which is a player motivation.
  - Source types: capped, trickle, grind, investment, random. Sink types: fixed, repeatable, exponential, competitive.
  - Power levels: constant (x^0), linear (x^1), exponential, adaptive.
  - Rule: lower-power sources should feed equal or higher-power sinks. Capped sources pair with fixed sinks, trickle sources with repeatable sinks, and grind/investment sources with exponential or competitive sinks.
  - "The chain should always be pulled somewhat taut": sinks slightly larger than sources. Too large causes scarcity, and too small causes pooling.
  - Source: [Lost Garden: Value chains](https://lostgarden.com/2021/12/12/value-chains/)
- Cook: fixed sinks get swamped by long-term players in ongoing games, so reserve them for fixed-length content. Over the long term, a higher-power source always swamps a lower-power sink, whatever the magnitudes. Scaling a sink's magnitude instead of its power is called a "bad habit" that makes games brittle. — [Lost Garden: Value chains](https://lostgarden.com/2021/12/12/value-chains/)
- Overabundance example: a 10-gold daily login reaches 7,300 gold after two years. Remedies:
  - stronger repeatable or exponential sinks
  - overflow pools that feed other chains
  - capping investment sources with level caps or slot limits, which turns them into trickle sources

  Source: [Lost Garden: Value chains](https://lostgarden.com/2021/12/12/value-chains/)
- Worked example: a 10-turn game at 5 gold/turn (50 total) can use a repeatable sink (10 gold per victory point, so 5 points) or a single fixed 50-gold purchase. — [Lost Garden: Value chains](https://lostgarden.com/2021/12/12/value-chains/)

### Inferences
- Map to the studio game:
  - Contract income is a grind/investment source that grows with team size and level.
  - Salaries, license fees, AI subscriptions and loan interest are repeatable sinks that scale with headcount. That is a matching power level, which is good.
  - Purchased workstations/seats are fixed sinks, so they lose meaning late game unless they carry recurring upkeep or scale in price (for example seat n costs base × r^n).
- To keep late-game money meaningful, add sinks whose power grows with the company:
  - per-seat licenses and per-head AI tools
  - salary raises from promotions
  - severance that scales with seniority
  - "prestige" sinks (bigger offices, market-value ranking), which act as competitive sinks with no ceiling
- Suggested health metric (inference): recurring burn per day ≈ 60-85% of average daily contract income in steady state. That keeps the chain "taut" and leaves a margin for upgrades. Validate in simulation; this range is not sourced.

### Gaps
- No source gave a quantitative target ratio of recurring expenses to income for tycoon games.
- I could not access the GDC talk "Economic Balancing and Improved Monetization Through Clever Sink Design" ([GDC Vault](https://gdcvault.com/play/1020524/Economic-Balancing-and-Improved-Monetization)). Only the title was visible.

## 2. Cost and reward curves, upgrade pricing, payback periods, snowball / death spirals, rubber-banding, comebacks

### Takeaway
The standard incremental pattern is exponential cost against linear (or polynomial) production, plus periodic multipliers. That makes each successive upgrade's payback period longer, which naturally slows snowballing. Price upgrades by payback time (cost ÷ extra income per period). Use negative feedback loops and recoverable setbacks to stop death spirals, but prefer comeback opportunities over handicapping the leader.

### Cited Findings
- Idle-game cost formula (Anthony Pecorella, Kongregate): cost_next = cost_base × rate_growth^owned and production_total = production_base × owned × multipliers. — [Game Developer: The Math of Idle Games, Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- AdVenture Capitalist Lemonade Stand example from the same article:
  - growth rate 1.07, base cost 4, base production 1.67/s
  - at 10 owned, the next one costs ≈ 7.87 and production is 16.7/s
  - a stacking x2 multiplier at 25 and 50 owned

  Source: [Game Developer: The Math of Idle Games, Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Costs grow exponentially while production grows linearly or polynomially. Early on, income outpaces costs, and later exponential costs overtake production. — [Game Developer: The Math of Idle Games, Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Bulk-buy formula: cost of n units = b·r^k·(r^n − 1)/(r − 1). Max affordable = floor(log_r(c(r − 1)/(b·r^k) + 1)). Here b is the base price, r the growth rate, k the number owned and c the cash on hand. — [Game Developer: The Math of Idle Games, Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i)
- Prestige/reset formulas, for "soft reset / new era" ideas:
  - AdVenture Capitalist: p = 150·√(lifetime/10^15)
  - Cookie Clicker: p = ∛(lifetime/10^12)
  - Realm Grinder: p = (√(1 + 8·c_max/10^12) − 1)/2
  - Doubling prestige needs about 3-4x (AdCap), about 8x (Cookie Clicker) or about 4x (Realm Grinder) more earnings.

  Source: [Game Developer: The Math of Idle Games, Part III](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Payback = cost / income boost per unit time, and ROI is its inverse. More complete models add the time spent saving and the opportunity cost. Later purchases of escalating-cost generators have longer paybacks. These are community or fan-made tools, not developer-published formulas. — [West Games payback calculator](https://west-games.com/idle-game-payback-calculator/); [Envato Tuts+: Numbers getting bigger](https://code.tutsplus.com/numbers-getting-bigger-the-design-and-math-of-incremental-games--cms-24023a)
- Schreiber/Romero, Game Balance:
  - For transitive mechanics, balance so benefits = cost along a "cost curve".
  - An increasing curve favors late-game play, and a decreasing curve favors the early game.
  - Method: reduce every cost and benefit to one comparable number, then sum and check the ratio.
  - "Rule of 2": double a value that seems too low, or halve one that seems too high.
  - Offering a choice between benefits should cost more than either benefit alone.
  - These points come from secondary notes on the book. — [Mechanics of Magic: Game Balancing Notes](https://mechanicsofmagic.com/2023/11/29/game-balancing-notes/); [bowling-bash: Game Balance ch3 transitive](https://bowling-bash.blogspot.com/2011/03/literature-game-balance-ch3-transitive.html); [Routledge: Game Balance](https://www.routledge.com/Game-Balance/Schreiber-Romero/p/book/9781498799577)
- Feedback loops: positive loops destabilize (snowball) and end games faster, as in 4X games. Negative loops stabilize ("rubber banding", as in Mario Kart). Too much negative feedback feels like punishing skill, and too much snowball removes agency from the losing player. — [tinysubversions: Feedback](https://tinysubversions.com/2012/01/feedback/index.html); [Chemeketa: Feedback Loops](https://computerscience.chemeketa.edu/cis125greader/MechanicsDynamics/FeedbackLoops.html); [Bugnet: positive and negative feedback loops](https://bugnet.io/blog/positive-and-negative-feedback-loops-in-game-design)
- Comebacks should come through opportunity and skill rather than handouts. Blue-shell style handicaps can discourage good decisions. These are practitioner opinions. — [Bugnet: how to design a comeback mechanic](https://bugnet.io/blog/how-to-design-a-comeback-mechanic); [Law of Game Design: Rubber bands](https://lawofgamedesign.com/tag/mario-kart/)
- Recoverable setbacks avoid death spirals. Offworld Trading Company replaced a permanent stock-price penalty with repayable debt, so an early shortfall was "no longer a death sentence". — [Designer Notes: OTC #5 Debt](https://www.designer-notes.com/otc-designer-notes-5-debt/)

### Inferences (worked numbers, my own)
- Upgrade pricing by payback, in contracts: set price = target_payback_contracts × extra_profit_per_contract.
  - Example: an extra workstation seat lets you staff one more dev who adds 400/contract net of salary. With a 3-contract payback, the seat costs about 1,200.
  - Each further seat could cost base × 1.15^n, so paybacks stretch: seat 5 ≈ 2.0x, seat 10 ≈ 4.0x the first.
- Suggested payback targets (not sourced; tune by playtest):
  - early game: 2-4 contracts, for a fast sense of progress
  - mid game: 5-8
  - late game: 10+, or prestige/ranking purchases with no direct ROI
- Anti-stagnation early:
  - guaranteed low-risk "starter" contracts
  - a small grace period before salaries start
  - an emergency loan (see section 4)
- Anti-snowball late:
  - recurring costs per head
  - exponential seat prices
  - harder or ambitious contracts that bring higher fines
  - market-value ranking against AI competitors whose growth scales (negative feedback)

### Gaps
- No primary source gave canonical payback targets for tycoon upgrades. Values above are inferred.
- I did not access Schreiber's original "Game Balance Concepts" blog posts (the URLs I tried returned 404).

## 3. Risk/reward tiers for contracts (safe vs ambitious) and expected value design

### Takeaway
Compute each contract tier's expected value (EV), including the deposit at risk and the fine. Because players are loss-averse, risky tiers need a clear EV premium over safe ones, or players will avoid them. Losses should be visible and recoverable.

### Cited Findings
- Loss aversion: players care much more about losses than equal gains and will avoid penalties even when that isn't optimal. Engelstein cites a case where most people chose a sure $3,000 over a gamble with EV $3,200. — [The Thoughtful Gamer on Engelstein's "Achievement Relocked"](https://thethoughtfulgamer.com/2021/06/10/engelsteins-achievement-relocked-and-the-nature-of-error/)
- Academic study (Univ. of Saskatchewan HCI): designers should account for loss aversion when structuring risk and reward. A risky mechanic fails if its rewards don't outweigh the punishment for failure. — [USask HCI paper (PDF)](https://hci.usask.ca/wp-content/cache/mendeley-file-cache/6eb59aeb-38be-37ad-950c-7c625cb4cce2.pdf)
- Practitioner view: too little risk and players max out and get bored; too much risk without a clear payoff frustrates them. — [Game Wisdom: risk and reward](https://game-wisdom.com/?p=31376)
- Classic loss-aversion psychology suggests a 50/50 bet "feels like" 30/70 against the player. This is a blog-level claim. — [Psychology of Games: Level drain and loss aversion](https://www.psychologyofgames.com/2022/06/level-drain-and-loss-aversion-in-dd/)

### Inferences (worked numbers, my own)
- EV of a contract = p_success × payment − (1 − p_success) × (deposit_lost + fine) − salary_cost_during_contract.
- Example tiers, with team salary cost 1,000 over the contract:
  - Safe: payment 3,000, deposit 300, fine 0, p = 0.95. EV = 2,850 − 0.05×300 − 1,000 = 1,835.
  - Standard: payment 6,000, deposit 1,000, fine 1,000, p = 0.80. EV = 4,800 − 0.2×2,000 − 1,000 = 3,400.
  - Ambitious: payment 12,000, deposit 3,000, fine 4,000, p = 0.60. EV = 7,200 − 0.4×7,000 − 1,000 = 3,400. That ties Standard on EV, so loss-averse players will skip it.
  - Raise Ambitious to payment 15,000 (EV = 5,200) or add non-cash rewards (XP, reputation) to earn a roughly 1.3-1.5x EV premium.
- Show p_success to the player, derived from team skill against contract difficulty, so the risk is legible and educational.
- Cap a fine at a fraction of cash or treasury (say ≤ 50%) to avoid instant game-over spirals.

### Gaps
- No game-design source quantified a recommended "risk premium" multiplier. The 1.3-1.5x figure is a suggestion only, informed by the Engelstein example where an approximately 7% EV edge was not enough.

## 4. Loans/debt mechanics that are fair and educational

### Takeaway
Good loan systems are transparent (players see debt, rate and rating), recoverable, and priced by risk. Interest rises with leverage, which deters abuse and teaches credit concepts. Be careful: very high rates at the bottom tier can create unrecoverable spirals.

### Cited Findings
- Offworld Trading Company (Soren Johnson):
  - Debt accrues automatically when you must buy required resources.
  - Interest changes daily with a bond rating based on the ratio of debt to total assets. AAA/AA/A pay 2-6%, and a D rating jumps to 30%.
  - A D rating also locks you out of the black market.
  - Holding $300K cash with $200K debt is considered stronger than $100K cash with no debt.
  - Transparency and recoverability were explicit goals. At a D rating, debt can grow faster than you can repay it, to make players "acutely aware".

  Source: [Designer Notes: OTC #5 Debt](https://www.designer-notes.com/otc-designer-notes-5-debt/)
- Parkitect: loans are central, about 40% of playtime by the author's account. Up to two loans at once, with several rotating offers, and refinancing larger loans with cheaper ones. Critics frame it as a "pure game of finance". RollerCoaster Tycoon uses loans mainly to bridge cash flow until an attraction earns. — [Vice: Parkitect loan predatory lending](https://www.vice.com/en/article/parkitect-loan-predatory-lending)
- A developer (Positech) proposed rates that rise with existing loans and with larger amounts. A player suggested a punishing "bankruptcy loan" usable only a few times. These are forum design ideas. — [Positech forums: bank loans system](https://forums.positech.co.uk/t/thoughts-on-designing-the-bank-loans-system/9809); [Positech forums: Better financials](https://forums.positech.co.uk/t/better-financials/10185)
- Bankruptcy as a mechanic is "very controversial and difficult to get right". Debt spirals where payments never reduce the principal frustrate players. — [Make It Big in Games: Balancing game economies](https://makeitbigingames.com/2024/08/balancing-game-economies-a-beginners-guide/); [itch.io player post](https://itch.io/post/15254120)

### Inferences (worked numbers, my own)
- Daily interest: debt_{t+1} = debt_t × (1 + r_daily). Convert from an annualized rate with r_daily = (1 + APR)^(1/365) − 1. For example, 12% APR ≈ 0.031%/day.
  - With game "days" much shorter than real ones, consider 0.5-2%/day on short loans.
  - At 1%/day the debt doubles in about 70 days (rule of 70). Show this "doubling time" in the UI as an educational hook.
- Fixed installment (amortized): payment = P·r/(1 − (1 + r)^−n).
  - Example: P = 10,000, r = 1%/day, n = 30 days, so payment ≈ 387/day and total interest ≈ 1,616.
- Credit limit = k × (average daily profit over the last N days) or a fraction of market value. For example, limit = min(0.5 × market_value, 20 × avg_daily_profit).
- Rate tiers keyed to debt/assets, mirroring OTC: < 0.25 → 1x base rate, 0.25-0.5 → 1.5x, 0.5-0.8 → 2.5x, > 0.8 → no new loans.
  - Avoid a 30%-style cliff unless you intend a fail state.
  - Guarantee that the minimum payment always exceeds the interest, so principal falls.

### Gaps
- I found no published loan numbers (rates, terms) for RollerCoaster Tycoon, Parkitect or Game Dev Tycoon in accessible sources.

## 5. Staff progression economics: XP curves, salary by level, promotions, turnover/severance

### Takeaway
XP curves are usually polynomial (about level²) or exponential with a modest base, sometimes piecewise. Studio-sim precedents tie salary growth to level and gate promotions behind skill thresholds plus a cost. I found no source specifically on severance design.

### Cited Findings
- Exponential XP curve: E(L) = a·(1 − b^L)/(1 − b), with inverse L(E) = log((a + (b − 1)E)/a)/log(b). Diablo 3 levels in the first range use y = 150x² + 1050x. WoW-style ΔE(L) = (8L + Diff(L)) × MXP(L) × RF(L). — [Davide Aversa: RPG level-based progression](https://davideaversa.it/blog/gamedesign-math-rpg-level-based-progression/)
- Common families are linear (base × L), polynomial (base × L^2 is a "safe starting point") and exponential. A ×2 exponential would make level 100 cost 10^29 × level 10. The source is a calculator site, so treat it as lower authority. — [Ziva XP curve calculator](https://ziva.sh/tools/xp-level-curve-calculator)
- Example: GameDev StackExchange gives XP = 100 × 2^(L−2), which "grows out of control rather quickly". RuneScape level 99 needs 13,034,431 XP against 83 for level 2. — [GameDev StackExchange answer (mirror)](https://backiee.wasmer.app/https_gamedev_stackexchange_com/a/64060)
- Pacing guidance (single practitioner source): a level-up every 10-30 minutes early, 30-60 minutes mid/late. — [Bugnet: progression pacing](https://bugnet.io/blog/how-to-design-a-games-progression-pacing)
- Game Dev Tycoon (fan-sourced, v1.4.3):
  - Training costs RP + cash, e.g. Game Dev Gems 5 RP / 15K, Game Design Course 30 RP / 140K, Staff Management 25K, and Welcome Training 10K per employee (efficiency 0.05 to 0.28).
  - Max staff is 7.
  - Salaries rise as staff level up (per a developer-community comment).

  Sources: [LeetGuides: GDT specialists](https://leetguides.blogspot.com/2019/08/game-dev-tycoon-specialists-development.html); [itch.io comment](https://itch.io/post/2187174)
- Game Dev Story (Kairosoft):
  - A promotion or career change needs a Career Change Manual and level 5 in the prerequisite careers. For example, Director needs Coder 5 + Writer 5, and Hacker needs Hard. Eng. 5.
  - Advanced careers carry much higher salary, with "a big salary hike".

  Source: [Kairosoft wiki: Careers (Game Dev Story)](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))

### Inferences (worked numbers, my own)
- XP to the next level: XP(L) = 100 × L^1.8, giving L1→2 = 100, L5 ≈ 1,800, L10 ≈ 6,300.
- Salary: salary(L) = base × 1.12^(L−1), roughly +12% per level, so L10 ≈ 2.8x base.
  - Pair this with productivity(L) = base × (1 + 0.15·(L−1)), +15% per level linear.
  - Early levels are then net-positive and later levels are roughly break-even. This is a natural soft cap and a reason to hire juniors (negative feedback against snowball).
- Promotion: a one-time cost of about 5-10 days of the new salary, plus a skill threshold, mirroring the Game Dev Story gating.
- Severance = days_per_year_of_service × years × daily_salary (real-world style). For example, 5 days per in-game "year" of tenure, with tenure measured in game months. This scaling makes firing senior staff a real decision and acts as a sink.
- Turnover: a monthly quit chance rising when salary < market_salary(L) gives a reason to give raises (a repeatable sink).

### Gaps
- I found no game-design source on severance or turnover cost mechanics in management games.
- Game Dev Tycoon's exact salary table was not retrievable.

## 6. Tools for balancing: spreadsheets, simulation/Monte Carlo, telemetry; key references

### Takeaway
Start with spreadsheets (closed-form curves such as cost^n, payback and EV). Then simulate personas with Monte Carlo runs to see outcome distributions rather than averages. After release or playtests, calibrate with telemetry.

### Cited Findings
- Machinations was created by Joris Dormans to model, document and simulate game economies. — [O'Reilly: Game Mechanics: Advanced Game Design, ch.5 Machinations](https://www.oreilly.com/library/view/game-mechanics-advanced/9780132946728/ch05.html)
- Use Python, VBA or Machinations to predict player behaviour before (soft) launch. — [Machinations: What is game economy design](https://machinations.io/articles/what-is-game-economy-design)
- Machinations persona example:
  - Monte Carlo with 100 simulated players over 120 steps (1 step = 1 minute), giving "a distribution of outcomes, not just a misleading average".
  - Personas: F2P, Hybrid and Premium. Hybrid ended about 61% stronger than F2P, and the top 2% of F2P outperformed 19% of Premium.
  - A Gold Sink was used to manage inflation.

  Source: [Machinations: Balancing F2P economies with personas](https://machinations.io/articles/balancing-f2p-economies-simulating-player-personas-and-progression-curves-with-machinations)
- Pecorella's Kongregate idle-math series includes downloadable spreadsheet models. He calls his prestige model rough and says to iterate with playtesting. — [Math of Idle Games Part I](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-i); [Part III](https://www.gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Relevant GDC talks (titles and descriptions only, content not verified):
  - "Balancing the Economy for Albion Online" (Matt Woodward) — [GDC Vault](https://gdcvault.com/play/1024070/Balancing-the-Economy-for-Albion)
  - "Economic Balancing and Improved Monetization Through Clever Sink Design" — [GDC Vault](https://gdcvault.com/play/1020524/Economic-Balancing-and-Improved-Monetization)
  - "Macroeconomics of a Game" (GDC 2019) — [GDC Vault](https://gdcvault.com/play/1026070/Macroeconomics-of-a-Game)
  - Wooga's "Balancing Your Game: A Formula-Driven Approach" (Brian Davis, GDC Europe 2016) — [GDC news](https://www.gdconf.com/news/learn-proven-formulas-for-balancing-your-next-game-at-gdc-europe)
- Book: Schreiber & Romero, *Game Balance* (CRC/Routledge, 2021), including the chapter "Transitive Mechanics and Cost Curves". — [Routledge](https://www.routledge.com/Game-Balance/Schreiber-Romero/p/book/9781498799577)
- An academic approach to balancing via simulation and PCG. — [AAAI AIIDE: Game Balancing via PCG and Simulations](https://ojs.aaai.org/index.php/AIIDE/article/view/36856)

### Inferences
- A suggested pipeline for this Unity project:
  1. A spreadsheet with per-day cash flow (income − salaries − licenses − AI subs − interest − installments).
  2. A headless C# simulation of N = 1,000 runs × 200 game days with 3 personas (cautious: safe contracts only; balanced; aggressive: ambitious contracts plus loans).
  3. Track day-of-bankruptcy rate, median cash at days 30/90/180, time to first seat purchase, and market-value spread between the p10 and p90 runs.
- Targets to test (unsourced):
  - bankruptcy rate < 5% for balanced and 15-30% for aggressive
  - cautious players are never soft-locked
  - the p90/p10 market value ratio at day 180 stays within about 3-5x, so the snowball is bounded

### Gaps
- No verified GDC talk specifically on Monte Carlo for tycoon economies.
- No public telemetry benchmarks for management-game economies found.
