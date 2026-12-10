using UnityEngine;


public class SphereLogic : MonoBehaviour
{

    Renderer render;
    bool hasBeenTouched;

    //------- teil für library
    [SerializeField] private CollectiblesLibrary library;  //librarys muss man  auch am script anhängen btw

    private SphereData sphereData;

    void Start()
    {
        render= GetComponent<Renderer>();
        hasBeenTouched= false;


        sphereData = library.pointSpheres[Random.Range(0, library.pointSpheres.Length)];
        render.material.color = sphereData.color;
    }



    void OnTriggerEnter(Collider col)
    {
        //if (col.collider.name == "Matt") für später falls wir nur collision mit tag "character/player" wollen
       // {
        render.material.color = Color.white;
        Debug.Log($"Collided with: {col.gameObject.name}", col.gameObject);
        ObjectsCollectedCounter.addSpheresTouched(1);
        if (!hasBeenTouched)
        {
            ObjectsCollectedCounter.addPointsCollected(sphereData.points);
            hasBeenTouched = true;
            //Destroy(gameObject);
        }

        // }
    }

}
