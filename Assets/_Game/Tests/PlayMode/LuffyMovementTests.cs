using System.Collections;
using System.Linq;
using Game.Combat;
using Game.Enemies;
using Game.Items;
using Game.Npc;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public class LuffyMovementTests
    {
        private const string ScenePath = "Assets/_Game/Tests/PlayMode/Fixtures/MovementMechanics.unity";
        private Keyboard keyboard;
        private LuffyMotor motor;
        private Rigidbody2D body;
        private BoxCollider2D bodyCollider;
        private Animator animator;
        private SpriteRenderer sprite;
        private bool previousRunInBackground;
        private InputSettings.BackgroundBehavior previousBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode previousEditorInputBehavior;

        [UnitySetUp]
        public IEnumerator LoadPrototype()
        {
            previousRunInBackground = Application.runInBackground;
            previousBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            previousEditorInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#if UNITY_EDITOR
            SceneManager.sceneLoaded += ArrangeCombatFixtures;
#endif
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Movement mechanics fixtures require the Unity Editor.");
            yield break;
#endif
            keyboard = InputSystem.AddDevice<Keyboard>();
            motor = Object.FindAnyObjectByType<LuffyMotor>();
            Assert.That(motor, Is.Not.Null);
            body = motor.GetComponent<Rigidbody2D>();
            bodyCollider = motor.GetComponent<BoxCollider2D>();
            animator = motor.GetComponent<Animator>();
            sprite = motor.GetComponentInChildren<SpriteRenderer>();
            yield return Until(() => motor.IsGrounded, "Luffy did not reach the prototype floor.");
        }

        [UnityTearDown]
        public IEnumerator ReleaseKeyboard()
        {
#if UNITY_EDITOR
            SceneManager.sceneLoaded -= ArrangeCombatFixtures;
#endif
            if (keyboard != null)
                InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorInputBehavior;
            InputSystem.settings.backgroundBehavior = previousBackgroundBehavior;
            Application.runInBackground = previousRunInBackground;
            yield return null;
        }

#if UNITY_EDITOR
        private static void ArrangeCombatFixtures(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != ScenePath)
                return;

            // These component regressions retain the independent brawler and gunner
            // fixtures. DeckTransitionTests exercises the sequential campaign objective.
            Object.FindAnyObjectByType<DeckEnemyObjective>().enabled = false;
            var brawler = SpawnFixture("PirateBrawler", new Vector2(28f, -.12f), "prototype.central-deck.brawler.01");
            var gunner = SpawnFixture("PirateGunner", new Vector2(-7.8f, -.34f), "prototype.west-deck.gunner.01");
            var gunnerSettings = new SerializedObject(gunner);
            gunnerSettings.FindProperty("requireInitialApproach").boolValue = true;
            gunnerSettings.ApplyModifiedPropertiesWithoutUndo();
            var encounter = new SerializedObject(Object.FindAnyObjectByType<SwordsmanEncounter>());
            var members = encounter.FindProperty("members");
            members.arraySize = 5;
            members.GetArrayElementAtIndex(3).objectReferenceValue = brawler;
            members.GetArrayElementAtIndex(4).objectReferenceValue = gunner;
            encounter.ApplyModifiedPropertiesWithoutUndo();
        }

        private static EncounterPirate SpawnFixture(string name, Vector2 position, string id)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Game/Prefabs/{name}.prefab");
            var pirate = Object.Instantiate(prefab, position, Quaternion.identity).GetComponent<EncounterPirate>();
            var state = new SerializedObject(pirate);
            state.FindProperty("progressId").stringValue = id;
            state.ApplyModifiedPropertiesWithoutUndo();
            return pirate;
        }
