using System;
using UnityEngine;

public static class ObjectsCollectedCounter
{
    private static int pillarsCollected = 0;
    private static int pillarsTouched = 0;

    /*damit können wir events hinzufügen, also eine action und deren name.
     * Alle methoden die über den namen aufgerufen werden // ObjectsCollectedCounter.OnTouchedChanged += touchedValueChanged; werden erneut aktiviert
     * Mit einem INNT deshalb Action<int>
     */
    public static event Action<int> OnCollectedChanged;
    public static event Action<int> OnTouchedChanged;

    public static void addPillarsCollected(int value)
    {
        pillarsCollected += value;
        Debug.Log("Pillars collected:" + pillarsCollected);

        //hier wird es aufgerufen. In evoke geben wir den int wert weiter
        OnCollectedChanged?.Invoke(pillarsCollected);
    }

    public static void addPillarsTouched(int value)
    {
        pillarsTouched += value;
        Debug.Log("Pillars touched:" + pillarsTouched);

        OnTouchedChanged?.Invoke(pillarsTouched);
    }

    public static int getPillarsCollected()
    {
        return pillarsCollected;
    }

    public static int getPillarsTouched()
    {
        return pillarsTouched;
    }


}
