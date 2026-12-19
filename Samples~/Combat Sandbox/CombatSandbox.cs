using UnityEngine;

namespace Normalcoco.Combat2D.Samples
{
    /// <summary>Attach to an empty GameObject in an empty 2D scene and press Play.</summary>
    public sealed class CombatSandbox : MonoBehaviour
    {
        private Combatant2D attacker;
        private Combatant2D target;
        private Hitbox2D weapon;
        private Rigidbody2D targetBody;
        private HitStop2D stop;
        private string result = "Choose a combat action.";
        private Texture2D texture;
        private Sprite sprite;

        private void Start()
        {
            texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            stop = gameObject.AddComponent<HitStop2D>();

            attacker = MakeActor("Attacker", new Vector2(-1, 0), new Color(0.2f, 0.65f, 1));
            target = MakeActor("Target", new Vector2(1, 0), new Color(1, 0.4f, 0.3f), true);
            targetBody = target.GetComponent<Rigidbody2D>();

            var hit = new GameObject("Attack box");
            hit.transform.SetParent(attacker.transform, false);
            hit.transform.localPosition = new Vector2(1.1f, 0);
            weapon = hit.AddComponent<Hitbox2D>();
            var shape = hit.GetComponent<BoxCollider2D>();
            shape.isTrigger = true;
            shape.size = new Vector2(2.3f, 1.1f);
            weapon.SetHitStop(stop);
            weapon.HitResolved += (_, resolution) => result = resolution.ToString();

            if (!Camera.main)
            {
                var camera = new GameObject("Sandbox Camera");
                camera.transform.SetParent(transform, false);
                camera.transform.position = new Vector3(0, 0, -10);
                var component = camera.AddComponent<Camera>();
                component.orthographic = true;
                component.orthographicSize = 4;
            }
        }

        private Combatant2D MakeActor(string actorName, Vector2 position, Color color, bool dynamicBody = false)
        {
            var go = new GameObject(actorName);
            go.transform.SetParent(transform, false);
            go.transform.position = position;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            if (dynamicBody)
            {
                var body = go.AddComponent<Rigidbody2D>();
                body.gravityScale = 0f;
                body.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
            var actor = go.AddComponent<Combatant2D>();
            var hurt = new GameObject("Hurtbox");
            hurt.transform.SetParent(go.transform, false);
            hurt.AddComponent<Hurtbox2D>().Bind(actor);
            hurt.GetComponent<BoxCollider2D>().isTrigger = true;
            return actor;
        }

        private void Reposition()
        {
            targetBody.position = new Vector2(1, 0);
            targetBody.velocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        private void Strike()
        {
            Reposition();
            result = "No target detected";
            weapon.BeginAttack();
            weapon.EndAttack();
        }

        private void OnGUI()
        {
            if (!target || !weapon) return;
            GUILayout.BeginArea(new Rect(16, 16, 285, 260), GUI.skin.box);
            GUILayout.Label("Combat Sandbox | Target HP: " + target.Health);
            GUILayout.Label("Result: " + result);
            if (GUILayout.Button("Strike")) Strike();
            if (GUILayout.Button("Parry + strike"))
            {
                target.OpenParryWindow(0.3f);
                Strike();
            }
            if (GUILayout.Button("Invincible + strike"))
            {
                target.GrantInvulnerability(0.3f);
                Strike();
            }
            if (GUILayout.Button("Reset target"))
            {
                target.ResetHealth();
                Reposition();
                result = "Reset";
            }
            GUILayout.Label("Blue = attacker, orange = target");
            GUILayout.EndArea();
        }

        private void OnDestroy()
        {
            if (stop) stop.Release();
            if (sprite) Destroy(sprite);
            if (texture) Destroy(texture);
        }
    }
}
