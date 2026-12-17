using UnityEngine;
using System.Collections;
using System;
using System.Threading;
using System.Collections.Generic;

/// <summary>
/// This class is responsible for generating a map using Perlin noise and displaying it in the editor or in the game.
/// </summary>

public class LS_MapGenerator : MonoBehaviour
{

    public enum DrawMode
    {
        NoiseMap,
        Mesh,
        FalloffMap
    }
   public DrawMode drawMode;

    public LS_TerrainData terrainData;
    public LS_NoiseData noiseData;
    public LS_TextureData textureData;

    public Material terrainMaterial;


    [Range(0, 6)]
    public int editorLevelOfDetail;

   public bool autoUpdate;


    float[,] falloffMap;

    Queue<MapThreadInfo<MapData>> mapDataThreadInfoQueue = new Queue<MapThreadInfo<MapData>>(); 
    Queue<MapThreadInfo<MeshData>> meshDataThreadInfoQueue = new Queue<MapThreadInfo<MeshData>>();



    void OnValuesUpdated()
    {
        if (!Application.isPlaying)
        {
            DrawMapInEditor();
        }
    }

    void OnTextureValuesUpdated()
    {
        textureData.ApplyToMaterial(terrainMaterial);
    }


    public int mapChunkSize
    {
        get
        {
            if (terrainData.useFlatShading)
            {
                return 95; //number because 240 is divisible by all levels of 12, then minus one || 96 - 1 is good for flatshading so mesh does not have too many vertices each
            } else
            {
                return 239;
            }
        }
    }

    //Recherchire was threading ist und die funktionen

    public void RequestMapData(Vector2 centre, Action<MapData> callback)
    {
        textureData.UpdateMeshHeights(
            terrainMaterial,
            terrainData.minHeight,
            terrainData.maxHeight
        );

        ThreadStart threadStart = delegate
        {
            MapDataThread(centre, callback);
        };

        new Thread(threadStart).Start();
    }

    void MapDataThread(Vector2 centre, Action<MapData> callback) {
        MapData mapData = GenerateMapData(centre);
        //die lock schaut das wenn ein thread diese queue erreicht w�rend die queue l�uft kann kein anderer threat kann es auch greifen.Es muss erst warten
        lock (mapDataThreadInfoQueue)
        {
            mapDataThreadInfoQueue.Enqueue(new MapThreadInfo<MapData>(callback, mapData));
        }
    }


    public void RequestMeshData(MapData mapData,int lod, Action<MeshData> callback)
    {
        ThreadStart threadStart = delegate
        {
            MeshDataThread(mapData,lod, callback);
        };
        new Thread(threadStart).Start();
    }

    void MeshDataThread(MapData mapData, int lod, Action<MeshData> callback)
    {
        MeshData meshData = LS_MeshGenerator.GenerateTerrainMesh(mapData.heightMap, terrainData.meshHeightMultiplier, terrainData.meshHeightCurve, lod, terrainData.useFlatShading);
        lock (meshDataThreadInfoQueue)
        {
            meshDataThreadInfoQueue.Enqueue(new MapThreadInfo<MeshData>(callback, meshData));
        }
    }



    private void Update()
    {
        if (mapDataThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < mapDataThreadInfoQueue.Count; i++)
            {
                MapThreadInfo <MapData> threadInfo = mapDataThreadInfoQueue.Dequeue();
                threadInfo.callback(threadInfo.parameter);
            }
        }

        if (meshDataThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < meshDataThreadInfoQueue.Count; i++)
            {
                MapThreadInfo<MeshData> threadInfo = meshDataThreadInfoQueue.Dequeue();
                threadInfo.callback(threadInfo.parameter);
            }
        }

    }




    MapData GenerateMapData(Vector2 centre)
    {
        float[,] noiseMap = LS_Noise.GenerateNoiseMap(mapChunkSize + 2, mapChunkSize + 2, noiseData.seed, noiseData.noiseScale, noiseData.octaves, noiseData.persistance, noiseData.lacunarity, centre + noiseData.offset, noiseData.normalizeMode); //vergiss nicht class namen zu �ndern! Aufruf vom noise genertor //+ 2 ist f�r die bordersize

        if (terrainData.useFalloff) {

            if (falloffMap == null)
            {
                falloffMap = LS_FalloffGenerator.GenerateFalloffMap(mapChunkSize + 2);
            }

            for (int y = 0; y < mapChunkSize + 2; y++)
            {
                for (int x = 0; x < mapChunkSize + 2; x++)
                {
                    if (terrainData.useFalloff)
                    {
                        noiseMap[x, y] = Mathf.Clamp01(noiseMap[x, y] - falloffMap[x, y]);
                    }
                }
            }
        }
        //textureData.UpdateMeshHeights(terrainMaterial, terrainData.minHeight, terrainData.maxHeight);
        return new MapData(noiseMap);
    }

    public void DrawMapInEditor()
    {
        textureData.ApplyToMaterial(terrainMaterial);

        textureData.UpdateMeshHeights(
            terrainMaterial,
            terrainData.minHeight,
            terrainData.maxHeight
        );

        MapData mapData = GenerateMapData(Vector2.zero);

        LS_MapDisplay display = FindAnyObjectByType<LS_MapDisplay>();
        if (drawMode == DrawMode.NoiseMap)
        {
            display.DrawTexture(LS_TextureGenerator.TextureFromHeightMap(mapData.heightMap));
        }
        else if (drawMode == DrawMode.Mesh)
        {
            display.DrawMesh(LS_MeshGenerator.GenerateTerrainMesh(mapData.heightMap, terrainData.meshHeightMultiplier, terrainData.meshHeightCurve, editorLevelOfDetail, terrainData.useFlatShading));
        }
        else if (drawMode == DrawMode.FalloffMap)
        {
            display.DrawTexture(LS_TextureGenerator.TextureFromHeightMap(LS_FalloffGenerator.GenerateFalloffMap(mapChunkSize)));
        }
    }

    private void OnValidate() //clamping f�r den inspector, wird aufgerufen immer wenn sich ein value �ndert
    {
        if (terrainData != null)
        {
            terrainData.OnValuesUpdated -= OnValuesUpdated;
            terrainData.OnValuesUpdated += OnValuesUpdated; //we get subscribed tihi aber wir wollen nur einmal subscriben deshalb entfernen sonst zu viele aufrufe
        }
        if (noiseData != null)
        {
            noiseData.OnValuesUpdated -= OnValuesUpdated;
            noiseData.OnValuesUpdated += OnValuesUpdated;
        }
        if (textureData != null)
        {
            textureData.OnValuesUpdated -= OnTextureValuesUpdated;
            textureData.OnValuesUpdated += OnTextureValuesUpdated;
        }
    }

    struct MapThreadInfo<T> //generic damit es Mapdata und meshdata �bernehmen kan
    {
        public readonly Action<T> callback;
        public readonly T parameter;

        public MapThreadInfo (Action<T> callback, T parameter)
        {
            this.callback = callback;
            this.parameter = parameter;
        }

    }



}


public struct MapData
{
    public readonly float[,] heightMap;

    public MapData(float[,] heightMap)
    {
        this.heightMap = heightMap;
    }

}
