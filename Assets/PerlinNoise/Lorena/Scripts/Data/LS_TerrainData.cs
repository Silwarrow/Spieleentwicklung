using UnityEngine;

[CreateAssetMenu(fileName = "LS_TerrainData", menuName = "Scriptable Objects/WorldGeneration/LS_TerrainData")]
public class LS_TerrainData : LS_UpdatableData
{
    public float uniformScale = 2f;

    public bool useFlatShading;
    public bool useFalloff;

    public float meshHeightMultiplier;
    public AnimationCurve meshHeightCurve; //lässt uns die gravity anpassen wie stark welche level effected werden

    public float minHeight
    {
        get
        {
            return uniformScale * meshHeightMultiplier * meshHeightCurve.Evaluate(0);
        }
    }

    public float maxHeight
    {
        get
        {
            return uniformScale * meshHeightMultiplier * meshHeightCurve.Evaluate(1);
        }
    }

}
