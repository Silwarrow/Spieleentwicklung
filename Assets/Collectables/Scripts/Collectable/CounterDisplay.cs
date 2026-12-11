using TMPro;
using UnityEngine;

public class CounterDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text collectedPointsDisplay;
    [SerializeField] private TMP_Text touchedDisplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {

        //wenn in ObjectsCounter die Action aufgerufen wird, soll erneut die methode aufgerufen werden
        ObjectsCollectedCounter.OnCollectedPointsChanged += collectedValueChanged; 
        ObjectsCollectedCounter.OnTouchedChanged += touchedValueChanged;

        collectedValueChanged(ObjectsCollectedCounter.getPointsCollected()); //hatte davor ein int, aber ist schneller eigentlich in der methode von get direkt aufzurufen
        touchedValueChanged(ObjectsCollectedCounter.getSpheresTouched());
    }

    void OnDisable()
    {
    ObjectsCollectedCounter.OnCollectedPointsChanged -= collectedValueChanged;
    ObjectsCollectedCounter.OnTouchedChanged -= touchedValueChanged;
    }

    void collectedValueChanged(int value)
    {
        collectedPointsDisplay.SetText(value.ToString());
    }

    void touchedValueChanged(int value)
    {
        touchedDisplay.SetText(value.ToString());
    }

}
