using UnityEngine;

public class EnergyLogic : MonoBehaviour
{
    Renderer render;
    bool hasBeenTouched;

    private EnergyData energyData;
    [SerializeField] private CollectiblesLibrary library;

    void Awake()
    {
        render = GetComponent<Renderer>();
        hasBeenTouched = false;
        energyData = library.energyData[0];
        render.material.color = energyData.color;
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

        Debug.Log($"Energy collected from: {col.gameObject.name}", col.gameObject);
        if (energyData.setToFull)
        {
            EnergyCounter.resetCurrentEnergy(EnergyCounter.startingEnergy);
            Debug.Log($"Set to full: {energyData.setToFull}");
        }
        else
        {
            EnergyCounter.addEnergy(energyData.energyGiven);
            Debug.Log($"Energy given: {energyData.energyGiven}");
        }
        Destroy(gameObject);

        // }
    }
}
