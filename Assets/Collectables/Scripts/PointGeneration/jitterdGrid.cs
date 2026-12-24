using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// es wird ein Grid erstellt mit einer bestimmten Dichte an Punkten pro chunk.
/// die Anzahl der Punkte pro Chunk ist konstant. Kann mit "pointsPerChunk" festgelegt werden
/// </summary>

public class jitteredGrid : MonoBehaviour
{


    public CollectiblesLibrary library; //librarys muss man  auch am script anhängen btw

    [Header("Point Settings")]
    public GameObject pointPrefab;           // Im Inspector auf das Prefab der Kugel setzen
    public int pointsPerChunk = 1;
    public int worldSeed = 0;


    [Header("Chunk Settings")]
    public Transform target;                 // Im Inspector auf das Spieler setzen
    public float chunkSize = 10f;            // Kantenlänge eines Chunks    
    public int viewDistanceInChunks = 3;     // wie viele Chunks in jede Richtung angezeigt werden sollen
    public bool showChunkGrid = true;

    [Header("Terrain")]
    public bool avoidTerrain = true;
    public LayerMask terrainMask;            // Im Inspector auf "Terrain" stellen
    public float rayStartY = 1000f;          // muss über dem höchsten Terrainpunkt liegen. auf dieser Höhe wird ein Raycast gestartet (geschätzter wert)
    public float minHeightAboveTerrain = 2f; // Sicherheitsabstand zum Boden, damit Kugeln nicht in den Boden clippen

    bool needsRetry; // true, wenn ein Chunk wegen fehlender Terrain-Collider noch nicht geladen werden konnte

    
    Dictionary<Vector3Int, List<GameObject>> loadedChunks = new Dictionary<Vector3Int, List<GameObject>>(); // speichert für jeden geladenen Chunk die Liste der Kugeln, die in diesem Chunk erzeugt wurden   
    HashSet<PointId> collectedPoints = new HashSet<PointId>(); // speichert die eindeutigen Nummern der Punkte, die schon eingesammelt wurden
    Vector3Int lastCenterChunk; // speichert die Chunk-Koordinaten des Mittelpunkts, um zu erkennen, ob der Spieler in einen anderen Chunk gewechselt ist
    bool hasLoadedOnce = false; // speichert, ob die Punkte schon einmal geladen wurden, um zu verhindern, dass beim Start die Punkte doppelt geladen werden


    
    // gibt eine Liste an Punkten zurück, die im Chunk liegen. Jeder Punkt ist ein Vector2 (x,y). 
    public List<ChunkPoint> PointsInChunk(int x, int y, int z) // x und y sind die Chunkkoordinaten
    {
        
        int seedVal = Hash(x, y, z); // seedVal wird durch die Chunk-Koordinaten und den Welt-Seed bestimmt. somit werden die Punkte immer gleich verteilt sein, bei gleichem Welt-Seed und gleichen Chunk Koordinaten
        var rng = new System.Random(seedVal); // rng enthält die Zufallszahlen für diesen Chunk. diese werden ebenfalls immer gleich sein, bei gleichem Welt-Seed und gleichen Chunk Koordinaten

        
        // Bestimmt die Anzahl der Punkte in diesem Chunk.
        int PointAmount = pointsPerChunk;
      
        
        // bestimmt die Ecken des Chunk Rechtecks
        float minX = x * chunkSize; 
        float maxX = minX + chunkSize; 
        float minY = y * chunkSize; 
        float maxY = minY + chunkSize; 
        float minZ = z * chunkSize; 
        float maxZ = minZ + chunkSize; 



        // füllt eine Liste mit zufälligen Punkten im Chunk. Jeder Punkt ist ein Vector2 (x,y).
        var points = new List<ChunkPoint>(PointAmount); //liste enthällt für jeden Punkt im Chunk die Koordinaten (x,y)
        for (int i = 0; i < PointAmount; i++)
        {
            
            ChunkPoint point;
            point.position = new Vector3(
                SampleUniform(rng, minX, maxX),
                SampleUniform(rng, minY, maxY),
                SampleUniform(rng, minZ, maxZ)
            );
            //point.typeIndex = rng.Next(0, library.pointSpheres.Length); //ALT, OHNE GEWICHTUNG  --  wählt einen zufälligen Typ aus der Bibliothek. bestimmt die Farbe und Punktzahl
            point.typeIndex = assignRandomSphere(rng); //in dieser methode berechnen wir mit "gewicht" also prozent wie häufig eine farbe ist anstatt komplett random

            points.Add(point);
        }
        
        return points;
    }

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

