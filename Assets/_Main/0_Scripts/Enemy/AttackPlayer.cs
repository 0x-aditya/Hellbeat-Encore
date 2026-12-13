
using System.Collections;
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 20f;
    [SerializeField] private float originHeight = 1f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Animation")]
    [SerializeField] private Animator enemyAnimator;

    [Header("Debug Colours")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color windupColor = Color.blue;
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    public bool IsAttacking { get; private set; }

    private PlayerHealth _player;
    private Material _mat;
    private Color _baseColor;

    private Vector3 _rayStart;
    private Vector3 _rayEnd;
    private float _rayVisibleUntil;
    private bool _rayHitPlayer;

    void Start()
    {
        _player = FindAnyObjectByType<PlayerHealth>();

        if (enemyAnimator == null)
        {
            enemyAnimator = GetComponentInChildren<Animator>();
        }

        if (!targetRenderer)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        if (targetRenderer)
        {
            _mat = targetRenderer.material;
            _baseColor = _mat.color;
        }
    }

    public bool IsInRange
    {
        get
        {
            if (!_player)
                return false;

            Vector3 origin =
                transform.position + Vector3.up * originHeight;

            return Vector3.Distance(origin, _player.AimPoint)
                <= attackRange;
        }
    }

    public bool BeginAttack(float windupTime)
    {
        if (IsAttacking || !_player)
            return false;

        if (!IsInRange)
            return false;

        StartCoroutine(AttackRoutine(windupTime));

        return true;
    }

    private IEnumerator AttackRoutine(float windupTime)
    {
        IsAttacking = true;

        // Wind-up colour.
        float t = 0f;

        while (t < windupTime)
        {
            t += Time.deltaTime;

            float progress = windupTime > 0f
                ? t / windupTime
                : 1f;

            SetColor(Color.Lerp(
                _baseColor,
                windupColor,
                progress
            ));

            yield return null;
        }

        // Play punch animation.
        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger("Punch");
        }

        SetColor(attackColor);

        FireRaycast();

        yield return new WaitForSeconds(flashDuration);

        SetColor(_baseColor);

        IsAttacking = false;
    }

    private void FireRaycast()
    {
        Vector3 origin =
            transform.position + Vector3.up * originHeight;

        Vector3 toPlayer = _player.AimPoint - origin;

        Vector3 dir = toPlayer.normalized;

        _rayStart = origin;
        _rayEnd = origin + dir * attackRange;
        _rayHitPlayer = false;

        if (Physics.Raycast(
            origin,
            dir,
            out RaycastHit hit,
            attackRange,
            hitMask,
            QueryTriggerInteraction.Ignore))
        {
            _rayEnd = hit.point;

            if (hit.collider.GetComponentInParent<PlayerHealth>() == _player)
            {
                _rayHitPlayer = true;

                _player.TakeDamage(damage);
            }
        }

        _rayVisibleUntil = Time.time + 0.5f;

        Debug.DrawLine(
            _rayStart,
            _rayEnd,
            _rayHitPlayer ? Color.red : Color.yellow,
            0.5f
        );
    }

    // Call this from your enemy movement AI.
    public void SetRunning(bool running)
    {
        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsRunning", running);
        }
    }

    private void SetColor(Color c)
    {
        if (_mat)
        {
            _mat.color = c;
        }
    }

    private void OnDestroy()
    {
        if (_mat)
        {
            Destroy(_mat);
        }
    }

    private void OnDrawGizmos()
    {
        if (Time.time < _rayVisibleUntil)
        {
            Gizmos.color = _rayHitPlayer
                ? Color.red
                : Color.yellow;

            Gizmos.DrawLine(_rayStart, _rayEnd);

            Gizmos.DrawWireSphere(_rayEnd, 0.15f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);

        Gizmos.DrawWireSphere(
            transform.position + Vector3.up * originHeight,
            attackRange
        );
    }
}
