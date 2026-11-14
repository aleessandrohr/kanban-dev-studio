# Management/tycoon mechanics in software-studio-like games (design reference for Kanban Dev Studio)

Research note: about 16 tool calls. Several primary wikis could not be reached: the Software Inc. wiki "Employees" page returned 404, the Two Point fandom wiki returned 402, and naguide (Startup Company) returned 403. So the numbers here are thin. Anything from background knowledge that I could not verify this session is kept out of Cited Findings and listed under Gaps or marked "(unverified)" in Inferences.

## Software Inc. (Coredumping): roles, teams/leaders, skills, furniture, recurring costs, market

### Takeaway
Software Inc. is the closest analogue. Employees have skills and specializations and work in teams that need compatibility. Leaders take over routine work: team meetings, development cycles and HR. Recurring costs (rent, utilities, salaries, servers, heating) are the main pressure on cash flow. Servers, hosting contracts, distribution deals and a stock market give passive income later in the game.

### Cited Findings
- Steam description: you hire employees to design, develop, support, update, research and market software and hardware. Each employee has "needs, demands, skills and specializations", and you can educate them and must keep them satisfied. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)
- Employees work in teams that need compatibility and cohesion. You can poach a lead designer from a competitor. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)
- Key tasks such as managing development cycles and HR can be delegated to team leaders. You can play as one founder or split the company among several founders. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)
- Leads hold team meetings that raise group efficiency. Leads trained in the HR skill automate routine HR tasks. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Specialization matters. A 2D Editor or Audio Tool needs only one specialization, so one person can build it. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Training takes staff out of production:
  - Early game: send 2 employees at a time, for 3 months.
  - Late game: send 3-4 at a time, for 6 months. This slows development but builds a stronger team. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Early costs and pacing:
  - Solo start: rent and utilities cost about $700.
  - Each extra rookie developer costs about $2,000.
  - Starting with no loans means the founder takes no salary, which buys time before the first release.
  - Advice is to expand slowly and track servers, staff, heating, rent and salaries.
  - Higher difficulties make high salaries hard to sustain. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Marketing:
  - Marketing costs money and matters more for later products.
  - A dedicated team of 1 Lead and 9-10 Marketers reaches "Prominent" fairly easily.
  - Marketing contracts come with a daily quota. Meeting about 70% keeps the client happy. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Passive income:
  - Buy and link 3-4 servers and hire a receptionist so hosting contracts appear. Accept hosting deals above about 0.35/mb.
  - An online distribution platform sells other companies' games. Cuts can be renegotiated monthly, and longer relationships improve the chance of a bigger cut.
  - Large partner companies give smaller cuts and can strain your servers. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Support teams:
  - Staff them with low-salary programmers and a lead with "Great" or "Amazing" compatibility.
  - Over time they gain specialization and programming skill and can move into development. This acts as an internal progression ladder. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Automated "project" teams staffed for a single product can run simple, low-variance products as passive income. — [SI Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Buildings: free-form construction up to 10 stories plus a basement. Furniture and computers break and need repair staff. Furniture is moddable. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)
- Market:
  - The market is randomly populated with simulated competitors.
  - You compete through product sales, patents and deals, and can eventually take rivals over.
  - A randomized stock market lets you trade.
  - Contract work is an income source. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)
