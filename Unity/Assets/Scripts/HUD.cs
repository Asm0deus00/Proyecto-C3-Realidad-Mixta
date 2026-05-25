using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    [Header("Speed")]
    public TextMeshProUGUI speedText;

    [Header("Timer")]
    public TextMeshProUGUI timerText;

    [Header("Turbo")]
    public Image      turboBarFill;
    public GameObject turboReadyIndicator;
    public GameObject turboActiveIndicator;

    [Header("Pause Overlay")]
    public GameObject pauseOverlay;

    [Header("Finish Banner")]
    public GameObject finishBanner;
    public TextMeshProUGUI finalTimeText;

    private CarController _car;
    private RaceManager   _race;

    void Update()
    {
        if (_car  == null) _car  = FindObjectOfType<CarController>();
        if (_race == null) _race = RaceManager.Instance;

        UpdateSpeed();
        UpdateTimer();
        UpdateTurbo();
        UpdatePause();
        UpdateFinish();
    }

    void UpdateSpeed()
    {
        if (_car == null || speedText == null) return;
        int kmh = Mathf.Max(0, Mathf.RoundToInt(_car.CurrentSpeedKmh));
        speedText.text = $"{kmh}<size=55%> km/h</size>";
    }

    void UpdateTimer()
    {
        if (_race == null || timerText == null) return;
        timerText.text = FormatTime(_race.ElapsedTime);
    }

    void UpdateTurbo()
    {
        if (_car == null) return;
        if (turboBarFill          != null) turboBarFill.fillAmount = _car.TurboCharge;
        if (turboReadyIndicator   != null) turboReadyIndicator.SetActive(_car.TurboCharge >= 1f && !_car.TurboIsActive);
        if (turboActiveIndicator  != null) turboActiveIndicator.SetActive(_car.TurboIsActive);
    }

    void UpdatePause()
    {
        if (pauseOverlay == null || _race == null) return;
        pauseOverlay.SetActive(_race.IsPaused);
    }

    void UpdateFinish()
    {
        if (finishBanner == null || _race == null) return;
        bool finished = _race.IsFinished;
        finishBanner.SetActive(finished);
        if (finished && finalTimeText != null)
            finalTimeText.text = "FINAL: " + FormatTime(_race.FinalTime);
    }

    public static string FormatTime(float t)
    {
        t = Mathf.Max(0f, t);
        int m  = Mathf.FloorToInt(t / 60f);
        int s  = Mathf.FloorToInt(t % 60f);
        int ms = Mathf.FloorToInt((t * 100f) % 100f);
        return $"{m:00}:{s:00}.<size=75%>{ms:00}</size>";
    }
}