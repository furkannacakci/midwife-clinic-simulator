using MidwifeClinic.Input;
using UnityEngine;

namespace MidwifeClinic.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FpsPlayerController : MonoBehaviour
    {
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float mouseSensitivity = 2.1f;
        [SerializeField] private float keyboardTurnSpeed = 125f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private Animator movementAnimator;

        private CharacterController controller;
        private float pitch;
        private float verticalVelocity;
        private bool controlsEnabled = true;
        private bool walkingAnimationActive;
        private float combatAnimationUntil;
        private float nextFreePunchAt;
        private float nextFreeKickAt;
        private int currentAnimationState;
        private GameObject animatorObject;
        private bool animatorObjectWasActiveBeforeCombat;
        private bool combatForcedAnimatorVisible;
        private static readonly int WalkState = Animator.StringToHash("Base Layer.Walk");
        private static readonly int WalkShortState = Animator.StringToHash("Walk");
        private static readonly int PunchState = Animator.StringToHash("Base Layer.CombatPunch");
        private static readonly int KickState = Animator.StringToHash("Base Layer.CombatKick");
        private static readonly int TurnRightState = Animator.StringToHash("Base Layer.TurnRight");
        private static readonly int TurnLeftState = Animator.StringToHash("Base Layer.TurnLeft");
        private static readonly int TurnRightShortState = Animator.StringToHash("TurnRight");
        private static readonly int TurnLeftShortState = Animator.StringToHash("TurnLeft");

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !enabled;

            if (!enabled)
            {
                SetWalkingAnimation(false);
            }
        }

        public void SetMovementAnimator(Animator animator)
        {
            movementAnimator = animator;
            if (movementAnimator == null)
            {
                return;
            }

            animatorObject = movementAnimator.gameObject;
            movementAnimator.applyRootMotion = false;
            movementAnimator.speed = 0f;
            walkingAnimationActive = false;
            currentAnimationState = 0;
            ResetToStandingPose();
        }

        public void PlayPunchAnimation()
        {
            PlayCombatAnimation(PunchState, 0.55f);
        }

        public void PlayKickAnimation()
        {
            PlayCombatAnimation(KickState, 0.9f);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraRoot == null && Camera.main != null)
            {
                cameraRoot = Camera.main.transform;
            }
        }

        private void Start()
        {
            SetControlsEnabled(true);
        }

        private void Update()
        {
            if (!controlsEnabled)
            {
                SetWalkingAnimation(false);
                TickCombatVisibility();
                return;
            }

            Look();
            FreeCombatInput();
            Move();
            TickCombatVisibility();
        }

        private void FreeCombatInput()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Y) && Time.time >= nextFreePunchAt)
            {
                PlayPunchAnimation();
                nextFreePunchAt = Time.time + 0.55f;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.T) && Time.time >= nextFreeKickAt)
            {
                PlayKickAnimation();
                nextFreeKickAt = Time.time + 0.9f;
            }
        }

        private void Look()
        {
            Vector2 mobileLook = MobileInputBridge.ConsumeLook();
            float yaw = (UnityEngine.Input.GetAxis("Mouse X") + mobileLook.x) * mouseSensitivity;
            float pitchDelta = (UnityEngine.Input.GetAxis("Mouse Y") + mobileLook.y) * mouseSensitivity;

            transform.Rotate(Vector3.up * yaw);
            pitch = Mathf.Clamp(pitch - pitchDelta, -80f, 80f);

            if (cameraRoot != null)
            {
                cameraRoot.localEulerAngles = new Vector3(pitch, 0f, 0f);
            }
        }

        private void Move()
        {
            Vector2 mobileMove = MobileInputBridge.Move;
            float horizontal = Mathf.Clamp(UnityEngine.Input.GetAxis("Horizontal") + mobileMove.x, -1f, 1f);
            float vertical = Mathf.Clamp(UnityEngine.Input.GetAxis("Vertical") + mobileMove.y, -1f, 1f);
            bool turningInPlace = Mathf.Abs(horizontal) > 0.1f && Mathf.Abs(vertical) < 0.1f;
            bool wantsWalkAnimation = UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.S) || Mathf.Abs(vertical) > 0.1f;

            if (turningInPlace)
            {
                transform.Rotate(Vector3.up * horizontal * keyboardTurnSpeed * Time.deltaTime);
                PlayTurnAnimation(horizontal > 0f);
                horizontal = 0f;
            }

            Vector3 motion = transform.right * horizontal * 0.72f + transform.forward * vertical;
            motion = Vector3.ClampMagnitude(motion, 1f) * moveSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -1f;
            }

            verticalVelocity += gravity * Time.deltaTime;
            motion.y = verticalVelocity;
            controller.Move(motion * Time.deltaTime);
            if (!turningInPlace)
            {
                SetWalkingAnimation(wantsWalkAnimation);
                KeepWalkingAnimationLooping(wantsWalkAnimation);
            }
        }

        private void SetWalkingAnimation(bool walking)
        {
            if (Time.time < combatAnimationUntil)
            {
                return;
            }

            if (movementAnimator == null)
            {
                return;
            }

            if (walking)
            {
                movementAnimator.speed = 1f;
                PlayWalkAnimation(currentAnimationState == WalkState ? -1f : 0f);
                walkingAnimationActive = true;
                return;
            }

            if (!walkingAnimationActive && currentAnimationState == 0)
            {
                return;
            }

            walkingAnimationActive = false;
            currentAnimationState = 0;
            ResetToStandingPose();
        }

        private void ResetToStandingPose()
        {
            if (movementAnimator == null || !movementAnimator.isActiveAndEnabled)
            {
                return;
            }

            movementAnimator.Rebind();
            movementAnimator.Update(0f);
            movementAnimator.speed = 0f;
        }

        private void KeepWalkingAnimationLooping(bool walking)
        {
            if (!walking || movementAnimator == null || !movementAnimator.isActiveAndEnabled || movementAnimator.runtimeAnimatorController == null)
            {
                return;
            }

            AnimatorStateInfo state = movementAnimator.GetCurrentAnimatorStateInfo(0);
            if (state.length > 0.01f && state.normalizedTime >= 0.98f)
            {
                PlayWalkAnimation(0f);
            }
        }

        private void PlayWalkAnimation(float normalizedTime)
        {
            if (movementAnimator == null || !movementAnimator.isActiveAndEnabled || movementAnimator.runtimeAnimatorController == null)
            {
                return;
            }

            int stateHash = ResolveStateHash(WalkState, WalkShortState);
            if (stateHash != 0)
            {
                currentAnimationState = stateHash;
                if (normalizedTime >= 0f)
                {
                    movementAnimator.Play(stateHash, 0, normalizedTime);
                }
            }
        }

        private void PlayCombatAnimation(int stateHash, float duration)
        {
            if (movementAnimator == null || movementAnimator.runtimeAnimatorController == null)
            {
                return;
            }

            EnsureAnimatorVisibleForCombat();
            if (!movementAnimator.isActiveAndEnabled)
            {
                return;
            }

            stateHash = ResolveStateHash(stateHash, 0);
            if (stateHash == 0)
            {
                return;
            }

            walkingAnimationActive = false;
            movementAnimator.speed = 1f;
            movementAnimator.Play(stateHash, 0, 0f);
            currentAnimationState = stateHash;
            combatAnimationUntil = Time.time + duration;
        }

        private void EnsureAnimatorVisibleForCombat()
        {
            if (animatorObject == null)
            {
                return;
            }

            if (!combatForcedAnimatorVisible)
            {
                animatorObjectWasActiveBeforeCombat = animatorObject.activeSelf;
            }

            if (!animatorObject.activeSelf)
            {
                animatorObject.SetActive(true);
            }

            combatForcedAnimatorVisible = true;
        }

        private void TickCombatVisibility()
        {
            if (!combatForcedAnimatorVisible || Time.time < combatAnimationUntil || animatorObject == null)
            {
                return;
            }

            combatForcedAnimatorVisible = false;
            if (!animatorObjectWasActiveBeforeCombat)
            {
                animatorObject.SetActive(false);
            }
        }

        private void PlayTurnAnimation(bool right)
        {
            if (movementAnimator == null || !movementAnimator.isActiveAndEnabled || movementAnimator.runtimeAnimatorController == null)
            {
                return;
            }

            int stateHash = ResolveStateHash(
                right ? TurnRightState : TurnLeftState,
                right ? TurnRightShortState : TurnLeftShortState);
            if (stateHash == 0)
            {
                return;
            }

            AnimatorStateInfo state = movementAnimator.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash == stateHash && state.normalizedTime < 0.92f)
            {
                return;
            }

            walkingAnimationActive = false;
            movementAnimator.speed = 1f;
            movementAnimator.Play(stateHash, 0, 0f);
            currentAnimationState = stateHash;
        }

        private int ResolveStateHash(int fullPathHash, int shortNameHash)
        {
            if (movementAnimator == null || movementAnimator.runtimeAnimatorController == null)
            {
                return 0;
            }

            if (fullPathHash != 0 && movementAnimator.HasState(0, fullPathHash))
            {
                return fullPathHash;
            }

            if (shortNameHash != 0 && movementAnimator.HasState(0, shortNameHash))
            {
                return shortNameHash;
            }

            return 0;
        }
    }
}
