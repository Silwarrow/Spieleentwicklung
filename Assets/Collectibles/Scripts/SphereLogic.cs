using UnityEngine;

public class SphereLogic : MonoBehaviour
{

    Renderer render;
    bool hasBeenTouched;

    void Start()
    {
        render= GetComponent<Renderer>();
        hasBeenTouched= false;
    }



    void OnTriggerEnter(Collider col)
    {
        //if (col.collider.name == "Matt") für später falls wir nur collision mit tag "character/player" wollen
       // {
        render.material.color = Color.orange;
        Debug.Log($"Collided with: {col.gameObject.name}", col.gameObject);
        ObjectsCollectedCounter.addSpheresTouched(1);
        if (!hasBeenTouched)
        {
            ObjectsCollectedCounter.addPointsCollected(1);
            hasBeenTouched = true;
            //Destroy(gameObject);
        }

        // }
    }

}
