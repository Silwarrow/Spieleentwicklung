using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class FlightDurationDisplay : MonoBehaviour
{

    [SerializeField] Slider durationSlider;
    [SerializeField] Button resetButton;
    [SerializeField] float decreaseSpeed = 1f;

    float currentValue;
    float startingValue;

    bool shouldDecrease = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentValue = durationSlider.value;
        startingValue = durationSlider.value;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentValue > 0 && shouldDecrease)
        {
            currentValue = Mathf.Max(0, currentValue - decreaseSpeed * Time.deltaTime); //deltatime damit pro sekunde ist statt frame
            //btw mathf sehr cool weil egal was ihr rechnet, so falls es minus wird macht es trotzdem 0 also keine lauter if stateents
            durationSlider.value = currentValue;
        }
    }

    public void resetPressed()
    {
        StartCoroutine(ResetDuration()); 
    }
    //couroutines habe ich mal wegen einem anderen game von so einem tutorial genommen
    //ich verstehe sie nicht ganz und die syntax cra´zy aber man kann mit dennen warten
    //besonderst wenn erst so 1 fertig sein muss und uh yeah.-..

    private IEnumerator ResetDuration()
    {
        shouldDecrease = false;

        durationSlider.value = startingValue;
        currentValue = startingValue;

        yield return new WaitForSeconds(0.8f); //ich wollte halt das der slider bei reset kurz wartet weil es sonst janky aussah
        //können wir aber später entfernen idunno

        shouldDecrease = true;
    }

}
