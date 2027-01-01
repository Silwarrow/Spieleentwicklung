using UnityEngine;


public class SphereLogic : MonoBehaviour
{

    Renderer render;
    bool hasBeenTouched;

    private SphereData sphereData;

    private System.Action onCollected; // wird beim Einsammeln aufgerufen, damit sich das Grid die Kugel merken kann


    void Awake()
    {
        render = GetComponent<Renderer>();
        hasBeenTouched = false;
    }

    // Initialisiert die Kugel mit den Daten aus der Bibliothek und einer Aktion, die beim Einsammeln ausgeführt wird
    public void Init(SphereData data, System.Action onCollected)
    {
        sphereData = data;
        this.onCollected = onCollected;
        render.material.color = sphereData.color;
    }



    void OnTriggerEnter(Collider col)
    {
        //if (col.collider.name == "Matt") für später falls wir nur collision mit tag "character/player" wollen
        // {
        if (hasBeenTouched)
        {
            return; // schon eingesammelt (z. B. mehrere Collider im selben Frame)
        } 
        
        hasBeenTouched = true;

        Debug.Log($"Collided with: {col.gameObject.name}", col.gameObject);
        ObjectsCollectedCounter.addSpheresTouched(1);
        ObjectsCollectedCounter.addPointsCollected(sphereData.points);

        onCollected?.Invoke(); // merken, damit die Kugel nach dem Neuladen des Chunks nicht wieder auftaucht
        Destroy(gameObject);

        // }
    }

}
