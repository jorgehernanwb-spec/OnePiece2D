using Game.Combat;
using UnityEngine;

namespace Game.Player
{
    [DefaultExecutionOrder(110)]
    [RequireComponent(typeof(Animator), typeof(LuffyMotor), typeof(Rigidbody2D))]
    public sealed class LuffyAnimation : MonoBehaviour
    {
        private static readonly int Walking = Animator.StringToHash("Walking");
        private static readonly int Grounded = Animator.StringToHash("Grounded");
        private static readonly int Rising = Animator.StringToHash("Rising");
        private static readonly int Crouching = Animator.StringToHash("Crouching");

        private static readonly int HardLanding = Animator.StringToHash("HardLanding");
        private static readonly int LandSpeed = Animator.StringToHash("LandSpeed");
        private static readonly int LandState = Animator.StringToHash("Land");
        private static readonly int FallState = Animator.StringToHash("Base Layer.Fall");
        private static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");
        private static readonly int HatSpeed = Animator.StringToHash("HatSpeed");
        private const string BaseLayer = "Base Layer.";
        private const string AttackPrefix = "Luffy_Attack_";
        private const float AuthoredImpactHold = 0.2f;

        [SerializeField] private SpriteRenderer visual;
        [SerializeField, Min(0.01f)] private float highDropThreshold = 1.2f;
        [SerializeField, Min(0.01f)] private float impactHoldDuration = AuthoredImpactHold;

