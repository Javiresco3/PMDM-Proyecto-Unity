using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [System.Serializable]
    public class EnemyGroup
    {
        [SerializeField] private EnemyMovement enemyPrefab;
        [SerializeField] private int count = 3;
        [SerializeField] private float spawnInterval = 1.2f;
        [SerializeField] private float delayBeforeGroup = 0f;

        public EnemyMovement EnemyPrefab => enemyPrefab;
        public int Count => count;
        public float SpawnInterval => spawnInterval;
        public float DelayBeforeGroup => delayBeforeGroup;
    }

    [System.Serializable]
    public class Wave
    {
        [SerializeField] private string waveName = "Oleada 1";
        [SerializeField] private EnemyGroup[] enemyGroups;

        public string WaveName => waveName;
        public EnemyGroup[] EnemyGroups => enemyGroups;
    }

    public enum WaveState
    {
        WaitingToStart,
        Spawning,
        WaveInProgress,
        Cooldown,
        Completed
    }

    [Header("Configuración de Oleadas")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private WaypointPath waypointPath;
    [SerializeField] private Transform enemiesContainer;

    private int currentWaveIndex = 0;
    private int activeEnemies = 0;
    private int activeSpawnRoutines = 0;
    private WaveState currentState = WaveState.WaitingToStart;
    private float countdownTimer = 0f;

    public event Action<int, int> OnWaveChanged;
    public event Action<float> OnCountdownTick;
    public event Action OnAllWavesCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (waves == null || waves.Length == 0)
        {
            Debug.LogWarning("[WaveManager] No hay oleadas configuradas en el Inspector.");
            return;
        }

        countdownTimer = timeBetweenWaves;
        currentState = WaveState.Cooldown;
    }

    private void Update()
    {
        if (currentState == WaveState.Cooldown)
        {
            countdownTimer -= Time.deltaTime;
            OnCountdownTick?.Invoke(Mathf.Max(0f, countdownTimer));

            if (countdownTimer <= 0f)
            {
                StartNextWave();
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void StartNextWave()
    {
        if (currentWaveIndex >= waves.Length)
        {
            currentState = WaveState.Completed;
            OnAllWavesCompleted?.Invoke();
            return;
        }

        OnWaveChanged?.Invoke(currentWaveIndex + 1, waves.Length);
        LaunchWaveGroups(waves[currentWaveIndex]);
    }

    private void LaunchWaveGroups(Wave wave)
    {
        currentState = WaveState.Spawning;
        activeSpawnRoutines = 0;

        if (wave.EnemyGroups != null)
        {
            for (int g = 0; g < wave.EnemyGroups.Length; g++)
            {
                EnemyGroup group = wave.EnemyGroups[g];
                if (group == null || group.EnemyPrefab == null || group.Count <= 0)
                {
                    continue;
                }

                activeSpawnRoutines++;
                StartCoroutine(SpawnGroupRoutine(group));
            }
        }

        if (activeSpawnRoutines == 0)
        {
            currentState = WaveState.WaveInProgress;
            CheckWaveCompletion();
        }
    }

    private IEnumerator SpawnGroupRoutine(EnemyGroup group)
    {
        if (group.DelayBeforeGroup > 0f)
        {
            yield return new WaitForSeconds(group.DelayBeforeGroup);
        }

        for (int i = 0; i < group.Count; i++)
        {
            SpawnEnemy(group.EnemyPrefab);

            if (i < group.Count - 1)
            {
                yield return new WaitForSeconds(group.SpawnInterval);
            }
        }

        activeSpawnRoutines = Mathf.Max(0, activeSpawnRoutines - 1);

        if (activeSpawnRoutines == 0)
        {
            currentState = WaveState.WaveInProgress;
            CheckWaveCompletion();
        }
    }

    private void SpawnEnemy(EnemyMovement prefab)
    {
        if (prefab == null || waypointPath == null)
        {
            return;
        }

        Transform firstWaypoint = waypointPath.GetWaypoint(0);
        if (firstWaypoint == null)
        {
            return;
        }

        Vector3 spawnPos = new Vector3(firstWaypoint.position.x, firstWaypoint.position.y, 0f);
        EnemyMovement newEnemy = Instantiate(prefab, spawnPos, Quaternion.identity, enemiesContainer);
        newEnemy.SetPath(waypointPath);
        activeEnemies++;
    }

    public void OnEnemyDefeated()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
        CheckWaveCompletion();
    }

    private void CheckWaveCompletion()
    {
        if (currentState == WaveState.WaveInProgress && activeEnemies == 0)
        {
            currentWaveIndex++;

            if (currentWaveIndex >= waves.Length)
            {
                currentState = WaveState.Completed;
                OnAllWavesCompleted?.Invoke();
            }
            else
            {
                currentState = WaveState.Cooldown;
                countdownTimer = timeBetweenWaves;
            }
        }
    }

    public int CurrentWaveIndex => currentWaveIndex;
    public int TotalWaves => waves != null ? waves.Length : 0;
    public WaveState CurrentState => currentState;
}