## User Scenarios

### User Story 1 - Art Attack (Priority: P1)
A player stores the Ruben Doll in a pocket and attacks monsters with artistic valuables: the hits do triple damage, and when a monster dies it drops a money bag worth double the value those valuables lost hitting it.
**Acceptance**: with the doll pocketed an art hit is boosted and the doll wears; the bag appears only when the monster dies; with the doll out of the pocket hits are normal and add nothing.

## Requirements
- FR-001: Registers a charm with CharmCore for the prefab Valuable Museum RubenDoll.
- FR-002: A hit counts when the valuable is on the artistic list and the player holding it, or the one who just threw it, carries the doll.
- FR-003: Damage of such a hit is multiplied by DamageMultiplier (default 3).
- FR-004: The value the valuable loses in the hit (all of it when destroyed) is remembered per monster.
- FR-005: On the monster's death, one surplus bag worth MoneyMultiplier (default 2) times the total is spawned, using the game's bag size thresholds.
- FR-006: Settings through CharmCore: Enabled, WearPercent, DamageMultiplier, MoneyMultiplier, DebugMode; host-authoritative except DebugMode.
- FR-007: All players install it (Category 2); depends on Pockets and CharmCore.
