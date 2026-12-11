using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// This class is responsible for generating a noise map using Perlin noise.
/// </summary>


public static class LS_Noise
{

    public enum NormalizeMode
    {
        Local,
        Global
    }
    public static float[,] GenerateNoiseMap(int mapWidth, int mapHeight, int seed, float scale, int octaves, float persistance, float lacunarity, Vector2 offset, NormalizeMode normalizeMode)  //octaves = smoothness/wiederholungen
    {
        float[,] noiseMap = new float[mapWidth, mapHeight];

        System.Random prng = new System.Random(seed);
        Vector2[] octaveOffsets = new Vector2[octaves];

        float maxPossibleHeight = 0;

        float amplitude = 1;
        float frequency = 1;
        float noiseHeight = 0;


        for (int i = 0; i < octaves; i++)
        {
            float offsetX = prng.Next(-100000, 100000) + offset.x; //range, da tutorial meint bei zu hohen zahlen wiederholt sich die r�ckgabe �mmer
            float offsetY = prng.Next(-100000, 100000) - offset.y;
            octaveOffsets[i] = new Vector2(offsetX, offsetY);

            maxPossibleHeight += amplitude;
            amplitude *= persistance;
        }

        if (scale <= 0)
        {  //damit kein division durch 0 error falls 0 eingegeben wird
            scale = 0.0001f;
        }

        float maxLocalNoiseHeight = float.MinValue;
        float minLocalNoiseHeight = float.MaxValue;

        float halfWidth = mapWidth / 2f; //wir wollen die h�lfte der Map um Mittig bei scale "zoomed" zu k�nnen
        float halfHeight = mapHeight / 2f;


        for (int y = 0; y < mapHeight; y++)   //looo through the map
        {
            for (int x = 0; x < mapWidth; x++)
            {
                amplitude = 1;
                frequency = 1;
                noiseHeight = 0;

                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = (x-halfWidth + octaveOffsets[i].x) / scale * frequency;  //das unser yoff wie coding train  //frequency ist entfernung von sample points, h�he �ndert sich also mehr rapide
                    float sampleY = (y-halfHeight + octaveOffsets[i].y) / scale * frequency;  // das unser xoff

                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1;  //Die mathematik mapped unsere werte auf -1 zu 1
                    noiseHeight += perlinValue * amplitude;
                    amplitude *= persistance;
                    frequency *= lacunarity;
                }
                if (noiseHeight > maxLocalNoiseHeight)
                {
                    maxLocalNoiseHeight = noiseHeight;
                }
                else if (noiseHeight < minLocalNoiseHeight)
                {
                    minLocalNoiseHeight = noiseHeight;
                }
                noiseMap[x, y] = noiseHeight;
            }
        }
            for (int y = 0; y < mapHeight; y++)   //looo through the map
            {
                for (int x = 0; x < mapWidth; x++)
                {
                if (normalizeMode == NormalizeMode.Local)
                {
                    noiseMap[x, y] = Mathf.InverseLerp(minLocalNoiseHeight, maxLocalNoiseHeight, noiseMap[x, y]); //normalizen der noise
                }else
                {
                    float normalizedHeight = (noiseMap[x, y] + 1) / (2f * maxPossibleHeight / 1.75f);
                    noiseMap[x, y] = Mathf.Clamp(normalizedHeight,0, int.MaxValue);
                }
                }
            }
        return noiseMap;
    }
}
