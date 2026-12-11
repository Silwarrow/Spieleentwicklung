using UnityEngine;

[CreateAssetMenu(fileName = "LS_NoiseData", menuName = "Scriptable Objects/WorldGeneration/LS_NoiseData")]
public class LS_NoiseData : LS_UpdatableData
{
    public LS_Noise.NormalizeMode normalizeMode;

    public float noiseScale;

    public int octaves;
    [Range(0f, 1f)] public float persistance;
    public float lacunarity;

    public int seed;
    public Vector2 offset;

    protected override void OnValidate()
    {
        if (lacunarity < 1)
        {
            lacunarity = 1;
        }
        if (octaves < 0)
        {
           octaves = 0;
        }
        base.OnValidate(); //irgendwie weil beide methoden gleich heißen muss man den diese crazy method namen geben idunno
    }
}

