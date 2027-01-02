using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Jittered Grid: Die Welt wird in gleich große Chunks aufgeteilt und in jedem Chunk liegt genau ein zufälliger Punkt.
/// </summary>
public class JitteredGrid : MonoBehaviour
{
    [Header("Sphere")]
    public SphereLogic spherePrefab;     // Prefab mit SphereLogic, z. B. [NEW]PointSphere
    public CollectiblesLibrary library;  // Farben, Punktwerte und Gewichtung

    [Header("Grid")]
    [Delayed] public float chunkSize = 200f; // Kantenlänge eines Chunks. kleiner = mehr Punkte. Delayed: gilt erst nach Enter
    public int worldSeed = 0;                // anderer Seed = andere Verteilung
    [Delayed] public float maxHeight = 300f;           // oberhalb dieser Höhe gibt es keine Spheres

    [Header("Terrain")]
    public LS_MapGenerator mapGenerator;             // liefert die Terrain- und Noise-Einstellungen
    [Delayed] [Min(0f)] public float minGroundDistance = 15f;  // so weit liegt eine Sphere mindestens über dem Boden

    [Header("Laden")]
    public Transform target;                    // Spieler. wenn leer, zählt die Position dieses GameObjects
    [Delayed] [Min(0f)] public float viewDistance = 800f; // so weit wird in jede Richtung mindestens geladen, auch nach oben und unten

    [Header("Vorschau")]
    public bool showGrid = true;


    readonly Dictionary<Vector3Int, SphereLogic> loadedChunks = new Dictionary<Vector3Int, SphereLogic>(); // beeinhaltet alle Chunks, die aktuell geladen sind.
    readonly HashSet<Vector3Int> collectedChunks = new HashSet<Vector3Int>(); // Chunks, deren Sphere eingesammelt wurde
    readonly List<Vector3Int> chunksToUnload = new List<Vector3Int>();

    Vector3Int lastCenterChunk; // zuletzt geladener Chunk. liegt am anfang bei (0,0,0)
    bool hasLoadedOnce = false;

    // Enthält die Anzahl der Chunks in jede Richtung
    int ViewRadius => Mathf.CeilToInt(viewDistance / chunkSize); //bsp: viewDistance = 800, chunkSize = 200 => 800/200 = 4 => Radius = 4 Chunks in jede Richtung


// ---------------------------------Chunks laden / entladen------------------------------------------------------ //

    void Start()
    {
        if (spherePrefab == null || library == null || library.pointSpheres == null || library.pointSpheres.Length == 0)
        {
            Debug.LogError("JitteredGrid: Sphere Prefab oder Library fehlt oder die Library ist leer.", this);
            enabled = false; // ohne diese Angaben kann nichts erzeugt werden
        }

        if (mapGenerator == null)
        {
            Debug.LogError("JitteredGrid: Map Generator fehlt, ohne ihn ist die Bodenhöhe unbekannt.", this);
            enabled = false;
        }
    }

    void Update()
    {
        Vector3Int currentChunk = GetCurrentChunk(); //centerChunk = der Chunk, in dem sich der Spieler gerade befindet
        if (hasLoadedOnce == true && currentChunk == lastCenterChunk) 
        {
            return; // Spieler ist noch im selben Chunk: nichts zu tun
        }

        // ab hier: Spieler hat chunk gewechselt

        hasLoadedOnce = true;
        lastCenterChunk = currentChunk; 

        UnloadOldChunks(currentChunk); 
        LoadNewChunks(currentChunk);
    }


    // Entfernt alle Chunks, die außerhalb des Sichtbereichs liegen
    // 1. Schritt: alle zu weit entfernten Chunks sammeln
    // 2. Schritt: die gesammelten Chunks entfernen
    void UnloadOldChunks(Vector3Int currentChunk)
    {
        int radius = ViewRadius; // Sichtbereich

        //zu weit entfernte Chunks sammeln
        //ein Dictionary darf man nicht verändern, während man es durchläuft
        chunksToUnload.Clear();
        foreach (Vector3Int chunk in loadedChunks.Keys) //für jeden geladenen Chunk prüfen, ob er noch im Sichtbereich liegt.
        {
            if (Mathf.Abs(chunk.x - currentChunk.x) > radius ||
                Mathf.Abs(chunk.y - currentChunk.y) > radius ||
                Mathf.Abs(chunk.z - currentChunk.z) > radius) //chunk.x - currentChunk.x = abstand zum Spieler in Chunks.
            {
                chunksToUnload.Add(chunk); // außerhalb des Sichtbereichs: zum Entladen vormerken
            }
        }

        //die gesammelten Chunks entfernen
        foreach (Vector3Int chunk in chunksToUnload)
        {
            SphereLogic sphere = loadedChunks[chunk]; // hole die Sphere des Chunks, um sie zu zerstören
            if (sphere != null) // wenn die Sphere noch nicht eingesammelt wurde
            {
                Destroy(sphere.gameObject);
            }
            loadedChunks.Remove(chunk);
        }
    }

