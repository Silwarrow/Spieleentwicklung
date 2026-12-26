using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;

    private bool hasTime = true;

    private void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime = Mathf.Max(0, remainingTime - Time.deltaTime);

        } else if (remainingTime < 0) {
            remainingTime = 0;
            hasTime = false;
            timerText.text = string.Format("{0:00}:{1:00}", 00, 00);
        }

            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public bool doesTimeRemain()
    {
        return hasTime;
    }
}
