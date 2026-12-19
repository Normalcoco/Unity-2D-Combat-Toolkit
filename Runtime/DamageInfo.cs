using UnityEngine;

namespace Normalcoco.Combat2D
{
    public enum HitResult
    {
        Ignored,
        Damaged,
        Parried
    }

    /// <summary>A single damage attempt. Knockback is a world-space impulse.</summary>
    public readonly struct DamageInfo
    {
        public readonly Combatant2D Source;
        public readonly int Amount;
        public readonly Vector2 Knockback;
        public readonly bool CanBeParried;

        public DamageInfo(Combatant2D source, int amount, Vector2 knockback,
            bool canBeParried = true)
        {
            Source = source;
            Amount = Mathf.Max(0, amount);
            Knockback = knockback;
            CanBeParried = canBeParried;
        }
    }
}
