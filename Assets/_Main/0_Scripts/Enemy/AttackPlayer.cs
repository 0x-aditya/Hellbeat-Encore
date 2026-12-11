using System.Collections;
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 20f;
    [SerializeField] private float originHeight = 1f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Debug colours")]
    [SerializeField] private Renderer targetRenderer; // auto-found if empty
    [SerializeField] private Color windupColor = Color.blue;
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    public bool IsAttacking { get; private set; }

    private PlayerHealth _player;
    private Material _mat;
    private Color _baseColor;

    // for gizmos
    private Vector3 _rayStart, _rayEnd;
    private float _rayVisibleUntil;
    private bool _rayHitPlayer;

    void Start()
    {
        _player = FindAnyObjectByType<PlayerHealth>();
        if (!targetRenderer) targetRenderer = GetComponentInChildren<Renderer>();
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
            if (!_player) return false;
            Vector3 origin = transform.position + Vector3.up * originHeight;
            return Vector3.Distance(origin, _player.AimPoint) <= attackRange;
        }
    }

    public bool BeginAttack(float windupTime)
    {
        if (IsAttacking || !_player) return false;
        if (!IsInRange) return false;

        StartCoroutine(AttackRoutine(windupTime));
        return true;
    }

    private IEnumerator AttackRoutine(float windupTime)
    {
        IsAttacking = true;

        // Slowly turn blue
        float t = 0f;
        while (t < windupTime)
        {
            t += Time.deltaTime;
            SetColor(Color.Lerp(_baseColor, windupColor, t / windupTime));
            yield return null;
        }

        SetColor(attackColor);
        FireRaycast();
        yield return new WaitForSeconds(flashDuration);

        SetColor(_baseColor);
        IsAttacking = false;
    }

    private void FireRaycast()
    {
        Vector3 origin = transform.position + Vector3.up * originHeight;
        Vector3 toPlayer = _player.AimPoint - origin;
        Vector3 dir = toPlayer.normalized;

        _rayStart = origin;
        _rayEnd = origin + dir * attackRange;
        _rayHitPlayer = false;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, attackRange, hitMask, QueryTriggerInteraction.Ignore))
        {
            _rayEnd = hit.point;
            if (hit.collider.GetComponentInParent<PlayerHealth>() == _player)
            {
                _rayHitPlayer = true;
                _player.TakeDamage(damage);
            }
        }

        _rayVisibleUntil = Time.time + 0.5f;
        Debug.DrawLine(_rayStart, _rayEnd, _rayHitPlayer ? Color.red : Color.yellow, 0.5f);
    }

    private void SetColor(Color c)
    {
        if (_mat) _mat.color = c;
    }

    private void OnDestroy()
    {
        if (_mat) Destroy(_mat);
    }

    private void OnDrawGizmos()
    {
        if (Time.time < _rayVisibleUntil)
        {
            Gizmos.color = _rayHitPlayer ? Color.red : Color.yellow;
            Gizmos.DrawLine(_rayStart, _rayEnd);
            Gizmos.DrawWireSphere(_rayEnd, 0.15f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * originHeight, attackRange);
    }
}