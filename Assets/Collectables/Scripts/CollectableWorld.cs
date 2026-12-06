using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CollectableWorld : MonoBehaviour {

	[Header("Referenzen")]
	public Transform viewer;      // Spieler (oder Kamera)
	public Mesh mesh;             // z. B. Low-Poly-Kugel
	public Material material;     // "Enable GPU Instancing" muss aktiv sein!

	[Header("Welt")]
	public int worldSeed = 12345;
	public float chunkSize = 32f;
	public int viewRadius = 2;    // in Chunks
	public int maxChunksPerFrame = 2;

	[Header("Punkte")]
	public float radius = 4f;     // Mindestabstand der Punkte
	public int rejectionSamples = 30;
	public float pointScale = 1f; // Durchmesser der Kugel, höchstens radius

	class Chunk {
		public Matrix4x4[] matrices;
		public Bounds bounds;
	}

	readonly Dictionary<Vector3Int, Chunk> chunks = new Dictionary<Vector3Int, Chunk>();
	readonly List<Vector3Int> toLoad = new List<Vector3Int>();
	readonly List<Vector3Int> toRemove = new List<Vector3Int>();
	readonly Plane[] frustum = new Plane[6];

	Vector3Int lastViewerChunk = new Vector3Int(int.MinValue, 0, 0);
	RenderParams renderParams;
	Camera cam;

	void Start() {
		cam = Camera.main;
		renderParams = new RenderParams(material) {
			shadowCastingMode = ShadowCastingMode.Off,
			receiveShadows = false
		};
	}

	void Update() {
		Vector3Int viewerChunk = WorldToChunk(viewer.position);
		if (viewerChunk != lastViewerChunk) {
			lastViewerChunk = viewerChunk;
			RefreshChunkLists(viewerChunk);
		}
		LoadPendingChunks();
		RenderChunks();
	}

	Vector3Int WorldToChunk(Vector3 pos) {
		// FloorToInt, nicht (int): sonst stimmen negative Koordinaten nicht
		return new Vector3Int(
			Mathf.FloorToInt(pos.x / chunkSize),
			Mathf.FloorToInt(pos.y / chunkSize),
			Mathf.FloorToInt(pos.z / chunkSize));
	}

	void RefreshChunkLists(Vector3Int center) {
		// Zu weit entfernte Chunks entladen (+1 Puffer, damit nichts flackert)
		toRemove.Clear();
		int keepSqr = (viewRadius + 1) * (viewRadius + 1);
		foreach (KeyValuePair<Vector3Int, Chunk> kv in chunks) {
			if ((kv.Key - center).sqrMagnitude > keepSqr) toRemove.Add(kv.Key);
		}
		foreach (Vector3Int c in toRemove) chunks.Remove(c);

		// Fehlende Chunks im Sichtradius vormerken
		toLoad.Clear();
		int loadSqr = viewRadius * viewRadius;
		for (int dx = -viewRadius; dx <= viewRadius; dx++)
			for (int dy = -viewRadius; dy <= viewRadius; dy++)
				for (int dz = -viewRadius; dz <= viewRadius; dz++) {
					if (dx * dx + dy * dy + dz * dz > loadSqr) continue;
					Vector3Int coord = center + new Vector3Int(dx, dy, dz);
					if (!chunks.ContainsKey(coord)) toLoad.Add(coord);
				}

		// Nahe Chunks zuerst
		toLoad.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));
	}

	void LoadPendingChunks() {
		int built = 0;
		while (toLoad.Count > 0 && built < maxChunksPerFrame) {
			Vector3Int coord = toLoad[0];
			toLoad.RemoveAt(0);
			if (!chunks.ContainsKey(coord)) {
				chunks.Add(coord, BuildChunk(coord));
				built++;
			}
		}
	}

	Chunk BuildChunk(Vector3Int coord) {
		List<Vector3> local = PoissonDiscSampling.GeneratePoints(
			radius, Vector3.one * chunkSize, ChunkSeed(coord), rejectionSamples);

		Vector3 origin = (Vector3)coord * chunkSize;
		Vector3 scale = Vector3.one * pointScale;
		Matrix4x4[] matrices = new Matrix4x4[local.Count];
		for (int i = 0; i < local.Count; i++) {
			matrices[i] = Matrix4x4.TRS(origin + local[i], Quaternion.identity, scale);
		}

		return new Chunk {
			matrices = matrices,
			bounds = new Bounds(origin + Vector3.one * (chunkSize * 0.5f), Vector3.one * chunkSize)
		};
	}

	int ChunkSeed(Vector3Int c) {
		unchecked {
			return (c.x * 73856093) ^ (c.y * 19349663) ^ (c.z * 83492791) ^ worldSeed;
		}
	}

	void RenderChunks() {
		GeometryUtility.CalculateFrustumPlanes(cam, frustum);

		foreach (Chunk chunk in chunks.Values) {
			// Chunk außerhalb des Kamerabilds: überspringen
			if (!GeometryUtility.TestPlanesAABB(frustum, chunk.bounds)) continue;

			RenderParams rp = renderParams;
			rp.worldBounds = chunk.bounds;

			// Ein Aufruf zeichnet höchstens 1023 Instanzen, daher in Blöcken
			int total = chunk.matrices.Length;
			for (int start = 0; start < total; start += 1023) {
				int count = Mathf.Min(1023, total - start);
				Graphics.RenderMeshInstanced(rp, mesh, 0, chunk.matrices, count, start);
			}
		}
	}
}
