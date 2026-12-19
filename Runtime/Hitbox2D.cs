using System;
using System.Collections.Generic;
using UnityEngine;

namespace Normalcoco.Combat2D
{
    /// <summary>Samples a box during an explicit attack window; one attempt per target per attack.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Hitbox2D : MonoBehaviour
    {
        [SerializeField] private Combatant2D owner;
        [SerializeField] private LayerMask hurtboxLayers = ~0;
        [SerializeField, Min(1)] private int damage = 10;
        [SerializeField] private Vector2 knockback = new Vector2(3f, 1f);
        [SerializeField] private bool canBeParried = true;
        [SerializeField] private bool allowFriendlyFire;
        [SerializeField] private HitStop2D hitStop;
        [SerializeField, Min(0f)] private float hitStopSeconds = 0.06f;

        private readonly List<Collider2D> overlaps = new List<Collider2D>(16);
        private readonly HashSet<Combatant2D> attempted = new HashSet<Combatant2D>();
        private BoxCollider2D shape;
        private bool sampling;

        public bool IsAttacking { get; private set; }
        public event Action<Combatant2D, HitResult> HitResolved;

        private void Awake()
        {
            shape = GetComponent<BoxCollider2D>();
            if (!owner) owner = GetComponentInParent<Combatant2D>();
        }

        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            owner = GetComponentInParent<Combatant2D>();
        }

        public void Bind(Combatant2D combatant) => owner = combatant;
        public void SetHitStop(HitStop2D controller) => hitStop = controller;

        /// <summary>Starts a fresh swing and checks the current overlaps immediately.</summary>
        public void BeginAttack()
        {
            if (!isActiveAndEnabled || !owner || !owner.IsAlive || sampling) return;
            attempted.Clear();
            IsAttacking = true;
            Sample();
        }

        public void EndAttack()
        {
            IsAttacking = false;
            attempted.Clear();
        }

        private void FixedUpdate()
        {
            if (IsAttacking) Sample();
        }

        private void OnDisable() => EndAttack();

        private void Sample()
        {
            if (sampling || !IsAttacking || !shape || !shape.enabled) return;
            if (!owner || !owner.IsAlive)
            {
                EndAttack();
                return;
            }

            sampling = true;
            try
            {
                var filter = new ContactFilter2D { useTriggers = true };
                filter.SetLayerMask(hurtboxLayers);
                overlaps.Clear();
                shape.OverlapCollider(filter, overlaps);

                foreach (var collider in overlaps)
                {
                    if (!IsAttacking || !owner || !owner.IsAlive) break;
                    if (!collider || !collider.TryGetComponent(out Hurtbox2D hurtbox)
                        || !hurtbox.isActiveAndEnabled) continue;

                    var target = hurtbox.Target;
                    if (!target || target == owner || !target.IsAlive) continue;

                    // Team zero is unassigned; only matching nonzero teams are allies.
                    if (!allowFriendlyFire && owner.Team != 0 && owner.Team == target.Team)
                        continue;
                    if (!attempted.Add(target)) continue;

                    float direction = Mathf.Sign(target.transform.position.x - owner.transform.position.x);
                    Vector2 impulse = new Vector2(Mathf.Abs(knockback.x) * direction, knockback.y);
                    var result = target.ReceiveHit(new DamageInfo(owner, damage, impulse, canBeParried));
                    if (result != HitResult.Ignored && hitStop) hitStop.Request(hitStopSeconds);
                    HitResolved?.Invoke(target, result);
                }
            }
            finally
            {
                overlaps.Clear();
                sampling = false;
            }
        }
    }
}
