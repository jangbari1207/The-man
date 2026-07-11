using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Animator ani;
    private Vector2 moveDir;
    private SpriteRenderer sr;
    [SerializeField] private float jumpForce = 10f;
    private int jumpCount = 0;
    [SerializeField] private int maxJumpCount = 1;
    public bool isGrounded;
    private Attack attack;

    [SerializeField] private float dashForce = 12f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCooldown = 1f;   // 추가

    private bool isDashing;
    private float lastDashTime;                         // 추가

    private Vector2 spawnPoint;
    private DamageableResources myResources;
    private Collider2D myCollider;

    [Header("죽음 연출 설정")]
    [SerializeField] private GameObject deathPanel;
    private bool isDead = false;

    [SerializeField] private float footstepInterval = 0.45f;
    private float footstepTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        attack = GetComponent<Attack>();
        myResources = GetComponent<DamageableResources>();
        myCollider = GetComponent<Collider2D>();
        lastDashTime = -dashCooldown;
        spawnPoint = transform.position;
    }

    private void OnEnable()
    {
        if (myResources != null)
        {
            myResources.OnDamage += CheckDeath;
        }
    }

    private void OnDisable()
    {
        if (myResources != null)
        {
            myResources.OnDamage -= CheckDeath;
        }
    }

    private void CheckDeath(DamageResultData data)
    {
        if (isDead) return;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Hit);
        }

        if (myResources != null && myResources.IsDestroyed)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        isDashing = false;
        moveDir = Vector2.zero;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (attack != null)
        {
            attack.enabled = false;
        }

        if (myCollider != null)
        {
            myCollider.enabled = false;
        }

        if (ani != null)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Die);
            }

            ani.SetTrigger("Dead");
        }
        Boss1Move boss = FindFirstObjectByType<Boss1Move>();
        if (boss != null)
        {
            boss.ResetBoss();
        }
        Boss2Move boss2 = FindFirstObjectByType<Boss2Move>();
        if (boss2 != null)
        {
            boss2.ResetBoss();
        }
        StartCoroutine(ShowDeathPanelRoutine());
    }

    private IEnumerator ShowDeathPanelRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }
    }

    public void Respawn()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.linearVelocity = Vector2.zero;
        }

        transform.position = spawnPoint;

        if (myResources != null)
        {
            if (HpManager.Instance != null)
            {
                HpManager.Instance.PlayerCurrentHealth = myResources.MaxValue;
            }

            myResources.Initialize();
        }

        if (attack != null)
        {
            attack.enabled = true;
        }

        if (myCollider != null)
        {
            myCollider.enabled = true;
        }

        if (ani != null)
        {
            ani.SetFloat("Speed", 0f);
            ani.Play("Idle", 0, 0f);
        }

        isDead = false;

        HealthUI healthUI = FindFirstObjectByType<HealthUI>();
        if (healthUI != null)
        {
            healthUI.ResetUI();
        }
      
    }

    private void OnMove(InputValue value)
    {
        if (isDead) return;

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.dialoguePanel.activeSelf)
        {
            moveDir = Vector2.zero;
            return;
        }

        moveDir = value.Get<Vector2>();
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.dialoguePanel.activeSelf)
        {
            moveDir = Vector2.zero;
            ani.SetFloat("Speed", 0f);
            return;
        }

        if (moveDir.x < 0)
        {
            sr.flipX = true;
        }
        else if (moveDir.x > 0)
        {
            sr.flipX = false;
        }

        float moveSpeed = Mathf.Abs(moveDir.x);
        ani.SetFloat("Speed", moveSpeed > 0 ? 1f : 0f);

        bool canPlayFootstep = moveSpeed > 0 &&
                               !isDashing &&
                               isGrounded;

        footstepTimer -= Time.deltaTime;

        if (canPlayFootstep && footstepTimer <= 0f)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Move);
            }

            footstepTimer = footstepInterval;
        }

        // 대쉬 입력 + 쿨타임 1초
        if ((Keyboard.current.leftShiftKey.wasPressedThisFrame ||
             Keyboard.current.rightShiftKey.wasPressedThisFrame) &&
            !isDashing &&
            Time.time >= lastDashTime + dashCooldown)
        {
            Dash();
        }
    }

    private void OnJump(InputValue value)
    {
        if (isDead) return;

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.dialoguePanel.activeSelf)
        {
            return;
        }

        if (value.isPressed && jumpCount < maxJumpCount)
        {
            isGrounded = false;

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Jump);
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpCount++;
            ani.SetTrigger("Jump");
        }
    }

    private void Dash()
    {
        lastDashTime = Time.time;   // 쿨타임 시작
        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;

        ani.SetTrigger("Dash");

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.Dash);
        }

        float dir = sr.flipX ? -1f : 1f;

        rb.linearVelocity = new Vector2(dir * dashForce, 0f);

        yield return new WaitForSeconds(dashTime);

        isDashing = false;
    }

    private void FixedUpdate()
    {
        if (isDead || isDashing) return;

        float xMove = moveDir.x;
        rb.linearVelocity = new Vector2(xMove * speed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        CheckGrounded(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;
        CheckGrounded(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    private void CheckGrounded(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                jumpCount = 0;
                return;
            }
        }
    }
}