    // Lädt alle Chunks im Sichtbereich um den Spieler, die noch nicht geladen sind
    void LoadNewChunks(Vector3Int currentChunk)
    {
        int radius = ViewRadius; // Sichtbereich
        
        for (int x = -radius; x <= radius; x++) //von -radius bis +radius, also alle Chunks in X Richtung
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int z = -radius; z <= radius; z++)
                {
                    Vector3Int chunk = currentChunk + new Vector3Int(x, y, z); // Chunk-Koordinaten des zu ladenden Chunks
                    if (!loadedChunks.ContainsKey(chunk)) //wenn der Chunk noch nicht geladen ist
                    {
                        SphereLogic sphere = SpawnSphere(chunk); //erzeuge die Sphere. null = Sphere wurde schon eingesammelt oder liegt zu hoch oder zu tief
                        loadedChunks.Add(chunk, sphere); 
                    }
                }
            }
        }
    }

    // In welchem Chunk ist der Spieler?
    Vector3Int GetCurrentChunk()
    {
        Vector3 center = target.position;
        return new Vector3Int(
            Mathf.FloorToInt(center.x / chunkSize), // FloorToInt: abrunden, damit negative Koordinaten auch korrekt sind
            Mathf.FloorToInt(center.y / chunkSize),
            Mathf.FloorToInt(center.z / chunkSize)); //bsp: Spieler bei 350, 0, 0 => 350/200 = 1,75 => FloorToInt = 1 => Spieler ist in Chunk (1,0,0)
    }


// ---------------------------------Spheres erzeugen------------------------------------------------------ //

    // Erzeugt die Sphere eines Chunks. Gibt null zurück, wenn sie schon eingesammelt wurde oder zu hoch oder zu tief liegt
    SphereLogic SpawnSphere(Vector3Int chunk)
    {
        if (collectedChunks.Contains(chunk))
        {
            return null;
        }

        System.Random rng = CreateRandom(chunk);
        Vector3 position = RandomPoint(rng, chunk);
        if (!IsValidHeight(position))
        {
            return null;
        }

        //point.typeIndex = rng.Next(0, library.pointSpheres.Length); //ALT, OHNE GEWICHTUNG  --  wählt einen zufälligen Typ aus der Bibliothek. bestimmt die Farbe und Punktzahl
        int index = assignRandomSphere(rng); // in dieser methode berechnen wir mit "gewicht" also prozent, wie häufig eine Farbe ist, anstatt komplett random
        SphereData data = library.pointSpheres[index];
        
        SphereLogic sphere = Instantiate(spherePrefab, position, Quaternion.identity, transform);
        sphere.Init(data, () => collectedChunks.Add(chunk)); // beim Einsammeln merkt sich das Grid den Chunk
        return sphere;
    }

    // Wählt eine Sphere-Art aus der Bibliothek aus. Je höher ihr weight, desto häufiger kommt sie vor
    private int assignRandomSphere(System.Random rng)
    {
        int totalWeight = 0;

        for (int i = 0; i < library.pointSpheres.Length; i++) {
            totalWeight += library.pointSpheres[i].weight;
        }

        int randomWeightNumber = rng.Next(0,totalWeight); 
        int currentWeight = 0;

        for (int i = 0; i < library.pointSpheres.Length; i++)
        {
            currentWeight += library.pointSpheres[i].weight;

            if (randomWeightNumber < currentWeight)
            {
                return i;
            }
        }
        return 0; //fallback falls es was nicht findet

    }

    // Claude version von assignRandomSphere, die wir aber nicht mehr brauchen
    /* SphereData PickSphereData(System.Random rng)
    {
        int totalWeight = 0;
        foreach (SphereData data in library.pointSpheres)
        {
            totalWeight += data.weight;
        }

        int roll = rng.Next(totalWeight);
        foreach (SphereData data in library.pointSpheres)
        {
            if (roll < data.weight)
            {
                return data;
            }
            roll -= data.weight;
        }

        return library.pointSpheres[0]; // nur wenn alle weights 0 sind
    } */