        private Animator animator;
        private LuffyMotor motor;
        private Rigidbody2D body;
        private PrototypeMovementBounds respawn;
        private bool wasGrounded;
        private float? lastSupportedHeight;
        private bool impactPending;
        private LuffyCombat combat;
        private LuffyDefense defense;
        private bool showingDefense;
        private int reflectionShown;
        private bool showingAttack;
        private readonly System.Collections.Generic.Dictionary<AttackKind, float> attackClipLengths = new();
        private LuffyHat hat;
        private HatSpritePresentation hatSprites;
        private ElasticAirKick elasticKick;
        private ElasticKickPresentation kickSprites;
        private LuffyPistol pistol;
        private LuffyPistolPresentation pistolSprites;
        private LuffyGatlingGun gatling;
        private LuffyGatlingPresentation gatlingSprites;
        private LuffyBazooka bazooka;
        private LuffyBazookaPresentation bazookaSprites;
        private bool showingSpecial;
        private float hatClipLength;
        private float previousX;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            motor = GetComponent<LuffyMotor>();
            body = GetComponent<Rigidbody2D>();
            respawn = GetComponent<PrototypeMovementBounds>();
            combat = GetComponent<LuffyCombat>();
            defense = GetComponent<LuffyDefense>();
            hat = GetComponent<LuffyHat>();
            hatSprites = GetComponent<HatSpritePresentation>();
            elasticKick = GetComponent<ElasticAirKick>();
            kickSprites = GetComponent<ElasticKickPresentation>();
            pistolSprites = GetComponent<LuffyPistolPresentation>();
            if (pistolSprites != null)
                pistol = GetComponent<LuffyPistol>();
            gatlingSprites = GetComponent<LuffyGatlingPresentation>();
            if (gatlingSprites != null)
                gatling = GetComponent<LuffyGatlingGun>();
            bazookaSprites = GetComponent<LuffyBazookaPresentation>();
            if (bazookaSprites != null)
                bazooka = GetComponent<LuffyBazooka>();
            previousX = transform.position.x;
            if (combat != null)
            {
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name.StartsWith(AttackPrefix, System.StringComparison.Ordinal)
                        && System.Enum.TryParse<AttackKind>(clip.name.Substring(AttackPrefix.Length), out var kind))
                        attackClipLengths[kind] = clip.length;
                    if (clip.name == "Luffy_HatPutOn")
                        hatClipLength = clip.length;
                }
            }
        }

        private void OnEnable()
        {
            if (respawn != null)
                respawn.Respawned += ResetPresentationAfterRespawn;
            if (combat != null)
                combat.AttackStarted += ShowAttack;
            if (pistol != null)
                pistol.PhaseChanged += ShowPistolPhase;
            if (gatling != null)
                gatling.PhaseChanged += ShowGatlingPhase;
            if (bazooka != null)
                bazooka.PhaseChanged += ShowBazookaPhase;
        }

        private void OnDisable()
        {
            if (respawn != null)
                respawn.Respawned -= ResetPresentationAfterRespawn;
            if (combat != null)
                combat.AttackStarted -= ShowAttack;
            if (pistol != null)
                pistol.PhaseChanged -= ShowPistolPhase;
            if (gatling != null)
                gatling.PhaseChanged -= ShowGatlingPhase;
            if (bazooka != null)
                bazooka.PhaseChanged -= ShowBazookaPhase;
            ClearSpecial();
            showingAttack = false;
            showingDefense = false;
            reflectionShown = 0;
            lastSupportedHeight = null;
            wasGrounded = false;
            impactPending = false;
        }

        private void FixedUpdate()
        {
            // The collider keeps its feet at the same local Y while crouching.
            // The body height on each support therefore represents the surface difference.
            bool grounded = motor.IsGrounded;
            if (grounded)
            {
                if (!wasGrounded && lastSupportedHeight.HasValue
                    && lastSupportedHeight.Value - body.position.y >= highDropThreshold)
                    impactPending = true;

                lastSupportedHeight = body.position.y;
            }

            wasGrounded = grounded;
        }

        public void ResetPresentationAfterRespawn()
        {
            lastSupportedHeight = null;
            wasGrounded = false;
            impactPending = false;
            animator.SetBool(HardLanding, false);
            showingAttack = false;
            showingDefense = false;
            reflectionShown = 0;
            if (hat != null)
                hat.ResetHat();
            previousX = transform.position.x;
            animator.Play(FallState, 0, 0f);
        }

        private void Update()
        {
            animator.SetBool(Walking, motor.IsWalking);
            animator.SetBool(Grounded, motor.IsGrounded);
            animator.SetBool(Rising, body.linearVelocityY > 0.05f);
            animator.SetBool(Crouching, motor.IsCrouching);
            if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == LandState)
                impactPending = false;

            animator.SetBool(HardLanding, impactPending);
            animator.SetFloat(LandSpeed, AuthoredImpactHold / Mathf.Max(0.01f, impactHoldDuration));
            if (SpecialIsPlaying)
                return;
            if (!UpdateDefense())
                UpdateHat();
        }

        private void ShowAttack(AttackKind kind, float duration)
        {
            showingAttack = true;
            showingDefense = false;
            if (hat != null)
                hat.NotifyAttack(Time.timeAsDouble + duration);
            animator.SetFloat(AttackSpeed, attackClipLengths[kind] / duration);
            animator.Play(Animator.StringToHash(BaseLayer + AttackPrefix + kind), 0, 0f);
        }

        private void ResumeLocomotion(float walkPhase = 0f)
        {
            showingAttack = false;
            string state = !motor.IsGrounded ? (body.linearVelocityY > 0.05f ? "Jump" : "Fall")
                : impactPending ? "Land"
                : motor.IsCrouching ? "Crouch"
                : GroundLocomotion();
            animator.Play(Animator.StringToHash(BaseLayer + state), 0, state == "Walk" ? walkPhase : 0f);
        }

        private string GroundLocomotion()
        {
            if (hat != null && hat.Phase != HatPhase.Exploration)
                return motor.IsWalking ? "CombatWalk" : "CombatIdle";
            return motor.IsWalking ? "Walk" : "Idle";
        }

        private bool UpdateDefense()
        {
            if (defense == null || (showingAttack && combat.IsBasicAttacking))
                return false;

            bool reflection = defense.IsRequested && defense.IsReflecting;
            if (defense.IsGuarding || reflection)
            {
                showingAttack = false;
                showingDefense = true;
                hat?.Tick(Time.timeAsDouble, compatible: false);
                string state = reflection ? "GuardBulletImpact" : motor.IsCrouching ? "GuardCrouch" : "GuardStand";
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName(state) || (reflection && reflectionShown != defense.ReflectionSequence))
                    animator.Play(Animator.StringToHash(BaseLayer + state), 0, 0f);
                reflectionShown = defense.ReflectionSequence;
                return true;
            }

            reflectionShown = 0;
            if (showingDefense)
            {
                showingDefense = false;
                ResumeLocomotion();
            }

            return false;
        }

        private void UpdateHat()
        {
            if (showingAttack && combat.IsBasicAttacking)
                return;

            if (showingAttack)
                ResumeLocomotion();

            if (hat == null)
                return;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            var previousPhase = hat.Phase;
            bool compatible = motor.IsGrounded && !motor.IsCrouching && !impactPending
                && !state.IsName("Land") && !state.IsName("CrouchRelease");
            hat.Tick(Time.timeAsDouble, compatible);

            if (previousPhase != hat.Phase)
            {
                if (hat.Phase == HatPhase.PuttingOn)
                {
                    if (state.IsName("CombatWalk"))
                        hatSprites.SetWalkPhase(state.normalizedTime);
                    animator.SetFloat(HatSpeed, hatClipLength / hat.PutOnDuration);
                    animator.Play(Animator.StringToHash(BaseLayer + "HatPutOn"), 0, 0f);
                }
                else
                {
                    ResumeLocomotion(hat.Phase == HatPhase.Exploration && motor.IsWalking
                        ? hatSprites.WalkingPhase : 0f);
                }

                return;
            }

            bool combatLocomotion = state.IsName("CombatIdle") || state.IsName("CombatWalk");
            if (combatLocomotion && !compatible)
                ResumeLocomotion();
            else if (compatible && hat.Phase == HatPhase.Combat
                && (combatLocomotion || state.IsName("Idle") || state.IsName("Walk")))
            {
                string desired = GroundLocomotion();
                if (!state.IsName(desired))
                    animator.Play(Animator.StringToHash(BaseLayer + desired), 0, 0f);
            }
        }

        private void LateUpdate()
        {
            if (SpecialIsPlaying)
            {
                PresentSpecial();
                previousX = transform.position.x;
                return;
            }

            ClearSpecial();
            visual.flipX = (showingAttack ? combat.Facing : motor.FacingDirection) < 0;
            bool extending = showingAttack && elasticKick != null && elasticKick.IsExtended;
            if (!extending)
                kickSprites?.Present(false);
            float x = transform.position.x;
            if (hatSprites != null)
            {
                var state = animator.GetCurrentAnimatorStateInfo(0);
                bool fitting = hat.Phase == HatPhase.PuttingOn && state.IsName("HatPutOn");
                bool crouchPose = motor.IsCrouching || state.IsName("CrouchRelease") || state.IsName("Land");
                bool backPose = !showingAttack && !showingDefense && hat.Phase == HatPhase.Combat
                    && (crouchPose || !motor.IsGrounded);
                hatSprites.Present(fitting, motor.IsWalking, x - previousX, backPose,
                    crouchPose, body.linearVelocityY > 0.05f);
            }

            if (extending)
                kickSprites?.Present(true);
            previousX = x;
        }

        private bool SpecialIsPlaying => (pistolSprites != null && pistolSprites.IsPlaying)
            || (gatlingSprites != null && gatlingSprites.IsPlaying)
            || (bazookaSprites != null && bazookaSprites.IsPlaying);

        private void ShowPistolPhase(PistolPhase phase) =>
            ShowSpecialPhase(phase == PistolPhase.Preparation, phase == PistolPhase.Recovery);

        private void ShowGatlingPhase(GatlingPhase phase) =>
            ShowSpecialPhase(phase == GatlingPhase.Preparation, phase == GatlingPhase.Recovery);

        private void ShowBazookaPhase(BazookaPhase phase) =>
            ShowSpecialPhase(phase == BazookaPhase.Preparation, phase == BazookaPhase.Recovery);

        private void ShowSpecialPhase(bool preparing, bool recovering)
        {
            if (!SpecialIsPlaying)
            {
                ClearSpecial();
                return;
            }

            if (preparing)
            {
                showingDefense = false;
                hat?.NotifyAttack(Time.timeAsDouble);
                ResumeLocomotion();
            }
            else if (recovering)
                hat?.NotifyAttack(Time.timeAsDouble);
            PresentSpecial();
        }

        private void PresentSpecial()
        {
            if (!showingSpecial)
            {
                kickSprites?.Present(false);
                hatSprites?.Present(false, false, 0f, false, false, false);
                visual.forceRenderingOff = true;
                showingSpecial = true;
            }
            if (pistolSprites != null && pistolSprites.IsPlaying)
                pistolSprites.Present(visual);
            else if (gatlingSprites != null && gatlingSprites.IsPlaying)
                gatlingSprites.Present(visual);
            else
                bazookaSprites.Present(visual);
        }

        private void ClearSpecial()
        {
            if (!showingSpecial)
                return;
            pistolSprites?.Clear();
            gatlingSprites?.Clear();
            bazookaSprites?.Clear();
            visual.forceRenderingOff = false;
            showingSpecial = false;
        }
    }
}
