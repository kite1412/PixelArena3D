using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(AttackController))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(DamagePopup))]
public class EnemyController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int AttackedHash = Animator.StringToHash("Attacked");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    public EnemyData enemyData;

    private Health health;
    private NavMeshAgent navMeshAgent;
    private AttackController attackController;
    private Animator animator;
    private CapsuleCollider collider;
    private Canvas healthBarCanvas;
    private Canvas damagePopupCanvas;
    private DamagePopup damagePopup;

    private float nextAttackTime = 0f;
    private bool isDeadPending = false;
    private Vector3 lastTargetDirection;
    private Image healthBarFill;
    public Vector3 targetPosition;
    public Action<EnemyController> OnDeath;

    void Awake()
    {
        health = GetComponent<Health>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        attackController = GetComponent<AttackController>();
        animator = GetComponentInChildren<Animator>();
        collider = GetComponent<CapsuleCollider>();
        damagePopup = GetComponent<DamagePopup>();

        navMeshAgent.stoppingDistance = attackController.attackData.range;
        health.MaxHealth = enemyData.health;
        health.OnDeath += PlayDeathAnimation;

        collider.height = enemyData.height;
        collider.radius = enemyData.height;
        collider.center = new Vector3(0f, enemyData.height, 0f);        

        health.OnDamageTaken += ShowDamagePopup;
    }

    void Start()
    {
        Bounds colliderBounds = collider.bounds;
        healthBarCanvas = transform.Find("HealthBar").GetComponentInChildren<Canvas>();

        if (healthBarCanvas.TryGetComponent(out RectTransform rectTransform))
        {
            rectTransform.position = new Vector3(colliderBounds.center.x - rectTransform.sizeDelta.x / 2f, 
                colliderBounds.max.y + 0.2f, 
                colliderBounds.center.z);

            healthBarFill = rectTransform.Find("Health").transform.Find("Fill").GetComponent<Image>();
            healthBarFill.sprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1),
                new Vector2(0f, 0f)
            );

            healthBarFill.type = Image.Type.Filled;
            healthBarFill.fillMethod = Image.FillMethod.Horizontal;
            healthBarFill.fillOrigin = (int)Image.OriginHorizontal.Right;

            health.OnHealthChanged += OnHealthChanged;
        }

        damagePopupCanvas = transform.Find("DamagePopup").GetComponent<Canvas>();

        if (damagePopupCanvas.TryGetComponent(out RectTransform damageRectTransform))
            damageRectTransform.position = new Vector3(colliderBounds.center.x, 
                colliderBounds.max.y + (healthBarCanvas != null ? 1.5f : 0.5f), 
                colliderBounds.center.z);
    }

    void Update()
    {
        if (targetPosition == null || isDeadPending) return;

        Vector3 currentPosition = transform.position;

        lastTargetDirection = (targetPosition - currentPosition).normalized;

        float distance = Vector3.Distance(currentPosition, targetPosition);
        bool shouldMove = distance > navMeshAgent.stoppingDistance;

        navMeshAgent.isStopped = !shouldMove;

        animator.SetFloat(
            SpeedHash, 
            shouldMove ? 1f : 0f,
            0.1f,
            Time.deltaTime);

        if (shouldMove)
        {
            nextAttackTime = 0f;
            navMeshAgent.SetDestination(targetPosition);
        }
        else
        {
            if (nextAttackTime != 0f)
            {
                if (Time.time >= nextAttackTime)
                {
                    animator.SetTrigger(AttackHash);
                    attackController.ExecuteAttack(currentPosition + lastTargetDirection * navMeshAgent.stoppingDistance);
                    nextAttackTime = Time.time + attackController.attackData.cooldown;
                }
            }
            else
                nextAttackTime = Time.time + attackController.attackData.cooldown;
        }
    }

    void OnDestroy()
    {
        OnDeath?.Invoke(this);
    }

    public void FadeOutAndDestroy()
    {
        SkinnedMeshRenderer meshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        isDeadPending = true;
        healthBarCanvas.enabled = false;

        StartCoroutine(AnimationUtil.FadeOut(meshRenderer, 1f, () =>
        {
            Destroy(gameObject);
        }));
    }

    private void OnHealthChanged(float newHealth)
    {
        if (newHealth > 0)
            animator.SetTrigger(AttackedHash);

        if (healthBarFill != null)
            healthBarFill.fillAmount = newHealth / enemyData.health;
    }

    private void PlayDeathAnimation()
    {
        animator.SetTrigger(DeathHash);
    }

    private void ShowDamagePopup(float damage)
    {
        if (damagePopup != null)
            damagePopup.Initialize(damage);
    }
}
