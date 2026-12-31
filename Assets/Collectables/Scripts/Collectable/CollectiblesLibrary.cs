using UnityEngine;

//ich will nur mal anmekrne das ich mich super smart f�hle, weil ich das im praxis gelernt habe


/*F�r alle:
 * So in meinen eigenen Worten erstellen wir ein "objekt" das ganz viele Daten speichern kann (das super cool zB, wenn ihr ganz viele sprites oder so habt und die immer �ndert)
 * Der Code gibt nur so die Struktur her
 * Sp�ter wird es dann zu einem Objekt (sieht anderst aus) und das da unten ist der Pfad um in zu erstellen mit rechtsklick
 */
[CreateAssetMenu(fileName = "CollectiblesLibrary", menuName = "Scriptable Objects/CollectiblesLibrary")]
public class CollectiblesLibrary : ScriptableObject
{
    public SphereData[] pointSpheres;  //wir wollen ein array haben mit einem objekt (oder struct wie es in c# hei�t. Und f�r unsere Sph�ren brauchen wir punkte und farbe :)-
                                       //sp�ter kann hier ein array f�r die energyballs hin

    public EnergyData[] energyData;
}

[System.Serializable]
public struct SphereData
{
    public int points;
    public Color color;
    [Range(0, 20)]
    public int weight;
}

[System.Serializable]
public struct EnergyData
{
    public int energyGiven;
    public Color color;
    public bool setToFull;
}

//idee von mir wenn ich zeit hab: unterschiedliche sfx wenn man die einsammelt