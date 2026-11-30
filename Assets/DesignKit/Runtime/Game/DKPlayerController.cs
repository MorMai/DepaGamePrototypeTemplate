using System;
using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The player. Every number comes from a <see cref="DKPlayerData"/> asset (L3.4),
    /// and it has the "jumps that feel fair" tricks from L3.3: coyote time, jump buffer and variable height.
    /// Controls come from <see cref="DKInput"/>, so nothing needs wiring.
    /// </summary>
    [DKInfo("L3.3", "Moves, jumps, takes damage and respawns. Tune the feel in its Player Data asset, not in code.")]
    [AddComponentMenu("Design Kit/Player/Player Controller")]
    [RequireComponent(typeof(CharacterController))]
    [DefaultExecutionOrder(-10)]
    public class DKPlayerController : DKBehaviour
    {
        [Tooltip("ALL numbers and feedback for the player live in this asset (L3.4). Empty = class defaults + a warning.")]
        public DKPlayerData data;

        [Header("Parts of this prefab (wiring, not tuning)")]
        [Tooltip("The visual model; used for squash & stretch and blinking when hurt.")]
        public Transform model;
        public ParticleSystem runTrail;
        public AudioSource footsteps;

        // Engineering constants (not design tuning): how the code keeps the controller glued to the ground.
        private const float k_GroundStickSpeed = -2f;
        private const float k_GroundProbeExtra = 0.25f;
        private const float k_ScaleRecovery = 10f;

        public event Action Jumped;
        public event Action Landed;
        public event Action<int> Damaged;
        public event Action Died;
        public event Action Respawned;
        /// <summary>(current, max)</summary>
        public event Action<int, int> HealthChanged;

        private CharacterController m_Controller;
        private Transform m_View;
        private Vector3 m_Horizontal;
        private Vector3 m_Knockback;
        private float m_Vertical;
        private float m_Coyote;
        private float m_Buffer;
        private int m_JumpsUsed;
        private bool m_FromJump;
        private bool m_JumpCut;
        private bool m_WasGrounded;
        private float m_FallSpeedBeforeLanding;
        private float m_Invulnerable;
        private int m_Health;
        private bool m_ControlLocked;
        private bool m_Dead;

        private Transform m_Ground;
        private Vector3 m_GroundLocalPoint;
        private IDKStandable m_Standable;
        private Renderer[] m_ModelRenderers;

        public DKPlayerData Data
        {
            get { return data; }
        }

        public int Health
        {
            get { return m_Health; }
        }

        public int MaxHealth
        {
            get { return D.maxHealth; }
        }

        public bool IsGrounded
        {
            get { return m_Controller != null && m_Controller.isGrounded; }
        }

        /// <summary>0 = standing still, 1 = full running speed.</summary>
        public float Speed01
        {
            get { return D.moveSpeed > 0f ? Mathf.Clamp01(m_Horizontal.magnitude / D.moveSpeed) : 0f; }
        }

        public float VerticalVelocity
        {
            get { return m_Vertical; }
        }

        private DKPlayerData D
        {
            get { return data != null ? data : DKPlayerData.Default; }
        }

        public bool IsInvulnerable
        {
            get { return m_Invulnerable > 0f; }
        }

        public Collider GroundCollider
        {
            get { return m_Ground != null ? m_Ground.GetComponent<Collider>() : null; }
        }

        private void Awake()
        {
            m_Controller = GetComponent<CharacterController>();
            m_Health = D.maxHealth;
            if (model != null)
            {
                m_ModelRenderers = model.GetComponentsInChildren<Renderer>();
            }
        }

        private void Start()
        {
            if (Camera.main != null)
            {
                m_View = Camera.main.transform;
            }

            RaiseHealth();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || m_Dead)
            {
                return;
            }

            if (m_View == null && Camera.main != null)
            {
                m_View = Camera.main.transform;
            }

            bool grounded = m_Controller.isGrounded;

            if (UpdateClimb(dt, grounded))
            {
                return;
            }

            HandleHorizontal(dt, grounded);
            HandleJump(dt, grounded);
            HandleGravity(dt, grounded);

            Vector3 platformDelta = PlatformDelta();
            Vector3 motion = (m_Horizontal + m_Knockback) * dt + Vector3.up * (m_Vertical * dt) + platformDelta + m_ExternalMotion;
            m_ExternalMotion = Vector3.zero;
            if (!grounded && m_Vertical < 0f)
            {
                m_FallSpeedBeforeLanding = -m_Vertical;
            }

            m_Controller.Move(motion);

            AfterMove();
            HandleRotation(dt);
            HandleEffects(dt);
            HandleInvulnerability(dt);

            DKGame game = DKGame.Current;
            float killHeight = game != null ? game.Level.killHeight : DKLevelData.Default.killHeight;
            if (transform.position.y < killHeight)
            {
                DKGame.Instance.PlayerFell(this);
            }
        }

        // ---------------------------------------------------------------- ladders

        private DKLadder m_Ladder;
        private bool m_Climbing;

        public bool IsClimbing
        {
            get { return m_Climbing; }
        }

        /// <summary>Called by a Ladder while the player is inside its zone.</summary>
        public void EnterLadder(DKLadder ladder)
        {
            m_Ladder = ladder;
        }

        public void ExitLadder(DKLadder ladder)
        {
            if (m_Ladder != ladder) return;
            m_Ladder = null;
            m_Climbing = false;
        }

        /// <summary>Push toward the ladder to climb, away to go down, Jump to let go. Returns true while climbing.</summary>
        private bool UpdateClimb(float dt, bool grounded)
        {
            if (m_Ladder == null || m_Dead)
            {
                m_Climbing = false;
                return false;
            }

            Vector2 raw = m_ControlLocked ? Vector2.zero : DKInput.MoveValue;
            Vector3 input = new Vector3(raw.x, 0f, raw.y);
            if (m_View != null) input = Quaternion.Euler(0f, m_View.eulerAngles.y, 0f) * input;
            Vector3 into = m_Ladder.ClimbDirection;
            float climb = Vector3.Dot(input, into);

            if (!m_Climbing)
            {
                if (climb < 0.5f) return false;
                m_Climbing = true;
                m_Vertical = 0f;
                m_Horizontal = Vector3.zero;
            }

            if (!m_ControlLocked && DKInput.Jump.WasPressedThisFrame())
            {
                m_Climbing = false;
                m_Horizontal = -into * D.moveSpeed * 0.6f;
                DoJump(0.6f);
                return false;
            }

            Vector3 motion = Vector3.up * (Mathf.Clamp(climb, -1f, 1f) * D.climbSpeed * dt);

            // Stay lined up with the ladder.
            Vector3 toLine = m_Ladder.ClosestPointOnLine(transform.position) - transform.position;
            toLine.y = 0f;
            motion += toLine * Mathf.Clamp01(dt * 8f);

            // Top: step over onto the ledge. Bottom: let go when standing on the ground.
            if (climb > 0f && transform.position.y >= m_Ladder.TopY - 0.15f)
            {
                motion += into * 1.2f + Vector3.up * 0.3f;
                m_Climbing = false;
            }
            else if (climb < 0f && grounded)
            {
                m_Climbing = false;
            }

            motion += m_ExternalMotion;
            m_ExternalMotion = Vector3.zero;
            m_Controller.Move(motion);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(into), dt * 12f);
            m_Vertical = 0f;
            m_FallSpeedBeforeLanding = 0f;
            HandleEffects(dt);
            HandleInvulnerability(dt);
            return true;
        }

        private void HandleHorizontal(float dt, bool grounded)
        {
            Vector2 raw = m_ControlLocked ? Vector2.zero : DKInput.MoveValue;
            Vector3 input = new Vector3(raw.x, 0f, raw.y);
            if (m_View != null)
            {
                input = Quaternion.Euler(0f, m_View.eulerAngles.y, 0f) * input;
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            Vector3 target = input * D.moveSpeed;
            float rate = target.sqrMagnitude > 0.0001f ? D.acceleration : D.deceleration;
            if (!grounded)
            {
                rate *= D.airControl;
            }

            m_Horizontal = Vector3.MoveTowards(m_Horizontal, target, rate * dt);
            m_Knockback = Vector3.MoveTowards(m_Knockback, Vector3.zero, D.knockbackRecovery * dt);
        }

        private void HandleJump(float dt, bool grounded)
        {
            if (grounded)
            {
                m_Coyote = D.coyoteTime;
                if (m_Vertical <= 0f)
                {
                    m_JumpsUsed = 0;
                }
            }
            else
            {
                m_Coyote -= dt;
                if (m_Coyote <= 0f && m_JumpsUsed == 0)
                {
                    // Walked off a ledge: the ground jump is gone, air jumps remain.
                    m_JumpsUsed = 1;
                }
            }

            if (!m_ControlLocked && DKInput.Jump.WasPressedThisFrame())
            {
                m_Buffer = D.jumpBuffer + 0.0001f;
            }

            if (m_Buffer > 0f)
            {
                if (m_JumpsUsed == 0 && (grounded || m_Coyote > 0f))
                {
                    DoJump(1f);
                }
                else if (m_JumpsUsed > 0 && m_JumpsUsed < D.maxJumps)
                {
                    DoJump(D.airJumpHeightRatio);
                }
            }

            m_Buffer -= dt;

            // Variable height: let go early = shorter jump.
            if (D.variableJumpHeight && m_FromJump && !m_JumpCut && m_Vertical > 0f && !DKInput.Jump.IsPressed())
            {
                m_Vertical *= D.jumpCutMultiplier;
                m_JumpCut = true;
            }
        }

        private void DoJump(float heightRatio)
        {
            float height = D.jumpHeight * heightRatio;
            m_Vertical = Mathf.Sqrt(2f * D.Gravity * height);
            m_JumpsUsed++;
            m_Coyote = 0f;
            m_Buffer = 0f;
            m_FromJump = true;
            m_JumpCut = false;

            Stretch(D.jumpStretch);
            if (D.jumpFeedback != null)
            {
                D.jumpFeedback.Play(transform.position);
            }

            Action handler = Jumped;
            if (handler != null) handler();
        }

        private void HandleGravity(float dt, bool grounded)
        {
            if (grounded && m_Vertical <= 0f)
            {
                m_Vertical = k_GroundStickSpeed; // keeps the controller pressed onto slopes and platforms
                m_FromJump = false;
                return;
            }

            float gravity = D.Gravity * (m_Vertical < 0f ? D.fallGravityMultiplier : 1f);
            m_Vertical -= gravity * dt;
            if (m_Vertical < -D.maxFallSpeed)
            {
                m_Vertical = -D.maxFallSpeed;
            }

            // Bonked a ceiling.
            if (m_Vertical > 0f && (m_Controller.collisionFlags & CollisionFlags.Above) != 0)
            {
                m_Vertical = 0f;
            }
        }

        private Vector3 PlatformDelta()
        {
            if (m_Ground == null || !m_WasGrounded)
            {
                return Vector3.zero;
            }

            Vector3 delta = m_Ground.TransformPoint(m_GroundLocalPoint) - transform.position;
            // Ignore teleports / huge jumps (e.g. a platform respawning).
            return delta.sqrMagnitude < 1f ? delta : Vector3.zero;
        }

        private void AfterMove()
        {
            bool grounded = m_Controller.isGrounded;
            Transform newGround = null;

            if (grounded)
            {
                float scale = Mathf.Abs(transform.lossyScale.y);
                Vector3 origin = transform.position + m_Controller.center * scale;
                float radius = m_Controller.radius * scale * 0.9f;
                float distance = (m_Controller.height * 0.5f * scale) - radius + k_GroundProbeExtra;
                RaycastHit hit;
                if (Physics.SphereCast(origin, radius, Vector3.down, out hit, distance, ~0, QueryTriggerInteraction.Ignore))
                {
                    newGround = hit.collider.transform;
                }
            }

            if (newGround != m_Ground)
            {
                if (m_Standable != null)
                {
                    m_Standable.OnPlayerLeft(this);
                }

                m_Ground = newGround;
                m_Standable = newGround != null ? newGround.GetComponentInParent<IDKStandable>() : null;
                if (m_Standable != null)
                {
                    m_Standable.OnPlayerLanded(this);
                }
            }

            if (m_Ground != null)
            {
                m_GroundLocalPoint = m_Ground.InverseTransformPoint(transform.position);
            }

            if (grounded && !m_WasGrounded && m_FallSpeedBeforeLanding > D.landFeedbackMinSpeed)
            {
                Stretch(-D.landSquash);
                if (D.landFeedback != null)
                {
                    D.landFeedback.Play(transform.position);
                }

                Action handler = Landed;
                if (handler != null) handler();
            }

            if (grounded)
            {
                m_FallSpeedBeforeLanding = 0f;
            }

            m_WasGrounded = grounded;
        }

        private void HandleRotation(float dt)
        {
            Vector3 flat = m_Horizontal;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.01f)
            {
                return;
            }

            float targetYaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
            float yaw = Mathf.LerpAngle(transform.eulerAngles.y, targetYaw, D.turnSpeed * dt);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void HandleEffects(float dt)
        {
            if (model != null)
            {
                model.localScale = Vector3.Lerp(model.localScale, Vector3.one, dt * k_ScaleRecovery);
            }

            bool grounded = m_Controller.isGrounded;
            float speed = Speed01;

            if (footsteps != null)
            {
                if (grounded && speed > 0.3f)
                {
                    if (!footsteps.isPlaying) footsteps.Play();
                    footsteps.UnPause();
                    footsteps.pitch = Mathf.Lerp(0.8f, 1.2f, speed);
                }
                else
                {
                    footsteps.Pause();
                }
            }

            if (runTrail != null)
            {
                ParticleSystem.EmissionModule emission = runTrail.emission;
                emission.enabled = grounded && speed > 0.75f;
            }
        }

        private void HandleInvulnerability(float dt)
        {
            if (m_Invulnerable <= 0f)
            {
                return;
            }

            m_Invulnerable -= dt;
            bool visible = m_Invulnerable <= 0f || Mathf.Repeat(m_Invulnerable, 0.15f) > 0.075f;
            SetModelVisible(visible);
        }

        private void SetModelVisible(bool visible)
        {
            if (m_ModelRenderers == null)
            {
                return;
            }

            for (int i = 0; i < m_ModelRenderers.Length; i++)
            {
                if (m_ModelRenderers[i] != null)
                {
                    m_ModelRenderers[i].enabled = visible;
                }
            }
        }

        /// <summary>CharacterController does not push Rigidbodies by itself (L3.2: only physics objects have a Rigidbody).</summary>
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody body = hit.rigidbody;
            if (body == null || body.isKinematic || hit.moveDirection.y < -0.3f)
            {
                return;
            }

            Vector3 push = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
            body.linearVelocity = new Vector3(push.x * D.pushStrength, body.linearVelocity.y, push.z * D.pushStrength);
        }

        // ---------------------------------------------------------------- public API

        private Vector3 m_ExternalMotion;

        /// <summary>Moves the player this frame on top of its own movement (conveyor belts, a taut rope pulling back).</summary>
        public void AddExternalMotion(Vector3 delta)
        {
            m_ExternalMotion += delta;
        }

        /// <summary>Hurts the player. Returns true if the hit counted (not invulnerable).</summary>
        public bool Damage(int amount, Vector3 fromPosition)
        {
            if (m_Dead || amount <= 0 || m_Invulnerable > 0f)
            {
                return false;
            }

            m_Health = Mathf.Max(0, m_Health - amount);
            m_Invulnerable = D.invulnerableTime;

            Vector3 away = transform.position - fromPosition;
            away.y = 0f;
            if (away.sqrMagnitude < 0.001f)
            {
                away = -transform.forward;
            }

            m_Knockback = away.normalized * D.knockback;
            m_Vertical = Mathf.Max(m_Vertical, D.hurtHop);
            m_FromJump = false;

            if (D.hurtFeedback != null)
            {
                D.hurtFeedback.Play(transform.position);
            }

            Action<int> damaged = Damaged;
            if (damaged != null) damaged(amount);
            RaiseHealth();

            if (m_Health <= 0)
            {
                m_Dead = true;
                Action died = Died;
                if (died != null) died();
                DKGame.Instance.PlayerDied(this);
            }

            return true;
        }

        public void Heal(int amount)
        {
            m_Health = Mathf.Clamp(m_Health + amount, 0, MaxHealth);
            RaiseHealth();
        }

        public void ResetHealth()
        {
            m_Health = MaxHealth;
            m_Dead = false;
            RaiseHealth();
        }

        /// <summary>Throws the player up to the given height (bounce pads, stomps).</summary>
        public void Bounce(float height)
        {
            m_Vertical = Mathf.Sqrt(2f * D.Gravity * Mathf.Max(0.1f, height));
            m_FromJump = false;
            m_JumpsUsed = Mathf.Max(1, Mathf.Min(m_JumpsUsed, D.maxJumps - 1));
            m_Coyote = 0f;
            Stretch(D.jumpStretch);
        }

        /// <summary>Positive = stretch up (jump), negative = squash down (land).</summary>
        private void Stretch(float amount)
        {
            if (model == null || Mathf.Approximately(amount, 0f))
            {
                return;
            }

            model.localScale = new Vector3(1f - amount, 1f + amount, 1f - amount);
        }

        /// <summary>Moves the player instantly (respawn, portals).</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            m_Controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            m_Controller.enabled = true;
            m_Horizontal = Vector3.zero;
            m_Knockback = Vector3.zero;
            m_Vertical = 0f;
            m_Ground = null;
            m_WasGrounded = false;
            if (m_Standable != null)
            {
                m_Standable.OnPlayerLeft(this);
                m_Standable = null;
            }
        }

        /// <summary>Called by the game after a fall or death.</summary>
        public void OnRespawned(bool restoreHealth)
        {
            m_Dead = false;
            if (restoreHealth)
            {
                m_Health = MaxHealth;
            }

            m_Invulnerable = D.invulnerableTime;
            RaiseHealth();
            Action handler = Respawned;
            if (handler != null) handler();
        }

        /// <summary>Stops reading input (cut-scenes, result screen).</summary>
        public void LockControls(bool locked)
        {
            m_ControlLocked = locked;
        }

        private void RaiseHealth()
        {
            Action<int, int> handler = HealthChanged;
            if (handler != null) handler(m_Health, MaxHealth);
        }

        public override string Explain()
        {
            DKPlayerData d = D;
            string prefix = data == null ? "(No Player Data: using class defaults.) " : "";
            return prefix + string.Format(
                "Runs at {0} m/s. Jumps {1} m high in {2} s ({3} jump(s) in a row). Coyote time {4} s, jump buffer {5} s. Has {6} health.",
                d.moveSpeed, d.jumpHeight, d.timeToPeak, d.maxJumps, d.coyoteTime, d.jumpBuffer, d.maxHealth);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null)
            {
                warnings.Add("Assign a Player Data asset so designers can tune the feel without code (L3.4).");
            }

            if (Camera.main == null)
            {
                warnings.Add("No camera tagged MainCamera: movement will not follow the camera direction.");
            }
        }
    }
}