- Furniture effects:
  - A player reported that stacking more effect items than the vanilla clock plus bookshelf made lead designers lose inspiration and other staff get tired. They said this did not match the wiki.
  - Furniture can be assigned to specific employees. Players also ask how to trigger the "own office" perk reliably. — [Steam discussions](https://steamcommunity.com/app/362620/discussions/0/1368380934290831902) (community anecdote, low reliability)
- A mod adds a "Pen & Paper" computer that works at 15% efficiency. This implies computers carry an efficiency multiplier. — [Steam Workshop changelog](https://steamcommunity.com/sharedfiles/filedetails/changelog/703606204) (mod, not vanilla)
- The developer states on Steam that the game is not fully balanced and that features are often reconsidered based on feedback. — [Steam: Software Inc.](https://store.steampowered.com/app/362620/Software_Inc/)

### Inferences
- The leader-as-automation pattern (leads run meetings and HR) is a strong model for a Kanban "team lead / Scrum master" upgrade. It cuts micromanagement in exchange for salary.
- A support team that grows into developers is a natural junior-to-mid ladder, and fits a Kanban "maintenance/bugs" lane.
- Computers with an efficiency multiplier map cleanly to an upgradeable workstation that is both capacity and speed.
- (unverified, background knowledge) The game models employee stress and satisfaction, salary demands, and company value or shares that can be bought back. I could not confirm the numbers this session.

### Gaps
- Exact skill, XP or level formulas, raise rules, severance, and burnout or stress numbers. The wiki Employee page returned 404.
- Exact computer and furniture effect values (e.g. comfort, environment, computer tiers).
- How company valuation and the stock buy-back work.
- No Software Inc.-specific critique of micromanagement was found. The PC Gamer "running a games company into the ground" piece and the Gaming Respawn review exist but were not read in full: [PC Gamer](https://www.pcgamer.com/running-a-games-company-into-the-ground-in-software-inc), [Gaming Respawn](https://gamingrespawn.com/?p=581).

## Mad Games Tycoon 2 (Eggcode): rooms, staff skills, training, workstations, engines

### Takeaway
MGT2 splits production into rooms with capacity caps (development, research, QA, training, staff room). Progress comes from research (genres, topics, features), engines you build and license, and staff XP and training. Players complain that training is slow when rooms are large.

### Cited Findings
- Room sizes and staffing:
  - Research room: fits 3 staff.
  - Development room: 4-5 staff. It should include at least a sound artist, a graphic designer, a programmer and 1-2 game designers.
  - QA: unlocked by research.
  - Bathroom and lounge: 4x3 each.
  - A second building allows a second development room. With two fully staffed dev rooms you can develop 2 games at once. — [gameplay.tips Beginner's Guide](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- Facilities: cleaning robots and bins are essential, and wall pictures make staff more comfortable. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- Research pacing:
  - Start with 2 hires and research a popular genre or topic plus 2 gameplay features.
  - After 3-4 research items, move everyone to development.
  - Once the first game profits, hire dedicated researchers. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- Engines:
  - Keep engines updated with the latest features.
  - Early licensing: sell for $1,000-5,000 with 5% profit share.
  - Later licensing: sell for $1,000 with 10% profit share. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- Publishers and IP:
  - Sticking with one publisher builds reputation, which can lead to an exclusive contract. Higher difficulty means fewer publishers.
  - Add-ons are worth making for games that sold well for more than 15 weeks. Sequels strengthen the IP. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- QA reports tell you whether a game fits its theme and whether the design sliders are correct. This is a feedback loop on design choices. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- Economy pacing: money is tight early, so don't expand too fast and keep a cushion. First-game profit varies widely by difficulty, from Very Easy to Legendary. — [gameplay.tips](https://gameplay.tips/guides/mad-games-tycoon-2-beginners-guide.html)
- An update added a Staff Room for breaks, plus staff XP that can be spent to upgrade an employee. — [Steam discussion](https://steamcommunity.com/app/1342330/discussions/0/3113646913580836336) (community-reported; patch notes not verified)
- Training:
  - One player trained 25 staff in a single room and it took about 2 years.
  - Others recommend small training rooms, likened to an assembly line, or three rooms of 10.
  - Players disagree on whether training secondary skills is worth it. Some say it helps more on higher difficulties. — [Steam discussions](https://steamcommunity.com/app/1342330/discussions/0/3058492406517208479) (anecdotal)

### Inferences
- Rooms as work stations with a staff cap is a direct analogue to Kanban columns with WIP limits: Research = Discovery, Dev = In Progress, QA = Review/Test.
- A QA report that tells you whether your sliders were right is an educational feedback device worth copying, for example a retrospective report.

### Gaps
- Exact staff skill list and values, training cost and speed formulas, and workstation or furniture tiers. No primary wiki was reached.
- Salary and morale formulas.

## Startup Company (Hovgaard Games): components into features, employee tiers, servers, investors, marketing

### Takeaway
Startup Company turns production into a crafting chain. Developers make raw components, and Lead Developers or experts assemble them into modules and features. Management layers are required (Managers need HR). Servers measured in CU are an operating cost. Hype, marketing and contracts drive income. Early reviewers said it was too easy and got tedious.

### Cited Findings
- Products: early on there were only four product types (Social Media, Shopping, Video Sharing, Streaming). A Framework tier caps how many features and upgrades a product can have. — [KeenGamer preview](https://www.keengamer.com/articles/previews/startup-company-preview/) (early access, may be outdated)
- Production chain:
  - Developers produce "raw components".
  - Lead Developers turn components into modules.
  - Advanced modules need several component types and higher-tier Expert workers. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Staff:
  - 9 employee types.
  - Sales Executives win contracts.
  - Low-tier employees need Managers, and Managers need an HR Representative.
  - Happiness is managed by sending staff on vacation to prevent quitting. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Offices start at 8 workstations, with 20- and 50-workstation buildings available. Moving refunds furniture, but you must rebuy it. Decorations and benefits raise worker speed. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Contracts unlock money, XP and new worker types. Some must be bid on against rivals (parodies such as "TheTube" and "Amazine"). — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Hype is tracked per product and drives passive income. You can buy shares in other companies. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Servers:
  - Server upgrades and maintenance add to costs, alongside personnel.
  - Platforms with lower CU per ms put less strain on servers.
  - A hosting tab shows total, used and free CU plus hosting expenses. — [Steam discussion](https://steamcommunity.com/app/606800/discussions/0/3211505894140617410), via search snippet of [naguide](https://naguide.com/?p=299) (page itself returned 403)
- Recruiting: candidates show productivity, monthly salary and a required work-environment rating (WER). Players advise hiring for a high speed-to-salary ratio. — search snippets of [naguide](https://naguide.com/?p=299) and [Steam discussion](https://steamcommunity.com/app/606800/discussions/0/1471967615878120865) (snippet-level, not verified in full)
- Criticism:
  - Difficulty is too low and there is no end game. After about 3 hours, contracts and research stop mattering.
  - Vacation management becomes tedious.
  - Praise: a good balance of micro and macro play, and menus that are easy to navigate. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)

### Inferences
- The required work-environment rating (WER) is a clean gate: better hires require better office comfort. This is useful for tying furniture upgrades to hiring tiers in Kanban Dev Studio.
- The component-to-module-to-feature chain resembles Kanban card decomposition (subtasks into a feature). It is a good educational fit, but it carries the "crafting tedium" risk.
- The manager and HR layers show span-of-control costs. This is a teachable overhead mechanic.

### Gaps
- Investor and valuation mechanics (funding rounds, equity dilution), employee level numbers, salary scaling, and server CU pricing. No primary source was reached. The community wiki is reportedly outdated ([Steam discussion](https://steamcommunity.com/app/606800/discussions/0/3211505894140617410)).

## Game Dev Story (Kairosoft): stats, training, levels, job changes, boosters

### Takeaway
Game Dev Story uses a compact RPG-style staff system:
- Four starting careers, each leveling to 5.
- Advanced careers unlock by combining level-5 prerequisites.
- Job changes cost a rare item.
- Leveling raises salary.
- Training and research data convert into stats.
It is simple and readable, which makes it a good model for an educational game.

### Cited Findings
- Starting careers are Coder, Writer, Designer and Sound Engineer. Advanced careers unlock as follows:
  - Director: Level 5 Coder and Writer.
  - Producer: Level 5 Designer and Sound Engineer.
  - Hardware Engineer: Level 5 Director and Producer.
  - Hacker: Level 5 Hardware Engineer. It is strong in all stats. — [Kairosoft Wiki: Careers](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- Each career levels to 5. Staff can hold levels in several careers but use only one at a time. — [Kairosoft Wiki](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- Each career is strong in a development phase: Writer in Proposal, Designer in Alpha, Sound Engineer in Beta, Coder in Debugging. — [Kairosoft Wiki](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- A Career Change Manual is bought from a salesman who visits once a year. Directors have high contract fees and salary, and Hackers are much higher still. — [Kairosoft Wiki](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- Console hardware bonuses need multiple Hardware Engineers (e.g. 4 for one CPU option, 6 for one media option). — [Kairosoft Wiki](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- Research data from contracts is spent to level staff, and leveling gives them a raise. The "Anime" training is cheap and raises all four stats early on. — search snippets of [Giant Bomb forum](https://www.giantbomb.com/game-dev-story/3030-32908/forums/upgrading-your-staff-members-461580/) and [Reddit r/Kairosoft](https://cal1.lr.ggtyler.dev/r/Kairosoft/comments/1i43qzw/help_me_understand_game_dev_story/m7s15pr/?context=3) (snippets)
- Sources disagree on the Hardware Engineer unlock. One says Level 5 in every job except Hacker, another says Level 5 in all. The wiki says Level 5 Director plus Producer. — search snippets of [PocketGamer](https://www.pocketgamer.com/game-dev-story/hardware-engineer) vs [Kairosoft Wiki](https://kairosoft.wiki.gg/wiki/Careers_(Game_Dev_Story))
- Pacing advice:
  - Weigh skill against salary and hire a mix of classes.
  - Ad spend can match development spend, and hype can out-earn quality.
  - Develop 4-6 game types, then make sequels.
  - A hit may take about 20 attempts.
  - Consoles need ongoing spending. — [PocketGamer guide](https://www.pocketgamer.com/game-dev-story/guide/)

### Inferences
- The career tree (two level-5 careers unlock a hybrid) is a very legible promotion model. It maps to Junior Dev plus Tester leading to Tech Lead, for example.
- Linking level-ups to automatic raises is a good educational lesson: growth costs money.

### Gaps
- Exact stat numbers, training costs and booster item effects. The pages reached did not quantify them.

## Two Point Hospital / Campus and Project Hospital: training, promotions, salary demands, room items

### Takeaway
Two Point Hospital uses an XP-to-promotion ladder. Each promotion raises salary and opens a new qualification slot, which you fill through training in a dedicated room. Raises cannot be undone. Room items and equipment condition affect outcomes. I found no reliable Project Hospital data.

### Cited Findings
- Training:
  - Training needs a dedicated room, and only one trainer can use a training room at a time. Build at least two.
  - Train right after a promotion unlocks a new skill slot.
  - If you wait too long, further training is required before the next promotion. — [Gamepressure](https://www.gamepressure.com/two-point-hospital/when-is-the-best-time-to-train-employees/z8b411)
- Staff gain promotion progress with every hour worked. Each promotion raises salary. — [Gamepressure (search snippet)](https://www.gamepressure.com/two-point-hospital/when-is-the-best-time-to-train-employees/z8b411)
- The training room needs a minimum of 3x3 and costs $6,500. — search snippet attributed to a Two Point guide (source page not verified; low confidence)
- Wages can be raised without limit but never lowered. Guides warn to be careful with promotions and raises. — search snippet of [SegmentNext staff guide](https://segmentnext.com/two-point-hospital-staff-guide) (snippet)
- The trait "Will work for peanuts" means the staff member accepts a lower salary and smaller promotion raises without much unhappiness. Salary and mood both feed morale. — search snippets of Two Point guides ([Twinfinite](https://twinfinite.net/?p=376673), [SegmentNext](https://segmentnext.com/two-point-hospital-manage-staff))
- Treatment success depends on staff competence and on equipment condition. Equipment can be upgraded by levels. — search snippet of [Gamepressure tips](https://www.gamepressure.com/two-point-hospital/tips-for-start/zcb3fa)

### Inferences
- Promotion, salary demand and a new skill slot form a good loop for Kanban Dev Studio: seniority raises cost and unlocks a new capability, such as code review or deploys.
- Irreversible raises are a teachable trade-off.
- (unverified, background knowledge) In Two Point games you accept or refuse a promotion's salary demand, and refusing hurts happiness. Room "prestige" and "attractiveness" come from decorations. Machine upgrades are researched. Verify on the wiki.

### Gaps
- Project Hospital: no relevant results found. Search returned only Two Point content.
- Two Point Campus specifics, exact salary-demand formula, and XP per level. The fandom wiki returned 402.
- Big Pharma: not researched, because the budget ran out. It is relevant only as a production-chain or machine-upgrade analogue.

## Cross-cutting: praise and criticism (micromanagement, grind, opacity)

### Takeaway
The recurring complaints across the genre are tedious late-game micromanagement and a lack of end-game challenge. Requests for vacation or HR attention and long training cycles are typical sources. Delegation through leaders or HR, and automated teams, are the common fixes.

### Cited Findings
- Startup Company: too easy, no end game, contracts and research stop mattering after about 3 hours, and vacation management is tedious. — [KeenGamer](https://www.keengamer.com/articles/previews/startup-company-preview/)
- Similar games draw the same criticism:
  - Game Dev Studio: "unnecessary micromanagement" hampers flow. — [Vaporlens: Game Dev Studio](https://vaporlens.app/app/773580/game_dev_studio) (AI-aggregated summary, low reliability)
  - Good Company: excessive late-game micromanagement. — [Vaporlens: Good Company](https://vaporlens.app/app/911430/good_company) (AI-aggregated summary, low reliability)
- Software Inc. counters micromanagement with delegation: leaders manage development cycles and HR, and automated project teams run simple products. — [Steam](https://store.steampowered.com/app/362620/Software_Inc/); [SI Wiki](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
- Opacity: a Software Inc. player says the wiki's furniture claims do not match what they saw in game. — [Steam discussion](https://steamcommunity.com/app/362620/discussions/0/1368380934290831902)
- MGT2 training cycles can take about 2 in-game years in a large room. — [Steam discussion](https://steamcommunity.com/app/1342330/discussions/0/3058492406517208479)

### Inferences
- For an educational game:
  - Make modifiers visible, e.g. show the computer speed multiplier and furniture comfort numbers.
  - Offer delegation upgrades such as a team lead or HR to absorb late-game busywork.
  - Add escalating late-game pressure (competitors, bigger contracts) so the economy doesn't flatten after a few hours.

### Gaps
- Systematic review data (Steam review breakdowns) was not gathered within the budget.
