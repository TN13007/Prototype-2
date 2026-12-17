# Game Vision

**Status:** Vision — a living product direction. It is expected to evolve as player journeys are explored and implementation provides evidence.  
**Product:** Text-based fantasy life simulation / RPG  
**Reference:** Degrees of Lewdity (DOL), for studying time-based world simulation and text presentation only  
**Engine baseline:** Godot 4.7.2 .NET / C#

## How to use this vision

This document describes the intended player experience and the rules the game is exploring. It is not a frozen specification or a promise that every described system will be built. Ideas, examples and open questions remain revisable.

The feature catalogue is the navigation index for candidate capabilities: [Feature Catalogue](features/FEATURE-CATALOG.md). Each feature links to its current state in the [Feature Status Register](features/FEATURE-STATUS.md). The register is authoritative for implementation status; this vision is authoritative only for the current product direction.

## 1. Product direction

A text-based life simulation RPG set in a modern fantasy world where ordinary life coexists with cultivation, nobles, hunters and gods.

The player creates a character and enters a world that already has its own people, routines, relationships and events. The game is experienced through descriptions, dialogue, choices, activities and turn-based encounters. There is no single mandatory life path: the player may study, work, train, hunt, cultivate, explore or remain close to family and community.

The player begins at age 20. Character creation may define appearance, attributes, resources, housing and background. Initial background examples include living with both parents, living with only one parent, or being an orphan raised by a church. Family members and other important NPCs have their own wishes, secrets and daily lives.

Content boundaries:
- All characters are adults (18+).
- No sexual content.
- No card-based gameplay.

## 2. Intended player experience

The player should feel that:
- They are living inside a world, not selecting scenes from a story that waits for them.
- Time matters. Activities take time, and the world continues while the player is occupied elsewhere.
- NPCs have their own lives, relationships, memories and priorities.
- Choices are meaningful because they change the world and can create consequences later.
- The game does not need to protect the player from every poor decision. The rules stay consistent; the player is responsible for managing time, health, preparation and risk.
- Different playthroughs can produce different personal histories, even when they begin from similar circumstances.

The intended appeal comes from two connected parts: thoughtful turn-based decisions and stories that emerge from the player's own actions in a simulated world.

## 3. Core play loop

1. Read the current situation: time, location, player condition, nearby people and relevant events.
2. Choose an activity, destination or interaction.
3. Spend the required time and resources while the world continues to progress.
4. Resolve the activity, social situation or encounter.
5. Apply the outcome to the player, NPCs and world.
6. Let schedules, memories and world conditions produce later reactions or events.
7. Decide what to do next.

This is a recurring loop, not a fixed sequence of daily turns. The player can change plans at any time, but time still passes and the world does not pause simply because the player changes their mind.

## 4. Foundational world rules

### 4.1 Time is continuous and explicit

In-game time is represented as hours and minutes. Actions and travel consume defined durations. NPCs can have schedules and time-dependent activities. Events may become possible at particular times or when world conditions are met.

The day is not divided into a fixed number of player turns.

### 4.2 The world continues without the player

NPCs are simulated even when they are not near the player. They can follow routines, pursue goals, interact with other NPCs and respond to changing conditions.

An NPC may act when its conditions are satisfied. Authored scenarios may also define actions or outcomes that an NPC needs to complete. The player's presence is not a prerequisite for the world to progress.

The exact implementation/update granularity is a technical question; the design expectation is that the world remains active beyond the player's immediate location.

### 4.3 NPC relationships are grounded in memory

Relationships are based primarily on remembered events rather than a set of relationship meters.

Examples of potentially meaningful memories:
- Someone helped, harmed, rescued or abandoned an NPC.
- A promise was made, kept or broken.
- A secret was revealed or concealed.
- Two NPCs had a conflict, reconciliation or important shared experience.

NPCs can remember events involving the player and events involving other NPCs. Their later reactions depend on what they remember, their personality and their current circumstances. The game should not reduce this history to a single friendship or hostility number as its primary representation.

### 4.4 Rules are consistent; consequences belong to the player

The world should not silently rescue the player from the consequences of their decisions. Health, energy, time, preparation and other resources follow consistent rules. For example, entering a dangerous encounter while exhausted can lead to defeat or death.

