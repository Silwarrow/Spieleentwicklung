using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// es wird ein Grid erstellt mit einer bestimmten Dichte an Punkten pro chunk. Es gibt zwei Varianten für die Punkteverteilung:
/// 1. Poisson-Variante: die Anzahl der Punkte pro Chunk ist Poisson-verteilt. Die Punkte werden zufällig im Chunk verteilt.
/// 2. Jittered-Grid-Variante: die Anzahl der Punkte pro Chunk ist konstant. Kann mit "pointsPerChunk" festgelegt werden
/// mit useJitteredGrid kann zwischen den beiden Varianten gewechselt werden.
/// </summary>

public class jitteredGrid : MonoBehaviour
{


    public bool useJitteredGrid = false; //true: Jittered-Grid-Variante, false: Poisson-Variante
    
    public CollectiblesLibrary library; //librarys muss man  auch am script anh�ngen btw

    [Header("Point Settings")]
    public GameObject pointPrefab; // Prefab für die Punkte, die im Spiel angezeigt werden sollen
    public float density = 1.3f;
    public int pointsPerChunk = 1;
    public int worldSeed = 0;


    [Header("Chunk Settings")]
    public Transform target; // z. B. Kamera oder Spieler
    public float chunkSize = 10f;    // Kantenlänge eines Chunks    
    public int viewDistanceInChunks = 3; // wie viele Chunks in jede Richtung angezeigt werden sollen
    public bool showChunkGrid = true; 

    
    const int STEP = 500; // wichtig für die Poisson-Variante: verhindert Underflow bei großen L (z. B. 1000 Punkte pro Chunk)

    
    Dictionary<Vector2Int, List<GameObject>> loadedChunks = new Dictionary<Vector2Int, List<GameObject>>(); // speichert für jeden geladenen Chunk die Liste der Kugeln, die in diesem Chunk erzeugt wurden   
    HashSet<Vector3Int> collectedPoints = new HashSet<Vector3Int>(); // speichert die eindeutigen Nummern der Punkte, die schon eingesammelt wurden
    Vector2Int lastCenterChunk; // speichert die Chunk-Koordinaten des Mittelpunkts, um zu erkennen, ob der Spieler in einen anderen Chunk gewechselt ist
    bool hasLoadedOnce = false; // speichert, ob die Punkte schon einmal geladen wurden, um zu verhindern, dass beim Start die Punkte doppelt geladen werden


    
    // gibt eine Liste an Punkten zurück, die im Chunk liegen. Jeder Punkt ist ein Vector2 (x,y). 
    public List<ChunkPoint> PointsInChunk(int x, int y) // x und y sind die Chunkkoordinaten
    {
        
        int seedVal = Hash(x, y); // deterministischer Seed für diesen Chunk. somit werden die Punkte immer gleich sein, auch wenn man den Chunk wieder verlässt und zurückkehrt
        var rng = new System.Random(seedVal); // r enthält die Zufallszahlen für diesen Chunk. 

        
        // Bestimmt die Anzahl der Punkte in diesem Chunk.
        int PointAmount;
        if (useJitteredGrid == true)
        {
            PointAmount = pointsPerChunk;
        }
        else
        {
            double L = chunkSize * chunkSize * density;
            PointAmount = SamplePoisson(rng, L);
        }
      
        
        // bestimmt die Ecken des Chunk Rechtecks
        float minX = x * chunkSize; 
        float maxX = minX + chunkSize; 
        float minY = y * chunkSize; 
        float maxY = minY + chunkSize; 



        // generiert die Punkte im Chunk
        var points = new List<ChunkPoint>(PointAmount); //liste enthällt für jeden Punkt im Chunk die Koordinaten (x,y)
        for (int i = 0; i < PointAmount; i++)
        {
            
            ChunkPoint point;
            point.position = new Vector2(
                SampleUniform(rng, minX, maxX),
                SampleUniform(rng, minY, maxY)
            );
            point.typeIndex = rng.Next(0, library.pointSpheres.Length);
            points.Add(point);
        }
        
        return points;
    }



    static float SampleUniform(System.Random rng, float min, float max)
    {
        return (float)(rng.NextDouble() * (max - min) + min); //wählt eine zufällige Zahl zwischen min und max
        // rng.NextDouble(): gibt eine zufällige Zahl zwischen 0 und 1 zurück
    }

    
    

    // Poisson-Variante: wählt eine Poisson-verteilte Zahl mit Erwartungswert L
    static int SamplePoisson(System.Random r, double L)
    {
        double left = L;
        int k = 0;
        double p = 1.0;

        while (true)
        {
            k++;
            p *= r.NextDouble();
            while (p < 1.0 && left > 0.0)
            {
                if (left > STEP)
                {
                    p *= System.Math.Exp(STEP);
                    left -= STEP;
                }
                else
                {
                    p *= System.Math.Exp(left);
                    left = 0.0;
                }
            }
            if (p <= 1.0) break;
        }
        return k - 1;
    }

    

// --------------------------------Hash-Seed-Generator------------------------------------------------------- //


    // gibt einen deterministischen Seed für die Chunkkoordinaten zurück. Somit werden die Punkte immer gleich sein, auch wenn man den Chunk wieder verlässt und zurückkehrt  
    // die langen zahlen sind primzahlen, die dafür sorgen, dass die Punkte gleichmäßig verteilt werden.  
    int Hash(int x, int y)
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
            return (int)h;
        }
    }


    static uint Mix(uint h)
    {
        //unchecked: wenn die Zahl zu groß ist, schneide die oberen Bits ab und mache einfach weiter.
        //beispiel: 0xFFFFFFFF + 1 = 0x00000000, 0xFFFFFFFF + 2 = 0x00000001, usw.
        unchecked
        {
            h ^= h >> 16;
            h *= 0x85EBCA6Bu; 
            h ^= h >> 13;
            h *= 0xC2B2AE35u; //
            h ^= h >> 16;
            return h;
        }
    }