    static float SampleUniform(System.Random rng, float min, float max)
    {
        return (float)(rng.NextDouble() * (max - min) + min); //wählt eine zufällige Zahl zwischen min und max
        // rng.NextDouble(): gibt eine zufällige Zahl zwischen 0 und 1 zurück
    }

    

// --------------------------------Hash-Seed-Generator------------------------------------------------------- //


    // gibt einen deterministischen Seed für die Chunkkoordinaten zurück. Somit werden die Punkte immer gleich sein, auch wenn man den Chunk wieder verlässt und zurückkehrt  
    // die langen zahlen sind primzahlen, die dafür sorgen, dass die Punkte gleichmäßig verteilt werden.
    // Hash ist abhängig von den Chunkkoordinaten und dem Welt-Seed
    int Hash(int x, int y, int z)
    {
        //unchecked: wenn die Zahl zu groß ist, schneide die oberen Bits ab und mache einfach weiter.
        //beispiel: 0xFFFFFFFF + 1 = 0x00000000, 0xFFFFFFFF + 2 = 0x00000001, usw.
        unchecked 
        {
            uint h = (uint)worldSeed * 0x9E3779B1u; 
            // Startwert, damit verschiedene worldSeeds verschiedene Punktmengen erzeugen
            // 0x9E3779B1: goldene Zahl

            h = Mix(h ^ (uint)x ^ 0x68E31DA4u); // ^ == XOR: wenn die Bits unterschiedlich sind, ist das Ergebnis 1, sonst 0. Beispiel: 1010 ^ 1100 = 0110   
            h = Mix(h ^ (uint)y ^ 0xB5297A4Du); 
            h = Mix(h ^ (uint)z ^ 0x1B873593u); 
            return (int)h; //uint in int umwandeln. int ist signed, uint ist unsigned. 0xFFFFFFFF = -1 in int, 0xFFFFFFFF = 4294967295 in uint
        }
    }


    static uint Mix(uint h)
    {
        //unchecked: wenn die Zahl zu groß ist, schneide die oberen Bits ab und mache einfach weiter.
        //beispiel: 0xFFFFFFFF + 1 = 0x00000000, 0xFFFFFFFF + 2 = 0x00000001, usw.
        unchecked
        {
            h ^= h >> 16; // >>: bitweise Verschiebung nach rechts. Beispiel: 1010 >> 2 = 0010
            h *= 0x85EBCA6Bu; // 0x85EBCA6B: primzahl, die dafür sorgt, dass die Punkte gleichmäßig verteilt werden 
            h ^= h >> 13;
            h *= 0xC2B2AE35u; //
            h ^= h >> 16;
            return h;
        }
    }


// ---------------------------------Chunks laden / entladen------------------------------------------------------ //


