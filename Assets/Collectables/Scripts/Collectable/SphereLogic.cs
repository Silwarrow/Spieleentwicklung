using UnityEngine;


public class SphereLogic : MonoBehaviour
{

    Renderer render;
    bool hasBeenTouched;

    private SphereData sphereData;

    private PointId pId;
    private jitteredGrid owner;


    void Awake()
    {
        render = GetComponent<Renderer>();
        hasBeenTouched = false;
    }

    // Initialisiert die Kugel mit den Daten aus der Bibliothek, der eindeutigen Nummer und einer Referenz auf den Spawner
    public void Init(SphereData data, PointId pointId, jitteredGrid spawner)
    {
        sphereData = data;
        pId = pointId;
        owner = spawner;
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

        owner.MarkCollected(pId); // merken, damit die Kugel nach dem Neuladen des Chunks nicht wieder auftaucht
        Destroy(gameObject);

        // }
    }

}
