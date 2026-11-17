using System;
using UnityEngine;

public class RuneForgeManager : MonoBehaviour
{
    public static RuneForgeManager Instance { get; private set; }

    public enum RuneType
    {
        Fire = 0,    // Q
        Ice = 1,     // W
        Nature = 2,  // E
        Arcane = 3   // R
    }

    [Header("Configuración de Forja (Escalable por Nivel)")]
    [SerializeField] private int sequenceLength = 4;
    [SerializeField] private float sequenceTimeLimit = 6f;
    [SerializeField] private float lockoutDuration = 2f;
    [SerializeField] private int resourceReward = 25;

    private RuneType[] currentSequence;
    private int currentStepIndex = 0;
    private float timer = 0f;
    private bool isLocked = false;

    public event Action<RuneType[], int> OnSequenceUpdated;
    public event Action<float, float, bool> OnTimerUpdated;
    public event Action<bool> OnLockoutChanged;
    public event Action<int> OnSequenceCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        int safeLength = Mathf.Max(1, sequenceLength);
        currentSequence = new RuneType[safeLength];
    }

    private void Start()
    {
        GenerateNewSequence();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (isLocked)
        {
            UpdateLockoutTimer();
            return;
        }

        UpdateSequenceTimer();
        HandleRuneInput();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void UpdateLockoutTimer()
    {
        timer -= Time.deltaTime;
        OnTimerUpdated?.Invoke(Mathf.Max(0f, timer), lockoutDuration, true);

        if (timer <= 0f)
        {
            isLocked = false;
            OnLockoutChanged?.Invoke(false);
            GenerateNewSequence();
        }
    }

    private void UpdateSequenceTimer()
    {
        if (sequenceTimeLimit <= 0f)
        {
            return;
        }

        timer -= Time.deltaTime;
        OnTimerUpdated?.Invoke(Mathf.Max(0f, timer), sequenceTimeLimit, false);

        if (timer <= 0f)
        {
            GenerateNewSequence();
        }
    }

    private void HandleRuneInput()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ProcessRunePress(RuneType.Fire);
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            ProcessRunePress(RuneType.Ice);
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            ProcessRunePress(RuneType.Nature);
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            ProcessRunePress(RuneType.Arcane);
        }
    }

    private void ProcessRunePress(RuneType pressedRune)
    {
        if (currentSequence == null || currentStepIndex >= currentSequence.Length)
        {
            return;
        }

        if (pressedRune == currentSequence[currentStepIndex])
        {
            currentStepIndex++;

            if (currentStepIndex >= currentSequence.Length)
            {
                CompleteSequence();
            }
            else
            {
                OnSequenceUpdated?.Invoke(currentSequence, currentStepIndex);
            }
        }
        else
        {
            TriggerLockout();
        }
    }

    private void CompleteSequence()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddGold(resourceReward);
        }

        OnSequenceCompleted?.Invoke(resourceReward);
        GenerateNewSequence();
    }

    private void TriggerLockout()
    {
        isLocked = true;
        timer = lockoutDuration;
        OnLockoutChanged?.Invoke(true);
        OnTimerUpdated?.Invoke(timer, lockoutDuration, true);
    }

    private void GenerateNewSequence()
    {
        if (currentSequence == null || currentSequence.Length == 0)
        {
            return;
        }

        for (int i = 0; i < currentSequence.Length; i++)
        {
            currentSequence[i] = (RuneType)UnityEngine.Random.Range(0, 4);
        }

        currentStepIndex = 0;
        timer = sequenceTimeLimit;
        OnSequenceUpdated?.Invoke(currentSequence, currentStepIndex);
        OnTimerUpdated?.Invoke(timer, sequenceTimeLimit, false);
    }

    public static string GetKeyLabel(RuneType rune)
    {
        switch (rune)
        {
            case RuneType.Fire:
                return "Q";
            case RuneType.Ice:
                return "W";
            case RuneType.Nature:
                return "E";
            case RuneType.Arcane:
                return "R";
            default:
                return "?";
        }
    }

    public RuneType[] CurrentSequence => currentSequence;
    public int CurrentStepIndex => currentStepIndex;
    public bool IsLocked => isLocked;
    public int ResourceReward => resourceReward;
}