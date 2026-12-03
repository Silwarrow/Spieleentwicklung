using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PoissonDiscSampling {

	public static List<Vector3> GeneratePoints(float radius, Vector3 sampleRegionSize, int numSamplesBeforeRejection = 30) {
	
		float cellSize = radius / Mathf.Sqrt(3); //zellengröße

		//grid speichert in jeder Zelle den Index des Punktes, der in dieser Zelle liegt
		int[,,] grid = new int[
			Mathf.CeilToInt(sampleRegionSize.x / cellSize), //Anzahl der Zellen in x-Richtung
			Mathf.CeilToInt(sampleRegionSize.y / cellSize),
			Mathf.CeilToInt(sampleRegionSize.z / cellSize)];

		List<Vector3> points = new List<Vector3>(); //Punkte, die später im Spiel gezeichnet werden
		
		List<Vector3> spawnPoints = new List<Vector3>(); 
		//Punkt, um den herum neue Punkte generiert werden. 
		// wird jedes mal um eins erhöht, wenn ein neuer Kandidat platziert werden darf

		spawnPoints.Add(sampleRegionSize / 2); //Startpunkt in der Mitte des Bereichs
		
		//schleife hört erst auf, wenn spawnPoints leer ist
		//spawnPoints ist leer, wenn die Kandidaten suche für jeden Punkt in spawnPoints erfolglos war
		while (spawnPoints.Count > 0) { 
			
			//neuen Startpunkt aus der Liste der spawnPoints random auswählen
			int spawnIndex = Random.Range(0, spawnPoints.Count); //zufälliger Punkt aus der spawnPoints Liste wird ausgewählt
			Vector3 spawnCentre = spawnPoints[spawnIndex]; //dieser Punkt wird der neue Startpunkt
			bool candidateAccepted = false;

			//versuche 30 mal um den Startpunkt einen neuen Punkt (kandidat) zu platzieren
			//hört auf, wenn ein Kandidat platziert werden konnte oder 30 mal versucht wurde
			for (int i = 0; i < numSamplesBeforeRejection; i++) {
				
				Vector3 dir = Random.onUnitSphere; //Random Richtung vom Startpunkt aus
				Vector3 candidate = spawnCentre + dir * Random.Range(radius, 2 * radius); //Kandidat: neuer Punkt mit random distanz (maximal 2*radius entfernt)

				if (IsValid(candidate, sampleRegionSize, cellSize, radius, points, grid)) { //wenn Kandidat platziert werden darf
					points.Add(candidate); 
					spawnPoints.Add(candidate); //kandidat kommt in die Liste der Startpunkte und kann für die nächste Iteration wenn er Glück hat zum neuen Startpunkt werden
					grid[(int)(candidate.x / cellSize), (int)(candidate.y / cellSize), (int)(candidate.z / cellSize)] = points.Count; //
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

	//überprüfung, ob Kandidat platziert werden darf
	//prüft, ob sich im Umfeld des aktuellen Punktes ein anderer Punkt aufhällt
	static bool IsValid(Vector3 candidate, Vector3 sampleRegionSize, float cellSize, float radius, List<Vector3> points, int[,,] grid) {
		if (candidate.x >= 0 && candidate.x < sampleRegionSize.x &&
			candidate.y >= 0 && candidate.y < sampleRegionSize.y &&
			candidate.z >= 0 && candidate.z < sampleRegionSize.z) {

			int cellX = (int)(candidate.x / cellSize);
			int cellY = (int)(candidate.y / cellSize);
			int cellZ = (int)(candidate.z / cellSize);

			int searchStartX = Mathf.Max(0, cellX - 2);
			int searchEndX = Mathf.Min(cellX + 2, grid.GetLength(0) - 1);
			int searchStartY = Mathf.Max(0, cellY - 2);
			int searchEndY = Mathf.Min(cellY + 2, grid.GetLength(1) - 1);
			int searchStartZ = Mathf.Max(0, cellZ - 2);
			int searchEndZ = Mathf.Min(cellZ + 2, grid.GetLength(2) - 1);

			for (int x = searchStartX; x <= searchEndX; x++) {
				for (int y = searchStartY; y <= searchEndY; y++) {
					for (int z = searchStartZ; z <= searchEndZ; z++) {
						int pointIndex = grid[x, y, z] - 1;
						if (pointIndex != -1) {
							float sqrDst = (candidate - points[pointIndex]).sqrMagnitude;
							if (sqrDst < radius * radius) {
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