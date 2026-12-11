using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : ScriptLibrary.Singletons.Singleton<EnemyManager>
{
    [SerializeField] private List<AttackPlayer> enemies = new List<AttackPlayer>();
    [SerializeField, Range(0f, 1f)] private float attackChance = 0.6f; 
    [SerializeField] private int maxRetries = 10;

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

    public void Register(AttackPlayer enemy)   { if (!enemies.Contains(enemy)) enemies.Add(enemy); }
    public void Unregister(AttackPlayer enemy) { enemies.Remove(enemy); }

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