The design goal is not to anticipate and prevent every bad outcome. It is to make the rules understandable and let the world react consistently.

### 4.5 Stories emerge from simulation and authored content

A story can begin from an authored scenario, an NPC goal, a schedule, a remembered event or a combination of world conditions. Once active, the world rules and character decisions determine what happens next.

Do not write a bespoke script for every possible player action. Author important situations and conditions; let the simulation produce the consequences that follow.

## 5. Turn-based interactions

Social encounters and combat are two forms of consequential turn-based interaction. They should share the broad idea of reading a situation, choosing an action and resolving its consequences, while keeping their specific rules distinct.

### Social encounters

Use for situations where there is something meaningful to gain or lose, such as negotiation, persuasion, investigation or reconciliation.

The other character's words and behavior provide clues about their current stance. The player may listen, ask questions, present evidence, make promises, compromise, apply pressure or leave. Outcomes can succeed fully, succeed with conditions, be postponed or break down. A failed interaction should still move the situation forward.

### Combat

Combat is a tactical encounter in which the player reads an opponent's intent and chooses actions based on position, condition, skills, equipment and available resources. The player may fight, retreat, rescue someone or attempt to capture an opponent. Preparation and the player's current condition matter.

Specific combat rules and the relationship between solo and party encounters remain open for later design.

## 6. Example player journey: a day with family and an unexpected encounter

This is an illustrative scenario, not a mandatory scripted route.

The player is a young man whose only close family member is his mother.

- **Morning:** He wakes up and eats the breakfast his mother prepared.
- **Morning activity:** He goes to the adventurers' training area to practice swordsmanship.
- **Around noon:** He eats lunch and accepts a church request to gather medicinal herbs.
- **Afternoon:** He travels out and gathers the herbs.
- **Around 17:00:** On the way, he encounters a goblin. Neither side simply ignores the other; a fight begins and the goblin dies.
- **After the fight:** He returns to the church, completes the request and receives treatment for his injuries.
- **Evening:** He returns home. His mother scolds him because she is worried, then they eat dinner.
- **Night:** He bathes, gets ready for bed and sleeps.

The point of this example is the interaction between ordinary activities and world rules: time passes, activities have durations, a task leads the player somewhere, an unexpected encounter changes their condition, the church can respond to that condition, and the mother reacts based on her concern and what she knows.

The sequence is not a fixed quest chain. It is one possible day that can be altered by the player's choices and by what the world is doing.

## 7. Example player journey: the third day below the dungeon

This is a stress-test scenario for time, character condition, party decisions and memory. It is not a commitment to include dungeon combat in the first prototype.

The player is a 24-year-old scout travelling with three adult adventurers: a shield-bearing team leader (Tank), a healer and a guide. The party is on floor 6 of a 12-floor dungeon.

- **Before dawn:** The player has slept for only 3.5 hours, for the second consecutive night. Fatigue is 6/10, so descriptions of hostile intent are less clear. During the final watch, the player hears three knocks, a pause, then three more. The player may wake the party, investigate alone, count the rhythm or call the guide.
- **Morning discussion:** The healer counts four remaining potions and wants to retreat because the Tank is poisoned. The Tank wants to continue because the contract payment is needed to buy back his sister's home. The player notices that he is hiding his right hand and cannot raise it properly.
- **A private conversation:** The player speaks to the Tank away from the others. He admits why the money matters. The party agrees to explore one more floor and retreat if they do not find what they need. The player takes an additional watch shift.
- **Later encounter:** A creature moves along the ceiling. At fatigue 7/10, the player may receive only a vague description; when more alert, the player can notice that one of its limbs is coiled toward the healer. The player pushes the healer aside. A warning makes the guide react too late and get injured. The Tank raises his shield, but his right hand is still unusable.
- **A costly choice:** The player can intervene and risk injury, throw the oil lamp and lose a source of light, or call for retreat and abandon supplies. In this example, the player throws the lamp. The creature burns, then escapes into a crack rather than being killed.
- **That night:** Only one lamp remains. Three party members can walk; one must be supported. When the player offers to keep watch all night, the Tank says, “Sleep. I still have one hand.” This response is available because the player spoke privately with him earlier.

