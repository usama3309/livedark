using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float totalTime = 60f; // Set the timer duration
    private float timeRemaining;
    private bool isTimerActive = false; // Timer is disabled initially

    public TMP_Text timerText; // Assign this in the Inspector
    public TMP_Text StatusOfTime; // Assign this in the Inspector

    void Start()
    {
        timeRemaining = totalTime;
    }

    void Update()
    {
        // Check for "T" key press to toggle the timer
        if (Input.GetKeyDown(KeyCode.T))
        {
            isTimerActive = !isTimerActive; // Toggle the timer state
            StatusOfTime.text = "Time is: "+(isTimerActive==true?"Enable":"Disable");
        }

        if (isTimerActive && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerDisplay();
        }
        else if (timeRemaining <= 0)
        {
            RestartGame();
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();
        }
        Debug.Log("time remaining:" + timeRemaining.ToString());
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Restart the current scene
    }
}
