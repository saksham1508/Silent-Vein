using UnityEngine;
using SilentVein.Core.Services; // placeholder namespace

namespace SilentVein.Gameplay.Player
{
    // Simple third-person movement stub using CharacterController
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 3.8f;
        [SerializeField] private float sprintSpeed = 5.2f;
        [SerializeField] private float crouchSpeed = 2.2f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector3 velocity;
        private bool isGrounded;

        // TODO: wire up to actual Input System service
        private Vector2 inputMove;
        private bool inputSprint;
        private bool inputCrouch;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            // TEMP input (replace with Input System)
            inputMove = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            inputSprint = Input.GetKey(KeyCode.LeftShift);
            inputCrouch = Input.GetKey(KeyCode.LeftControl);

            float speed = walkSpeed;
            if (inputCrouch) speed = crouchSpeed; else if (inputSprint) speed = sprintSpeed;

            Vector3 camF = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 camR = cameraTransform ? cameraTransform.right : Vector3.right;
            Vector3 move = (camF * inputMove.y + camR * inputMove.x);
            if (move.sqrMagnitude > 1f) move.Normalize();

            controller.Move(move * speed * Time.deltaTime);

            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0) velocity.y = -2f; // stick to ground
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}