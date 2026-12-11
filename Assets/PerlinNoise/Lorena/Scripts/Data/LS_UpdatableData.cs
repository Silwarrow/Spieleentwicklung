using UnityEngine;

[CreateAssetMenu(fileName = "LS_UpdatableData", menuName = "Scriptable Objects/WorldGeneration/")]
public class LS_UpdatableData : ScriptableObject
{
    public event System.Action OnValuesUpdated;
    public bool autoUpdate;

    protected virtual void OnValidate() //gets called when a vlaue is changed on the inspector
    {
        if (autoUpdate)
        {
            NotifyOfUpdatedValues();
        }
    }

    public void NotifyOfUpdatedValues()
    {
        if (OnValuesUpdated != null)
        {
            OnValuesUpdated();
        }
    }


}
