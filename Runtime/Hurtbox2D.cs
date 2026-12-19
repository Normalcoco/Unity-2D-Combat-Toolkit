using UnityEngine;

namespace Normalcoco.Combat2D
{
    /// <summary>Marks a collider as a receiving surface for a combatant.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Hurtbox2D : MonoBehaviour
    {
        [SerializeField] private Combatant2D target;
        public Combatant2D Target => target;

        private void Awake()
        {
            if (!target) target = GetComponentInParent<Combatant2D>();
        }

        private void Reset()
        {
            target = GetComponentInParent<Combatant2D>();
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        public void Bind(Combatant2D combatant) => target = combatant;
    }
}