    // prüft jeden Frame, ob das target in einen anderen Chunk gewechselt ist. wenn ja, werden die neuen Punkte geladen und die alten Punkte entladen. 
    void Update()
    {
        if (pointPrefab == null || library == null)
        {
            return; // ohne Prefab oder Library gibt es nichts zu erzeugen
        }
        

        Vector3 center = target != null ? target.position : transform.position;
        // Mittelpunkt der Sicht, z. B. Kamera oder Spieler
        // target != null: Position von target, target = null: Position von GameObject

        // centerChunk sind die Chunk-Koordinaten des Mittelpunkts
        var centerChunk = new Vector3Int(
            Mathf.FloorToInt(center.x / chunkSize), //FloorToInt: abrunden
            Mathf.FloorToInt(center.y / chunkSize),
            Mathf.FloorToInt(center.z / chunkSize));


        if (hasLoadedOnce && centerChunk == lastCenterChunk && !needsRetry)
        {
            return; // noch im selben Chunk: nichts zu tun
        }

        //ab hier: der Spieler ist in einen anderen Chunk gewechselt, also müssen wir die Punkte neu laden

        lastCenterChunk = centerChunk; // neue Mittelpunkt-Koordinaten merken, damit man beim nächsten Frame erkennen kann, ob man in einen anderen Chunk gewechselt ist
        hasLoadedOnce = true; //wird nur nach dem ersten frame auf true gesetzt und bleibt dann immer true, damit man weiß, dass die Punkte schon einmal geladen wurden
        needsRetry = false; // true, wenn ein Chunk wegen fehlender Terrain-Collider noch nicht geladen werden konnte (Lod nicht 0). dann wird beim nächsten Frame erneut versucht, den Chunk zu laden

        // durchlaufe alle Chunks im Sichtbereich und lade die, die noch nicht geladen sind
        for (int dx = -viewDistanceInChunks; dx <= viewDistanceInChunks; dx++) //von ganz links bis ganz rechts im Sichtbereich
        {
            for (int dy = -viewDistanceInChunks; dy <= viewDistanceInChunks; dy++) //von ganz unten bis ganz oben im Sichtbereich
            {
                for (int dz = -viewDistanceInChunks; dz <= viewDistanceInChunks; dz++)
                {
                    // berechne die Chunk-Koordinaten
                    var chunk = new Vector3Int(centerChunk.x + dx, centerChunk.y + dy, centerChunk.z + dz); 
                    if (!loadedChunks.ContainsKey(chunk)) //wenn der Chunk noch nicht geladen ist, lade ihn. chunk ist nicht geladen, wenn seine koordinaten nicht im Dictionary enthalten sind
                        
                        if (!LoadChunk(chunk.x, chunk.y, chunk.z)) // false, wenn der Chunk noch nicht geladen werden konnte (Terrain-Collider fehlt noch)
                        {
                            needsRetry = true;
                        } 
                }
            }
        }



        // entlade alle Chunks, die nicht mehr im Sichtbereich liegen
        // (erst sammeln, dann entfernen: man darf ein Dictionary nicht verändern, während man es durchläuft)
        var toUnload = new List<Vector3Int>();
        foreach (var entry in loadedChunks) //durchläuft alle geladenen Chunks
        {
            if (Mathf.Abs(entry.Key.x - centerChunk.x) > viewDistanceInChunks || //wenn sich ein geladener chunk nicht mehr innerhalb der viewDistance befindet...
                Mathf.Abs(entry.Key.y - centerChunk.y) > viewDistanceInChunks ||
                Mathf.Abs(entry.Key.z - centerChunk.z) > viewDistanceInChunks)
                toUnload.Add(entry.Key); //...dann füge ihn der Liste der zu entladenden Chunks hinzu
        }
        foreach (var chunk in toUnload)
        {
            UnloadChunk(chunk); //...und entlade alle Chunks aus der Liste
        }
            
    }



    // erzeugt für jeden Punkt des Chunks eine Kugel. wird für jeden Chunk im Sichtbereich aufgerufen, der noch nicht geladen ist. 
    // Gibt false zurück, wenn der Terrainchunk noch nicht geladen werden konnte (Lod nicht 0).
    // überspringt Punkte, die schon eingesammelt wurden oder unter dem Terrain liegen
    bool LoadChunk(int x, int y, int z)
    {

        var points = PointsInChunk(x, y, z);

        bool checkTerrain = avoidTerrain == true && y * chunkSize <= rayStartY; //prüft, ob der Chunk unterhalb des rayStartY (höchter Terrainpunkt) liegt.

        var keep = new List<int>(points.Count); // speichert nur die indices der Punkte, die überm Terrain liegen und noch nicht eingesammelt wurden
        for (int i = 0; i < points.Count; i++)
        {
            var id = new PointId(new Vector3Int(x, y, z), i); //i ist eine eindeutige Nummer dieses Punktes.
            if (collectedPoints.Contains(id)) //wenn der Punkt schon eingesammelt wurde. 
            {
                continue; // nicht noch einmal erzeugen. continue: skippe den Rest der Schleife und gehe zum nächsten Punkt
            }

            if (checkTerrain == true) // chunk liegt unter dem höchsten Terrainpunkt
            {
                //prüfen, ob der Punkt über dem Terrain liegt. wenn nicht, skippe den Punkt
                Vector3 p = points[i].position;
                if (!Physics.Raycast(new Vector3(p.x, rayStartY, p.z), Vector3.down, out RaycastHit hit, Mathf.Infinity, terrainMask))
                {
                    return false; // Collider noch nicht da (lod nicht 0) -> später nochmal versuchen.
                }
                if (p.y < hit.point.y + minHeightAboveTerrain) // position des Punktes liegt unterhalb des Terrains + Sicherheitsabstand. hit.point.y: y-Koordinate des Punktes, an dem der Raycast das Terrain getroffen hat
                {
                    continue; // skippe Punkt Erzeugung
                }
            }
            keep.Add(i);
        }

        //Kugeln erzeugen
        var spheres = new List<GameObject>(keep.Count);
        foreach (int i in keep)
        {
            var id = new PointId(new Vector3Int(x, y, z), i);
            GameObject sphere = Instantiate(pointPrefab, points[i].position, Quaternion.identity, transform); // transform: als Kind dieses GameObjects, damit die Hierarchie aufgeräumt bleibt
            sphere.GetComponent<SphereLogic>().Init(library.pointSpheres[points[i].typeIndex], id, this); // Kugel bekommt die Daten aus der Bibliothek, die eindeutige Nummer und eine Referenz auf den Spawner (damit die Kugel sich selbst als eingesammelt markieren kann)
            spheres.Add(sphere);
        }

        loadedChunks.Add(new Vector3Int(x, y, z), spheres);
        return true;
    }


