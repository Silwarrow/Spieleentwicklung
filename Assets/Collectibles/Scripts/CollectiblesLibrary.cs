using UnityEngine;

//ich will nur mal anmekrne das ich mich super smart fühle, weil ich das im praxis gelernt habe


/*Für alle:
 * So in meinen eigenen Worten erstellen wir ein "objekt" das ganz viele Daten speichern kann (das super cool zB, wenn ihr ganz viele sprites oder so habt und die immer ändert)
 * Der Code gibt nur so die Struktur her
 * Später wird es dann zu einem Objekt (sieht anderst aus) und das da unten ist der Pfad um in zu erstellen mit rechtsklick
 */
[CreateAssetMenu(fileName = "CollectiblesLibrary", menuName = "Scriptable Objects/CollectiblesLibrary")]
public class CollectiblesLibrary : ScriptableObject
{
    public SphereData[] pointSpheres;  //wir wollen ein array haben mit einem objekt (oder struct wie es in c# heißt. Und für unsere Sphären brauchen wir punkte und farbe :)-
    //später kann hier ein array für die energyballs hin
}

[System.Serializable]
public struct SphereData
{
    public int points;
    public Color color;
}

//idee von mir wenn ich zeit hab: unterschiedliche sfx wenn man die einsammelt