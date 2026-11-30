using TMPro;
using UnityEngine;

public class CounterDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text collectedDisplay;
    [SerializeField] private TMP_Text touchedDisplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //wenn in ObjectsCounter die Action aufgerufen wird, soll erneut die methode aufgerufen werden
        ObjectsCollectedCounter.OnCollectedChanged += collectedValueChanged;
        ObjectsCollectedCounter.OnTouchedChanged += touchedValueChanged;

        collectedValueChanged(ObjectsCollectedCounter.getPillarsCollected()); //hatte davor ein int, aber ist schneller eigentlich in der methode von get direkt aufzurufen
        touchedValueChanged(ObjectsCollectedCounter.getPillarsTouched());
    }

    void collectedValueChanged(int value)
    {
        collectedDisplay.SetText(value.ToString());
    }

    void touchedValueChanged(int value)
    {
        touchedDisplay.SetText(value.ToString());
    }

}