#endif

        [UnityTest]
        public IEnumerator SwordsmanKeepsChasingPastCobyWithOrWithoutTheNpc()
        {
            var enemy = PrimarySwordsman();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            for (int pass = 0; pass < 2; pass++)
            {
                coby.gameObject.SetActive(pass == 0);
                body.position = new Vector2(4.1f, -0.32f);
                enemyBody.position = new Vector2(6.6f, -0.32f);
                yield return Until(() => enemy.State == SwordsmanState.Chase, "The swordsman did not acquire Luffy.");
                body.position = new Vector2(2.2f, -0.32f);
                Assert.That(encounter.IsActiveFor(body.position), Is.False);
                float start = enemyBody.position.x;
                yield return new WaitForSeconds(0.25f);
                Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Chase), $"Coby active: {pass == 0}");
                Assert.That(enemyBody.position.x, Is.LessThan(start - 0.15f));

                body.position = new Vector2(-5.8f, -0.32f);
                yield return Until(() => enemy.State == SwordsmanState.Idle, "The swordsman never released the distant target.");
            }
        }

        [UnityTest]
        public IEnumerator SwordsmanRetreatReproductionCrossesCobyOnTheWestDeck()
        {
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            var enemy = PrimarySwordsman();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var enemyMotor = enemy.GetComponent<SwordsmanMotor>();
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);
            Assert.That(coby.GetComponentsInChildren<Collider2D>(true), Is.Empty);
            Assert.That(Object.FindAnyObjectByType<TrainingTarget>().GetComponent<Collider2D>().isTrigger, Is.True);
            Assert.That(Object.FindAnyObjectByType<TrainingPirate>().GetComponent<Collider2D>().isTrigger, Is.True);

            var results = new System.Collections.Generic.List<string>();
            for (int pass = 0; pass < 2; pass++)
            {
                enemy.ReturnToEncounterStart();
                coby.gameObject.SetActive(pass == 0);
                cobyBody.position = new Vector2(-4.15f, -1.15f);
                enemyBody.position = new Vector2(7.6f, -0.32f);
                body.position = new Vector2(5.1f, -0.32f);
                yield return Until(() => enemy.State == SwordsmanState.Chase, "The swordsman did not acquire Luffy.");

                Press(Key.A);
                yield return Until(() => body.position.x < -0.65f, "Luffy did not cross the old pursuit boundary.");
                Press();
                Vector2 boundaryAim = motor.GetComponent<LuffyDefense>().ProjectileAimPoint;
                Assert.That(enemyMotor.HasSight(boundaryAim), Is.True);
                Assert.That(Vector2.Distance(boundaryAim, enemyBody.position), Is.LessThan(7f));
                float before = enemyBody.position.x;
                yield return new WaitForSeconds(0.35f);
                bool stoppedAtBoundary = enemyBody.position.x >= before - 0.10f;

                Press(Key.A);
                yield return Until(() => body.position.x < -5.45f, "Luffy did not cross the west side of Coby.");
                Press();
                body.position = new Vector2(-5.8f, -0.32f);
                Vector2 aim = motor.GetComponent<LuffyDefense>().ProjectileAimPoint;
                Assert.That(enemyMotor.HasSight(aim), Is.True);
                Assert.That(encounter.IsActiveFor(aim), Is.False);
                yield return new WaitForSeconds(0.25f);

                float deadline = Time.time + 2.8f;
                while (enemyBody.position.x > -4.25f && Time.time < deadline)
                    yield return null;
                if (stoppedAtBoundary || enemyBody.position.x > -4.25f)
                    results.Add($"Coby active: {pass == 0}, stopped at old boundary: {stoppedAtBoundary}, state: {enemy.State}, x: {enemyBody.position.x:F2}");
                else
                {
                    body.position = new Vector2(-8.1f, -0.32f);
                    yield return Until(() => enemy.State == SwordsmanState.Idle, "The west pursuit limit was not enforced.");
                }
            }
            Assert.That(results, Is.Empty, string.Join(" | ", results));
        }

        [UnityTest]
        public IEnumerator WestGunnerUsesItsNormalApproachGateAndShootsThroughCoby()
        {
            var gunner = Object.FindAnyObjectByType<PirateGunner>();
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            var enemyMotor = gunner.GetComponent<SwordsmanMotor>();
            var defense = motor.GetComponent<LuffyDefense>();

            for (int pass = 0; pass < 2; pass++)
            {
                gunner.ReturnToEncounterStart();
                coby.gameObject.SetActive(pass == 0);
                body.position = new Vector2(-2.15f, -0.32f);
                yield return new WaitForSeconds(0.22f);
                Assert.That(enemyMotor.HasSight(defense.ProjectileAimPoint), Is.True);
                Assert.That(gunner.State, Is.EqualTo(GunnerState.Idle));
                TestContext.WriteLine($"Coby active {pass == 0}: sight clear, Gunner idle outside initial approach.");

                body.position = new Vector2(-2.65f, -0.32f);
                yield return Until(() => gunner.State == GunnerState.Aim, "The gunner did not acquire Luffy.");
                float cobyX = coby.GetComponent<Rigidbody2D>().position.x;
                Assert.That(cobyX, Is.InRange(gunner.MuzzlePosition.x, body.position.x));
                int before = gunner.ShotsFired;
                float health = defense.Health;
                yield return Until(() => gunner.ShotsFired == before + 1, "The gunner did not fire.");
                if (pass == 0)
                {
                    yield return Until(() => coby.State == ObserverState.Scared, "The shot did not scare Coby.");
                    Assert.That(visual.sprite.name, Does.StartWith("ScaredCover_"));
                    Assert.That(coby.GetComponentsInChildren<Collider2D>(), Is.Empty);
                }
                yield return Until(() => defense.Health == health - 12f, "The shot did not reach Luffy through Coby's position.");
                TestContext.WriteLine($"Coby active {pass == 0}: Aim and Shoot reached Luffy for 12 HP.");
            }

            gunner.ReturnToEncounterStart();
            coby.gameObject.SetActive(true);
            var wall = new GameObject("West gunner sight obstruction");
            wall.transform.position = new Vector3(-5.6f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.15f, 3f);
            Physics2D.SyncTransforms();
            int shots = gunner.ShotsFired;
            yield return new WaitForSeconds(0.6f);
            Assert.That(enemyMotor.HasSight(defense.ProjectileAimPoint), Is.False);
            Assert.That(gunner.ShotsFired, Is.EqualTo(shots));
            Object.Destroy(wall);
        }

        [UnityTest]
        public IEnumerator EastboundSwordAndBrawlerCrossCobyAndAttackLuffy()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);
            var swordsman = PrimarySwordsman();
            foreach (var other in Swordsmen().Where(other => other != swordsman))
                other.gameObject.SetActive(false);
            var brawler = Brawler();

            Object.FindAnyObjectByType<TrainingPirate>().gameObject.SetActive(false);
            Assert.That(Physics2D.Raycast(new Vector2(8.85f, -0.8f), Vector2.down, 1f).collider, Is.Null,
                "The gap between the west and central decks must remain open.");
            body.position = new Vector2(7.35f, -0.32f);
            cobyBody.position = new Vector2(5.15f, -1.15f);
            var swordBody = swordsman.GetComponent<Rigidbody2D>();
            swordBody.position = new Vector2(3.7f, -0.32f);
            Assert.That(swordsman.GetComponent<SwordsmanMotor>().HasSight(body.position), Is.True);
            yield return Until(() => swordsman.State == SwordsmanState.Chase, "The swordsman did not acquire Luffy to the east.");
            yield return Until(() => coby.State == ObserverState.Scared, "The swordsman did not trigger ScaredCover.");
            float coveredX = cobyBody.position.x;
            float deadline = Time.time + 2.6f;
            while (swordBody.position.x <= cobyBody.position.x + 0.25f && Time.time < deadline)
                yield return null;
            var swordMotor = swordsman.GetComponent<SwordsmanMotor>();
            TestContext.WriteLine($"Sword: {swordBody.position}, {swordsman.State}, supported: {swordMotor.Supported}, sight: {swordMotor.HasSight(body.position)}, Coby: {cobyBody.position}, Luffy: {body.position}");
            Assert.That(swordBody.position.x, Is.GreaterThan(cobyBody.position.x + 0.25f));
            yield return Until(() => swordsman.State == SwordsmanState.Attack, "The swordsman did not attack after crossing Coby.");
            swordsman.gameObject.SetActive(false);

            var brawlerBody = brawler.GetComponent<Rigidbody2D>();
            brawlerBody.position = new Vector2(3.7f, -0.34f);
            Assert.That(brawler.GetComponent<SwordsmanMotor>().HasSight(body.position), Is.True);
            int attacks = brawler.AttacksStarted;
            yield return Until(() => brawlerBody.position.x > cobyBody.position.x + 0.25f, "The brawler did not cross Coby.");
            yield return Until(() => brawler.AttacksStarted > attacks, "The brawler did not attack after crossing Coby.");
            Assert.That(coby.GetComponentsInChildren<Collider2D>(), Is.Empty);
            Assert.That(cobyBody.position.x, Is.EqualTo(coveredX).Within(0.03f));
        }

        [UnityTest]
        public IEnumerator CobyUsesAnOpaqueUntintedRendererDuringPlay()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            yield return null;
            AssertCobyPalette(visual);
        }

        private static void AssertCobyPalette(SpriteRenderer visual)
        {
            Assert.That(visual.color, Is.EqualTo(Color.white));
            Assert.That(visual.HasPropertyBlock(), Is.False);
            Assert.That(visual.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/2D/Sprite-Lit-Default"));
        }

        [UnityTest]
        public IEnumerator SwordsmanRetainsTargetDuringAShortSightObstruction()
        {
            var enemy = PrimarySwordsman();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            body.position = new Vector2(4.1f, -0.32f);
            enemyBody.position = new Vector2(6.6f, -0.32f);
            yield return Until(() => enemy.State == SwordsmanState.Chase, "Luffy was not acquired.");
            var wall = new GameObject("Swordsman sight obstruction");
            wall.transform.position = new Vector3(5.3f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.15f, 2f);
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            float stopped = enemyBody.position.x;
            yield return new WaitForSeconds(0.25f);
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Chase));
            Assert.That(enemyBody.position.x, Is.EqualTo(stopped).Within(0.06f));
            Object.Destroy(wall);
            yield return Until(() => enemyBody.position.x < stopped - 0.15f, "The chase did not resume after sight returned.");
        }

        [UnityTest]
        public IEnumerator CobyFollowsBothWaysAndStopsAtIdealSpacing()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);
            var movement = coby.GetComponent<ObserverMotor>();
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            Assert.That(coby.State, Is.EqualTo(ObserverState.Idle));
            body.position = new Vector2(0.45f, -0.32f);
            yield return Until(() => coby.State == ObserverState.Follow, "Coby did not follow Luffy.");
            AssertCobyPalette(visual);
            Assert.That(visual.flipX, Is.False);
            Press(Key.J);
            yield return Until(() => coby.State == ObserverState.Observe, "Coby did not notice nearby combat.");
            AssertCobyPalette(visual);
            Press();
            float stopped = movement.Position.x;
            yield return new WaitForSeconds(0.4f);
            Assert.That(movement.Position.x, Is.EqualTo(stopped).Within(0.001f));
            yield return Until(() => coby.State == ObserverState.Idle, "Coby did not resume and stop at ideal distance.");
            Assert.That(body.position.x - movement.Position.x, Is.EqualTo(2.5f).Within(0.025f));

            body.position = new Vector2(-5.3f, -0.32f);
            yield return Until(() => coby.State == ObserverState.Follow && visual.flipX, "Coby did not adjust after Luffy crossed.");
            yield return Until(() => coby.State == ObserverState.Idle, "Coby did not reach the left-hand stopping distance.");
            float settled = movement.Position.x;
            Assert.That(settled - body.position.x, Is.EqualTo(2.5f).Within(0.025f));
            body.position += Vector2.left * 0.2f;
            yield return new WaitForSeconds(0.3f);
            Assert.That(coby.State, Is.EqualTo(ObserverState.Idle));
            Assert.That(movement.Position.x, Is.EqualTo(settled).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator CobyCoversUntilTheNearbyPirateLeaves()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var movement = coby.GetComponent<ObserverMotor>();
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            var opponent = Brawler().GetComponent<Rigidbody2D>();
            opponent.constraints = RigidbodyConstraints2D.FreezeAll;
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);
            Assert.That(visual.sprite.name, Does.StartWith("Idle_"));
            body.position = new Vector2(0.45f, -0.32f);
            Press(Key.J);
            yield return Until(() => coby.State == ObserverState.Observe, "Coby did not observe at a safe distance.");
            Press();

            var feet = movement.Position;
            Vector2 original = opponent.position;
            opponent.position = feet + new Vector2(-0.5f, 0.71f);
            Physics2D.SyncTransforms();
            yield return Until(() => coby.State == ObserverState.Scared, "Danger did not take priority.");
            Assert.That(coby.GetComponent<NearbyCombat>().CurrentThreat, Is.EqualTo(opponent.gameObject));
            Assert.That(visual.flipX, Is.True);
            Assert.That(visual.sprite.name, Is.EqualTo("ScaredCover_01"));
            yield return Until(() => visual.sprite.name == "ScaredCover_06", "Coby did not reach the cover pose.");
            AssertCobyPalette(visual);
            yield return new WaitForSeconds(0.35f);
            Assert.That(visual.sprite.name, Is.EqualTo("ScaredCover_06"));
            Assert.That(movement.Position, Is.EqualTo(feet));

            opponent.position = original;
            Physics2D.SyncTransforms();
            yield return Until(() => visual.sprite.name == "ScaredCover_04", "Coby did not stand back up.");
            yield return Until(() => coby.State == ObserverState.Follow, "Coby did not resume following after danger cleared.");
            yield return Until(() => movement.Position.x > feet.x + 0.12f, "Coby did not move after recovery.");
        }

        [UnityTest]
        public IEnumerator CobyReactsToNearbyHitboxAndProjectileWithoutBeingHit()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);
            var feet = coby.GetComponent<ObserverMotor>().Position;
            var center = feet + Vector2.up * 0.65f;
            body.position = new Vector2(feet.x - 0.85f, -0.32f);
            Press(Key.J);
            yield return Until(() => coby.State == ObserverState.Scared, "A nearby attack did not scare Coby.");
            Press();
            yield return Until(() => coby.State != ObserverState.Scared, "Coby did not recover from the attack.");
            body.position = new Vector2(-1.62f, -0.32f);

            var projectile = CombatProjectile.Spawn("Coby danger test", motor.GetComponent<LuffyDefense>(),
                center + Vector2.right * 0.65f, Vector2.left, 4f, 2f, 3f, 15f, ~0, null);
            yield return Until(() => coby.State == ObserverState.Scared, "A nearby projectile did not scare Coby.");
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            Assert.That(visual.flipX, Is.False);
            yield return Until(() => projectile != null && projectile.transform.position.x < center.x - 0.12f,
                "Coby intercepted the projectile.");
            Assert.That(coby.GetComponent<ObserverMotor>().Position, Is.EqualTo(feet));
            yield return new WaitForSeconds(0.12f);
            Assert.That(coby.GetComponent<NearbyCombat>().CurrentThreat, Is.Null);
            Assert.That(visual.flipX, Is.False);
            Object.Destroy(projectile.gameObject);
        }

        [UnityTest]
        public IEnumerator CobyIgnoresRecedingShotsAndDoesNotActivateSwordsmen()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var movement = coby.GetComponent<ObserverMotor>();
            var sensor = coby.GetComponent<NearbyCombat>();
            var defense = motor.GetComponent<LuffyDefense>();
            var enemy = PrimarySwordsman();
            var pirateBody = enemy.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<PirateGunner>().gameObject.SetActive(false);

            for (int pass = 0; pass < 3; pass++)
            {
                enemy.enabled = false;
                body.position = new Vector2(-1.62f, -0.32f);
                body.linearVelocity = Vector2.zero;
                yield return new WaitForFixedUpdate();
                enemy.enabled = true;
                enemy.ReturnToEncounterStart();
                pirateBody.position = new Vector2(6.6f, -0.32f);
                coby.gameObject.SetActive(pass != 1);
                yield return new WaitForFixedUpdate();
                Vector2 center = movement.Position + Vector2.up * 0.65f;
                var shot = CombatProjectile.Spawn("Coby activation comparison", defense,
                    center - Vector2.right * 0.55f, pass == 2 ? Vector2.right : Vector2.left,
                    3f, 1f, 1f, 0f, ~0, null);
                if (pass == 2)
                    yield return Until(() => coby.State == ObserverState.Scared, "The approaching shot did not trigger cover.");
                else
                {
                    yield return new WaitForSeconds(0.18f);
                    if (pass == 0)
                    {
                        Assert.That(coby.State, Is.Not.EqualTo(ObserverState.Scared));
                        Assert.That(sensor.CurrentThreat, Is.Null);
                    }
                }
                Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Idle),
                    $"Pass {pass}, Luffy {body.position}, Coby {coby.State}");
                if (shot != null)
                    Object.Destroy(shot.gameObject);
                body.position = new Vector2(4.1f, -0.32f);
                yield return Until(() => enemy.State == SwordsmanState.Chase, "Luffy did not activate the encounter.");
            }
        }

        [UnityTest]
        public IEnumerator CobyCrossesTheDeckWithTheTrainingShooterPresent()
        {
            foreach (var pirate in Object.FindObjectsByType<EncounterPirate>(FindObjectsSortMode.None))
                pirate.gameObject.SetActive(false);
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var npc = coby.GetComponent<Rigidbody2D>();
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            body.position = new Vector2(12.4f, -0.32f);
            npc.position = new Vector2(3.8f, -1.15f);
            float deadline = Time.time + 3f;
            while (npc.position.x < 9.4f && Time.time < deadline)
                yield return null;
            Assert.That(npc.position.x, Is.GreaterThan(9.4f));
            yield return Until(() => coby.State == ObserverState.Land, "Coby did not complete the crossing.");
            yield return new WaitForFixedUpdate();
            Assert.That(npc.position.y, Is.EqualTo(-1.15f).Within(0.025f));
            TestContext.WriteLine($"Coby {coby.State} at {npc.position}, Luffy {body.position}, training shooter {shooter.transform.position}");
        }

        [UnityTest]
        public IEnumerator CobyFollowsAcrossTheWestDeckGapAndLandsOnce()
        {
            foreach (var pirate in Object.FindObjectsByType<EncounterPirate>(FindObjectsSortMode.None))
                pirate.gameObject.SetActive(false);
            Object.FindAnyObjectByType<TrainingPirate>().gameObject.SetActive(false);
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var cobyBody = coby.GetComponent<Rigidbody2D>();
            var visual = coby.GetComponentInChildren<SpriteRenderer>();
            body.position = new Vector2(12.4f, -0.32f);
            cobyBody.position = new Vector2(7.15f, -1.15f);
            yield return Until(() => coby.State == ObserverState.Jump, "Coby did not launch across the deck gap.");
            Assert.That(visual.sprite.name, Is.EqualTo("Jump_01"));
            float takeoff = cobyBody.position.x;
            yield return Until(() => coby.State == ObserverState.Fall, "Coby did not begin descent.");
            Assert.That(cobyBody.position.y, Is.GreaterThan(-0.65f));
            Assert.That(visual.sprite.name, Does.StartWith("Fall_"));
            yield return Until(() => coby.State == ObserverState.Land, "Coby did not land on the central deck.");
            Assert.That(visual.sprite.name, Is.EqualTo("Land_01"));
            yield return new WaitForFixedUpdate();
            Assert.That(cobyBody.position.x, Is.GreaterThan(takeoff + 1.2f));
            Assert.That(cobyBody.position.y, Is.EqualTo(-1.15f).Within(0.025f));
            yield return Until(() => coby.State == ObserverState.Idle, "Coby did not settle at the follow distance.");
            yield return new WaitForSeconds(0.35f);
            Assert.That(visual.sprite.name, Does.StartWith("Idle_"));
            Assert.That(coby.GetComponentsInChildren<Collider2D>(true), Is.Empty);
        }

        [UnityTest]
        public IEnumerator CobyPlansRiseAndDropButRejectsWallsAndUnsupportedLandings()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            coby.enabled = false;
            var movement = coby.GetComponent<ObserverMotor>();
            var npc = coby.GetComponent<Rigidbody2D>();
            var low = CobyTestSurface(new Vector2(20f, 5.9f), new Vector2(2f, 0.2f));
            var high = CobyTestSurface(new Vector2(22.7f, 6.4f), new Vector2(2f, 0.2f));
            npc.position = new Vector2(20.65f, 6f);
            Physics2D.SyncTransforms();

            Assert.That(movement.TryBeginTraversal(new Vector2(27f, 6.5f), 26f, 2f), Is.True);
            while (movement.AdvanceTraversal())
                yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(npc.position.y, Is.EqualTo(6.5f).Within(0.02f));
            Assert.That(movement.TryBeginTraversal(new Vector2(17f, 6f), 19.7f, 2f), Is.True);
            while (movement.AdvanceTraversal())
                yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(npc.position.y, Is.EqualTo(6f).Within(0.02f));

            var wall = CobyTestSurface(new Vector2(21.25f, 7f), new Vector2(0.1f, 3f));
            Physics2D.SyncTransforms();
            Assert.That(movement.TryBeginTraversal(new Vector2(26f, 6.5f), 22.5f, 2f), Is.False);
            Object.Destroy(wall);
            Object.Destroy(high);
            yield return null;
            Assert.That(movement.TryBeginTraversal(new Vector2(26f, 6.5f), 22.5f, 2f), Is.False);
            Object.Destroy(low);
        }

        [UnityTest]
        public IEnumerator CobyWalksShipStairsInBothDirectionsAfterStoppingAndReversing()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            coby.enabled = false;
            var movement = coby.GetComponent<ObserverMotor>();
            var npc = coby.GetComponent<Rigidbody2D>();
            // Ship stair profile relative to the lower deck, isolated from combat.
            var deck = CobyTestSurface(new Vector2(25f, 5.5f), new Vector2(16f, 1f));
            foreach (float sign in new[] { 1f, -1f })
            {
                var stairs = ShipStairs(sign);
                npc.position = new Vector2(25f - sign * 4f, 6f);
                Physics2D.SyncTransforms();
                foreach (float offset in new[] { 1.2f, 0.6f, 2.8f, -1f })
                {
                    float goal = 25f + sign * offset;
                    float multiplier = offset == 2.8f ? 1.25f : 1f;
                    for (int i = 0; i < 120 && Mathf.Abs(goal - movement.Position.x) > 0.001f; i++)
                    {
                        Vector2 before = movement.Position;
                        Assert.That(movement.TryStep(goal, multiplier), Is.True, $"Blocked at {before:F3}");
                        yield return new WaitForFixedUpdate();
                        Assert.That(Vector2.Distance(before, movement.Position), Is.LessThan(0.1f));
                    }
                    Assert.That(movement.Position.x, Is.EqualTo(goal).Within(0.001f));
                    float height = Mathf.Clamp(0.03f + (offset - 0.42f) * 0.35f, 0f, 0.66f);
                    Assert.That(movement.Position.y, Is.EqualTo(6f + height).Within(0.002f));
                    yield return new WaitForFixedUpdate();
                    Assert.That(movement.Position.x, Is.EqualTo(goal).Within(0.001f));
                }
                Object.Destroy(stairs);
                yield return null;
            }
            Object.Destroy(deck);
        }

        [UnityTest]
        public IEnumerator CobyResumesFollowingFromBlockedShipStairTakeoff()
        {
            var deck = CobyTestSurface(new Vector2(25f, 5.5f), new Vector2(16f, 1f));
            var stairs = ShipStairs(1f);
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            var npc = coby.GetComponent<Rigidbody2D>();
            // Reproduce x=30.08 and Luffy x=35.12 relative to the ramp origin x=29.82.
            npc.position = new Vector2(25.26f, 6f);
            body.position = new Vector2(30.30f, 6.66f + bodyCollider.bounds.extents.y - bodyCollider.offset.y);
            Physics2D.SyncTransforms();
            yield return Until(() => motor.IsGrounded && npc.position.y > 6.64f &&
                coby.State == ObserverState.Idle, "Coby did not recover on the upper landing.");
            Assert.That(body.position.x - npc.position.x, Is.EqualTo(2.5f).Within(0.025f));
            Object.Destroy(stairs);
            Object.Destroy(deck);
        }

        private static GameObject ShipStairs(float sign)
        {
            var stairs = new GameObject("Ship stairs");
            stairs.transform.position = new Vector2(25f, 6f);
            stairs.AddComponent<PolygonCollider2D>().points = new[]
            {
                new Vector2(0f, -0.06f), Vector2.zero, new Vector2(sign * 0.42f, 0.03f),
                new Vector2(sign * 2.22f, 0.66f), new Vector2(sign * 5.63f, 0.66f),
                new Vector2(sign * 5.63f, -0.06f)
            };
            return stairs;
        }

        private static GameObject CobyTestSurface(Vector2 center, Vector2 size)
        {
            var platform = new GameObject("Coby traversal test surface");
            platform.transform.position = center;
            platform.AddComponent<BoxCollider2D>().size = size;
            return platform;
        }

        [UnityTest]
        public IEnumerator CobyTerrainSweepStopsAtWallsAndUncoveredEdges()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            coby.enabled = false;
            var movement = coby.GetComponent<ObserverMotor>();
            var feet = movement.Position;
            var wall = new GameObject("Coby test wall");
            wall.transform.position = (Vector3)(feet + new Vector2(0.22f, 0.45f));
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.06f, 1f);
            Physics2D.SyncTransforms();
            Assert.That(movement.TryStep(feet.x + 1f), Is.False);

            var ledge = new GameObject("Coby test platform");
            ledge.transform.position = new Vector3(20f, 6f);
            ledge.AddComponent<BoxCollider2D>().size = new Vector2(1f, 0.2f);
            var npcBody = coby.GetComponent<Rigidbody2D>();
            npcBody.position = new Vector2(20.31f, 6.1f);
            Physics2D.SyncTransforms();
            Assert.That(movement.TryStep(21f), Is.False);
            Assert.That(movement.TryStep(20f), Is.True);
            yield return new WaitForFixedUpdate();
            Assert.That(movement.Position.y, Is.EqualTo(6.1f).Within(0.001f));
            Object.Destroy(wall);
            Object.Destroy(ledge);
        }

        [UnityTest]
        public IEnumerator CobyDoesNotBecomeACombatTargetOrProjectileObstacle()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();
            coby.enabled = false;
            var movement = coby.GetComponent<ObserverMotor>();
            var feet = movement.Position;
            var center = feet + Vector2.up * 0.5f;
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            int turns = encounter.ActiveAttackers;
            var attack = new AttackDefinition(0.25f, 0f, 1f, Vector2.zero, Vector2.one,
                1000f, Vector2.right, HitReaction.Knockdown, 1f);
            foreach (var hitbox in new[] { motor.GetComponent<AttackHitbox>(), PrimarySwordsman().GetComponent<AttackHitbox>() })
            {
                hitbox.BeginAttack();
                hitbox.SampleArea(attack, center, Vector2.one * 0.3f, 1);
                hitbox.EndAttack();
            }
            Assert.That(Physics2D.OverlapPointAll(center).Any(c => c.transform.IsChildOf(coby.transform)), Is.False);
            Assert.That(coby.GetComponent<DamageReceiver>(), Is.Null);
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(turns));

            var source = motor.GetComponent<LuffyDefense>();
            var projectile = CombatProjectile.Spawn("Coby test projectile", source,
                center - Vector2.right * 0.48f, Vector2.right, 4f, 3f, 3f, 15f, ~0, sprite.sprite);
            yield return Until(() => projectile != null && projectile.transform.position.x > center.x + 0.22f,
                "The projectile was intercepted at Coby.");
            Assert.That(movement.Position, Is.EqualTo(feet));
            Object.Destroy(projectile.gameObject);

            body.position = new Vector2(feet.x - 0.65f, -0.32f);
            Press(Key.D);
            yield return Until(() => body.position.x > feet.x + 0.30f, "Coby blocked Luffy's walk.");
            Press();
            Assert.That(movement.Position, Is.EqualTo(feet));
        }

        [UnityTest]
        public IEnumerator WalksInBothDirectionsAndFlipsSprite()
        {
            float start = body.position.x;
            Press(Key.D);
            yield return Until(() => body.position.x > start + 0.15f && !sprite.flipX,
                "D did not move Luffy right.");
            float right = body.position.x;
            Press(Key.LeftArrow);
            yield return Until(() => body.position.x < right - 0.15f && sprite.flipX,
                "Left Arrow did not move Luffy left and flip the sprite.");
            Press(Key.A);
            yield return Until(() => body.linearVelocityX < -0.1f, "A did not move Luffy left.");
            Press(Key.RightArrow);
            yield return Until(() => body.linearVelocityX > 0.1f && !sprite.flipX,
                "Right Arrow did not move Luffy right and reset the flip.");
        }

        [UnityTest]
        public IEnumerator JumpsOnceAndLandsWithoutJumpingAgainWhileHeld()
        {
            float floorHeight = body.position.y;
            Press(Key.Space);
            yield return Until(() => !motor.IsGrounded && body.linearVelocityY > 0.1f
                && body.position.y > floorHeight + 0.1f, "Space did not jump from the floor.");

            Press();
            yield return Until(() => body.linearVelocityY < -0.5f, "Luffy did not start descending.");
            Press(Key.Space);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(body.linearVelocityY, Is.LessThanOrEqualTo(0f), "Luffy jumped again in the air.");
            }

            yield return Until(() => motor.IsGrounded, "Luffy did not land.");
            Assert.That(body.position.y, Is.EqualTo(floorHeight).Within(0.08f));
            for (int i = 0; i < 4; i++)
                yield return new WaitForFixedUpdate();
            Assert.That(motor.IsGrounded, Is.True, "Holding Space caused a jump on landing.");

            Press();
            yield return null;
            Press(Key.Space);
            yield return Until(() => body.linearVelocityY > 0.1f, "A new press after landing did not jump.");
        }

        [UnityTest]
        public IEnumerator PlaysIdleWalkAndIdleWithTheExistingSprites()
        {
            yield return Until(() => IsPlaying("Idle") && sprite.sprite.name.StartsWith("Luffy_Idle_"),
                "The default Idle state did not play.");
            Press(Key.D);
            yield return Until(() => IsPlaying("Walk") && sprite.sprite.name.StartsWith("Luffy_Walk_"),
                "Moving did not play Walk with a walk sprite.");
            Press();
            yield return Until(() => IsPlaying("Idle") && sprite.sprite.name.StartsWith("Luffy_Idle_"),
                "Releasing movement did not return to Idle.");
        }

        [UnityTest]
        public IEnumerator CrouchesWithEitherKeyAndPreservesColliderFeet()
        {
            Vector2 standingSize = bodyCollider.size;
            float standingBottom = bodyCollider.offset.y - standingSize.y * 0.5f;
            foreach (Key key in new[] { Key.S, Key.DownArrow })
            {
                Press(key, Key.D, Key.Space);
                yield return Until(() => motor.IsCrouching && IsPlaying("Crouch") && sprite.sprite.name == "Luffy_Crouch_C3", $"{key} did not crouch.");
                Assert.That(motor.IsGrounded, Is.True);
                Assert.That(body.linearVelocityX, Is.EqualTo(0f).Within(0.01f));
                Assert.That(bodyCollider.size.y, Is.LessThan(standingSize.y));
                Assert.That(sprite.transform.localScale, Is.EqualTo(Vector3.one));
                Assert.That(body.linearVelocityY, Is.LessThan(0.03f));
                Assert.That(VisualFeetY(), Is.EqualTo(bodyCollider.bounds.min.y).Within(0.025f));
                Assert.That(bodyCollider.offset.y - bodyCollider.size.y * 0.5f,
                    Is.EqualTo(standingBottom).Within(0.001f));

                yield return new WaitForSeconds(0.45f);
                Assert.That(sprite.sprite.name, Is.EqualTo("Luffy_Crouch_C3"),
                    "Holding crouch should keep the final pose without looping.");
                Press();
                yield return Until(() => IsPlaying("CrouchRelease") && sprite.sprite.name == "Luffy_Crouch_C4",
                    "Releasing crouch did not play the recovery pose.");
                yield return Until(() => !motor.IsCrouching && IsPlaying("Idle"), "Releasing crouch did not stand up.");
                Assert.That(bodyCollider.size, Is.EqualTo(standingSize));
            }
        }

        [UnityTest]
        public IEnumerator VisibleFeetMeetThePlatformWhileStanding()
        {
            var floor = GameObject.Find("Prototype Floor");
            float physicalTop = floor.GetComponent<BoxCollider2D>().bounds.max.y;
            float visualTop = floor.GetComponent<SpriteRenderer>().bounds.max.y;

            yield return null;
            Assert.That(visualTop, Is.EqualTo(physicalTop).Within(0.001f));
            Assert.That(bodyCollider.bounds.min.y, Is.EqualTo(physicalTop).Within(0.025f));
            Assert.That(VisualFeetY(), Is.EqualTo(physicalTop).Within(0.025f));
        }

        [UnityTest]
        public IEnumerator BothLimitsStopOutwardMovementAndAllowReversal()
        {
            var bounds = motor.GetComponent<PrototypeMovementBounds>();
            var limits = bounds.GetHorizontalLimits();
            foreach (int direction in new[] { -1, 1 })
            {
                float limit = direction < 0 ? limits.x : limits.y;
                body.position = new Vector2(limit - direction * 0.2f, body.position.y);
                Press(direction < 0 ? Key.A : Key.D);
                yield return Until(() => Mathf.Abs(body.position.x - limit) < 0.03f,
                    "Luffy did not reach the prototype limit.");
                for (int i = 0; i < 8; i++)
                    yield return new WaitForFixedUpdate();
                Assert.That(body.position.x, Is.EqualTo(limit).Within(0.03f));

                Press(direction < 0 ? Key.D : Key.A);
                yield return Until(() => (limit - body.position.x) * direction > 0.15f,
                    "Reversing at the prototype limit did not move Luffy inward.");
            }
        }

        [UnityTest]
        public IEnumerator FallingBelowThePrototypeRespawnsAndRestoresMovement()
        {
            float spawnX = body.position.x;
            float floorY = body.position.y;
            body.position = new Vector2(spawnX + 2f, -10f);
            body.linearVelocity = new Vector2(3f, -20f);

            yield return Until(() => body.position.y > floorY + 0.3f,
                "Luffy did not respawn above the platform.");
            Assert.That(body.position.x, Is.EqualTo(spawnX).Within(0.02f));
            Assert.That(Mathf.Abs(body.linearVelocityY), Is.LessThan(5f));
            yield return Until(() => motor.IsGrounded, "Luffy did not land after respawning.");
            Press(Key.D);
            yield return Until(() => body.position.x > spawnX + 0.15f,
                "Movement did not resume after respawning.");
        }

        [UnityTest]
        public IEnumerator CameraFollowsAcrossTheFirstGapAndStaysInsideWorld()
        {
            var camera = Camera.main;
            camera.aspect = 16f / 9f;
            float initialX = camera.transform.position.x;
            float visibleRight = initialX + camera.orthographicSize * camera.aspect;

            body.position = new Vector2(6.9f, body.position.y);
            yield return Until(() => camera.transform.position.x > initialX + 0.2f,
                "The camera did not begin following.");
            Assert.That(camera.transform.position.x, Is.LessThan(body.position.x - 0.1f));

            Press(Key.D, Key.Space);
            yield return Until(() => motor.IsGrounded && body.position.x > 9.45f,
                "Luffy did not cross the first gap.");
            Press();
            Assert.That(body.position.x, Is.GreaterThan(visibleRight));
            yield return Until(() => camera.transform.position.x > initialX + 5f,
                "The camera did not follow into the next visible area.");
            AssertCameraInsideWorld(camera);

            body.position = new Vector2(35.3f, body.position.y);
            yield return Until(() => camera.transform.position.x + camera.orthographicSize * camera.aspect > 35.9f,
                "The camera did not reach the far end.");
            AssertCameraInsideWorld(camera);
        }

        [UnityTest]
        public IEnumerator ClimbsThreePlatformsAndCameraFollowsOnlyEstablishedHeight()
        {
            var camera = Camera.main;
            body.position = new Vector2(11.65f, body.position.y);
            yield return new WaitForSeconds(1.25f);
            float floorCameraY = camera.transform.position.y;

            Press(Key.D, Key.Space);
            yield return Until(() => !motor.IsGrounded && body.linearVelocityY > 1f, "The first jump did not begin.");
            Assert.That(camera.transform.position.y, Is.EqualTo(floorCameraY).Within(0.08f));
            yield return Until(() => StandingAbove(-0.35f), "Luffy did not land on the first platform.");

            Press(Key.D);
            yield return Until(() => body.position.x >= 15.25f, "Luffy did not reach the first platform edge.");
            Press(Key.D, Key.Space);
            yield return Until(() => StandingAbove(0.45f), "Luffy did not land on the second platform.");

            Press(Key.D);
            yield return Until(() => body.position.x >= 18.75f, "Luffy did not reach the second platform edge.");
            Press(Key.D, Key.Space);
            yield return Until(() => StandingAbove(1.25f), "Luffy did not land in the upper area.");
            Press();

            yield return Until(() => camera.transform.position.y > floorCameraY + 1f,
                "The camera did not follow the elevated route.");
            AssertCameraInsideWorld(camera);

            Press(Key.A);
            yield return Until(() => body.position.x < 19.6f && StandingAbove(0.45f),
                "Luffy could not return to the previous platform.");
        }

        [UnityTest]
        public IEnumerator FallingThroughAGapRespawnsPlayerAndCamera()
        {
            var camera = Camera.main;
            float spawnX = body.position.x;
            body.position = new Vector2(23.5f, body.position.y);
            yield return Until(() => camera.transform.position.x > 18f, "The camera did not reach the gap.");

            body.position = new Vector2(24.6f, body.position.y);
            yield return Until(() => Mathf.Abs(body.position.x - spawnX) < 0.05f,
                "Falling through the floor gap did not trigger a respawn.");
            Assert.That(camera.WorldToViewportPoint(motor.transform.position).x, Is.InRange(0f, 1f));
            AssertCameraInsideWorld(camera);
            yield return Until(() => motor.IsGrounded, "Luffy did not regain support after respawning.");
        }

        private bool StandingAbove(float surfaceY)
        {
            return motor.IsGrounded && Mathf.Abs(bodyCollider.bounds.min.y - surfaceY) < 0.035f;
        }

        private static void AssertCameraInsideWorld(Camera camera)
        {
            var center = camera.transform.position;
            float halfHeight = camera.orthographicSize;
            float halfWidth = halfHeight * camera.aspect;
            Assert.That(center.x - halfWidth, Is.GreaterThanOrEqualTo(-10.01f));
            Assert.That(center.x + halfWidth, Is.LessThanOrEqualTo(36.01f));
            Assert.That(center.y - halfHeight, Is.GreaterThanOrEqualTo(-4.81f));
            Assert.That(center.y + halfHeight, Is.LessThanOrEqualTo(7.21f));
        }

        [UnityTest]
        public IEnumerator SameLevelJumpFallsAndReturnsToIdleWithoutImpact()
        {
            yield return Until(() => IsPlaying("Idle"), "Idle did not settle.");
            Press(Key.Space);
            yield return Until(() => IsPlaying("Jump") && sprite.sprite.name.StartsWith("Luffy_Jump_"),
                "Ascent did not play Jump.");
            Assert.That(sprite.transform.localScale, Is.EqualTo(Vector3.one));
            yield return Until(() => IsPlaying("Fall") && sprite.sprite.name.StartsWith("Luffy_Fall_"),
                "Descent did not play Fall.");
            yield return AssertNoImpactFor(0.9f);
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(IsPlaying("Idle"), Is.True);
            Assert.That(VisualFeetY(), Is.EqualTo(bodyCollider.bounds.min.y).Within(0.03f));
        }

        [UnityTest]
        public IEnumerator WalkingOffAnElevatedPlatformFallsThenLandsIntoWalk()
        {
            body.position = new Vector2(23.5f, 2.2f);
            yield return Until(() => StandingAbove(1.25f), "Luffy did not reach the upper platform.");
            Press(Key.D);
            yield return Until(() => body.position.x > 24f && IsPlaying("Fall"),
                "Walking off the platform did not play Fall.");
            yield return Until(() => StandingAbove(-1.15f) && IsPlaying("Land"),
                "Landing across the gap did not play Land.");
            float startX = body.position.x;
            float impactStart = Time.time;
            float lowPoseTime = 0f;
            while (IsPlaying("Land") && Time.time - impactStart < 1f)
            {
                if (sprite.sprite.name == "Luffy_Land_L2")
                {
                    lowPoseTime += Time.deltaTime;
                    Assert.That(VisualFeetY(), Is.EqualTo(bodyCollider.bounds.min.y).Within(0.03f));
                    Assert.That(sprite.transform.localScale, Is.EqualTo(Vector3.one));
                }

                yield return null;
            }

            Assert.That(Time.time - impactStart, Is.InRange(0.32f, 0.65f));
            Assert.That(lowPoseTime, Is.GreaterThanOrEqualTo(0.15f));
            Assert.That(body.position.x, Is.GreaterThan(startX + 0.8f));
            yield return Until(() => IsPlaying("Walk") && sprite.sprite.name.StartsWith("Luffy_Walk_"),
                "Land did not return to Walk with movement held.");
            yield return AssertNoImpactFor(0.4f);
        }

        [UnityTest]
        public IEnumerator JumpFromAnUpperPlatformImpactsOnceAndReturnsToIdle()
        {
            body.position = new Vector2(23.3f, 2.2f);
            yield return Until(() => StandingAbove(1.25f), "Luffy did not reach the upper platform.");
            Press(Key.D, Key.Space);
            yield return Until(() => IsPlaying("Jump"), "The upper-platform jump did not play Jump.");
            yield return Until(() => body.position.x > 26f && !motor.IsGrounded,
                "Luffy did not move above the lower deck.");
            Press();
            yield return Until(() => StandingAbove(-1.15f) && IsPlaying("Land"),
                "The jump to a lower deck did not trigger an impact.");
            yield return Until(() => IsPlaying("Idle"), "Impact did not recover to Idle.");
            yield return AssertNoImpactFor(0.4f);
        }

        [UnityTest]
        public IEnumerator RespawnFromAnUpperPlatformDoesNotTriggerImpact()
        {
            float spawnX = body.position.x;
            body.position = new Vector2(23.5f, 2.2f);
            yield return Until(() => StandingAbove(1.25f), "Luffy did not reach the upper platform.");
            body.position = new Vector2(24.6f, body.position.y);
            yield return AssertNoImpactFor(2f);
            Assert.That(body.position.x, Is.EqualTo(spawnX).Within(0.05f));
            Assert.That(motor.IsGrounded, Is.True);
            Assert.That(IsPlaying("Idle"), Is.True);
        }

        private IEnumerator AssertNoImpactFor(float duration)
        {
            float end = Time.time + duration;
            do
            {
                Assert.That(IsPlaying("Land"), Is.False, "Land played without a new high-drop landing.");
                yield return null;
            }
            while (Time.time < end);
        }

        [UnityTest]
        public IEnumerator PunchOnlyHitsOnceInTheActiveWindowAndMirrorsLeft()
        {
            var hitbox = motor.GetComponent<AttackHitbox>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            body.position = new Vector2(target.transform.position.x + 0.76f, body.position.y);
            var duplicate = target.gameObject.AddComponent<BoxCollider2D>();
            duplicate.isTrigger = true;
            duplicate.size = new Vector2(0.5f, 1.2f);
            Press(Key.A);
            yield return Until(() => motor.FacingDirection < 0, "Luffy did not face left.");
            Press(Key.J);
            yield return Until(() => IsPlaying("Luffy_Attack_PunchA"), "J did not play the first punch.");
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(target.HitCount, Is.Zero);
            yield return Until(() => hitbox.IsActive && target.HitCount == 1, "The left punch missed its target.");
            Assert.That(sprite.flipX, Is.True);
            Assert.That(target.LastHit.Push.x, Is.LessThan(0f));
            yield return Until(() => IsPlaying("CombatIdle"), "The punch did not return to combat locomotion.");
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(target.HitCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator QueuedMixedComboEndsWithAKnockdown()
        {
            var combat = motor.GetComponent<LuffyCombat>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var attacks = new System.Collections.Generic.List<AttackKind>();
            combat.AttackStarted += (kind, _) => attacks.Add(kind);
            PlaceTargetAhead(target);
            Press(Key.J);
            yield return Until(() => attacks.Count == 1, "Punch did not start.");
            yield return new WaitForSeconds(0.125f);
            Press(Key.K);
            yield return Until(() => attacks.Count == 2, "Buffered K did not start.");
            Press();
            yield return new WaitForSeconds(0.22f);
            Press(Key.K);
            yield return Until(() => attacks.Count == 3, "The third attack did not start.");
            Assert.That(attacks, Is.EqualTo(new[] { AttackKind.PunchA, AttackKind.Kick, AttackKind.Sweep }));
            yield return Until(() => target.LastHit.Reaction == HitReaction.Knockdown,
                "The sweep did not apply knockdown.");
        }

        [UnityTest]
        public IEnumerator PunchesAlternateAndThirdPunchStaggersWithShortPush()
        {
            var combat = motor.GetComponent<LuffyCombat>();
            var attacks = new System.Collections.Generic.List<AttackKind>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            combat.AttackStarted += (kind, _) => attacks.Add(kind);
            PlaceTargetAhead(target);
            for (int count = 1; count <= 3; count++)
            {
                Press(Key.J);
                yield return Until(() => attacks.Count == count, "The punch did not start.");
                Press();
                yield return new WaitForSeconds(0.13f);
            }

            Assert.That(attacks, Is.EqualTo(new[] { AttackKind.PunchA, AttackKind.PunchB, AttackKind.PunchA }));
            yield return Until(() => target.HitCount == 3, "The punch finisher missed.");
            Assert.That(target.LastHit.Reaction, Is.EqualTo(HitReaction.Stagger));
            Assert.That(target.LastHit.Push.x, Is.EqualTo(0.35f));
        }

        [UnityTest]
        public IEnumerator AirKickHitsBelowOncePerAirbornePeriod()
        {
            var combat = motor.GetComponent<LuffyCombat>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var attacks = new System.Collections.Generic.List<AttackKind>();
            combat.AttackStarted += (kind, _) => attacks.Add(kind);
            PlaceTargetAhead(target);
            Press(Key.Space);
            yield return Until(() => !motor.IsGrounded && body.linearVelocityY > 0f, "Jump did not start.");
            Press(Key.K);
            yield return Until(() => IsPlaying("Luffy_Attack_AirKick"), "K did not play AirKick.");
            yield return Until(() => target.HitCount == 1, "The downward hitbox missed.");
            Press();
            yield return Until(() => !combat.IsAttacking, "AirKick did not finish.");
            Assert.That(motor.IsGrounded, Is.False);
            Press(Key.K);
            yield return new WaitForSeconds(0.10f);
            Assert.That(attacks, Is.EqualTo(new[] { AttackKind.AirKick }));
            Press();
            yield return Until(() => motor.IsGrounded, "Luffy did not land.");
            Press(Key.Space);
            yield return Until(() => !motor.IsGrounded && body.linearVelocityY > 0f, "The next jump did not start.");
            Press(Key.K);
            yield return Until(() => attacks.Count == 2, "Landing did not rearm AirKick.");
            Assert.That(attacks[1], Is.EqualTo(AttackKind.AirKick));
        }

        [UnityTest]
        public IEnumerator PunchPunchKickAppliesTheFrontKickKnockback()
        {
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            PlaceTargetAhead(target);

            yield return PlayThreeAttackInputs(Key.J, Key.J, Key.K);
            yield return Until(() => target.HitCount == 3, "The front kick finisher missed.");
            Assert.That(target.LastHit.Reaction, Is.EqualTo(HitReaction.Knockback));
            Assert.That(target.LastHit.Push.x, Is.EqualTo(1.25f));
        }

        [UnityTest]
        public IEnumerator PunchKickPunchAppliesTheExtendedStagger()
        {
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            PlaceTargetAhead(target);

            yield return PlayThreeAttackInputs(Key.J, Key.K, Key.J);
            yield return Until(() => target.HitCount == 3, "The extended punch finisher missed.");
            Assert.That(target.LastHit.Reaction, Is.EqualTo(HitReaction.Stagger));
            Assert.That(target.LastHit.ReactionDuration, Is.EqualTo(0.55f));
        }

        private IEnumerator PlayThreeAttackInputs(params Key[] keys)
        {
            int started = 0;
            float duration = 0f;
            motor.GetComponent<LuffyCombat>().AttackStarted += (_, time) =>
            {
                started++;
                duration = time;
            };

            for (int i = 0; i < keys.Length; i++)
            {
                Press(keys[i]);
                yield return Until(() => started == i + 1, "A buffered combo input did not start.");
                Press();
                yield return new WaitForSeconds(duration - 0.07f);
            }
        }

        private void PlaceTargetAhead(TrainingTarget target)
        {
            body.position = new Vector2(target.transform.position.x - 0.65f, body.position.y);
        }

        [UnityTest]
        public IEnumerator CrouchPunchAndKickHoldTheBodyLowUntilRecovery()
        {
            var combat = motor.GetComponent<LuffyCombat>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            PlaceTargetAhead(target);
            float standingHeight = bodyCollider.size.y;
            foreach (var (down, attack, state) in new[]
            {
                (Key.S, Key.J, "CrouchPunch"),
                (Key.DownArrow, Key.K, "CrouchKick"),
            })
            {
                int previousHits = target.HitCount;
                Press(down, attack);
                yield return Until(() => IsPlaying("Luffy_Attack_" + state), "Low attack did not start.");
                Assert.That(sprite.sprite.name, Does.StartWith("Luffy_" + state));
                Press(Key.D, Key.Space);
                while (combat.IsAttacking)
                {
                    Assert.That(motor.IsCrouching, Is.True);
                    Assert.That(bodyCollider.size.y, Is.EqualTo(standingHeight * 0.6f).Within(0.001f));
                    Assert.That(body.linearVelocityX, Is.EqualTo(0f).Within(0.01f));
                    Assert.That(motor.IsGrounded, Is.True);
                    yield return null;
                }

                Assert.That(target.HitCount, Is.EqualTo(previousHits + 1));
                Press();
                yield return Until(() => !motor.IsCrouching && bodyCollider.size.y == standingHeight,
                    "The collider did not recover after the attack.");
            }
        }

        [UnityTest]
        public IEnumerator ExtendedAirKickUsesItsFourthFrameAndMissesATargetFarAhead()
        {
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var hitbox = motor.GetComponent<AttackHitbox>();
            body.position = new Vector2(target.transform.position.x - 1.2f, body.position.y);
            Press(Key.Space);
            yield return Until(() => !motor.IsGrounded, "Jump did not start.");
            Press(Key.K);
            yield return Until(() => hitbox.IsActive, "The extended strike did not become active.");
            var extension = motor.GetComponent<ElasticKickPresentation>();
            var kick = motor.GetComponent<ElasticAirKick>();
            yield return Until(() => sprite.sprite.name == "Luffy_AirKickExtended_04" && extension.IsVisible,
                "The extended foot was not shown.");
            Assert.That(hitbox.IsActive, Is.True);
            Assert.That(extension.VisibleToeY, Is.EqualTo(kick.ToeY).Within(0.04f));
            var torso = sprite.transform.Find("Elastic Kick Torso");
            Assert.That(torso.lossyScale, Is.EqualTo(Vector3.one));
            yield return Until(() => !IsPlaying("Luffy_Attack_AirKick"), "AirKick did not finish.");
            Assert.That(target.HitCount, Is.Zero, "A forward target outside the downward foot was hit.");
            Assert.That(extension.IsVisible, Is.False);
            Assert.That(kick.IsExtended, Is.False);
        }

        [UnityTest]
        public IEnumerator HatStaysBehindUntilTwoAndAHalfSecondsAfterTheLastAttack()
        {
            var hat = motor.GetComponent<LuffyHat>();
            yield return StartHatCombat();
            yield return Until(() => IsPlaying("CombatIdle"), "CombatIdle did not play after the attack.");
            yield return new WaitForSeconds(1f);
            Press(Key.J);
            yield return Until(() => IsPlaying("Luffy_Attack_PunchB"), "The second attack did not start.");
            Press();
            yield return Until(() => IsPlaying("CombatIdle"), "CombatIdle did not resume.");
            float completed = Time.time;
            yield return new WaitForSeconds(2.3f);
            Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
            Assert.That(sprite.sprite.name, Does.StartWith("Luffy_CombatIdle_"));
            yield return Until(() => IsPlaying("HatPutOn"), "The hat fitting animation did not start.");
            Assert.That(Time.time - completed, Is.InRange(2.4f, 2.65f));
            Assert.That(motor.GetComponent<HatSpritePresentation>().IsLayered, Is.False);
            yield return Until(() => IsPlaying("Idle") && hat.Phase == HatPhase.Exploration,
                "The hat fitting animation did not return to Idle.");
        }

        [UnityTest]
        public IEnumerator WalkingHatFittingKeepsLegsMovingAndCanBeInterrupted()
        {
            var hat = motor.GetComponent<LuffyHat>();
            var layers = motor.GetComponent<HatSpritePresentation>();
            yield return StartHatCombat();
            body.position = new Vector2(-6f, body.position.y);
            Press(Key.D);
            yield return Until(() => IsPlaying("CombatWalk"), "CombatWalk did not play.");
            float walkingSpeed = body.linearVelocityX;
            yield return Until(() => IsPlaying("HatPutOn") && layers.IsLayered,
                "Walking hat fitting did not compose the moving legs.");
            float before = body.position.x;
            yield return new WaitForSeconds(0.12f);
            Assert.That(body.position.x, Is.GreaterThan(before + 0.25f));
            Assert.That(walkingSpeed, Is.GreaterThan(3f));
            Assert.That(body.linearVelocityX, Is.EqualTo(walkingSpeed).Within(0.05f));
            Press(Key.J);
            yield return Until(() => IsPlaying("Luffy_Attack_PunchB"), "The new attack did not interrupt HatPutOn.");
            Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
            Assert.That(layers.IsLayered, Is.False);
        }

        [UnityTest]
        public IEnumerator WalkingHatFittingCompletesAndReturnsToWalk()
        {
            var hat = motor.GetComponent<LuffyHat>();
            yield return StartHatCombat();
            body.position = new Vector2(5f, body.position.y);
            Press(Key.A);
            yield return Until(() => IsPlaying("HatPutOn"), "Walking hat fitting did not start.");
            float before = body.position.x;
            yield return Until(() => IsPlaying("Walk") && hat.Phase == HatPhase.Exploration,
                "Hat fitting did not return to Walk.");
            Assert.That(body.position.x, Is.LessThan(before - 1.3f));
        }

        private IEnumerator StartHatCombat()
        {
            var hat = motor.GetComponent<LuffyHat>();
            Assert.That(hat.Phase, Is.EqualTo(HatPhase.Exploration));
            Press(Key.J);
            yield return Until(() => IsPlaying("Luffy_Attack_PunchA"), "Attack did not start directly.");
            Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
            Assert.That(sprite.sprite.name, Does.StartWith("Luffy_PunchA_"));
            Press();
        }

        [UnityTest]
        public IEnumerator CombatJumpAndFallKeepUnitScaleAndUseHatBackPoses()
        {
            yield return StartHatCombat();
            yield return Until(() => IsPlaying("CombatIdle"), "Combat stance did not start.");
            var presentation = motor.GetComponent<HatSpritePresentation>();
            Press(Key.Space);
            yield return Until(() => IsPlaying("Jump") && presentation.BackPoseRenderer != null,
                "Combat jump did not render the hat-back pose.");
            Assert.That(presentation.BackPoseRenderer.sprite.name, Is.EqualTo("Luffy_CombatWalk_02"));
            Assert.That(presentation.BackPoseRenderer.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(sprite.forceRenderingOff, Is.True);

            yield return Until(() => IsPlaying("Fall") && presentation.BackPoseRenderer != null,
                "Combat fall did not render the hat-back pose.");
            Assert.That(presentation.BackPoseRenderer.sprite.name, Is.EqualTo("Luffy_CombatWalk_06"));
            Assert.That(presentation.BackPoseRenderer.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(motor.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(motor.GetComponent<LuffyHat>().Phase, Is.EqualTo(HatPhase.Combat));
        }

        [UnityTest]
        public IEnumerator ElasticFootStopsAtTheClosestSolidAndRespectsMaximumReach()
        {
            var kick = motor.GetComponent<ElasticAirKick>();
            var hitbox = motor.GetComponent<AttackHitbox>();
            var definition = new AttackDefinition(0.3f, 0.6f, 0.8f, Vector2.zero,
                new Vector2(0.44f, 0.36f), 1f, Vector2.zero, HitReaction.Stagger, 0f);

            body.position = new Vector2(14.2f, 1.55f);
            Physics2D.SyncTransforms();
            kick.Sample(hitbox, definition, 1, 0.7f);
            Assert.That(kick.HasSurface, Is.True);
            Assert.That(kick.ToeY, Is.EqualTo(-0.35f).Within(0.025f));
            Assert.That(hitbox.ActiveArea.yMin, Is.EqualTo(kick.ToeY).Within(0.001f));
            float platformReach = kick.Reach;

            body.position = new Vector2(-2f, 0.3f);
            Physics2D.SyncTransforms();
            kick.Sample(hitbox, definition, -1, 0.7f);
            Assert.That(kick.ToeY, Is.EqualTo(-1.15f).Within(0.025f));
            Assert.That(kick.Reach, Is.LessThan(platformReach));
            Assert.That(hitbox.ActiveArea.center.x, Is.LessThan(body.position.x));

            body.position = new Vector2(-2f, 4f);
            Physics2D.SyncTransforms();
            kick.Sample(hitbox, definition, 1, 0.7f);
            Assert.That(kick.HasSurface, Is.False);
            Assert.That(kick.Reach, Is.EqualTo(1.85f).Within(0.001f));
            kick.Sample(hitbox, definition, 1, 0.85f);
            Assert.That(kick.IsExtended, Is.False);
            Assert.That(hitbox.IsActive, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator GuardCrouchesBlocksAttacksAndAllowsJumpAfterRelease()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var combat = motor.GetComponent<LuffyCombat>();
            float standing = bodyCollider.size.y;
            Press(Key.LeftShift);
            yield return Until(() => IsPlaying("GuardStand"), "Shift did not enter standing guard.");
            Assert.That(defense.IsGuarding, Is.True);
            Press(Key.LeftShift, Key.S, Key.J);
            yield return Until(() => IsPlaying("GuardCrouch"), "Crouched guard did not start.");
            Assert.That(bodyCollider.size.y, Is.EqualTo(standing * 0.6f).Within(0.001f));
            Assert.That(combat.IsAttacking, Is.False);
            yield return new WaitForSeconds(0.15f);
            Assert.That(defense.Stamina, Is.EqualTo(100f));

            Press();
            yield return Until(() => !defense.IsGuarding && !motor.IsCrouching, "Guard did not release.");
            Press(Key.J);
            yield return Until(() => combat.IsAttacking, "An attack could not start after guard.");
            Press(Key.RightShift);
            Assert.That(defense.IsGuarding, Is.False);
            yield return Until(() => IsPlaying("GuardStand"), "Guard did not wait for the attack to end.");
            Press(Key.RightShift, Key.Space);
            yield return Until(() => !motor.IsGrounded && IsPlaying("Jump"), "Guard did not yield to the jump.");
            Assert.That(defense.IsGuarding, Is.False);
        }

        [UnityTest]
        public IEnumerator DefenseReducesFrontalPunchAndSwordButNotRearDamage()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            defense.ReceiveMelee(20f, MeleeKind.Punch, body.position + Vector2.right);
            Assert.That(defense.LastDamage, Is.EqualTo(3f).Within(0.001f));
            Assert.That(defense.Stamina, Is.EqualTo(80f));
            defense.ReceiveMelee(20f, MeleeKind.Sword, body.position + Vector2.right);
            Assert.That(defense.LastDamage, Is.EqualTo(7f).Within(0.001f));
            Assert.That(defense.Stamina, Is.EqualTo(55f));
            defense.ReceiveMelee(20f, MeleeKind.Punch, body.position + Vector2.left);
            Assert.That(defense.LastDamage, Is.EqualTo(20f));
            Assert.That(defense.Stamina, Is.EqualTo(55f));
            Press();
            yield return new WaitForSeconds(0.75f);
            Assert.That(defense.Stamina, Is.EqualTo(55f));
            yield return Until(() => defense.Stamina > 55f, "Resistance did not recover after release.");
        }

        [UnityTest]
        public IEnumerator EnemyBulletIgnoresPirateTargetsAndHurtsLuffy()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var projectile = FireFromShooter();
            Assert.That(projectile.Team, Is.EqualTo(CombatTeam.Pirate));
            yield return Until(() => defense.Health < 100f, "The enemy bullet did not reach Luffy.");
            Assert.That(target.HitCount, Is.Zero);
            Assert.That(defense.LastDamage, Is.EqualTo(15f));
            Assert.That(projectile == null || projectile.Consumed, Is.True);
        }

        [UnityTest]
        public IEnumerator ReflectionChangesOwnerAndHitsClosestPirateExactlyOnce()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            var projectile = FireFromShooter();
            yield return Until(() => projectile != null && projectile.Team == CombatTeam.Player,
                "The projectile did not change teams.");
            Assert.That(projectile.Owner, Is.SameAs(defense));
            Assert.That(projectile.SelectedTarget, Is.SameAs(target));
            Assert.That(defense.Stamina, Is.EqualTo(70f));
            yield return Until(() => IsPlaying("GuardBulletImpact"), "The bounce animation did not play.");
            yield return Until(() => target.HitCount == 1, "The reflected bullet missed the nearest pirate.");
            yield return new WaitForSeconds(0.35f);
            Assert.That(target.HitCount, Is.EqualTo(1));
            Assert.That(shooter.HitCount, Is.Zero);
            Assert.That(defense.Health, Is.EqualTo(100f));
        }

        [UnityTest]
        public IEnumerator ReflectedBulletCanHitItsOriginalShooter()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            Object.FindAnyObjectByType<TrainingTarget>().GetComponent<BoxCollider2D>().enabled = false;
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            var projectile = FireFromShooter();
            yield return Until(() => projectile != null && projectile.Team == CombatTeam.Player,
                "The bullet did not reflect.");
            Assert.That(projectile.SelectedTarget, Is.SameAs(shooter));
            yield return Until(() => shooter.HitCount == 1, "The original shooter was not hit.");
            Assert.That(defense.Health, Is.EqualTo(100f));
        }

        [UnityTest]
        public IEnumerator ReflectionRejectsTargetsBehindSolidObstacles()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            Object.FindAnyObjectByType<TrainingTarget>().GetComponent<BoxCollider2D>().enabled = false;
            var wall = new GameObject("Bullet test wall");
            wall.transform.position = new Vector3(2f, 0f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.1f, 3f);

            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            var emitter = Object.FindAnyObjectByType<DefenseTraining>();
            var projectile = emitter.SpawnBullet(body.position + Vector2.right * 1.5f, Vector2.left);
            yield return Until(() => projectile != null && projectile.Team == CombatTeam.Player,
                "The bullet did not reflect.");
            Assert.That(projectile.SelectedTarget, Is.Null);
            yield return Until(() => projectile == null || projectile.Consumed, "The wall did not stop the bullet.");
            Assert.That(shooter.HitCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator BrokenGuardCannotReflect()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            for (int i = 0; i < 4; i++)
                defense.ReceiveMelee(1f, MeleeKind.Sword, body.position + Vector2.right);
            Assert.That(defense.IsBroken, Is.True);
            Assert.That(defense.Stamina, Is.Zero);
            var emitter = Object.FindAnyObjectByType<DefenseTraining>();
            float health = defense.Health;
            emitter.SpawnBullet(body.position + Vector2.right, Vector2.left);
            yield return Until(() => defense.Health < health, "The broken guard still blocked the bullet.");
            Assert.That(defense.ReflectionSequence, Is.Zero);
            Press();
            yield return Until(() => !defense.IsBroken && defense.Stamina > 0f, "Guard did not recover.");
        }

        [UnityTest]
        public IEnumerator BulletWithInsufficientResistanceBreaksAndDamages()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            for (int i = 0; i < 3; i++)
                defense.ReceiveMelee(0f, MeleeKind.Sword, body.position + Vector2.right);
            Assert.That(defense.Stamina, Is.EqualTo(25f));
            FireFromShooter();
            yield return Until(() => defense.Health < 100f, "The unaffordable shot did not hit Luffy.");
            Assert.That(defense.Stamina, Is.Zero);
            Assert.That(defense.ReflectionSequence, Is.Zero);
            Assert.That(defense.IsBroken, Is.True);
        }

        [UnityTest]
        public IEnumerator GuardDefersHatFittingWithoutRestartingItsTimer()
        {
            var hat = motor.GetComponent<LuffyHat>();
            yield return StartHatCombat();
            Press(Key.LeftShift);
            yield return Until(() => IsPlaying("GuardStand"), "Guard did not start.");
            yield return new WaitForSeconds(2.7f);
            Assert.That(hat.Phase, Is.EqualTo(HatPhase.Combat));
            Assert.That(IsPlaying("GuardStand"), Is.True);
            Press();
            float released = Time.time;
            yield return Until(() => IsPlaying("HatPutOn"), "Hat fitting did not resume after guard.");
            Assert.That(Time.time - released, Is.LessThan(0.25f));
        }

        private CombatProjectile FireFromShooter()
        {
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            var emitter = Object.FindAnyObjectByType<DefenseTraining>();
            var origin = shooter.ProjectileAimPoint;
            return emitter.SpawnBullet(origin, body.position - origin);
        }

        [UnityTest]
        public IEnumerator SwordsmanDetectsChasesFacesAndHitsOncePerSwing()
        {
            var enemy = MoveSwordsmanToFirstDeck(2.45f);
            var sword = enemy.GetComponent<SwordsmanSword>();
            var defense = motor.GetComponent<LuffyDefense>();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            yield return Until(() => enemy.State == SwordsmanState.Chase, "The pirate did not detect Luffy.");
            Assert.That(enemy.Facing, Is.EqualTo(-1));
            yield return Until(() => enemyBody.position.x < 2f, "The pirate did not chase.");
            yield return Until(() => enemy.State == SwordsmanState.Attack, "The pirate did not attack in range.");
            Assert.That(sword.IsActive, Is.False);
            Assert.That(defense.Health, Is.EqualTo(100f));
            yield return Until(() => sword.IsActive && defense.Health < 100f, "The sword impact missed.");
            Assert.That(defense.LastDamage, Is.EqualTo(18f));
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            Assert.That(defense.LastImpact, Is.EqualTo(DefenseImpact.Direct));
            yield return Until(() => enemy.State != SwordsmanState.Attack, "The swing did not finish.");
            yield return new WaitForSeconds(0.4f);
            Assert.That(defense.Health, Is.EqualTo(82f));
            Assert.That(sword.AttacksStarted, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SwordsmanDoesNotWalkAcrossAnUnsupportedEdge()
        {
            var enemy = MoveSwordsmanToFirstDeck(7f);
            GameObject.Find("Central Deck").GetComponent<BoxCollider2D>().enabled = false;
            body.bodyType = RigidbodyType2D.Kinematic;
            body.position = new Vector2(10.4f, body.position.y);
            yield return Until(() => enemy.State == SwordsmanState.Chase, "The pirate did not see across the gap.");
            yield return new WaitForSeconds(0.8f);
            Assert.That(enemy.transform.position.x, Is.InRange(7.4f, 7.75f));
            Assert.That(enemy.GetComponent<SwordsmanMotor>().Supported, Is.True);
        }

        [UnityTest]
        public IEnumerator SwordsmanSwordUsesLuffysExistingDefense()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.9f);
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => enemy.State == SwordsmanState.Attack && defense.IsGuarding,
                "The guard or sword attack did not start.");
            yield return Until(() => defense.Health < 100f, "A guarded sword hit was not applied.");
            Assert.That(defense.LastDamage, Is.EqualTo(6.3f).Within(0.001f));
            Assert.That(defense.LastImpact, Is.EqualTo(DefenseImpact.Blocked));
            Assert.That(defense.Stamina, Is.EqualTo(75f));
        }

        [UnityTest]
        public IEnumerator SwordHitboxIgnoresItsOwnerAndPirateAllies()
        {
            var enemy = MoveSwordsmanToFirstDeck(1.1f);
            var target = Object.FindAnyObjectByType<TrainingTarget>();
            var hitbox = enemy.GetComponent<AttackHitbox>();
            var definition = new AttackDefinition(1f, 0f, 1f, Vector2.zero, Vector2.one,
                50f, Vector2.right, HitReaction.Knockdown, 1f);
            Physics2D.SyncTransforms();
            hitbox.BeginAttack();
            hitbox.Sample(definition, new Vector2(1.1f, -0.3f), 1, 0.5f, HitDelivery.Sword);
            hitbox.EndAttack();

            Assert.That(enemy.Health, Is.EqualTo(85f));
            Assert.That(target.HitCount, Is.Zero);
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Idle));
            yield return null;
        }

        [UnityTest]
        public IEnumerator SwordPirateReactsToPunchAndFrontKickCombo()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.65f);
            yield return PlayThreeAttackInputs(Key.J, Key.J, Key.K);
            yield return Until(() => enemy.State == SwordsmanState.Knockback, "The kick finisher did not push back.");
            Assert.That(enemy.Health, Is.EqualTo(52f));
            float atImpact = enemy.transform.position.x;
            yield return new WaitForSeconds(0.2f);
            Assert.That(enemy.transform.position.x, Is.GreaterThan(atImpact + 0.2f));
        }

        [UnityTest]
        public IEnumerator SwordPirateRecoversFromSweepAndElasticKickWithoutRestartingRecovery()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.65f);
            yield return PlayThreeAttackInputs(Key.J, Key.K, Key.K);
            yield return Until(() => enemy.State == SwordsmanState.Knockdown, "Sweep did not knock down the pirate.");
            yield return new WaitForSeconds(0.45f);
            enemy.ReceiveHit(new AttackHit(1f, Vector2.right, HitReaction.Knockdown, 1f));
            yield return Until(() => enemy.State == SwordsmanState.GetUp, "The pirate did not get up.");
            yield return Until(() => enemy.State is SwordsmanState.Idle or SwordsmanState.Chase or SwordsmanState.Attack,
                "The pirate did not recover.");
            enemy.ReceiveHit(new AttackHit(1f, Vector2.zero, HitReaction.Stagger, 0.2f, HitDelivery.ElasticAirKick));
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Knockdown));
        }

        [UnityTest]
        public IEnumerator DefeatedPirateWaitsFallsFadesAndSignalsLootOnce()
        {
            var enemy = MoveSwordsmanToFirstDeck(3f);
            var presentation = enemy.GetComponent<SwordsmanPresentation>();
            var sword = enemy.GetComponent<SwordsmanSword>();
            int lootSignals = 0;
            enemy.DefeatedOnGround += _ => lootSignals++;
            enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0.2f));

            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Defeated));
            Assert.That(enemy.CanReceiveDamage, Is.False);
            Assert.That(sword.IsActive, Is.False);
            yield return new WaitForSeconds(2.15f);
            Assert.That(enemy != null, Is.True);
            Assert.That(presentation.Opacity, Is.EqualTo(1f));
            Assert.That(lootSignals, Is.EqualTo(1));
            yield return Until(() => enemy != null && presentation.Opacity is < 0.95f and > 0.05f,
                "No gradual fade was observed.");
            yield return Until(() => enemy == null, "The defeated pirate was not removed.");
            Assert.That(lootSignals, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ReflectedBulletCanDamageTheSwordsman()
        {
            var enemy = MoveSwordsmanToFirstDeck(1.1f);
            Object.FindAnyObjectByType<TrainingTarget>().GetComponent<BoxCollider2D>().enabled = false;
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "The guard did not start.");
            var bullet = FireFromShooter();
            yield return Until(() => bullet != null && bullet.Team == CombatTeam.Player, "The shot did not reflect.");
            Assert.That(bullet.SelectedTarget, Is.SameAs(enemy));
            yield return Until(() => enemy.Health < 85f, "The reflected shot did not damage the swordsman.");
            Assert.That(enemy.Health, Is.EqualTo(70f));
            Assert.That(shooter.HitCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator SwordsmanImpactAndRecoveryFollowTheConfiguredCadence()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.90f);
            var sword = enemy.GetComponent<SwordsmanSword>();
            Press(Key.LeftShift);
            yield return Until(() => enemy.State == SwordsmanState.Attack, "The sword did not begin.");
            double start = Time.fixedTimeAsDouble;
            yield return Until(() => sword.IsActive, "The sword hitbox never opened.");
            Assert.That(Time.fixedTimeAsDouble - start, Is.EqualTo(0.16).Within(0.05));
            yield return Until(() => !sword.IsActive, "The sword hitbox did not close.");
            Assert.That(Time.fixedTimeAsDouble - start, Is.EqualTo(0.36).Within(0.05));
            yield return Until(() => enemy.State != SwordsmanState.Attack, "The sword clip did not finish.");
            double recovery = Time.fixedTimeAsDouble;
            yield return Until(() => sword.AttacksStarted == 2, "The sword did not resume after recovery.");
            Assert.That(Time.fixedTimeAsDouble - recovery, Is.EqualTo(0.56).Within(0.05));
        }

        [UnityTest]
        public IEnumerator SwordsmanBracesOneLateJButCanBeInterruptedEarlierOrTwice()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.90f);
            var sword = enemy.GetComponent<SwordsmanSword>();
            var light = new AttackHit(8f, Vector2.zero, HitReaction.Stagger, 0.2f);
            yield return Until(() => enemy.State == SwordsmanState.Attack, "The first sword attack did not start.");
            double interruptedAt = Time.fixedTimeAsDouble;
            enemy.ReceiveHit(light);
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Hit));
            Assert.That(enemy.Health, Is.EqualTo(77f));
            yield return Until(() => sword.AttacksStarted == 2, "The sword remained idle after interruption.");
            Assert.That(Time.fixedTimeAsDouble - interruptedAt, Is.EqualTo(0.32).Within(0.06));

            Press(Key.J);
            yield return Until(() => enemy.Health == 69f, "Luffy's J did not connect.");
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Attack));
            Assert.That(enemy.GetComponent<SpriteRenderer>().color.g, Is.LessThan(0.8f));
            enemy.ReceiveHit(light);
            Assert.That(enemy.Health, Is.EqualTo(61f));
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Hit));
            Assert.That(sword.IsActive, Is.False);
        }

        [UnityTest]
        public IEnumerator SwordsmanStrongHitReleasesItsTurnToTheWaitingAlly()
        {
            var enemy = MoveSwordsmanToFirstDeck(body.position.x + 0.90f);
            var ally = Swordsmen()[1];
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            yield return Until(() => enemy.State == SwordsmanState.Attack, "The first sword attack did not start.");
            ally.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 1.05f, -0.31f);
            yield return new WaitForFixedUpdate();

            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            double interruptedAt = Time.fixedTimeAsDouble;
            enemy.ReceiveHit(new AttackHit(12f, Vector2.zero, HitReaction.Stagger, 0.25f));
            Assert.That(enemy.State, Is.EqualTo(SwordsmanState.Hit));
            Assert.That(enemy.Health, Is.EqualTo(73f));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            yield return Until(() => ally.State == SwordsmanState.Attack, "The waiting ally never received the turn.");
            Assert.That(Time.fixedTimeAsDouble - interruptedAt, Is.GreaterThanOrEqualTo(0.21));
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            Assert.That(enemy.GetComponent<SwordsmanSword>().AttacksStarted, Is.EqualTo(1));
        }

        private static PirateSwordsman[] Swordsmen() =>
            Object.FindObjectsByType<PirateSwordsman>().OrderBy(pirate => pirate.ProgressId).ToArray();

        private static PirateSwordsman PrimarySwordsman() =>
            Swordsmen().SingleOrDefault(pirate => pirate.ProgressId.EndsWith(".01", System.StringComparison.Ordinal));

        private static PirateSwordsman MoveSwordsmanToFirstDeck(float x)
        {
            var enemy = PrimarySwordsman();
            enemy.GetComponent<Rigidbody2D>().position = new Vector2(x, -0.31f);
            Object.FindAnyObjectByType<SwordsmanEncounter>().transform.position = new Vector3(x, 0f);
            return enemy;
        }

        [UnityTest]
        public IEnumerator LifeLossRespawnsInTheSameSceneAndProtectsWithoutBlockingAttacks()
        {
            var enemy = PrimarySwordsman();
            var defense = motor.GetComponent<LuffyDefense>();
            var combat = motor.GetComponent<LuffyCombat>();
            var bounds = motor.GetComponent<PrototypeMovementBounds>();
            var run = motor.GetComponent<PrototypeRun>();
            Vector2? respawnVelocity = null;
            Vector2? respawnPosition = null;
            bounds.Respawned += () =>
            {
                respawnVelocity = body.linearVelocity;
                respawnPosition = body.position;
            };
            int defeatCount = 0;
            defense.Defeated += () => defeatCount++;
            Assert.That(run.State.Lives, Is.EqualTo(3));

            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "Guard did not start.");
            defense.ReceiveMelee(0f, MeleeKind.Sword, body.position + Vector2.right);
            Assert.That(defense.Stamina, Is.EqualTo(75f));

            enemy.ReceiveHit(new AttackHit(10f, Vector2.zero, HitReaction.Stagger, 0.2f));
            float enemyHealth = enemy.Health;
            body.position = new Vector2(4f, body.position.y);
            Press(Key.J);
            yield return Until(() => combat.IsAttacking, "Attack did not start.");
            Defeat(defense);
            Defeat(defense);

            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.Respawning));
            Assert.That(run.State.Lives, Is.EqualTo(2));
            Assert.That(defeatCount, Is.EqualTo(1));
            Assert.That(defense.Health, Is.Zero);
            Assert.That(combat.IsAttacking, Is.False);
            Assert.That(motor.GetComponent<AttackHitbox>().IsActive, Is.False);
            Assert.That(motor.enabled, Is.False);

            var cinematic = motor.GetComponent<LuffyGameOverSequence>();
            var fade = motor.GetComponent<DeathScreenFade>();
            Assert.That(cinematic.Starts, Is.EqualTo(1));
            Press(Key.R);
            yield return Until(() => IsPlaying("DeathHit"), "The impact pose was not shown.");
            yield return Until(() => IsPlaying("DeathFall"), "The fall pose was not shown.");
            yield return Until(() => cinematic.Stage == DeathStage.Hold && IsPlaying("DeathIdle"), "The body did not reach its rest pose.");
            float held = Time.time;
            yield return Until(() => cinematic.Stage == DeathStage.FadeOut && fade.Opacity > 0f,
                "The temporary fade-out never started.");
            Assert.That(Time.time - held, Is.GreaterThanOrEqualTo(0.90f));
            Assert.That(motor.enabled, Is.False);
            yield return Until(() => cinematic.Stage == DeathStage.RespawnSupport, "The spawn was not covered.");
            Assert.That(fade.Opacity, Is.EqualTo(1f));
            yield return Until(() => cinematic.Stage == DeathStage.Reveal && IsPlaying("Respawn"), "There was no reveal after spawn.");
            Assert.That(motor.GetComponent<LuffyGroundCheck>().HasSupport(), Is.True);
            Assert.That(sprite.sprite.name, Does.StartWith("Luffy_Respawn_"));
            Assert.That(motor.enabled, Is.False);
            Assert.That(defense.Health, Is.EqualTo(100f));
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            Assert.That(defense.CanReceiveDamage, Is.False);
            Assert.That(fade.Opacity, Is.GreaterThan(0.5f));
            yield return Until(() => run.State.Phase == RunPhase.Playing, "Luffy did not respawn.");
            Assert.That(cinematic.Starts, Is.EqualTo(1));
            Assert.That(fade.Opacity, Is.Zero);
            Assert.That(motor != null && defense != null && enemy != null, Is.True);
            Assert.That(respawnPosition, Is.EqualTo(bounds.SpawnPosition));
            Assert.That(respawnVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(defense.Health, Is.EqualTo(100f));
            Assert.That(defense.Stamina, Is.EqualTo(100f));
            Assert.That(enemy.Health, Is.EqualTo(enemyHealth));
            Assert.That(run.Progress.TryGetEnemy(enemy.ProgressId, out var savedEnemy), Is.True);
            Assert.That(savedEnemy.Health, Is.EqualTo(enemyHealth));
            Assert.That(Camera.main.WorldToViewportPoint(body.position).x, Is.InRange(0f, 1f));

            Assert.That(defense.IsInvulnerable, Is.True);
            Defeat(defense);
            Assert.That(defense.Health, Is.EqualTo(100f));
            Assert.That(run.State.Lives, Is.EqualTo(2));
            Press();
            yield return Until(() => motor.IsGrounded && !keyboard.jKey.isPressed,
                "Luffy did not regain support or release the attack key.");
            var input = motor.GetComponent<LuffyAttackInput>();
            bool pressed = false;
            bool startedDuringProtection = false;
            input.Pressed += _ => pressed = true;
            combat.AttackStarted += (_, _) => startedDuringProtection = defense.IsInvulnerable;
            Press(Key.J);
            yield return Until(() => pressed, "The simulated keyboard did not deliver J after respawn.");
            yield return Until(() => startedDuringProtection,
                $"The attack did not start during protection. Combat enabled={combat.enabled}, motor enabled={motor.enabled}.");
            yield return Until(() => !defense.IsInvulnerable, "Protection did not expire.");
            defense.ReceiveHit(new AttackHit(1f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(defense.Health, Is.EqualTo(99f));
        }

        [UnityTest]
        public IEnumerator LifeLossPreservesDefeatedPirateEncounterAndBothItemStates()
        {
            const string initialItem = "prototype.start.token";
            var run = motor.GetComponent<PrototypeRun>();
            var defense = motor.GetComponent<LuffyDefense>();
            var enemy = PrimarySwordsman();
            string enemyId = enemy.ProgressId;
            body.position = new Vector2(0.5f, body.position.y);
            yield return Until(() => run.Progress.TryGetItem(initialItem, out var token) && token.Collected,
                "The initial token was not collected.");
            foreach (var pirate in Swordsmen())
                pirate.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            yield return Until(() => run.Progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out _),
                "The defeated encounter did not drop a token.");
            var drop = Object.FindAnyObjectByType<RunPickup>();
            Assert.That(drop.ItemId, Is.EqualTo(PrototypeEncounterProgress.DeckDrop));

            Defeat(defense);
            yield return Until(() => run.State.Phase == RunPhase.Playing, "Luffy did not respawn.");
            yield return Until(() => enemy == null, "The defeated enemy did not disappear.");
            Assert.That(run.Progress.TryGetEnemy(enemyId, out var record), Is.True);
            Assert.That(record.State, Is.EqualTo(EnemySpawnState.Defeated));
            Assert.That(run.Progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave), Is.True);
            Assert.That(run.Progress.IsZoneComplete(PrototypeEncounterProgress.DeckZone), Is.True);
            Assert.That(run.Progress.TryGetItem(initialItem, out var picked) && picked.Collected, Is.True);
            Assert.That(run.Progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out var available), Is.True);
            Assert.That(available.Dropped && !available.Collected, Is.True);
            Assert.That(Swordsmen(), Is.Empty);

            Object.Instantiate(drop.gameObject);
            yield return null;
            yield return null;
            Assert.That(Object.FindObjectsByType<RunPickup>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(drop != null, Is.True);
        }

        [UnityTest]
        public IEnumerator ThirdDefeatPlaysOneCinematicAndOnlyThenAllowsFullRestart()
        {
            var coby = Object.FindAnyObjectByType<CobyObserver>();

            var run = motor.GetComponent<PrototypeRun>();
            var defense = motor.GetComponent<LuffyDefense>();
            var cinematic = motor.GetComponent<LuffyGameOverSequence>();
            var combat = motor.GetComponent<LuffyCombat>();
            var enemy = PrimarySwordsman();
            string enemyId = enemy.ProgressId;
            enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));

            var gunner = Object.FindAnyObjectByType<PirateGunner>();
            string gunnerId = gunner.ProgressId;
            var gunnerBody = gunner.GetComponent<Rigidbody2D>();
            Vector2 gunnerSpawn = gunnerBody.position;
            gunner.ReceiveHit(new AttackHit(9f, Vector2.zero, HitReaction.Stagger, 0.1f));
            gunnerBody.position += Vector2.right;
            var brawler = Brawler();
            string brawlerId = brawler.ProgressId;
            var brawlerBody = brawler.GetComponent<Rigidbody2D>();
            Vector2 brawlerSpawn = brawlerBody.position;
            brawler.ReceiveHit(new AttackHit(20f, Vector2.zero, HitReaction.Stagger, 0.2f));
            brawlerBody.position += Vector2.left;

            var camera = Camera.main;
            float initialSize = camera.orthographicSize;
            var fade = motor.GetComponent<DeathScreenFade>();

            for (int i = 2; i >= 1; i--)
            {
                Defeat(defense);
                Assert.That(run.State.Lives, Is.EqualTo(i));
                Assert.That(cinematic.Starts, Is.EqualTo(3 - i));
                yield return Until(() => run.State.Phase == RunPhase.Playing, "An intermediate life did not respawn.");
                yield return Until(() => !defense.IsInvulnerable && motor.IsGrounded, "Respawn protection did not end.");
                Assert.That(Object.FindObjectsByType<CobyObserver>(FindObjectsSortMode.None), Is.EqualTo(new[] { coby }));
                if (i == 2)
                {
                    Assert.That(Object.FindAnyObjectByType<PirateGunner>(), Is.SameAs(gunner));
                    Assert.That(gunner.Health, Is.EqualTo(91f));
                    Assert.That(Vector2.Distance(gunnerBody.position, gunnerSpawn), Is.LessThan(0.08f));
                    gunner.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
                }
                else
                {
                    yield return Until(() => gunner == null, "The defeated gunner returned on life loss.");
                    Assert.That(run.Progress.TryGetEnemy(gunnerId, out var record) && record.State == EnemySpawnState.Defeated, Is.True);
                }
                Assert.That(Brawler(), Is.SameAs(brawler));
                Assert.That(brawler.Health, Is.EqualTo(i == 2 ? 300f : 285f));
                Assert.That(Vector2.Distance(brawlerBody.position, brawlerSpawn), Is.LessThan(0.08f));
                if (i == 2)
                    brawler.ReceiveHit(new AttackHit(15f, Vector2.zero, HitReaction.Stagger, 0f));
            }

            Defeat(defense);
            Defeat(defense);
            Assert.That(run.State.Lives, Is.Zero);
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.FinalDefeat));
            Assert.That(cinematic.Starts, Is.EqualTo(3));
            float x = body.position.x;
            Press(Key.R, Key.D, Key.Space, Key.LeftShift, Key.K);
            yield return new WaitForSeconds(0.2f);
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.FinalDefeat));
            Assert.That(body.position.x, Is.EqualTo(x).Within(0.01f));
            Assert.That(defense.IsGuarding || combat.IsAttacking, Is.False);
            Assert.That(enemy == null, Is.True);

            Press();
            yield return Until(() => cinematic.Stage == DeathStage.Hold && IsPlaying("DeathIdle"),
                "The final body did not settle.");
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.FinalDefeat));
            yield return Until(() => cinematic.Stage == DeathStage.FadeOut && fade.Opacity > 0f,
                "The final dimming was skipped.");
            Assert.That(run.State.Phase, Is.EqualTo(RunPhase.FinalDefeat));
            yield return Until(() => run.State.Phase == RunPhase.GameOver, "Game Over did not follow the cinematic.");
            Assert.That(cinematic.Starts, Is.EqualTo(3));
            Assert.That(fade.Opacity, Is.InRange(0.4f, 0.8f));
            Assert.That(camera.orthographicSize, Is.LessThan(initialSize - 0.2f));
            AssertCameraInsideWorld(camera);
            Assert.That(Vector3.Distance(sprite.transform.lossyScale, Vector3.one), Is.LessThan(0.001f));
            float lowest = float.PositiveInfinity;
            foreach (var vertex in sprite.sprite.vertices)
                lowest = Mathf.Min(lowest, sprite.transform.TransformPoint(sprite.flipX ? -vertex.x : vertex.x, vertex.y, 0f).y);
            Assert.That(lowest, Is.EqualTo(bodyCollider.bounds.min.y).Within(0.03f));
            Assert.That(defense.Health, Is.Zero);
            Assert.That(Quaternion.Angle(sprite.transform.localRotation, Quaternion.identity), Is.LessThan(0.1f));
            Assert.That(sprite.sprite.name, Does.StartWith("Luffy_DeathIdle_"));

            // The mechanics fixture is excluded from the build. R must load the real campaign entry.
            typeof(PrototypeRun).GetField("entry", System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.NonPublic).SetValue(run, "Assets/_Game/Scenes/PrototypeMovement.unity");
            Press(Key.R);
            yield return Until(() => run == null, "R did not recreate the scene.");
            var freshCoby = Object.FindObjectsByType<CobyObserver>(FindObjectsSortMode.None).Single();
            Assert.That(freshCoby.GetComponent<ObserverMotor>().Position.x, Is.LessThan(-8f));
            var freshRun = Object.FindAnyObjectByType<PrototypeRun>();
            var freshEnemy = PrimarySwordsman();
            Assert.That(freshRun.State.Lives, Is.EqualTo(3));
            Assert.That(freshRun.State.Phase, Is.EqualTo(RunPhase.Playing));
            Assert.That(freshRun.GetComponent<LuffyDefense>().Health, Is.EqualTo(100f));
            Assert.That(freshRun.GetComponent<LuffyDefense>().Stamina, Is.EqualTo(100f));
            Assert.That(freshEnemy.Health, Is.EqualTo(85f));
            Assert.That(Object.FindObjectsByType<PirateBrawler>(FindObjectsSortMode.None), Is.Empty);
            Assert.That(Object.FindObjectsByType<PirateGunner>(FindObjectsSortMode.None), Is.Empty);
            yield return Until(() => freshRun.Progress.TryGetEnemy(enemyId, out var record)
                && record.State == EnemySpawnState.Spawned, "Restored pirate was not registered.");
            Assert.That(freshRun.Progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave), Is.False);
            Assert.That(freshRun.Progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out _), Is.False);
            Assert.That(Swordsmen(), Has.Length.EqualTo(8));
            Assert.That(Swordsmen().All(pirate => pirate.Health == 85f), Is.True);
        }

        [UnityTest]
        public IEnumerator AirborneDefeatUsesDrawnFramesAndWaitsForContactBeforeLyingDown()
        {
            var sequence = motor.GetComponent<LuffyGameOverSequence>();
            var ground = motor.GetComponent<LuffyGroundCheck>();
            body.position += Vector2.up * 2.7f;
            body.linearVelocityY = 3f;
            Defeat(motor.GetComponent<LuffyDefense>());
            yield return Until(() => sequence.Stage == DeathStage.Fall && IsPlaying("DeathFall"),
                "Airborne death did not progress to the fall clip.");
            while (!ground.HasSupport())
            {
                Assert.That(sprite.sprite.name, Is.EqualTo("Luffy_DeathFall_01").Or.EqualTo("Luffy_DeathFall_02").Or.EqualTo("Luffy_DeathFall_03"));
                Assert.That(sequence.Stage, Is.EqualTo(DeathStage.Fall));
                yield return null;
            }
            yield return Until(() => sprite.sprite.name == "Luffy_DeathFall_05",
                "The contact frame was skipped after landing.");
            yield return Until(() => sequence.Stage == DeathStage.Hold, "The rest pose was not shown.");
            Assert.That(sprite.sprite.name, Does.StartWith("Luffy_DeathIdle_"));
            var restingPosition = body.position;
            yield return new WaitForSeconds(0.35f);
            Assert.That(Vector2.Distance(body.position, restingPosition), Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(sprite.transform.lossyScale, Vector3.one), Is.LessThan(0.001f));
        }

        [UnityTest]
        public IEnumerator BrawlerPunchesUseDistinctWindowsGuardAndNoFriendlyFire()
        {
            var defense = motor.GetComponent<LuffyDefense>();
            var enemy = Brawler();
            var hitbox = enemy.GetComponent<AttackHitbox>();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            encounter.transform.position = body.position;
            enemyBody.position = new Vector2(body.position.x + 0.92f, -0.12f);
            var ally = Swordsmen()[0];
            Press(Key.LeftShift);
            yield return Until(() => enemy.State == BrawlerState.AttackA, "PunchA did not start.");
            float started = Time.time;
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            foreach (var pirate in Swordsmen())
                Assert.That(pirate.State, Is.Not.EqualTo(SwordsmanState.Attack));
            ally.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 0.46f, -0.31f);
            float beforeA = defense.Health;

            yield return Until(() => hitbox.IsActive, "PunchA never opened its hitbox.");
            Assert.That(Time.time - started, Is.EqualTo(0.28f).Within(0.08f));
            yield return Until(() => enemy.State == BrawlerState.Recovery, "PunchA did not recover.");
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(defense.LastImpact, Is.EqualTo(DefenseImpact.Blocked));
            Assert.That(beforeA - defense.Health, Is.EqualTo(22.5f * 0.15f).Within(0.01f));
            Assert.That(ally.Health, Is.EqualTo(85f));

            // The mixed queue may grant the swordsman a turn while the brawler recovers.
            yield return Until(() => ally.GetComponent<SwordsmanSword>().AttacksStarted > 0,
                "The swordsman never received the next mixed turn.");
            ally.ReturnToEncounterStart();
            encounter.transform.position = body.position;
            yield return Until(() => enemy.State == BrawlerState.AttackB, "PunchB did not start.");
            started = Time.time;
            Assert.That(hitbox.IsActive, Is.False);
            float beforeB = defense.Health;
            float playerX = body.position.x;
            Press();
            yield return Until(() => hitbox.IsActive, "PunchB never opened its hitbox.");
            Assert.That(Time.time - started, Is.EqualTo(0.45f).Within(0.08f));
            yield return Until(() => enemy.State == BrawlerState.Recovery, "PunchB did not recover.");
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(beforeB - defense.Health, Is.EqualTo(27f).Within(0.01f));
            Assert.That(body.position.x, Is.LessThan(playerX - 0.5f));
        }

        [UnityTest]
        public IEnumerator BrawlerChasesAndLandsOnReachablePlatform()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var hull = enemy.GetComponent<BoxCollider2D>();
            foreach (var sword in Swordsmen())
                sword.gameObject.SetActive(false);

            body.position = new Vector2(12.9f, -0.31f);
            enemyBody.position = new Vector2(10.4f, -0.12f);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX > 1f,
                "The brawler did not pursue.");
            body.position = new Vector2(14.75f, 0.57f);
            yield return Until(() => enemy.State == BrawlerState.Jump && enemyBody.linearVelocityY > 0,
                "The brawler did not jump toward a reachable platform.");
            yield return Until(() => enemy.State == BrawlerState.Land && planner.HasLanded,
                "The brawler did not land.");
            Assert.That(hull.bounds.min.y, Is.EqualTo(-0.35f).Within(0.035f));
        }

        [UnityTest]
        public IEnumerator BrawlerStopsAtAnUnsupportedEdge()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            encounter.transform.position = new Vector3(7f, 0f);
            GameObject.Find("Central Deck").GetComponent<BoxCollider2D>().enabled = false;
            enemyBody.position = new Vector2(6.1f, -0.12f);
            body.position = new Vector2(9.5f, -0.31f);
            body.bodyType = RigidbodyType2D.Kinematic;
            yield return new WaitForSeconds(0.9f);
            Assert.That(enemy.GetComponent<SwordsmanMotor>().Supported, Is.True);
            Assert.That(enemyBody.position.x, Is.GreaterThan(6.2f).And.LessThan(7.5f));
            Assert.That(planner.JumpsStarted, Is.Zero);
        }

        [UnityTest]
        public IEnumerator BrawlerGetUpKeepsWorldSupportUntilIdle()
        {
            var enemy = Brawler();
            var visual = enemy.GetComponent<SpriteRenderer>();
            var hull = enemy.GetComponent<BoxCollider2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            yield return Until(() => planner.HasLanded, "Brawler never reached the deck.");
            Vector2 position = enemy.GetComponent<Rigidbody2D>().position;
            float floor = hull.bounds.min.y;
            enemy.ReceiveHit(new AttackHit(16f, Vector2.zero, HitReaction.Knockdown, 0.3f));
            yield return Until(() => enemy.State == BrawlerState.GetUp, "Brawler did not enter GetUp.");
            yield return Until(() => visual.sprite.name == "GetUp_02", "Brawler skipped the braced hands.");
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.GetUp));
            yield return Until(() => visual.sprite.name == "GetUp_06", "Brawler skipped the rise.");
            yield return Until(() => enemy.State == BrawlerState.Idle && visual.sprite.name.StartsWith("Idle_"),
                "GetUp did not return to combat idle.");
            Assert.That(hull.bounds.min.y, Is.EqualTo(floor).Within(0.01f));
            Assert.That(Vector2.Distance(enemy.GetComponent<Rigidbody2D>().position, position), Is.LessThan(0.01f));
            Assert.That(visual.transform.lossyScale, Is.EqualTo(Vector3.one));
        }

        [UnityTest]
        public IEnumerator BrawlerLethalHitPlaysFlinchAndFreezesTheLastDeathPose()
        {
            var enemy = Brawler();
            var visual = enemy.GetComponent<SpriteRenderer>();
            var animator = enemy.GetComponent<Animator>();
            var hitbox = enemy.GetComponent<AttackHitbox>();
            enemy.ReceiveHit(new AttackHit(8f, Vector2.zero, HitReaction.Stagger, 0.3f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Hit));
            yield return Until(() => visual.sprite.name == "Hit_01", "The ordinary hit was never shown.");
            enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Defeated));
            Assert.That(hitbox.IsActive || enemy.CanReceiveDamage, Is.False);
            yield return Until(() => visual.sprite.name == "Hit_05", "The lethal reaction was never shown.");
            yield return Until(() => visual.sprite.name == "GetUp_02", "The fall skipped the braced contact.");
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Defeated));
            yield return Until(() => visual.sprite.name == "Death_06" && animator.speed == 0f,
                "Dead idle did not hold the final painted pose.");
            yield return new WaitForSeconds(0.3f);
            Assert.That(visual.sprite.name, Is.EqualTo("Death_06"));
            Assert.That(visual.color.a, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator BrawlerDefeatedWhileProneStaysDown()
        {
            var enemy = Brawler();
            var visual = enemy.GetComponent<SpriteRenderer>();
            enemy.ReceiveHit(new AttackHit(16f, Vector2.zero, HitReaction.Knockdown, 0.3f));
            yield return Until(() => visual.sprite.name == "Knockdown_06", "The knockdown did not reach its prone pose.");
            enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Defeated));
            yield return Until(() => visual.sprite.name.StartsWith("Death_"), "No defeat pose was shown.");
            Assert.That(visual.sprite.name, Is.EqualTo("Death_05").Or.EqualTo("Death_06"));
            yield return new WaitForSeconds(0.45f);
            Assert.That(visual.sprite.name, Is.EqualTo("Death_06"));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Defeated));
        }

        [UnityTest]
        public IEnumerator BrawlerTakesDamageWhileDownAndSignalsDefeatBeforeFading()
        {
            var enemy = Brawler();
            var run = motor.GetComponent<PrototypeRun>();
            string id = enemy.ProgressId;
            var hitbox = enemy.GetComponent<AttackHitbox>();
            enemy.ReceiveHit(new AttackHit(16f, Vector2.right, HitReaction.Knockdown, 0.3f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Knockdown));
            Assert.That(hitbox.IsActive, Is.False);
            enemy.ReceiveHit(new AttackHit(12f, Vector2.zero, HitReaction.Stagger, 0.2f));
            Assert.That(enemy.Health, Is.EqualTo(292f));
            yield return Until(() => enemy.State == BrawlerState.GetUp, "The living brawler never got up.");

            int drops = 0;
            enemy.DefeatedOnGround += _ => drops++;
            var visual = enemy.GetComponent<SpriteRenderer>();
            enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Defeated));
            Assert.That(enemy.CanReceiveDamage || hitbox.IsActive, Is.False);
            yield return Until(() => drops == 1, "Grounded defeat never signaled.");
            float settled = Time.time;
            yield return Until(() => visual.color.a < 1f, "The defeated brawler did not fade.");
            Assert.That(Time.time - settled, Is.EqualTo(2f).Within(0.1f));
            yield return Until(() => enemy == null, "The defeated brawler did not disappear.");
            Assert.That(Time.time - settled, Is.EqualTo(2.5f).Within(0.1f));
            Assert.That(drops, Is.EqualTo(1));
            Assert.That(run.Progress.TryGetEnemy(id, out var record) && record.State == EnemySpawnState.Defeated, Is.True);
        }

        [UnityTest]
        public IEnumerator PlayerComboInterruptsTheBrawlerAndKnocksItDown()
        {
            var enemy = Brawler();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            encounter.transform.position = body.position;
            enemy.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 1.43f, -0.12f);
            yield return Until(() => enemy.State == BrawlerState.AttackB, "The brawler never prepared its punch.");

            Press(Key.J);
            yield return Until(() => enemy.Health == 312f, "Luffy's punch did not hit the brawler.");
            Assert.That(enemy.GetComponent<AttackHitbox>().IsActive, Is.False);
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.AttackB));
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            Assert.That(enemy.GetComponent<SpriteRenderer>().color.g, Is.LessThan(0.8f));
            Press(Key.K);
            yield return Until(() => enemy.Health == 300f, "Luffy's kick did not hit the brawler.");
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Hit));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            Press();
            var combat = motor.GetComponent<LuffyCombat>();
            yield return Until(() => !combat.IsAttacking, "The kick did not finish.");
            Press(Key.K);
            yield return Until(() => enemy.State == BrawlerState.Knockdown, "Luffy's sweep did not knock it down.");
            Assert.That(enemy.Health, Is.EqualTo(284f));
            yield return Until(() => enemy.State == BrawlerState.GetUp, "The swept pirate did not get up.");
        }

        [UnityTest]
        public IEnumerator BrawlerUsesRecoveryBeforeStartingTheNextAvailablePunch()
        {
            var enemy = Brawler();
            enemy.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 0.92f, -0.12f);
            Press(Key.LeftShift);

            yield return Until(() => enemy.State == BrawlerState.AttackA, "PunchA did not start on entering range.");
            Assert.That(enemy.AttacksStarted, Is.EqualTo(1));
            yield return Until(() => enemy.State == BrawlerState.Recovery, "PunchA did not recover.");
            float recovery = Time.time;
            yield return Until(() => enemy.State == BrawlerState.AttackB, "PunchB did not start after recovery.");
            Assert.That(Time.time - recovery, Is.EqualTo(0.34f).Within(0.06f));
            Assert.That(enemy.AttacksStarted, Is.EqualTo(2));

            yield return Until(() => enemy.State == BrawlerState.Recovery, "PunchB did not recover.");
            recovery = Time.time;
            yield return Until(() => enemy.State == BrawlerState.AttackA, "PunchA did not resume after PunchB.");
            Assert.That(Time.time - recovery, Is.EqualTo(0.53f).Within(0.06f));
            Assert.That(enemy.AttacksStarted, Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator BrawlerWindupResistanceIsSpentOnceAndNeverStopsAKnockdown()
        {
            var enemy = Brawler();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            var hitbox = enemy.GetComponent<AttackHitbox>();
            enemy.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 0.92f, -0.12f);
            yield return Until(() => enemy.State == BrawlerState.AttackA, "PunchA did not start.");
            var light = new AttackHit(8f, Vector2.zero, HitReaction.Stagger, 0.2f);

            enemy.ReceiveHit(light);
            Assert.That(enemy.Health, Is.EqualTo(312f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.AttackA));
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            enemy.ReceiveHit(light);
            Assert.That(enemy.Health, Is.EqualTo(304f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Hit));
            Assert.That(encounter.ActiveAttackers, Is.Zero);

            yield return Until(() => enemy.State == BrawlerState.AttackB, "The brawler never retried after the stagger.");
            enemy.ReceiveHit(new AttackHit(8f, Vector2.zero, HitReaction.Knockdown, 0.3f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Knockdown));
            Assert.That(enemy.Health, Is.EqualTo(296f));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            Assert.That(hitbox.IsActive, Is.False);
            yield return Until(() => enemy.State == BrawlerState.GetUp, "The brawler did not recover from the knockdown.");
        }

        [UnityTest]
        public IEnumerator ReflectedBulletCanDamageTheBrawler()
        {
            var enemy = Brawler();
            enemy.GetComponent<Rigidbody2D>().position = new Vector2(1.1f, -0.12f);
            Object.FindAnyObjectByType<TrainingTarget>().GetComponent<BoxCollider2D>().enabled = false;
            var shooter = Object.FindAnyObjectByType<TrainingPirate>();
            var defense = motor.GetComponent<LuffyDefense>();
            Press(Key.LeftShift);
            yield return Until(() => defense.IsGuarding, "The guard did not start.");
            var bullet = FireFromShooter();
            yield return Until(() => bullet != null && bullet.Team == CombatTeam.Player, "The shot did not reflect.");
            Assert.That(bullet.SelectedTarget, Is.SameAs(enemy));
            yield return Until(() => enemy.Health == 305f, "The reflected shot did not damage the brawler.");
            Assert.That(shooter.HitCount, Is.Zero);
        }


        [UnityTest]
        public IEnumerator BrawlerChainsBothTrialPlatformsFromItsSceneSpawnAndReturnsToTheDeck()
        {
            var enemy = Brawler();
            var hull = enemy.GetComponent<BoxCollider2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            yield return Until(() => planner.HasLanded, "The brawler spawned without support.");
            Assert.That(hull.bounds.min.y, Is.EqualTo(-1.15f).Within(0.035f));
            var deck = GameObject.Find("Far Deck").GetComponent<BoxCollider2D>();
            Assert.That(hull.Distance(deck).distance, Is.GreaterThanOrEqualTo(-0.01f));

            body.position = new Vector2(34.1f, 1.59f);
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y > -0.4f,
                "The brawler did not reach the first trial step.");
            Assert.That(hull.bounds.min.y, Is.EqualTo(-0.30f).Within(0.035f));
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y > 0.6f,
                "The brawler did not reach the upper trial step.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(2));
            float upperTargetX = enemy.transform.position.x < 34f ? 34.9f : 33.1f;
            body.position = new Vector2(upperTargetX, 1.59f);
            yield return Until(() => enemy.AttacksStarted > 0, "The brawler did not resume its pursuit after landing.");

            body.position = new Vector2(28.2f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y < 0f,
                "The brawler did not descend to the lower trial step.");
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y < -1f,
                "The brawler did not return to the trial deck.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(4));
        }

        [UnityTest]
        public IEnumerator BrawlerRecognizesTheBlockedPocketUnderTheOriginalUpperPlatform()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            enemyBody.position = new Vector2(21.1f, -0.12f);
            body.position = new Vector2(21.5f, 2.17f);
            yield return new WaitForSeconds(0.6f);
            body.position = new Vector2(20.3f, 2.17f);
            yield return new WaitForSeconds(0.6f);
            Assert.That(planner.JumpsStarted, Is.Zero);
            Assert.That(enemy.GetComponent<SwordsmanMotor>().Supported, Is.True);
            Assert.That(enemyBody.position.x, Is.EqualTo(21.1f).Within(0.06f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Idle));
        }

        [UnityTest]
        public IEnumerator BrawlerPursuesFromBothSidesAndKeepsFacingNearTheCenterAfterHit()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var visual = enemy.GetComponent<SpriteRenderer>();
            enemyBody.position = new Vector2(2f, -0.12f);
            body.position = new Vector2(4.7f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX > 0f && !visual.flipX,
                "The brawler did not pursue to its right.");

            body.position = new Vector2(-0.7f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX < 0f && visual.flipX,
                "The brawler did not resume the chase to its left.");

            enemy.ReceiveHit(new AttackHit(8f, Vector2.zero, HitReaction.Stagger, 0.3f));
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Hit));
            body.position = enemyBody.position + new Vector2(0.07f, -0.19f);
            yield return new WaitForSeconds(0.28f);
            Assert.That(visual.flipX, Is.True);
            body.position = new Vector2(4.7f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX > 0f && !visual.flipX,
                "The brawler did not reacquire the other side after taking damage.");
        }

        [UnityTest]
        public IEnumerator BrawlerAcquiresWithinItsRadiusOutsideTheSwordsmanActivationCircle()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            enemyBody.position = new Vector2(20.9f, 2.28f);
            body.position = new Vector2(23.4f, 2.17f);
            Assert.That(Object.FindAnyObjectByType<SwordsmanEncounter>().IsActiveFor(body.position), Is.False);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX > 0f,
                "The swordsman activation radius clipped the brawler's local detection.");
        }

        [UnityTest]
        public IEnumerator BrawlerWalksOutFromUnderAnOverhangAndJumpsToLuffy()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var hull = enemy.GetComponent<BoxCollider2D>();
            CreateBrawlerTestPlatform(new Vector2(2f, 1.13f), new Vector2(1.85f, 0.24f));
            CreateBrawlerTestPlatform(new Vector2(5.5f, -0.42f), new Vector2(1.9f, 0.14f));
            enemyBody.position = new Vector2(2f, -0.12f);
            body.position = new Vector2(2f, 2.20f);
            yield return Until(() => enemy.State == BrawlerState.Chase && Mathf.Abs(enemyBody.position.x - 2f) > 0.5f,
                "The brawler did not seek a takeoff point beside the solid platform.");
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y > 1.2f,
                "The brawler did not land on Luffy's platform.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator BrawlerFollowsToALowerSurfaceThenStopsAtAnImpossiblePlatform()
        {
            var enemy = Brawler();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var hull = enemy.GetComponent<BoxCollider2D>();
            CreateBrawlerTestPlatform(new Vector2(1.5f, -0.42f), new Vector2(2f, 0.14f));
            enemyBody.position = new Vector2(1.5f, 0.68f);
            body.position = new Vector2(4.5f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Land && hull.bounds.min.y < -1f,
                "The brawler did not follow Luffy down.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));

            float x = enemyBody.position.x;
            CreateBrawlerTestPlatform(new Vector2(x, 2.1f), new Vector2(2f, 0.2f));
            body.position = new Vector2(x, 3.15f);
            yield return new WaitForSeconds(0.8f);
            Assert.That(enemy.State, Is.EqualTo(BrawlerState.Idle));
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            Assert.That(enemy.GetComponent<SwordsmanMotor>().Supported, Is.True);
            Assert.That(enemyBody.position.x, Is.EqualTo(x).Within(0.06f));

            body.position = new Vector2(x + 2f, -0.31f);
            yield return Until(() => enemy.State == BrawlerState.Chase && enemyBody.linearVelocityX > 0f,
                "The brawler stayed blocked after Luffy returned to the same level.");
        }

        private static void CreateBrawlerTestPlatform(Vector2 center, Vector2 size)
        {
            var platform = new GameObject("Brawler navigation test platform");
            platform.transform.position = center;
            platform.AddComponent<BoxCollider2D>().size = size;
        }


        [UnityTest]
        public IEnumerator GunnerAimsThenFiresOneBulletAndReloads()
        {
            var gunner = PlaceGunner(3.2f);
            var defense = motor.GetComponent<LuffyDefense>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            yield return Until(() => gunner.State == GunnerState.Aim, "Gunner did not acquire Luffy to its left.");
            int reflectionEvents = 0;
            defense.BulletReflected += () => reflectionEvents++;
            Assert.That(gunner.Facing, Is.EqualTo(-1));
            float aim = Time.time;
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            yield return Until(() => gunner.State == GunnerState.Shoot, "Gunner did not finish aiming.");
            Assert.That(Time.time - aim, Is.EqualTo(0.45f).Within(0.06f));
            yield return Until(() => gunner.ShotsFired == 1, "No bullet was fired.");
            var bullet = Object.FindAnyObjectByType<CombatProjectile>();
            Assert.That(bullet, Is.Not.Null);
            Assert.That(bullet.Owner, Is.SameAs(gunner));
            Assert.That(bullet.Team, Is.EqualTo(CombatTeam.Pirate));
            Assert.That(Vector2.Distance(bullet.transform.position, gunner.MuzzlePosition), Is.LessThan(0.30f));
            Assert.That(gunner.MuzzlePosition.x, Is.LessThan(gunner.transform.position.x));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            yield return Until(() => gunner.State == GunnerState.Reload, "Gunner never reloaded.");
            float reload = Time.time;
            yield return Until(() => defense.Health == 88f, "The first bullet did not deal 12 HP.");
            Assert.That(gunner.ShotsFired, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<CombatProjectile>(FindObjectsSortMode.None), Is.Empty);
            yield return Until(() => gunner.State == GunnerState.Aim, "Gunner did not aim after reloading.");
            Assert.That(Time.time - reload, Is.EqualTo(1.50f).Within(0.06f));
            Assert.That(defense.Health, Is.EqualTo(88f));
            Assert.That(reflectionEvents, Is.Zero);
        }

        [UnityTest]
        public IEnumerator GunnerRepositionsAndAcquiresLuffyOnItsOtherSide()
        {
            var gunner = PlaceGunner(1.4f);
            var enemyBody = gunner.GetComponent<Rigidbody2D>();
            float start = enemyBody.position.x;
            yield return Until(() => gunner.State == GunnerState.Reposition && enemyBody.position.x > start + 0.12f,
                "The gunner did not retreat.");
            body.position = enemyBody.position + new Vector2(3.2f, 0.03f);
            yield return Until(() => gunner.State == GunnerState.Aim && gunner.Facing == 1,
                "The gunner did not acquire Luffy on its right.");
            Assert.That(gunner.MuzzlePosition.x, Is.GreaterThan(enemyBody.position.x));
        }

        [UnityTest]
        public IEnumerator GunnerCannotShootThroughTerrainOrWalkOffTheDeck()
        {
            var gunner = PlaceGunner(3.2f);
            var wall = new GameObject("Gunner shot blocker");
            wall.transform.position = body.position + Vector2.right * 1.5f;
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.20f, 4f);
            yield return new WaitForSeconds(0.9f);
            Assert.That(gunner.ShotsFired, Is.Zero);

            Object.Destroy(wall);
            GameObject.Find("Central Deck").GetComponent<BoxCollider2D>().enabled = false;
            var enemyBody = gunner.GetComponent<Rigidbody2D>();
            enemyBody.position = new Vector2(7.3f, -0.34f);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.position = new Vector2(10.8f, -0.31f);
            yield return new WaitForSeconds(0.8f);
            Assert.That(gunner.GetComponent<SwordsmanMotor>().Supported, Is.True);
            Assert.That(enemyBody.position.x, Is.LessThan(7.8f));
        }

        [UnityTest]
        public IEnumerator GunnerCanJumpToAReachablePlatformInsideItsZone()
        {
            var gunner = Object.FindAnyObjectByType<PirateGunner>();
            var planner = gunner.GetComponent<SwordsmanJumpPlanner>();
            CreateBrawlerTestPlatform(new Vector2(-4.4f, -0.465f), new Vector2(1.9f, 0.23f));
            body.position = new Vector2(-4.1f, 0.58f);
            yield return Until(() => gunner.State == GunnerState.Jump, "Gunner never jumped to the lower platform.");
            yield return Until(() => gunner.State == GunnerState.Land, "Gunner never landed on the lower platform.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            Assert.That(gunner.GetComponent<BoxCollider2D>().bounds.min.y, Is.EqualTo(-0.35f).Within(0.04f));
        }

        [UnityTest]
        public IEnumerator GunnerBulletCanReflectBackIntoItsOwner()
        {
            var gunner = PlaceGunner(3.2f);
            var defense = motor.GetComponent<LuffyDefense>();
            Object.FindAnyObjectByType<TrainingTarget>().GetComponent<BoxCollider2D>().enabled = false;
            int reflected = 0;
            defense.BulletReflected += () => reflected++;
            Vector2 before = body.position;
            Press(Key.LeftShift);
            yield return Until(() => gunner.Health == 88f, "The reflected bullet did not hit its owner.");
            Assert.That(defense.ReflectionSequence, Is.EqualTo(1));
            Assert.That(reflected, Is.EqualTo(1));
            Assert.That(defense.ReflectionVisualDuration, Is.EqualTo(0.26f));
            Assert.That(Vector2.Distance(body.position, before), Is.LessThan(0.02f));
            Assert.That(defense.Health, Is.EqualTo(100f));
            yield return null;
            Assert.That(gunner.Health, Is.EqualTo(88f));
        }

        [UnityTest]
        public IEnumerator GunnerBulletIgnoresPiratesUntilLuffyReflectsIt()
        {
            var gunner = PlaceGunner(3.2f);
            var defense = motor.GetComponent<LuffyDefense>();
            var ally = Object.FindAnyObjectByType<TrainingTarget>();
            ally.transform.position = body.position + Vector2.right * 1.4f;
            Press(Key.LeftShift);
            yield return Until(() => gunner.ShotsFired == 1, "Gunner did not shoot through its ally.");
            Assert.That(ally.HitCount, Is.Zero);
            yield return Until(() => ally.HitCount == 1, "The reflected bullet did not hit the nearer pirate.");
            Assert.That(defense.ReflectionSequence, Is.EqualTo(1));
            Assert.That(defense.Health, Is.EqualTo(100f));
            Assert.That(gunner.Health, Is.EqualTo(100f));
            yield return new WaitForSeconds(0.2f);
            Assert.That(ally.HitCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator GunnerDropsItsTurnOnKnockdownAndNeverFiresAfterDefeat()
        {
            var gunner = PlaceGunner(3.2f);
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            encounter.transform.position = body.position;
            yield return Until(() => gunner.State == GunnerState.Aim, "The gunner never aimed.");
            var swordsman = PrimarySwordsman();
            swordsman.GetComponent<Rigidbody2D>().position = body.position + new Vector2(0.87f, 0.02f);
            gunner.ReceiveHit(new AttackHit(16f, Vector2.zero, HitReaction.Knockdown, 0.3f));
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Knockdown));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            yield return Until(() => swordsman.State == SwordsmanState.Attack, "The waiting swordsman did not get the turn.");
            Assert.That(gunner.ShotsFired, Is.Zero);
            yield return Until(() => gunner.State == GunnerState.GetUp, "The gunner did not get up.");

            int defeatSignals = 0;
            gunner.DefeatedOnGround += _ => defeatSignals++;
            gunner.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Defeated));
            yield return Until(() => defeatSignals == 1, "Defeat did not signal after grounding.");
            var renderer = gunner.GetComponent<SpriteRenderer>();
            float grounded = Time.time;
            yield return Until(() => renderer.color.a < 1f, "Defeat did not fade.");
            Assert.That(Time.time - grounded, Is.EqualTo(2f).Within(0.08f));
            yield return Until(() => gunner == null, "The defeated gunner did not disappear.");
            Assert.That(Time.time - grounded, Is.EqualTo(2.5f).Within(0.08f));
            Assert.That(defeatSignals, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator GunnerTakesDamageFromLuffysThreeStrikeSweep()
        {
            var gunner = PlaceGunner(0.65f);
            var wall = new GameObject("Gunner melee test boundary");
            wall.transform.position = body.position + Vector2.right * 1.20f;
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.20f, 3f);
            yield return PlayThreeAttackInputs(Key.J, Key.K, Key.K);
            yield return Until(() => gunner.State == GunnerState.Knockdown, "Sweep did not knock down the gunner.");
            Assert.That(gunner.Health, Is.EqualTo(64f));
            yield return Until(() => gunner.State == GunnerState.GetUp, "Gunner did not recover after the sweep.");
            yield return Until(() => gunner.State != GunnerState.GetUp, "Gunner did not finish getting up.");
            gunner.ReceiveHit(new AttackHit(1f, Vector2.zero, HitReaction.Stagger, 0.2f, HitDelivery.ElasticAirKick));
            Assert.That(gunner.Health, Is.EqualTo(63f));
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Knockdown));
        }

        [UnityTest]
        public IEnumerator GunnerLongShotTelegraphsOffscreenAndCrossesTheWestDeck()
        {
            var gunner = Object.FindAnyObjectByType<PirateGunner>();
            foreach (var swordsman in Swordsmen())
                swordsman.gameObject.SetActive(false);
            var presentation = gunner.GetComponent<GunnerPresentation>();
            var defense = motor.GetComponent<LuffyDefense>();
            var camera = Camera.main;
            camera.GetComponent<Game.Cameras.FollowCamera2D>().enabled = false;
            camera.aspect = 16f / 9f;
            var view = camera.transform.position;
            camera.transform.position = new Vector3(-6f, view.y, view.z);
            body.position = new Vector2(-4f, -0.31f);
            yield return Until(() => gunner.State == GunnerState.Aim, "The west encounter did not engage.");
            Assert.That(presentation.ShowsOffscreenWarning, Is.False);
            gunner.ReceiveHit(new AttackHit(1f, Vector2.zero, HitReaction.Stagger, 0.1f));

            body.position = new Vector2(7.4f, -0.31f);
            camera.transform.position = new Vector3(7.4f, view.y, view.z);
            yield return Until(() => presentation.ShowsOffscreenWarning, "The distant shot was not telegraphed.");
            Assert.That(gunner.ShotsFired, Is.Zero);
            float warned = Time.time;
            yield return Until(() => gunner.ShotsFired == 1, "The pistolero did not fire across the west deck.");
            Assert.That(Time.time - warned, Is.GreaterThanOrEqualTo(0.43f));
            yield return Until(() => defense.Health == 88f, "The longer shot did not reach Luffy.");
            Assert.That(gunner.ShotsFired, Is.EqualTo(1));
            Assert.That(presentation.ShowsOffscreenWarning, Is.False);
        }

        [UnityTest]
        public IEnumerator GunnerBulletExpiresAtItsConfiguredDistanceWithoutHitting()
        {
            var gunner = PlaceGunner(4.2f);
            yield return Until(() => gunner.ShotsFired == 1, "The gunner did not fire the range test bullet.");
            var bullet = Object.FindAnyObjectByType<CombatProjectile>();
            Assert.That(bullet, Is.Not.Null);
            Vector2 origin = gunner.MuzzlePosition;
            body.bodyType = RigidbodyType2D.Kinematic;
            body.position += Vector2.up * 4f;
            float lastDistance = 0f;
            float deadline = Time.time + 2f;
            while (bullet != null && !bullet.Consumed && Time.time < deadline)
            {
                lastDistance = Vector2.Distance(origin, bullet.transform.position);
                yield return new WaitForFixedUpdate();
            }

            Assert.That(bullet == null || bullet.Consumed, Is.True);
            Assert.That(lastDistance, Is.EqualTo(17.5f).Within(0.55f));
            Assert.That(motor.GetComponent<LuffyDefense>().Health, Is.EqualTo(100f));
        }

        [UnityTest]
        public IEnumerator GunnerUsesAnElevatedEscapeWhenItsRetreatPathIsBlocked()
        {
            var gunner = PlaceGunner(1.2f);
            float edge = body.position.x + 2.1f;
            CreateBrawlerTestPlatform(new Vector2(edge + 0.9f, -0.465f), new Vector2(1.8f, 0.23f));
            var planner = gunner.GetComponent<SwordsmanJumpPlanner>();
            yield return Until(() => gunner.State == GunnerState.Jump, "The gunner did not look for an escape above the obstacle.");
            yield return Until(() => gunner.State == GunnerState.Land, "The gunner did not land.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            Assert.That(gunner.GetComponent<BoxCollider2D>().bounds.min.y, Is.EqualTo(-0.35f).Within(0.035f));
            Assert.That(gunner.ShotsFired, Is.Zero);
            body.position = new Vector2(-4.5f, -0.31f);
            yield return Until(() => gunner.ShotsFired == 1, "The gunner did not resume shooting from the elevated position.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            Assert.That(gunner.GetComponent<BoxCollider2D>().bounds.min.y, Is.EqualTo(-0.35f).Within(0.035f));
        }

        [UnityTest]
        public IEnumerator CorneredGunnerBashesOnceThenReturnsToShooting()
        {
            var gunner = PlaceGunner(0.7f);
            var wall = CreateGunBashBoundary(1.14f);
            var defense = motor.GetComponent<LuffyDefense>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            var hitbox = gunner.GetComponent<AttackHitbox>();
            var renderer = gunner.GetComponent<SpriteRenderer>();
            yield return Until(() => gunner.State == GunnerState.GunBash, "Gunner did not start its bash.");
            float start = Time.fixedTime;
            var origin = gunner.GetComponent<Rigidbody2D>().position;
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            Assert.That(renderer.flipX, Is.True);
            Assert.That(renderer.sprite.name, Is.EqualTo("GunBash_01"));
            Assert.That(hitbox.IsActive, Is.False);
            Assert.That(defense.Health, Is.EqualTo(100f));

            yield return Until(() => hitbox.IsActive, "The bash did not become active.");
            Assert.That(Time.fixedTime - start, Is.EqualTo(0.25f).Within(0.06f));
            Assert.That(renderer.sprite.name, Is.EqualTo("GunBash_04"));
            Assert.That(defense.Health, Is.EqualTo(93f));
            yield return Until(() => !hitbox.IsActive, "The bash never ended.");
            Assert.That(renderer.sprite.name, Is.EqualTo("GunBash_05"));
            Assert.That(encounter.ActiveAttackers, Is.EqualTo(1));
            Assert.That(gunner.ShotsFired, Is.Zero);
            Assert.That(gunner.transform.localScale, Is.EqualTo(Vector3.one));
            Assert.That(gunner.GetComponent<Rigidbody2D>().position.x, Is.EqualTo(origin.x).Within(0.015f));
            Assert.That(defense.Health, Is.EqualTo(93f));

            Object.Destroy(wall);
            body.position += Vector2.right * 4.5f;
            yield return Until(() => gunner.State != GunnerState.GunBash, "Recovery did not finish.");
            Assert.That(Time.fixedTime - start, Is.EqualTo(0.99f).Within(0.06f));
            Assert.That(renderer.sprite.name, Does.Not.StartWith("GunBash_"));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            yield return Until(() => gunner.ShotsFired == 1, "Gunner did not resume shooting.");
        }

        [UnityTest]
        public IEnumerator GunBashRespectsFrontalGuardAndReleasesTheTurnWhenInterrupted()
        {
            var gunner = PlaceGunner(0.7f);
            CreateGunBashBoundary(1.14f);
            var defense = motor.GetComponent<LuffyDefense>();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            var hitbox = gunner.GetComponent<AttackHitbox>();
            var renderer = gunner.GetComponent<SpriteRenderer>();
            Press(Key.LeftShift);
            yield return Until(() => hitbox.IsActive, "Gunner did not attack the guarding player.");
            Assert.That(defense.LastImpact, Is.EqualTo(DefenseImpact.Blocked));
            Assert.That(defense.LastDamage, Is.LessThan(7f));
            gunner.ReceiveHit(new AttackHit(1f, Vector2.zero, HitReaction.Knockdown, 0.25f));
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Knockdown));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            Assert.That(hitbox.IsActive, Is.False);
            yield return Until(() => gunner.State == GunnerState.GunBash, "Gunner did not reevaluate after getting up.");
            gunner.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Defeated));
            Assert.That(encounter.ActiveAttackers, Is.Zero);
            Assert.That(hitbox.IsActive, Is.False);
        }

        [UnityTest]
        public IEnumerator GunnerRetreatsWhenSafeAndAvoidsGunBashOutsideRange()
        {
            var gunner = PlaceGunner(0.7f);
            yield return Until(() => gunner.State == GunnerState.Reposition, "Gunner did not favor a safe retreat.");

            var wall = CreateGunBashBoundary(1.82f);
            gunner.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 1.38f, -0.34f);
            yield return new WaitForSeconds(0.35f);
            Assert.That(gunner.State, Is.Not.EqualTo(GunnerState.GunBash));
            Object.Destroy(wall);
        }

        [UnityTest]
        public IEnumerator GunBashUsesTheUnflippedFullBodyFramesWhenFacingRight()
        {
            var gunner = PlaceGunner(-0.7f);
            var wall = CreateGunBashBoundary(-1.14f);
            var renderer = gunner.GetComponent<SpriteRenderer>();
            var hitbox = gunner.GetComponent<AttackHitbox>();
            yield return Until(() => hitbox.IsActive, "The right-facing bash did not connect.");
            Assert.That(gunner.Facing, Is.EqualTo(1));
            Assert.That(renderer.flipX, Is.False);
            Assert.That(renderer.sprite.name, Is.EqualTo("GunBash_04"));
            Assert.That(gunner.transform.Find("Knife"), Is.Null);
            Assert.That(gunner.transform.Find("Knife Slash"), Is.Null);
            Object.Destroy(wall);
        }

        private GameObject CreateGunBashBoundary(float offset)
        {
            var wall = new GameObject("GunBash test boundary");
            wall.transform.position = body.position + Vector2.right * offset;
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.20f, 3f);
            return wall;
        }

        [UnityTest]
        public IEnumerator LuffyWalksThroughGunnerWithoutMovingItsDynamicBody()
        {
            var gunner = PlaceGunner(1.05f);
            var enemyBody = gunner.GetComponent<Rigidbody2D>();
            var hull = gunner.GetComponent<BoxCollider2D>();
            var enemyMotor = gunner.GetComponent<SwordsmanMotor>();
            Assert.That(Physics2D.GetIgnoreCollision(bodyCollider, hull), Is.True);
            var floor = GameObject.Find("Prototype Floor").GetComponent<BoxCollider2D>();
            Assert.That(Physics2D.GetIgnoreCollision(hull, floor), Is.False);
            gunner.enabled = false;
            yield return Until(() => enemyMotor.Supported, "The gunner did not reach the deck.");
            float gunnerX = enemyBody.position.x;

            Press(Key.D);
            yield return Until(() => body.position.x > gunnerX + 0.68f, "Luffy could not pass through the gunner.");
            Press();
            Assert.That(enemyBody.position.x, Is.EqualTo(gunnerX).Within(0.015f));
            Assert.That(enemyBody.linearVelocityX, Is.EqualTo(0f).Within(0.01f));
            Assert.That(enemyMotor.Supported, Is.True);
        }

        [UnityTest]
        public IEnumerator GunnerStillTakesDamageAndMovesWhenACombatHitPushesIt()
        {
            var gunner = PlaceGunner(0.65f);
            var enemyBody = gunner.GetComponent<Rigidbody2D>();
            var enemyMotor = gunner.GetComponent<SwordsmanMotor>();
            Press(Key.J);
            yield return Until(() => gunner.Health == 92f, "J did not reach the gunner through the ignored body pair.");
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Hit));

            gunner.ReceiveHit(new AttackHit(20f, Vector2.right * 0.65f, HitReaction.Knockdown, 0.25f));
            float atImpact = enemyBody.position.x;
            Assert.That(gunner.Health, Is.EqualTo(72f));
            yield return Until(() => enemyBody.position.x > atImpact + 0.15f, "The combat hit did not push the gunner.");
            Assert.That(gunner.State, Is.EqualTo(GunnerState.Knockdown));
            Assert.That(enemyMotor.Supported, Is.True);
        }

        [UnityTest]
        public IEnumerator GunnerGroundedClipsKeepTheBodyAndSpriteAtUnitScale()
        {
            var gunner = PlaceGunner(1.2f);
            var sprite = gunner.GetComponent<SpriteRenderer>();
            var hull = gunner.GetComponent<BoxCollider2D>();
            var enemyMotor = gunner.GetComponent<SwordsmanMotor>();
            yield return Until(() => gunner.State == GunnerState.Reposition && sprite.sprite.name.StartsWith("Walk_"),
                "The retreat did not show Walk.");
            float floor = hull.bounds.min.y;
            yield return Until(() => gunner.State == GunnerState.Aim && sprite.sprite.name.StartsWith("Aim_"),
                "Walk did not hand off to Aim.");

            gunner.ReceiveHit(new AttackHit(8f, Vector2.zero, HitReaction.Stagger, 0.25f));
            yield return Until(() => sprite.sprite.name == "Death_01", "The reaction did not show its drawn flinch.");
            gunner.ReceiveHit(new AttackHit(8f, Vector2.zero, HitReaction.Knockdown, 0.25f));
            yield return Until(() => sprite.sprite.name == "Knockdown_04", "The pistolero did not reach its prone drawing.");
            yield return Until(() => gunner.State == GunnerState.GetUp && sprite.sprite.name == "Knockdown_04",
                "GetUp did not start from the same prone drawing.");
            yield return Until(() => sprite.sprite.name == "Idle_01", "The pistolero did not recover its standing silhouette.");
            Assert.That(sprite.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(hull.bounds.min.y, Is.EqualTo(floor).Within(0.015f));
            Assert.That(enemyMotor.Supported, Is.True);

            gunner.ReceiveHit(new AttackHit(200f, Vector2.zero, HitReaction.Stagger, 0f));
            yield return Until(() => sprite.sprite.name == "Death_01", "Defeat did not begin with the matching hit pose.");
            yield return Until(() => sprite.sprite.name == "Knockdown_04", "Defeat did not settle in the shared prone pose.");
            Assert.That(sprite.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(hull.bounds.min.y, Is.EqualTo(floor).Within(0.015f));
        }

        private PirateGunner PlaceGunner(float offset)
        {
            var gunner = Object.FindAnyObjectByType<PirateGunner>();
            gunner.GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + offset, -0.34f);
            return gunner;
        }

        private static PirateBrawler Brawler() => Object.FindAnyObjectByType<PirateBrawler>();


        private static void Defeat(LuffyDefense defense) =>
            defense.ReceiveHit(new AttackHit(300f, Vector2.zero, HitReaction.Stagger, 0f));
        [UnityTest]
        public IEnumerator SwordsmanJumpsToReachablePlatformThenAttacks()
        {
            var enemy = PrimarySwordsman();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var enemyBody = enemy.GetComponent<Rigidbody2D>();
            var enemyHull = enemy.GetComponent<BoxCollider2D>();
            body.position = new Vector2(14.75f, 0.57f);
            yield return Until(() => enemy.State == SwordsmanState.Jump && enemyBody.linearVelocityY > 0f,
                "The pirate did not launch toward the platform.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            yield return Until(() => planner.HasLanded && enemyHull.bounds.min.y > -0.42f,
                "The pirate did not land on the lower platform.");
            yield return Until(() => enemy.State == SwordsmanState.Attack, "The pirate did not resume attacking.");
            Assert.That(planner.JumpsStarted, Is.EqualTo(1));
            Assert.That(enemy.transform.lossyScale, Is.EqualTo(Vector3.one));
            Assert.That(enemyHull.bounds.min.y, Is.EqualTo(-0.35f).Within(0.035f));
        }

        [UnityTest]
        public IEnumerator SwordsmanRejectsAnArcObstructedByATallWall()
        {
            var enemy = PrimarySwordsman();
            var planner = enemy.GetComponent<SwordsmanJumpPlanner>();
            var wall = new GameObject("Arc blocker");
            wall.transform.position = new Vector3(12.45f, 0.7f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(0.14f, 4.4f);
            body.position = new Vector2(14.75f, 0.57f);
            yield return new WaitForSeconds(0.8f);
            Assert.That(planner.JumpsStarted, Is.Zero);
            Assert.That(enemy.transform.position.x, Is.LessThan(12.45f));
        }

        [UnityTest]
        public IEnumerator EncounterStartsWithThreeSeparatedPiratesWithStableIds()
        {
            var pirates = Swordsmen();
            Assert.That(pirates, Has.Length.EqualTo(3));
            string[] expected = Enumerable.Range(1, 3).Select(i => $"prototype.central-deck.swordsman.{i:00}").ToArray();
            Assert.That(pirates.Select(enemy => enemy.ProgressId), Is.EqualTo(expected));
            Assert.That(pirates.All(enemy => enemy.Health == 85f), Is.True);
            Assert.That(pirates.SelectMany((a, i) => pirates.Skip(i + 1).Select(b =>
                Vector2.Distance(a.transform.position, b.transform.position))).Min(), Is.GreaterThan(0.9f));
            Assert.That(pirates.All(enemy => enemy.GetComponent<SwordsmanMotor>().Supported), Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ThreePiratesPursueAndTakeTurnsWithoutBlockingEachOther()
        {
            var pirates = Swordsmen();
            var encounter = Object.FindAnyObjectByType<SwordsmanEncounter>();
            encounter.transform.position = body.position;
            for (int i = 0; i < pirates.Length; i++)
                pirates[i].GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + 2f + 0.35f * i, -0.31f);
            Press(Key.LeftShift);
            yield return Until(() => pirates.All(enemy => enemy.State == SwordsmanState.Chase),
                "The whole group did not pursue.");
            var swords = pirates.Select(enemy => enemy.GetComponent<SwordsmanSword>()).ToArray();
            float deadline = Time.time + 5f;
            bool sawAttack = false;
            while (Time.time < deadline && swords.Any(sword => sword.AttacksStarted == 0))
            {
                Assert.That(encounter.ActiveAttackers, Is.LessThanOrEqualTo(1));
                Assert.That(pirates.Count(enemy => enemy.State == SwordsmanState.Attack), Is.LessThanOrEqualTo(1));
                sawAttack |= swords.Any(sword => sword.IsActive);
                yield return null;
            }

            Assert.That(sawAttack, Is.True);
            Assert.That(swords.All(sword => sword.AttacksStarted == 1), Is.True, "A member repeated before the others took their turn.");
        }

        [UnityTest]
        public IEnumerator PunchKickAndSweepApplyIndependentDamageInsideTheArea()
        {
            var pirates = Swordsmen();
            float[] offsets = { 0.65f, 1.56f, 2.4f };
            for (int i = 0; i < pirates.Length; i++)
                pirates[i].GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + offsets[i], -0.31f);

            var combat = motor.GetComponent<LuffyCombat>();
            Press(Key.J);
            yield return Until(() => pirates[0].Health == 77f, "The first punch missed.");
            Assert.That(pirates[1].Health, Is.EqualTo(85f));
            Assert.That(pirates[2].Health, Is.EqualTo(85f));
            Press(Key.K);
            yield return Until(() => pirates[0].Health == 65f && pirates[1].Health == 73f,
                "The kick did not hit both targets once.");
            Press();
            yield return Until(() => !combat.IsAttacking, "Kick did not end.");
            Press(Key.K);
            yield return Until(() => pirates[0].State == SwordsmanState.Knockdown
                && pirates[1].State == SwordsmanState.Knockdown, "Sweep did not knock down both targets.");
            Assert.That(pirates[0].Health, Is.EqualTo(49f));
            Assert.That(pirates[1].Health, Is.EqualTo(57f));
            Assert.That(pirates[2].Health, Is.EqualTo(85f));
            yield return Until(() => pirates[0].State == SwordsmanState.GetUp
                && pirates[1].State == SwordsmanState.GetUp, "Both pirates did not recover.");
        }

        [UnityTest]
        public IEnumerator TwoDefeatedMembersStayGoneAndSurvivorReturnsWithItsHealthOnRespawn()
        {
            var pirates = Swordsmen();
            var run = motor.GetComponent<PrototypeRun>();
            var survivor = pirates[2];
            string[] defeated = pirates.Take(2).Select(enemy => enemy.ProgressId).ToArray();
            Vector2 spawn = survivor.GetComponent<Rigidbody2D>().position;
            survivor.ReceiveHit(new AttackHit(21f, Vector2.zero, HitReaction.Stagger, 0.2f));
            survivor.GetComponent<Rigidbody2D>().position += Vector2.left;
            foreach (var enemy in pirates.Take(2))
                enemy.ReceiveHit(new AttackHit(999f, Vector2.zero, HitReaction.Stagger, 0f));
            Defeat(motor.GetComponent<LuffyDefense>());
            yield return Until(() => run.State.Phase == RunPhase.Playing, "Luffy did not return.");
            yield return Until(() => Swordsmen().Length == 1, "Defeated members did not disappear separately.");
            Assert.That(run.State.Lives, Is.EqualTo(2));
            Assert.That(Swordsmen()[0], Is.SameAs(survivor));
            Assert.That(survivor.Health, Is.EqualTo(64f));
            Assert.That(Vector2.Distance(survivor.GetComponent<Rigidbody2D>().position, spawn), Is.LessThan(0.08f));
            Assert.That(defeated.All(id => run.Progress.TryGetEnemy(id, out var record)
                && record.State == EnemySpawnState.Defeated), Is.True);
            Assert.That(run.Progress.IsWaveComplete(PrototypeEncounterProgress.DeckWave), Is.False);
            Assert.That(run.Progress.TryGetItem(PrototypeEncounterProgress.DeckDrop, out _), Is.False);
        }

        [UnityTest]
        public IEnumerator GroupSwordCannotHarmTeammatesButAirKickKnocksDownPirateUnderfoot()
        {
            var pirates = Swordsmen();
            float[] offsets = { 0.34f, 1.3f, 2.1f };
            for (int i = 0; i < pirates.Length; i++)
                pirates[i].GetComponent<Rigidbody2D>().position = new Vector2(body.position.x + offsets[i], -0.31f);
            Physics2D.SyncTransforms();

            var hitbox = pirates[2].GetComponent<AttackHitbox>();
            var sword = new AttackDefinition(1f, 0f, 1f, Vector2.zero,
                new Vector2(3f, 1f), 99f, Vector2.right, HitReaction.Knockdown, 1f);
            hitbox.BeginAttack();
            hitbox.Sample(sword, body.position + Vector2.right * 1.7f, -1, 0.5f, HitDelivery.Sword);
            hitbox.EndAttack();
            Assert.That(pirates.All(enemy => enemy.Health == 85f && enemy.State == SwordsmanState.Idle), Is.True);

            Press(Key.Space);
            yield return Until(() => !motor.IsGrounded && body.linearVelocityY > 0f, "Jump did not start.");
            Press(Key.K);
            yield return Until(() => pirates[0].State == SwordsmanState.Knockdown, "AirKick missed the pirate below.");
            Assert.That(pirates[0].Health, Is.EqualTo(73f));
            Assert.That(pirates[1].Health, Is.EqualTo(85f));
            Assert.That(pirates[2].Health, Is.EqualTo(85f));
        }

        private float VisualFeetY()
        {
            bool hasLegacyPivot = sprite.sprite.name.StartsWith("Luffy_Idle_")
                || sprite.sprite.name.StartsWith("Luffy_Walk_");
            return sprite.transform.TransformPoint(0f, hasLegacyPivot ? 27f / 192f : 0f, 0f).y;
        }

        private bool IsPlaying(string state)
        {
            return animator.GetCurrentAnimatorStateInfo(0).IsName(state);
        }

        private void Press(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }

        private static IEnumerator Until(System.Func<bool> condition, string message)
        {
            float deadline = Time.realtimeSinceStartup + 3f;
            while (!condition() && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(condition(), Is.True, message);
        }
    }
}
