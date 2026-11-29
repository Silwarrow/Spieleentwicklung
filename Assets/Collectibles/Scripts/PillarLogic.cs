using UnityEngine;

public class PillarLogic : MonoBehaviour
{

    Renderer render;

    void Start()
    {
        render= GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider col)
    {
        //if (col.collider.name == "Matt")
       // {
         render.material.color = Color.orange;
        Debug.Log($"Collided with: {col.gameObject.name}", col.gameObject);
        // }
    }

}
