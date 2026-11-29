# Plan: Art Attack

1. Observe the game's own hit: prefix and finalizer on `PhysGrabObjectImpactDetector.OnCollisionStay` (host).
2. Boost the damage with a prefix on `EnemyHealth.Hurt`, only for the monster of the hit in progress.
3. Keep the lost value per monster in a game-free pool; wear the doll.
4. Spawn the surplus bag from a postfix on `EnemyHealth.DeathImpulseRPC`.
5. Unit test the arithmetic and the pool; contract test the patched and read members.
