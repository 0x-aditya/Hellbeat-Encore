using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyManager : ScriptLibrary.Singletons.Singleton<EnemyManager>
{
    [SerializeField] private List<AttackPlayer> enemies = new List<AttackPlayer>();
    [SerializeField, Range(0f, 1f)] private float attackChance = 0.6f;
    [SerializeField] private int maxRetries = 10;

    [Header("Respawn")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float minSpawnDistance = 8f;
    [SerializeField] private float maxSpawnDistance = 15f;
    [SerializeField] private float respawnDelay = 2f;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private bool snapToNavMesh = true;
    [SerializeField] private int spawnAttempts = 15;

    private RhythmHandler _handler;
    private readonly List<AttackPlayer> _candidates = new List<AttackPlayer>();

    void Start()
    {
        if (enemies.Count == 0)
            enemies.AddRange(FindObjectsByType<AttackPlayer>(FindObjectsSortMode.None));

        _handler = RhythmHandler.Instance;
        if (_handler) _handler.OnSpawn += OnNoteSpawned;
    }

    void OnDestroy()
    {
        if (_handler) _handler.OnSpawn -= OnNoteSpawned;
    }

    public void Register(AttackPlayer enemy)   { if (enemy && !enemies.Contains(enemy)) enemies.Add(enemy); }
    public void Unregister(AttackPlayer enemy) { enemies.Remove(enemy); }

    public void OnEnemyDied(AttackPlayer enemy)
    {
        if (enemy) Unregister(enemy);
        StartCoroutine(RespawnAfterDelay());
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if (!enemyPrefab || !player) return;

        Vector3 pos = player.position;
        bool found = false;

        for (int i = 0; i < spawnAttempts && !found; i++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            float dist = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 candidate = player.position + new Vector3(dir.x, 0f, dir.y) * dist;

            if (Physics.Raycast(candidate + Vector3.up * 50f, Vector3.down, out RaycastHit hit,
                    100f, groundMask, QueryTriggerInteraction.Ignore))
                candidate = hit.point;
            else
                candidate.y = player.position.y;

            if (snapToNavMesh)
            {
                if (!NavMesh.SamplePosition(candidate, out NavMeshHit navHit, 3f, NavMesh.AllAreas))
                    continue;
                candidate = navHit.position;
            }

            pos = candidate;
            found = true;
        }

        if (!found)
        {
            return;
            print("cannot spawn");
        }

        GameObject go = Instantiate(enemyPrefab, pos, Quaternion.identity);

        Vector3 look = player.position - go.transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
            go.transform.rotation = Quaternion.LookRotation(look);

        Register(go.GetComponent<AttackPlayer>());
    }

    private void OnNoteSpawned()
    {
        if (Random.value > attackChance) return;

        _candidates.Clear();
        foreach (var e in enemies)
            if (e && e.gameObject.activeInHierarchy && !e.IsAttacking)
                _candidates.Add(e);

        int tries = 0;
        while (_candidates.Count > 0 && tries < maxRetries)
        {
            tries++;
            int index = Random.Range(0, _candidates.Count);
            AttackPlayer chosen = _candidates[index];

            if (chosen.BeginAttack(_handler.travelTime))
                return;

            _candidates.RemoveAt(index);
        }
    }
}