// ---------------------------------Chunks laden / entladen------------------------------------------------------ //


    // prüft jeden Frame, ob das target in einen anderen Chunk gewechselt ist. Nur dann werden Chunks geladen/entladen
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
        var centerChunk = new Vector2Int(
            Mathf.FloorToInt(center.x / chunkSize), //FloorToInt: abrunden
            Mathf.FloorToInt(center.y / chunkSize));

        if (hasLoadedOnce && centerChunk == lastCenterChunk) 
        {
            return; // noch im selben Chunk: nichts zu tun
        }
        lastCenterChunk = centerChunk; // merke die Chunk-Koordinaten des Mittelpunkts, damit man beim nächsten Frame erkennen kann, ob man in einen anderen Chunk gewechselt ist
        hasLoadedOnce = true;


        // durchlaufe alle Chunks im Sichtbereich und lade die, die noch nicht geladen sind
        for (int dx = -viewDistanceInChunks; dx <= viewDistanceInChunks; dx++) //von ganz links bis ganz rechts im Sichtbereich
        {
            for (int dy = -viewDistanceInChunks; dy <= viewDistanceInChunks; dy++) //von ganz unten bis ganz oben im Sichtbereich
            {
                var chunk = new Vector2Int(centerChunk.x + dx, centerChunk.y + dy);
                if (!loadedChunks.ContainsKey(chunk))
                    LoadChunk(chunk.x, chunk.y);
            }
        }


        // entlade alle Chunks, die nicht mehr im Sichtbereich liegen
        // (erst sammeln, dann entfernen: man darf ein Dictionary nicht verändern, während man es durchläuft)
        var toUnload = new List<Vector2Int>();
        foreach (var entry in loadedChunks)
        {
            if (Mathf.Abs(entry.Key.x - centerChunk.x) > viewDistanceInChunks ||
                Mathf.Abs(entry.Key.y - centerChunk.y) > viewDistanceInChunks)
                toUnload.Add(entry.Key);
        }
        foreach (var chunk in toUnload)
            UnloadChunk(chunk);
    }


    // erzeugt für jeden Punkt des Chunks eine Kugel (außer er wurde schon eingesammelt)
    void LoadChunk(int x, int y)
    {
        var points = PointsInChunk(x, y);
        var spheres = new List<GameObject>(points.Count);

        for (int i = 0; i < points.Count; i++)
        {
            var id = new Vector3Int(x, y, i); // eindeutige Nummer dieses Punktes
            if (collectedPoints.Contains(id)) continue; // schon eingesammelt: nicht noch einmal erzeugen

            var position = new Vector3(points[i].position.x, points[i].position.y, 0f);
            GameObject sphere = Instantiate(pointPrefab, position, Quaternion.identity, transform); // transform: als Kind dieses GameObjects, damit die Hierarchie aufgeräumt bleibt
            sphere.GetComponent<SphereLogic>().Init(library.pointSpheres[points[i].typeIndex], id, this); //
            spheres.Add(sphere);
        }

        loadedChunks.Add(new Vector2Int(x, y), spheres);
    }


    // zerstört alle Kugeln des Chunks
    void UnloadChunk(Vector2Int chunk)
    {
        foreach (var sphere in loadedChunks[chunk])
        {
            if (sphere != null) Destroy(sphere); // null: wurde schon durch Einsammeln zerstört
        }
        loadedChunks.Remove(chunk);
    }


    // wird von der Kugel aufgerufen, wenn sie eingesammelt wurde
    public void MarkCollected(Vector3Int id)
    {
        collectedPoints.Add(id);
    }


// ---------------------------------Zeichnen------------------------------------------------------ //

    
    // zeigt die Punkte der Chunks rund um "target" als Gizmos in der Scene-View (XY-Ebene)
    void OnDrawGizmos()
    {
        if (showChunkGrid == false) {
            return; // nur die Punkte anzeigen, wenn showChunkGrid = true
        }

        Vector3 center = target != null ? target.position : transform.position;
        
        //Chunk-Koordinaten des Mittelpunkts
        int centerX = Mathf.FloorToInt(center.x / chunkSize);
        int centerY = Mathf.FloorToInt(center.y / chunkSize);

        // durchlaufe alle Chunks im Sichtbereich und zeichne die Punkte
        for (int dx = -viewDistanceInChunks; dx <= viewDistanceInChunks; dx++) //von ganz links bis ganz rechts im Sichtbereich
        {
            for (int dy = -viewDistanceInChunks; dy <= viewDistanceInChunks; dy++) //von ganz unten bis ganz oben im Sichtbereich
            {
                // x und y sind die Chunk-Koordinaten des aktuellen Chunks
                int x = centerX + dx; 
                int y = centerY + dy; 

                Gizmos.color = new Color(1f, 1f, 1f, 0.15f);
                Vector3 c = new Vector3((x + 0.5f) * chunkSize, (y + 0.5f) * chunkSize, 0f);
                Gizmos.DrawWireCube(c, new Vector3(chunkSize, chunkSize, 0f));
                
            }
        }
    }
}


// ein Punkt im Chunk: Position und Nummer der Kugel-Art in library.pointSpheres
public struct ChunkPoint
{
    public Vector2 position;
    public int typeIndex;
}