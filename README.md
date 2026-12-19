# Unity 2D Combat Toolkit

A small, input-agnostic melee combat foundation for Unity 2D action games. Add your own movement, animation, art and input on top of the combat components rather than rebuilding hit detection for each project.

**Status: 0.1.0-preview.1 — experimental.** The target API baseline is Unity 2022.3 LTS. The initial source and tests have not yet been executed in the Unity Editor. Compatibility with Unity 6 and other versions is not yet verified. No Asset Store assets or external runtime libraries are required.

## Features

- Explicit attack windows: check a hitbox immediately and on physics ticks until the window closes.
- Separate hitboxes and hurtboxes; multiple hurtboxes on a combatant resolve only once per swing.
- Integer health, damage, death notifications and temporary invulnerability.
- Single-use timed parry windows, including unparryable attacks.
- Optional team filtering, physics-based knockback and a global hit-stop controller.
- C# events for your animation, sound effects and UI systems.

## Installation (Git)

In Unity, open **Window → Package Manager → + → Add package from git URL**, then paste:

```
https://github.com/Normalcoco/Unity-2D-Combat-Toolkit.git
```

The default branch is a development preview; no stable release is published yet. Git must be available to Unity. For a reproducible build, append `#<commit-sha>` to the URL.

## Quick start

1. Create an attacker GameObject and add `Combatant2D`.
2. Make a child named Attack. Add `Hitbox2D` and size its automatically required BoxCollider2D so it covers the attack range. Enable Is Trigger, keep the collider enabled, and assign the owner or leave it as a parent lookup.
3. Add `Combatant2D` to the enemy. For knockback, add a Dynamic Rigidbody2D before adding Combatant2D, or assign the body in the inspector.
4. Create a child on the enemy, add `Hurtbox2D`, set its box to Is Trigger and size the receiving surface. The hurtbox locates its parent Combatant2D unless you assign a different target.
5. Select the appropriate hurtbox layers in Hitbox2D. Place characters within reach.
6. From your controller or an Animation Event, call `BeginAttack()` when the attack becomes active and `EndAttack()` when it ends. Do not call BeginAttack every frame.
7. Optional: add one HitStop2D controller to the scene and assign it in Hitbox2D.

If a transform has just been moved manually and you need an immediate query before the next physics step, call `Physics2D.SyncTransforms()` first where appropriate. Avoid doing this every frame unnecessarily.

```csharp
using UnityEngine;
using Normalcoco.Combat2D;

public class CombatAnimationEvents : MonoBehaviour
{
    [SerializeField] private Hitbox2D weapon;
    [SerializeField] private Combatant2D character;

    public void AttackStart() => weapon.BeginAttack();
    public void AttackEnd() => weapon.EndAttack();
    public void ParryStart() => character.OpenParryWindow(0.15f);
    public void ParryEnd() => character.CloseParryWindow();
}
```

## Combat Sandbox

In Package Manager, select 2D Combat Toolkit and import **Combat Sandbox** from Samples. Create an empty 2D scene, add a GameObject, attach CombatSandbox, and press Play. The scene builds two colored actors at runtime and exposes buttons for damage, parry, invulnerability and reset; no external files or input bindings are required. It is a setup helper, not a finished game scene.

## Runtime behavior

| Component | Responsibility |
| --- | --- |
| Combatant2D | Health, team, invulnerability, parry and receiving knockback |
| DamageInfo | Immutable damage payload with source, amount, impulse and parry flag |
| Hurtbox2D | Maps a receiving box to a Combatant2D |
| Hitbox2D | Layer-filtered overlap checks and per-swing target deduplication |
| HitStop2D | Optional brief global pause using unscaled-time recovery |

- Each attack makes at most one attempt per target (including ignored or parried attempts). A new attack clears the attempted set.
- Self-hits are ignored. A nonzero matching team is filtered unless friendly fire is enabled. Team 0 is unassigned.
- Valid parries are consumed before immunity is checked. An unparryable strike bypasses the parry but not invulnerability.
- Invulnerability and parry durations use scaled game time. Hit stop uses unscaled time to resume even at a time scale of zero.
- HitStop2D is global and assumes it owns time-scale changes during a freeze. For a game with an existing pause/time manager, leave this controller unassigned and integrate its equivalent using HitResolved.
- The toolkit does not include input, movement, animation state machines, networking, combo logic or artwork. Project-specific hit reactions should subscribe to Damaged, Parried, Died or HitResolved.

## Tests

The package includes Unity Test Framework PlayMode test source for health, repeated damage, parry, death, ally filtering, hitbox deduplication and hit-stop recovery. These tests are **not yet run**.

To try them in a host project, ensure Unity Test Framework is installed and add this package to the top-level `testables` array in the host project's `Packages/manifest.json`:

```json
"testables": ["com.normalcoco.combat2d"]
```

Open Window → General → Test Runner → PlayMode and run the package tests. Please report your Unity version and any failures in an issue.

## Contributing and roadmap

See [CONTRIBUTING.md](CONTRIBUTING.md) for reproduction and contribution guidelines. Next: verify the package in the Unity Editor, improve sample usability, test overlapping and interrupted attacks, and document integration with animation and input systems.

## License

[MIT](LICENSE). Original toolkit source; no game-specific assets are distributed.
