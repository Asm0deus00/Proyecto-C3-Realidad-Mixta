using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance { get; private set; }

    public bool  IsRacing  { get; private set; }
    public bool  IsPaused  { get; private set; }
    public bool  IsFinished { get; private set; }

    public float ElapsedTime => IsFinished ? _finalTime : (IsRacing ? Time.time - _startTime : 0f);
    public float FinalTime   => _finalTime;

    private float _startTime;
    private float _finalTime;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(Instance.gameObject); }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start() => StartRun();

    void Update()
    {
        if (!IsRacing) return;
        var input = ControllerInput.Instance;
        if (input == null) return;
        if (input.PauseTap)
        {
            if (IsPaused) ConfirmPauseSelection();
            else          Pause();
        }
    }

    public void StartRun()
    {
        _startTime     = Time.time;
        IsRacing       = true;
        IsPaused       = false;
        IsFinished     = false;
        Time.timeScale = 1f;
    }

    public void FinishRun()
    {
        if (!IsRacing || IsFinished) return;
        _finalTime = Time.time - _startTime;
        IsRacing   = false;
        IsFinished = true;
        Invoke(nameof(LoadEndScreen), 2f);
    }

    public void Pause()  { IsPaused = true;  Time.timeScale = 0f; }
    public void Resume() { IsPaused = false; Time.timeScale = 1f; }

    private void ConfirmPauseSelection()
    {
        float nav = ControllerInput.Instance?.MenuNav ?? 0f;
        if (nav < 0.5f) { Resume(); }
        else
        {
            Time.timeScale = 1f;
            Destroy(gameObject);
            SceneManager.LoadScene("Race");
        }
    }

    private void LoadEndScreen() => SceneManager.LoadScene("EndScreen");
}