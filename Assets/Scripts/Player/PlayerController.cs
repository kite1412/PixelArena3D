using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AttackController))]
[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private DamagePopup damagePopupPrefab;

    private CharacterController controller;
    private AttackController attackController;
    private Health health;
    private Animator animator;
    private Transform cameraTransform;

    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        attackController = GetComponent<AttackController>();
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();

        health.OnDeath += OnDeath;
        health.OnDamageTaken += ShowDamagePopup;

        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Start()
    {
        GameManager.Instance.PlayerMaxHealth = health.MaxHealth;

        health.OnHealthChanged += OnHealthChanged;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector2 input = Vector2.zero;

        if (keyboard.wKey.isPressed) input.y += 1;
        if (keyboard.sKey.isPressed) input.y -= 1;
        if (keyboard.aKey.isPressed) input.x -= 1;
        if (keyboard.dKey.isPressed) input.x += 1;

        input = Vector2.ClampMagnitude(input, 1f);

        bool isMoving = input.sqrMagnitude > 0f;
        bool isRunning = isMoving &&
            keyboard.leftShiftKey.isPressed;

        float speed = isRunning ? runSpeed : walkSpeed;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();
        }

        Vector3 direction = forward * input.y + right * input.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        if (direction.sqrMagnitude > 0f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;

        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsName("Attacking") ||
            (
                animator.IsInTransition(0) &&
                animator.GetNextAnimatorStateInfo(0).IsName("Attacking")
            );
        bool isAttackPressed = keyboard.spaceKey.wasPressedThisFrame;

        if (!isAttacking && !isAttackPressed)
        {
            controller.Move(velocity * Time.deltaTime);

            float animationSpeed = !isMoving
                ? 0f
                : isRunning ? 1f : 0.5f;

            animator.SetFloat(
                SpeedHash,
                animationSpeed,
                0.1f,
                Time.deltaTime);
        }

        if (isAttackPressed && !isAttacking && attackController.CanAttack)
        {
            int totalTargetsHit = attackController.ExecuteAttack(transform.position);
            Debug.Log($"Player attacked and hit {totalTargetsHit} targets.");
            animator.SetTrigger(AttackHash);
        }
    }

    private void OnHealthChanged(float newHealth)
    {
        Debug.Log($"Player health changed: {newHealth}");
        GameManager.Instance.ChangePlayerHealth(newHealth);
    }

    private void OnDeath()
    {
        Debug.Log("Player has died.");
        GameManager.Instance.GameOver();
        Destroy(gameObject);
    }

    private void ShowDamagePopup(float damage)
    {
        if (damagePopupPrefab == null) return;

        Vector3 position = transform.position 
            + controller.center 
            + Vector3.up * (controller.height / 2f + 1f); // 1f accounts for character's excluded head height from the CharacterController

        DamagePopup damagePopup = Instantiate(damagePopupPrefab, position, Quaternion.identity);

        damagePopup.Initialize(damage);
    }
}
