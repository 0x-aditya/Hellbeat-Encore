
using System.Collections;
using FMODUnity;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class PlayerAttack : MonoBehaviour
{
    private Animator _animator;
    private PlayerMovement _movement;

    public bool isAttacking = false;

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 0.25f;
    [SerializeField] private int numberOfAnimations = 2;
    [SerializeField] private float swordImpactSphereCastRadius = 2f;
    [SerializeField] private Transform swordImpactCastOrigin;
    [SerializeField] private float launchVelocity = 2f;
    [SerializeField] private GameObject smashParticle;

    [Header("Audio")]
    [SerializeField] private bool playSwordAudio;
    [SerializeField] private EventReference musicEventReference;

    [Header("Sword Collider")]
    [SerializeField] private GameObject swordCollider;
    [SerializeField] private float colliderExistenceTime;

    private float _lastAttackTime;

    public bool IsBlocking => Input.GetMouseButton(1);

    private CinemachineImpulseSource _impulseSource;
    private Transform _cam;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _movement = GetComponent<PlayerMovement>();
        _impulseSource = GetComponent<CinemachineImpulseSource>();

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            _cam = mainCamera.transform;
        }
        else
        {
            Debug.LogError("PlayerAttack: No active camera tagged MainCamera was found!");
        }
    }

    void Update()
    {
        // Do not allow attacks while the game is paused.
        if (Time.timeScale == 0f)
            return;

        // Do not attack while the cursor is visible.
        if (Cursor.visible)
            return;

        // Do not attack when clicking on UI.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        AttackInput();
    }

    private IEnumerator SpawnSwordCollider(int type)
    {
        if (swordCollider == null)
            yield break;

        swordCollider.SetActive(true);

        yield return new WaitForSeconds(colliderExistenceTime);

        swordCollider.SetActive(false);
    }

    void AttackInput()
    {
        if (isAttacking)
            return;

        if (Time.time - _lastAttackTime < attackCooldown)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            // Deal damage if an attack hitbox exists.
            AttackHitbox hitbox = GetComponentInChildren<AttackHitbox>();

            if (hitbox != null)
            {
                hitbox.DealDamage();
                print("hit!");
            }
            else
            {
                print("hitbox for player attack is null");
            }

            LookAtCameraDirection();

            SwordImpact();

            // Trigger sword ring effect if one exists.
            SwordRingStrike ringStrike =
                FindAnyObjectByType<SwordRingStrike>();

            if (ringStrike != null)
            {
                ringStrike.Strike();
            }

            // Play a random attack animation.
            if (_animator != null)
            {
                int random = Random.Range(1, numberOfAnimations + 1);
                _animator.SetTrigger($"Attack{random}");
            }

            StartCoroutine(SpawnSwordCollider(1));

            // Play sword audio.
            if (playSwordAudio)
            {
                var musicInstance =
                    RuntimeManager.CreateInstance(musicEventReference);

                musicInstance.start();
                musicInstance.release();
            }

            // Camera shake.
            if (_impulseSource != null)
            {
                _impulseSource.GenerateImpulse();
            }

            _lastAttackTime = Time.time;
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (_animator != null)
            {
                _animator.SetTrigger("Block1");
            }

            _lastAttackTime = Time.time;
        }
    }

    private void LookAtCameraDirection()
    {
        // Try to find the camera again if the reference is missing.
        if (_cam == null)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogWarning("PlayerAttack: Main camera is missing.");
                return;
            }

            _cam = mainCamera.transform;
        }

        Vector3 forward = _cam.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            return;

        transform.rotation =
            Quaternion.LookRotation(forward.normalized);
    }

    public void SwordImpact()
    {
        if (swordImpactCastOrigin == null)
            return;

        // Spawn impact particles if assigned.
        if (smashParticle != null)
        {
            GameObject smashParticleInstance = Instantiate(
                smashParticle,
                swordImpactCastOrigin.position,
                smashParticle.transform.rotation
            );

            Destroy(smashParticleInstance, 2f);
        }

        // Find nearby physics objects and launch them.
        Collider[] hits = Physics.OverlapSphere(
            swordImpactCastOrigin.position,
            swordImpactSphereCastRadius
        );

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;

            if (rb == null || rb.isKinematic)
                continue;

            Vector3 velocity = rb.linearVelocity;
            velocity.y = launchVelocity;
            rb.linearVelocity = velocity;
        }
    }

    private void OnDrawGizmos()
    {
        if (swordImpactCastOrigin == null)
            return;

        Gizmos.color = new Color(1f, 0.3f, 0.1f, 0.25f);

        Gizmos.DrawSphere(
            swordImpactCastOrigin.position,
            swordImpactSphereCastRadius
        );

        Gizmos.color = new Color(1f, 0.3f, 0.1f, 1f);

        Gizmos.DrawWireSphere(
            swordImpactCastOrigin.position,
            swordImpactSphereCastRadius
        );
    }
}