The scenario tests whether fatigue changes the information available to the player, whether NPCs have motives independent of the player, whether choices consume meaningful resources, and whether an NPC can later react to a specific remembered interaction. The encounter itself is illustrative; the first prototype does not need to implement combat or dungeon exploration.

## 8. What the example journeys establish

The everyday-life journey and the dungeon-party journey exercise different situations but share a small set of world rules:

- Time advances by minutes and hours while activities take place.
- Characters have their own current conditions and can be affected by what happens.
- NPCs can pursue personal priorities and disagree with one another.
- The player may act on incomplete information; character condition can affect what they notice.
- Choices can consume time, resources or safety and can have immediate and delayed consequences.
- Important interactions can be remembered and influence later dialogue or behavior.
- The world can continue changing when the player is occupied elsewhere.

The examples are not a complete specification. They are evidence for the rules above, not a requirement to build every activity or encounter shown in them.

## 9. Important gaps in the example journeys

The current examples do not yet prove the central requirement that NPCs can create and resolve stories without the player's involvement.

Two further scenarios are needed:

### NPCs without the player

The player spends a full day elsewhere while two NPCs pursue separate goals, encounter a disagreement and take actions without the player. When the player returns, the world reflects what happened. This should test NPC-to-NPC interaction, off-screen activity, independent goals and delayed consequences.

### Secrets and rumors

One NPC knows a secret and tells another. The information may be withheld, misunderstood or repeated inaccurately. The player later encounters the rumor and must decide whether to act on it. This should test who knows an event, how information spreads and how memories differ between characters.

These are design-validation scenarios, not commitments to implement a full rumor simulation immediately.

## 10. Death and a new run

When the player dies, the game produces a summary of what they did during that run. Important NPCs — including allies and enemies — may have their reactions included in the summary. A new run then begins.

Whether the next run inherits any world history, consequences or legacy from the previous run is not decided yet.



## 11. Current design boundaries

The following are established at this stage:
- Text-first fantasy life simulation RPG.
- Player begins at age 20; all characters are adults.
- In-game time uses hours and minutes.
- NPCs continue to be simulated away from the player.
- NPC relationships are grounded primarily in memories of meaningful events.
- The world follows consistent rules and does not automatically protect the player from bad decisions.
- Social encounters and combat are part of the broader game concept.
- The first prototype focuses on NPCs, relationships, dialogue, events and consequential choices. Map, needs and economy should remain minimal; combat is outside the first prototype scope.
- Death ends the current run and produces a summary before a new run begins.

The following remain open:
- Whether a new run inherits history or legacy from previous runs.
- The exact rules for how NPC memories are formed, retained and recalled.
- The exact simulation update granularity and performance strategy.
- Whether combat is primarily solo or can involve a party.
- The first playable journey and its final content scope.
- The detailed setting, locations, factions, character builds and progression.

## 12. Design process

Do not finalize the system catalogue, architecture or implementation roadmap from a list of imagined features.

Use concrete player-journey examples to identify recurring rules. Each example should show what the player does, what other characters do independently, what changes in the world and what consequences may appear later.

Implementation may begin with small foundations that have no gameplay prerequisites, provided each one supports an established world rule and can be verified independently. A system should have a small, deterministic test harness so its core behavior can be checked before the rest of the game exists.

When a system needs information from another system that is not ready, provide that dependency through a small, explicit contract and a controllable fake or fixture. The system under test should use the same contract regardless of whether the implementation is fake or real; it should not contain special fallback branches that silently change behavior when a dependency is missing. Do not introduce an interface for every dependency: use an explicit boundary only when separate development, substitution or isolated testing makes it useful.

A fake verifies the consuming system against the assumptions encoded in the fake. It does not prove that the real provider follows the same meaning or timing. Connect real systems as soon as their minimum contracts are available, then test the integration with both sides present. Keep unit tests, contract checks and integration checks distinct so failures can be located.

Build a small vertical slice as soon as the minimum pieces can be connected. Do not wait for every scenario or system to be fully specified.

The feature catalogue and dependency map are vision-level exploration tools, not accepted scope, implementation commitments or evidence that every listed system is needed. The [Feature Status Register](features/FEATURE-STATUS.md) records what actually exists on the default branch. Revisit the catalogue and dependency hypotheses as player journeys and implemented slices provide evidence.
