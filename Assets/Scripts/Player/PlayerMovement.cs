using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Transform planet;
    [SerializeField] Transform target;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float heightOffset = 1f;
    [SerializeField] float minAngle = 50f;
    [SerializeField] float maxAngle = 130f;
    [SerializeField] float attackRange = 3f;

    public static bool isAttacking;
    public static bool hasTarget;

    private float lockDistance;
    private float currentAngle;
    private float targetAngle;
    private bool isMoving;
    private SpriteRenderer sprite;
    private Animator animator;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        isAttacking = false;
        lockDistance = planet.GetComponent<CircleCollider2D>().radius * planet.transform.localScale.x + heightOffset;
        Vector3 dir = (transform.position - planet.position).normalized;
        currentAngle = Mathf.Atan2(dir.y, dir.x);
    }

    void Update()
    {
        if (GameManager.isPausing) return;

        if (!hasTarget) FreeMove();

        hasTarget = false;
        
        if (target != null)
        {
            Vector3 targetDir = (target.position - planet.position).normalized;
            targetAngle = Mathf.Atan2(targetDir.y, targetDir.x);
        }

        if (isMoving)
        {
            MoveTowardsTarget();
        }

        Vector3 offset = new Vector3(Mathf.Cos(currentAngle), Mathf.Sin(currentAngle)) * lockDistance;
        transform.position = planet.position + offset;

        float lookAngle = (currentAngle * Mathf.Rad2Deg + 90f + 360f) % 360f;
        transform.rotation = Quaternion.Euler(0f, 0f, lookAngle);

        FlipSprite();

        animator.SetBool("isWalking", isMoving);
    }

    private void FreeMove()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
            
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;

            Vector3 dir = (mouseWorld - planet.position).normalized;
            targetAngle = Mathf.Atan2(dir.y, dir.x);
            target = null;
            isMoving = true;
        }
    }

    private void FlipSprite()
    {
        if (!isMoving) return;

        float deltaAngle = Mathf.DeltaAngle(currentAngle * Mathf.Rad2Deg, targetAngle * Mathf.Rad2Deg);

        sprite.flipX = deltaAngle > 0;
    }

    void MoveTowardsTarget()
    {
        // if outside the bounds, stop and move slightly inside
        float currentDeg = currentAngle * Mathf.Rad2Deg;
        if (currentDeg < minAngle)
        {
            currentAngle = (minAngle + 0.5f) * Mathf.Deg2Rad;
            isMoving = false;
            target = null;
        }
        else if (currentDeg > maxAngle)
        {
            currentAngle = (maxAngle - 0.5f) * Mathf.Deg2Rad;
            isMoving = false;
            target = null;
        }
        
        float deltaAngle = Mathf.DeltaAngle(currentAngle * Mathf.Rad2Deg, targetAngle * Mathf.Rad2Deg);
        float rotateDir = Mathf.Sign(deltaAngle);

        float angularSpeed = moveSpeed / lockDistance;
        float step = angularSpeed * Time.deltaTime * rotateDir;

        if (target && Mathf.Abs(deltaAngle) <= attackRange)
        {
            isAttacking = true;
            animator.SetTrigger("attack");
            target.GetComponent<Building>().ProcessAttack();

            isMoving = false;
            target = null;
        }
        else if (Mathf.Abs(deltaAngle) < Mathf.Abs(step * Mathf.Rad2Deg))
        {
            currentAngle = targetAngle;
            isMoving = false;
            target = null;
        }
        else
        {
            currentAngle += step;
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
    }

    public void SetNewTarget(Transform newTarget)
    {
        target = newTarget;
        isMoving = true;
    }

    public void PlayAttackAudio()
    {
        if (AudioManager.Instance) AudioManager.Instance.PlayAttackAudio();
    }
}
