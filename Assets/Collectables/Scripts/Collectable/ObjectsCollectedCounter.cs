using System;
using UnityEngine;

public static class ObjectsCollectedCounter
{
    private static int pointsCollected = 0;
    private static int spheresTouched = 0;

    /*damit k�nnen wir events hinzuf�gen, also eine action und deren name.
     * Alle methoden die �ber den namen aufgerufen werden // ObjectsCollectedCounter.OnTouchedChanged += touchedValueChanged; werden erneut aktiviert
     * Mit einem INNT deshalb Action<int>
     */
    public static event Action<int> OnCollectedPointsChanged; 
    public static event Action<int> OnTouchedChanged; 

    public static void addPointsCollected(int value)
    {
        pointsCollected += value;
        Debug.Log("Pillars collected:" + pointsCollected);

        //hier wird es aufgerufen. In evoke geben wir den int wert weiter
        OnCollectedPointsChanged?.Invoke(pointsCollected); 
    }

    public static void addSpheresTouched(int value)
    {
        spheresTouched += value;
        Debug.Log("Pillars touched:" + spheresTouched);

        OnTouchedChanged?.Invoke(spheresTouched);
    }

    public static int getPointsCollected()
    {
        return pointsCollected;
    }

    public static int getSpheresTouched()
    {
        return spheresTouched;
    }


}
