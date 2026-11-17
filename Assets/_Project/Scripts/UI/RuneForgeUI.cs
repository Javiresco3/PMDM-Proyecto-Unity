using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RuneForgeUI : MonoBehaviour
{
    [System.Serializable]
    public class RuneSlotUI
    {
        [SerializeField] private GameObject rootObject;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text keyLabelText;

        public GameObject RootObject => rootObject;
        public Image BackgroundImage => backgroundImage;
        public TMP_Text KeyLabelText => keyLabelText;
    }

    [Header("Casillas de la Secuencia (Máximo soportado)")]
    [SerializeField] private RuneSlotUI[] runeSlots;

    [Header("Barra de Tiempo y Estado")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private Image timerFillImage;
    [SerializeField] private TMP_Text statusText;

    [Header("Colores por Elemento")]
    [SerializeField] private Color fireColor = new Color(0.85f, 0.25f, 0.2f, 1f);
    [SerializeField] private Color iceColor = new Color(0.2f, 0.7f, 0.9f, 1f);
    [SerializeField] private Color natureColor = new Color(0.25f, 0.75f, 0.35f, 1f);
    [SerializeField] private Color arcaneColor = new Color(0.65f, 0.3f, 0.85f, 1f);

    [Header("Colores de Estado")]
    [SerializeField] private Color completedStepColor = new Color(0.25f, 0.25f, 0.25f, 0.6f);
    [SerializeField] private Color lockedSlotColor = new Color(0.45f, 0.12f, 0.12f, 0.9f);
    [SerializeField] private Color normalTimerColor = new Color(1f, 0.84f, 0f, 1f);
    [SerializeField] private Color lockedTimerColor = new Color(1f, 0.23f, 0.23f, 1f);

    [Header("Referencias")]
    [SerializeField] private RuneForgeManager runeForgeManager;

    private bool isSubscribed = false;

    private void Start()
    {
        if (runeForgeManager == null)
        {
            runeForgeManager = RuneForgeManager.Instance;
        }

        SubscribeToEvents();

        if (runeForgeManager != null && runeForgeManager.CurrentSequence != null)
        {
            HandleSequenceUpdated(runeForgeManager.CurrentSequence, runeForgeManager.CurrentStepIndex);
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || runeForgeManager == null)
        {
            return;
        }

        runeForgeManager.OnSequenceUpdated += HandleSequenceUpdated;
        runeForgeManager.OnTimerUpdated += HandleTimerUpdated;
        runeForgeManager.OnLockoutChanged += HandleLockoutChanged;
        runeForgeManager.OnSequenceCompleted += HandleSequenceCompleted;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || runeForgeManager == null)
        {
            return;
        }

        runeForgeManager.OnSequenceUpdated -= HandleSequenceUpdated;
        runeForgeManager.OnTimerUpdated -= HandleTimerUpdated;
        runeForgeManager.OnLockoutChanged -= HandleLockoutChanged;
        runeForgeManager.OnSequenceCompleted -= HandleSequenceCompleted;
        isSubscribed = false;
    }

    private void HandleSequenceUpdated(RuneForgeManager.RuneType[] sequence, int currentIndex)
    {
        if (runeSlots == null || sequence == null)
        {
            return;
        }

        for (int i = 0; i < runeSlots.Length; i++)
        {
            RuneSlotUI slot = runeSlots[i];
            if (slot == null)
            {
                continue;
            }

            bool isActiveSlot = i < sequence.Length;
            if (slot.RootObject != null)
            {
                slot.RootObject.SetActive(isActiveSlot);
            }

            if (!isActiveSlot)
            {
                continue;
            }

            RuneForgeManager.RuneType rune = sequence[i];

            if (slot.KeyLabelText != null)
            {
                slot.KeyLabelText.text = RuneForgeManager.GetKeyLabel(rune);
            }

            if (slot.BackgroundImage != null)
            {
                slot.BackgroundImage.color = (i < currentIndex) ? completedStepColor : GetElementColor(rune);
            }
        }

        if (statusText != null && (runeForgeManager == null || !runeForgeManager.IsLocked))
        {
            statusText.text = "Forja Rúnica";
        }
    }

    private void HandleTimerUpdated(float remainingTime, float maxTime, bool isLockedState)
    {
        if (timerSlider != null)
        {
            timerSlider.maxValue = maxTime > 0f ? maxTime : 1f;
            timerSlider.value = remainingTime;
        }

        if (timerFillImage != null)
        {
            timerFillImage.color = isLockedState ? lockedTimerColor : normalTimerColor;
        }
    }

    private void HandleLockoutChanged(bool isLocked)
    {
        if (isLocked)
        {
            if (runeSlots != null)
            {
                for (int i = 0; i < runeSlots.Length; i++)
                {
                    RuneSlotUI slot = runeSlots[i];
                    if (slot != null && slot.BackgroundImage != null)
                    {
                        slot.BackgroundImage.color = lockedSlotColor;
                    }
                }
            }

            if (statusText != null)
            {
                statusText.text = "¡Fallo! Bloqueado (2s)";
            }
        }
        else if (statusText != null)
        {
            statusText.text = "Forja Rúnica";
        }
    }

    private void HandleSequenceCompleted(int reward)
    {
        if (statusText != null)
        {
            statusText.text = $"+{reward} Recursos";
        }
    }

    private Color GetElementColor(RuneForgeManager.RuneType rune)
    {
        switch (rune)
        {
            case RuneForgeManager.RuneType.Fire:
                return fireColor;
            case RuneForgeManager.RuneType.Ice:
                return iceColor;
            case RuneForgeManager.RuneType.Nature:
                return natureColor;
            case RuneForgeManager.RuneType.Arcane:
                return arcaneColor;
            default:
                return Color.white;
        }
    }
}