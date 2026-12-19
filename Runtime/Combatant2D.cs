using System;
using UnityEngine;

namespace Normalcoco.Combat2D
{
    [DisallowMultipleComponent]
    public sealed class Combatant2D : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(0)] private int team;
        [SerializeField, Min(0f)] private float damageInvulnerability = 0.12f;
        [SerializeField] private Rigidbody2D body;

        private float invulnerableUntil;
        private float parryUntil;

        public int MaxHealth => Mathf.Max(1, maxHealth);
        public int Health { get; private set; }
        public int Team => team;
        public bool IsAlive => Health > 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        public bool IsParrying => Time.time < parryUntil;

        public event Action<int, int> HealthChanged;
        public event Action<DamageInfo> Damaged;
        public event Action<DamageInfo> Parried;
        public event Action Died;

        private void Awake()
        {
            if (!body) body = GetComponent<Rigidbody2D>();
            Health = MaxHealth;
        }

        public void SetTeam(int value) => team = Mathf.Max(0, value);

        /// <summary>Parries the next parryable strike during this scaled-time window.</summary>
        public void OpenParryWindow(float seconds)
        {
            if (IsAlive) parryUntil = Time.time + Mathf.Max(0f, seconds);
        }

        public void CloseParryWindow() => parryUntil = 0f;

        public void GrantInvulnerability(float seconds)
        {
            if (IsAlive)
                invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + Mathf.Max(0f, seconds));
        }

        public void ResetHealth()
        {
            Health = MaxHealth;
            invulnerableUntil = parryUntil = 0f;
            HealthChanged?.Invoke(Health, MaxHealth);
        }

        public HitResult ReceiveHit(DamageInfo hit)
        {
            if (!isActiveAndEnabled || !IsAlive || hit.Amount <= 0 || hit.Source == this)
                return HitResult.Ignored;

            // A valid parry takes priority over damage immunity.
            if (hit.CanBeParried && IsParrying)
            {
                CloseParryWindow();
                Parried?.Invoke(hit);
                return HitResult.Parried;
            }

            if (IsInvulnerable) return HitResult.Ignored;

            Health = Mathf.Max(0, Health - hit.Amount);
            bool killed = Health == 0;
            GrantInvulnerability(damageInvulnerability);

            if (body && body.bodyType == RigidbodyType2D.Dynamic && hit.Knockback != Vector2.zero)
                body.AddForce(hit.Knockback, ForceMode2D.Impulse);

            HealthChanged?.Invoke(Health, MaxHealth);
            Damaged?.Invoke(hit);
            if (killed) Died?.Invoke();
            return HitResult.Damaged;
        }
    }
}
