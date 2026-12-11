using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PoissonDiscSampling {

	//seed sorgt dafür, dass derselbe Chunk immer dieselben Punkte bekommt
	public static List<Vector3> GeneratePoints(float radius, Vector3 sampleRegionSize, int seed, int numSamplesBeforeRejection = 30) {

		//eigener Zufallsgenerator statt UnityEngine.Random: gleicher Seed = gleiche Zufallszahlen, außerdem threadsicher
		System.Random rng = new System.Random(seed);

		float cellSize = radius / Mathf.Sqrt(3); //zellengröße

		//grid speichert in jeder Zelle den Index des Punktes, der in dieser Zelle liegt
		int[,,] grid = new int[
			Mathf.CeilToInt(sampleRegionSize.x / cellSize), //Anzahl der Zellen in x-Richtung. ceilToInt: aufrunden
			Mathf.CeilToInt(sampleRegionSize.y / cellSize), 
			Mathf.CeilToInt(sampleRegionSize.z / cellSize)];

		List<Vector3> points = new List<Vector3>(); //Punkte, die später im Spiel gezeichnet werden

		List<Vector3> spawnPoints = new List<Vector3>();
		//Punkte, um die herum neue Punkte generiert werden.
		//wird jedes mal um eins erhöht, wenn ein neuer Kandidat platziert werden darf
		//und um eins verringert, wenn um einen Punkt herum kein Platz mehr gefunden wurde

		//trägt einen angenommenen Punkt in points, spawnPoints und grid ein
		void AddPoint(Vector3 p) {
			points.Add(p);
			spawnPoints.Add(p); //Punkt kann für die nächste Iteration wenn er Glück hat zum neuen Startpunkt werden
			//Zelle des Punktes, Mathf.Min verhindert einen Index außerhalb des Arrays
			int cx = Mathf.Min((int)(p.x / cellSize), grid.GetLength(0) - 1);
			int cy = Mathf.Min((int)(p.y / cellSize), grid.GetLength(1) - 1);
			int cz = Mathf.Min((int)(p.z / cellSize), grid.GetLength(2) - 1);
			grid[cx, cy, cz] = points.Count; //Index + 1 speichern, damit 0 "leer" bedeuten kann
		}

		//Startpunkt zufällig im Bereich (nicht mehr in der Mitte, sonst sähe jeder Chunk gleich aus)
		//der Startpunkt ist jetzt selbst ein echter Punkt und steht auch im grid
		AddPoint(new Vector3
			((float)rng.NextDouble() * sampleRegionSize.x,
			(float)rng.NextDouble() * sampleRegionSize.y,
			(float)rng.NextDouble() * sampleRegionSize.z));

		//schleife hört erst auf, wenn spawnPoints leer ist
		//spawnPoints ist leer, wenn die Kandidaten suche für jeden Punkt in spawnPoints erfolglos war
		while (spawnPoints.Count > 0) {

			//neuen Startpunkt aus der Liste der spawnPoints random auswählen
			int spawnIndex = rng.Next(spawnPoints.Count); //zufälliger Punkt aus der spawnPoints Liste wird ausgewählt
			Vector3 spawnCentre = spawnPoints[spawnIndex]; //dieser Punkt wird der neue Startpunkt
			bool candidateAccepted = false;

			//versuche 30 mal um den Startpunkt einen neuen Punkt (kandidat) zu platzieren
			//hört auf, wenn ein Kandidat platziert werden konnte oder 30 mal versucht wurde
			for (int i = 0; i < numSamplesBeforeRejection; i++) {

				Vector3 dir = RandomOnUnitSphere(rng); //Random Richtung vom Startpunkt aus
				float dist = radius * (1f + (float)rng.NextDouble()); //Random distanz zwischen radius und 2*radius
				Vector3 candidate = spawnCentre + dir * dist; //Kandidat: neuer Punkt (maximal 2*radius entfernt)

				if (IsValid(candidate, sampleRegionSize, cellSize, radius, points, grid)) { //wenn Kandidat platziert werden darf
					AddPoint(candidate); //in points, spawnPoints und grid eintragen
					candidateAccepted = true;
					break; //wenn Kandidat platziert werden darf höre auf, weitere Kandidaten zu generieren
				}
			}
			if (!candidateAccepted) { //wenn 30 mal der versuch einen Kandidat zu platzieren fehlgeschlagen ist
				spawnPoints.RemoveAt(spawnIndex); //entferne den Startpunkt
			}
		}

		return points;
	}

	
	static Vector3 RandomOnUnitSphere(System.Random rng) {
		float z = 2f * (float)rng.NextDouble() - 1f; //zufällige Höhe zwischen -1 und 1
		float phi = 2f * Mathf.PI * (float)rng.NextDouble(); //zufälliger Winkel um die z-Achse
		float r = Mathf.Sqrt(1f - z * z); //Radius des Kreises auf dieser Höhe
		return new Vector3(r * Mathf.Cos(phi), r * Mathf.Sin(phi), z);
	}

	//überprüfung, ob Kandidat platziert werden darf
	//prüft, ob sich im Umfeld des aktuellen Punktes ein anderer Punkt aufhält
	static bool IsValid(Vector3 candidate, Vector3 sampleRegionSize, float cellSize, float radius, List<Vector3> points, int[,,] grid) {
		//befindet sich der Kandidat innerhalb der sampleRegion
		if (candidate.x >= 0 && candidate.x < sampleRegionSize.x &&
			candidate.y >= 0 && candidate.y < sampleRegionSize.y &&
			candidate.z >= 0 && candidate.z < sampleRegionSize.z) {

			//berechnet die Zelle, in der sich der Kandidat befindet. schneidet nachkomma ab
			int cellX = (int)(candidate.x / cellSize);
			int cellY = (int)(candidate.y / cellSize);
			int cellZ = (int)(candidate.z / cellSize);

			//definiert den Bereich, in dem nach anderen Punkten gesucht werden soll.
			//es werden nur die Zellen überprüft, die sich in einem 5x5x5 Bereich um die Zelle des Kandidaten befinden
			int searchStartX = Mathf.Max(0, cellX - 2); //definiert den Start der Suche in x-Richtung
			int searchEndX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
			int searchStartY = Mathf.Max(0, cellY - 2);
			int searchEndY = Mathf.Min(cellY + 2, grid.GetLength(1) - 1);
			int searchStartZ = Mathf.Max(0, cellZ - 2);
			int searchEndZ = Mathf.Min(cellZ + 2, grid.GetLength(2) - 1);

			//überprüft alle Zellen im definierten Bereich, ob sich dort ein Punkt befindet, der zu nah am Kandidaten liegt
			for (int x = searchStartX; x <= searchEndX; x++) {//überprüft alle Zellen in x-Richtung
				for (int y = searchStartY; y <= searchEndY; y++) {
					for (int z = searchStartZ; z <= searchEndZ; z++) {
						//grid-Wert 0 = Zelle leer, 1 = erster Punkt, 2 = zweiter Punkt usw.
						//nach "- 1" ist das der Index in points: -1 = kein Punkt, 0 = erster Punkt, 1 = zweiter Punkt usw.
						int pointIndex = grid[x, y, z] - 1;
						if (pointIndex != -1) { //wenn ein Punkt in der Zelle gefunden wurde
							float sqrDst = (candidate - points[pointIndex]).sqrMagnitude; //berechnet die quadratische Distanz zwischen Kandidat und dem Punkt in der Zelle
							if (sqrDst < radius * radius) { //wenn die Distanz kleiner als der Radius ist, darf der Kandidat nicht platziert werden
								return false;
							}
						}
					}
				}
			}
			return true;
		}
		return false;
	}
}