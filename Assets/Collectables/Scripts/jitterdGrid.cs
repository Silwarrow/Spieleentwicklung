using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Unity-Umsetzung des Pseudocodes aus BorisTheBrave, "Infinite Uniform Point Distributions" (2D).
/// Zeigt die Punkte der Chunks rund um "target" als Gizmos in der Scene-View (XY-Ebene).
/// </summary>
public class ChunkPoints2D : MonoBehaviour
{
    [Header("Wie im Pseudocode")]
    public float density = 1.3f;     // Dichte der Punkte pro Flächeneinheit
    public float chunkSize = 10f;    // Kantenlänge eines Chunks
    public int worldSeed = 0;

    [Header("Variante")]
    [Tooltip("Aus = Boris' Methode (Anzahl Poisson-verteilt). An = klassisches Jittered Grid (immer pointsPerChunk Punkte).")]
    public bool useJitteredGrid = false;
    public int pointsPerChunk = 1;

    [Header("Anzeige")]
    public Transform target;          // z. B. Kamera oder Spieler
    public int viewDistanceInChunks = 3; // wie viele Chunks in jede Richtung angezeigt werden sollen
    public bool showChunkGrid = true;

    const int STEP = 500; // wichtig für die Poisson-Variante: verhindert Underflow bei großen L (z. B. 1000 Punkte pro Chunk)

    

    // gibt die Punkte in einem Chunk zurück.
    public List<Vector2> PointsInChunk(int x, int y) // x und y sind die Chunkkoordinaten
    {
    
        int seed = Hash(x, y); // deterministischer Seed für diesen Chunk. somit werden die Punkte immer gleich sein, auch wenn man den Chunk wieder verlässt und zurückkehrt
        var r = new System.Random(seed); // r enthält die Zufallszahlen für diesen Chunk. 

        
        int n; //n enthält die Anzahl der Punkte in einem Chunk
        if (useJitteredGrid == true)
        {
            n = pointsPerChunk;
        }
        else
        {
            double L = chunkSize * chunkSize * density;
            n = SamplePoisson(r, L);
        }
      
        float minX = x * chunkSize; // x-Koordinate des linken unteren Punkts des Chunks
        float maxX = minX + chunkSize; // x-Koordinate des rechten oberen Punkts des Chunks
        float minY = y * chunkSize; // y-Koordinate des linken unteren Punkts des Chunks
        float maxY = minY + chunkSize; // y-Koordinate des rechten oberen Punkts des Chunks

        // Poisson-Variante: wählt n zufällige Punkte im Chunk aus
        var points = new List<Vector2>(n);
        for (int i = 0; i < n; i++)
        {
            points.Add(new Vector2(
                SampleUniform(r, minX, maxX),   
                SampleUniform(r, minY, maxY)));
        }
        return points;
    }




// -----------------------------------Poisson-Variante---------------------------------------------------- //




    // Poisson-Variante: wählt eine zufällige Zahl zwischen min und max
    static float SampleUniform(System.Random r, float min, float max)
    {
        return (float)(r.NextDouble() * (max - min) + min); //wählt eine zufällige Zahl zwischen min und max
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
    int Hash(int x, int y)
    {
        //unchecked: wenn die Zahl zu groß ist, schneide die oberen Bits ab und mache einfach weiter.
        //beispiel: 0xFFFFFFFF + 1 = 0x00000000, 0xFFFFFFFF + 2 = 0x00000001, usw.
        unchecked 
        {
            uint h = (uint)worldSeed * 0x9E3779B1u; 
            // Startwert, damit verschiedene worldSeeds verschiedene Punktmengen erzeugen
            // 0x9E3779B1: golden
            h = Mix(h ^ (uint)x ^ 0x68E31DA4u); // ^ == XOR: wenn die Bits unterschiedlich sind, ist das Ergebnis 1, sonst 0. Beispiel: 1010 ^ 1100 = 0110   
            h = Mix(h ^ (uint)y ^ 0xB5297A4Du); 
            return (int)h;
        }
    }


    // mischt die Bits, damit die Punkte gleichmäßig verteilt werden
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



// ---------------------------------Zeichnen------------------------------------------------------ //

    
    // zeigt die Punkte der Chunks rund um "target" als Gizmos in der Scene-View (XY-Ebene)
    void OnDrawGizmos()
    {
        Vector3 center = target != null ? target.position : transform.position; 
        // Mittelpunkt der Sicht, z. B. Kamera oder Spieler
        // target != null: Position von target, target = null: Position von GameObject

        // centerX und centerY sind die Chunk-Koordinaten des Mittelpunkts
        int centerX = Mathf.FloorToInt(center.x / chunkSize); //FloorToInt: abrunden
        int centerY = Mathf.FloorToInt(center.y / chunkSize); 

        // durchlaufe alle Chunks im Sichtbereich und zeichne die Punkte
        for (int dx = -viewDistanceInChunks; dx <= viewDistanceInChunks; dx++) //von ganz links bis ganz rechts im Sichtbereich
        {
            for (int dy = -viewDistanceInChunks; dy <= viewDistanceInChunks; dy++) //von ganz unten bis ganz oben im Sichtbereich
            {
                // x und y sind die Chunk-Koordinaten des aktuellen Chunks
                int x = centerX + dx; 
                int y = centerY + dy; 


                //zeichnet das Chunk gitter
                if (showChunkGrid == true)
                {
                    Gizmos.color = new Color(1f, 1f, 1f, 0.15f);
                    Vector3 c = new Vector3((x + 0.5f) * chunkSize, (y + 0.5f) * chunkSize, 0f);
                    Gizmos.DrawWireCube(c, new Vector3(chunkSize, chunkSize, 0f));
                }

                // zeichnet die Punkte im Chunk
                Gizmos.color = Color.yellow;
                foreach (var p in PointsInChunk(x, y))
                    Gizmos.DrawSphere(new Vector3(p.x, p.y, 0f), chunkSize * 0.02f);
            }
        }
    }
}