// ---------------------------------Punkte berechnen------------------------------------------------------ //

    // Gibt den Punkt eines Chunks zurück. Gleicher Chunk + gleicher Seed = immer derselbe Punkt,
    // deshalb liegt er nach dem Entladen und Neuladen wieder an derselben Stelle.
    public Vector3 GetPointInChunk(Vector3Int chunk)
    {
        System.Random rng = CreateRandom(chunk); // erzeugt den Zufallsgenerator für den Chunk
        Vector3 point = RandomPoint(rng, chunk); // erzeugt den Punkt im Chunk
        return point;
    }

    // Zufallsgenerator eines Chunks. liefert für denselben Chunk immer dieselbe Zahlenfolge
    System.Random CreateRandom(Vector3Int chunk)
    {
        int seed = ChunkSeed(chunk);
        return new System.Random(seed);
    }

    Vector3 RandomPoint(System.Random rng, Vector3Int chunk)
    {
        // NextDouble() liegt zwischen 0 und 1, also irgendwo zwischen linkem und rechtem Chunkrand
        float x = (chunk.x + (float)rng.NextDouble()) * chunkSize;
        float y = (chunk.y + (float)rng.NextDouble()) * chunkSize;
        float z = (chunk.z + (float)rng.NextDouble()) * chunkSize;
        return new Vector3(x, y, z);
    }

    // Macht aus Chunk-Koordinaten und worldSeed einen eigenen Seed pro Chunk
    int ChunkSeed(Vector3Int chunk)
    {
        unchecked // Überlauf ist hier gewollt
        {
            uint h = Mix((uint)worldSeed + 0x9E3779B9u);
            h = Mix(h ^ (uint)chunk.x);
            h = Mix(h ^ (uint)chunk.y);
            h = Mix(h ^ (uint)chunk.z);
            return (int)h;
        }
    }

    // Verwürfelt die Bits, damit benachbarte Chunks völlig verschiedene Seeds bekommen
    static uint Mix(uint h)
    {
        unchecked
        {
            h ^= h >> 16;
            h *= 0x85EBCA6Bu;
            h ^= h >> 13;
            h *= 0xC2B2AE35u;
            h ^= h >> 16;
            return h;
        }
    }


// ---------------------------------Terrain------------------------------------------------------ //

    // Liegt der Punkt weit genug über dem Boden und nicht über maxHeight?
    bool IsValidHeight(Vector3 position)
    {
        return position.y <= maxHeight && position.y >= GetGroundHeight(position) + minGroundDistance;
    }

    // Berechnet die Bodenhöhe mit derselben Noise-Funktion, aus der auch das Terrain entsteht.
    // Gilt für Normalize Mode "Global" und ohne Falloff
    float GetGroundHeight(Vector3 position)
    {
        LS_TerrainData terrain = mapGenerator.terrainData;
        LS_NoiseData noise = mapGenerator.noiseData;

        // Das Terrain wird um uniformScale vergrößert dargestellt, also Position zurückrechnen
        Vector2 mapPosition = new Vector2(position.x, position.z) / terrain.uniformScale;

        // Karte der Größe 1 x 1, weil wir nur die Höhe an dieser einen Stelle brauchen
        float[,] noiseMap = LS_Noise.GenerateNoiseMap(1, 1, noise.seed, noise.noiseScale, noise.octaves,
            noise.persistance, noise.lacunarity, mapPosition + noise.offset, noise.normalizeMode);

        // Noise-Wert in eine Höhe in der Spielwelt umrechnen, genau wie beim Terrain
        return terrain.meshHeightCurve.Evaluate(noiseMap[0, 0]) * terrain.meshHeightMultiplier * terrain.uniformScale;
    }


// ---------------------------------Zeichnen------------------------------------------------------ //

    // Zeichnet die Chunks auf Höhe des Spielers. Außerhalb des Play-Modus zusätzlich alle gültigen Punkte als Vorschau
    void OnDrawGizmos()
    {
        if (!showGrid)
        {
            return;
        }

        Vector3Int centerChunk = GetCurrentChunk();
        int radius = ViewRadius;
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int z = -radius; z <= radius; z++)
                {
                    Vector3Int chunk = centerChunk + new Vector3Int(x, y, z);
                    if (y == 0) // nur eine Ebene, sonst sieht man vor lauter Linien nichts
                    {
                        DrawChunkBorder(chunk);
                    }
                    if (!Application.isPlaying && mapGenerator != null)
                    {
                        Vector3 point = GetPointInChunk(chunk);
                        DrawPoint(point);
                    }
                }
            }
        }
    }

    void DrawChunkBorder(Vector3Int chunk)
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
        Vector3 chunkCenter = ((Vector3)chunk + Vector3.one * 0.5f) * chunkSize;
        Gizmos.DrawWireCube(chunkCenter, Vector3.one * chunkSize);
    }

    void DrawPoint(Vector3 point)
    {
        if (IsValidHeight(point))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(point, chunkSize * 0.05f);
        }
    }
}