    // zerstört alle Kugeln aus den Chunks, die nicht mehr im Sichtbereich liegen und entfernt sie aus dem Dictionary
    void UnloadChunk(Vector3Int chunk)
    {
        foreach (var sphere in loadedChunks[chunk])
        {
            if (sphere != null) // !null: wurde noch nicht durch Einsammeln zerstört
            {
                Destroy(sphere); 
            }
        }
        loadedChunks.Remove(chunk);
    }


    // wird von der Kugel aufgerufen, wenn sie eingesammelt wurde
    public void MarkCollected(PointId id)
    {
        collectedPoints.Add(id);
    }


// ---------------------------------Zeichnen------------------------------------------------------ //

    
    // zeichnet die Chunk-Grenzen im Editor, damit man sehen kann, wo die Chunks liegen
    void OnDrawGizmos()
    {
        if (showChunkGrid == false) {
            return; // nur die Punkte anzeigen, wenn showChunkGrid = true
        }

        Vector3 center = target != null ? target.position : transform.position;
        
        //Chunk-Koordinaten des Mittelpunkts
        int centerX = Mathf.FloorToInt(center.x / chunkSize);
        int centerY = Mathf.FloorToInt(center.y / chunkSize);
        int centerZ = Mathf.FloorToInt(center.z / chunkSize);

        // zeichne die Chunks im Sichtbereich als Wireframe-Quader
        for (int dx = -viewDistanceInChunks; dx <= viewDistanceInChunks; dx++) //von ganz links bis ganz rechts im Sichtbereich
        {
            for (int dy = -viewDistanceInChunks; dy <= viewDistanceInChunks; dy++) //von ganz unten bis ganz oben im Sichtbereich
            {
                for (int dz = -viewDistanceInChunks; dz <= viewDistanceInChunks; dz++)
                {
                    // x und y sind die Chunk-Koordinaten des aktuellen Chunks
                    int x = centerX + dx; 
                    int y = centerY + dy; 
                    int z = centerZ + dz; 

                    Gizmos.color = new Color(1f, 1f, 1f, 0.15f);
                    Vector3 c = new Vector3((x + 0.5f) * chunkSize, (y + 0.5f) * chunkSize, (z + 0.5f) * chunkSize);
                    Gizmos.DrawWireCube(c, new Vector3(chunkSize, chunkSize, chunkSize));
                }
                
            }
        }
    }
}


// ein Punkt im Chunk: Position und Nummer der Kugel-Art in library.pointSpheres
public struct ChunkPoint
{
    public Vector3 position;
    public int typeIndex;
}

// eindeutige Nummer eines Punktes: Chunk-Koordinaten und Index im Chunk
public struct PointId : System.IEquatable<PointId>
{
    public Vector3Int chunk;
    public int index;

    public PointId(Vector3Int chunk, int index)
    {
        this.chunk = chunk;
        this.index = index;
    }

    public bool Equals(PointId other)
    {
        return chunk == other.chunk && index == other.index;
    }

    public override bool Equals(object obj)
    {
        return obj is PointId other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (chunk.GetHashCode() * 397) ^ index;
        }
    }
}