using UnityEngine;

namespace Normalcoco.Combat2D
{
    /// <summary>Optional global hit stop. Use one controller per scene.</summary>
    [DisallowMultipleComponent]
    public sealed class HitStop2D : MonoBehaviour
    {
        private static HitStop2D activeOwner;
        private bool frozen;
        private float previousScale;
        private float endTime;

        public bool IsFrozen => frozen;

        public void Request(float seconds)
        {
            if (!isActiveAndEnabled || seconds <= 0f || float.IsNaN(seconds)
                || float.IsInfinity(seconds)) return;
            if (activeOwner && activeOwner != this) return;

            float deadline = Time.unscaledTime + seconds;
            if (frozen)
            {
                endTime = Mathf.Max(endTime, deadline);
                return;
            }

            // Respect a pre-existing pause; do not acquire a pause we did not create.
            if (Time.timeScale <= 0f) return;
            activeOwner = this;
            previousScale = Time.timeScale;
            endTime = deadline;
            frozen = true;
            Time.timeScale = 0f;
        }

        private void Update()
        {
            if (frozen && (Time.unscaledTime >= endTime || Time.timeScale != 0f))
                Release();
        }

        public void Release()
        {
            if (!frozen) return;
            frozen = false;
            if (activeOwner == this)
            {
                if (Time.timeScale == 0f) Time.timeScale = previousScale;
                activeOwner = null;
            }
        }

        private void OnDisable() => Release();
        private void OnDestroy() => Release();
    }
}
