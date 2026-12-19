using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Normalcoco.Combat2D.Tests
{
    public sealed class CombatTests
    {
        private readonly List<GameObject> objects = new List<GameObject>();

        private GameObject Create(string name)
        {
            var go = new GameObject(name);
            objects.Add(go);
            return go;
        }

        [TearDown]
        public void Cleanup()
        {
            for (int i = objects.Count - 1; i >= 0; i--)
                if (objects[i]) Object.DestroyImmediate(objects[i]);
            objects.Clear();
        }

        private DamageInfo Damage(int amount = 10, bool parryable = true) =>
            new DamageInfo(null, amount, Vector2.zero, parryable);

        [Test]
        public void DamageAndInvulnerability()
        {
            var c = Create("Target").AddComponent<Combatant2D>();
            Assert.AreEqual(100, c.Health);
            Assert.AreEqual(HitResult.Damaged, c.ReceiveHit(Damage()));
            Assert.AreEqual(90, c.Health);
            Assert.AreEqual(HitResult.Ignored, c.ReceiveHit(Damage()));
            Assert.AreEqual(90, c.Health);
        }

        [Test]
        public void ParryConsumesWindowWithoutDamage()
        {
            var c = Create("Target").AddComponent<Combatant2D>();
            int parries = 0;
            c.Parried += _ => parries++;
            c.OpenParryWindow(1f);
            Assert.AreEqual(HitResult.Parried, c.ReceiveHit(Damage()));
            Assert.AreEqual(100, c.Health);
            Assert.AreEqual(1, parries);
            Assert.IsFalse(c.IsParrying);
            Assert.AreEqual(HitResult.Damaged, c.ReceiveHit(Damage()));
        }

        [Test]
        public void UnparryableAttackAndDeath()
        {
            var c = Create("Target").AddComponent<Combatant2D>();
            int deaths = 0;
            c.Died += () => deaths++;
            c.OpenParryWindow(1f);
            Assert.AreEqual(HitResult.Damaged, c.ReceiveHit(Damage(100, false)));
            Assert.AreEqual(0, c.Health);
            Assert.AreEqual(HitResult.Ignored, c.ReceiveHit(Damage()));
            Assert.AreEqual(1, deaths);
            c.ResetHealth();
            Assert.IsTrue(c.IsAlive);
        }

        [Test]
        public void SelfHitAndZeroDamageAreIgnored()
        {
            var c = Create("Target").AddComponent<Combatant2D>();
            Assert.AreEqual(HitResult.Ignored, c.ReceiveHit(new DamageInfo(c, 20, Vector2.zero)));
            Assert.AreEqual(HitResult.Ignored, c.ReceiveHit(Damage(0)));
            Assert.AreEqual(100, c.Health);
        }

        [Test]
        public void MultipleHurtboxesResolveOnceAndAlliesAreFiltered()
        {
            var attacker = Create("Attacker").AddComponent<Combatant2D>();
            attacker.SetTeam(1);
            var hb = Create("Hitbox");
            hb.transform.SetParent(attacker.transform, false);
            var hitbox = hb.AddComponent<Hitbox2D>();
            var hitShape = hb.GetComponent<BoxCollider2D>();
            hitShape.isTrigger = true;
            hitShape.size = new Vector2(3, 3);

            var target = Create("Target").AddComponent<Combatant2D>();
            target.transform.position = new Vector2(1, 0);
            for (int i = 0; i < 2; i++)
            {
                var h = Create("Hurtbox");
                h.transform.SetParent(target.transform, false);
                h.AddComponent<Hurtbox2D>().Bind(target);
                h.GetComponent<BoxCollider2D>().isTrigger = true;
            }
            Physics2D.SyncTransforms();

            int resolutions = 0;
            hitbox.HitResolved += (_, __) => resolutions++;
            hitbox.BeginAttack();
            hitbox.EndAttack();
            Assert.AreEqual(1, resolutions);
            Assert.AreEqual(90, target.Health);

            target.ResetHealth();
            target.SetTeam(1);
            hitbox.BeginAttack();
            hitbox.EndAttack();
            Assert.AreEqual(1, resolutions);
            Assert.AreEqual(100, target.Health);
        }

        [UnityTest]
        public IEnumerator HitStopRestoresPreviousScale()
        {
            float original = Time.timeScale;
            var stop = Create("HitStop").AddComponent<HitStop2D>();
            try
            {
                Time.timeScale = 0.75f;
                stop.Request(0.03f);
                Assert.AreEqual(0f, Time.timeScale);
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.AreEqual(0.75f, Time.timeScale, 0.0001f);
            }
            finally
            {
                stop.Release();
                Time.timeScale = original;
            }
        }
    }
}
