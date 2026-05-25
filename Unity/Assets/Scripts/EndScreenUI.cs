using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EndScreenUI : MonoBehaviour
{
    [Header("Result")]
    public TextMeshProUGUI finalTimeLabel;

    [Header("Buttons")]
    public Button restartButton;
    public Button quitButton;

    void Start()
    {
        var race = RaceManager.Instance;
        if (finalTimeLabel != null)
        {
            if (race != null)
                finalTimeLabel.text = HUD.FormatTime(race.FinalTime);
            else
                finalTimeLabel.text = "--:--.--";
        }

        restartButton?.onClick.AddListener(() =>
        {
            if (RaceManager.Instance != null) Destroy(RaceManager.Instance.gameObject);
            SceneManager.LoadScene("Race");
        });

        quitButton?.onClick.AddListener(Application.Quit);
    }
}