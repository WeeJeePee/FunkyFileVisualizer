using UnityEngine;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(NavMeshSurface))]
public class GenerateLevel : MonoBehaviour
{
	[Header("Area")]
	public Vector2 areaSize = new(20f, 20f);

	[Header("Generation")]
	public int targetObstacleCount = 45;
	public int maxPlacementAttempts = 400;
	public bool randomSeed = true;
	public int seed = 12345;

	[Header("Cube Size")]
	public Vector3 minSize = new(0.75f, 0.75f, 0.75f);
	public Vector3 maxSize = new(3f, 4f, 3f);

	[Header("Spacing")]
	public float minimumGap = 2f;

	[Header("Perlin Noise")]
	[Tooltip("Higher = larger clusters.")]
	public float noiseScale = 0.12f;

	[Range(0f, 1f)]
	[Tooltip("Higher = fewer cubes.")]
	public float densityThreshold = 0.42f;

	[Header("Safe Zones")]
	public float safeZoneRadius = 3.5f;

	[Header("Colors")]
	public Gradient colorGradient;
	public bool randomBrightness = true;

	[Header("Parent")]
	public Transform obstacleParent;

	private readonly List<Bounds> placedBounds = new();

	Vector2 noiseOffset;

	async void Start() => await Generate();

	#if UNITY_EDITOR
	
	async void Update()
	{
		if (Application.isPlaying)
		{
			if (Input.GetKeyDown(KeyCode.G))
			{
				ClearExisting();
				await Generate();
			}				
		}
	}
	#endif

	[ContextMenu("Generate")]
	public async UniTask Generate()
	{
		ClearExisting();

		if (randomSeed)
			seed = Random.Range(int.MinValue, int.MaxValue);

		Random.InitState(seed);

		noiseOffset = new Vector2(
			Random.Range(-1000f, 1000f),
			Random.Range(-1000f, 1000f));

		Vector3 startZone = new(
			-areaSize.x / 2 + safeZoneRadius,
			0,
			-areaSize.y / 2 + safeZoneRadius);

		Vector3 endZone = new(
			areaSize.x / 2 - safeZoneRadius,
			0,
			areaSize.y / 2 - safeZoneRadius);

		int created = 0;

		for (int attempt = 0; attempt < maxPlacementAttempts && created < targetObstacleCount; attempt++)
		{
			Vector3 size = new(
				Random.Range(minSize.x, maxSize.x),
				Random.Range(minSize.y, maxSize.y),
				Random.Range(minSize.z, maxSize.z));

			Vector3 pos = new(
				Random.Range(-areaSize.x / 2, areaSize.x / 2),
				size.y / 2,
				Random.Range(-areaSize.y / 2, areaSize.y / 2));

			// Keep start and finish areas clear
			if (Vector3.Distance(pos, startZone) < safeZoneRadius)
				continue;

			if (Vector3.Distance(pos, endZone) < safeZoneRadius)
				continue;

			// Perlin density test
			float noise = Mathf.PerlinNoise(
				pos.x * noiseScale + noiseOffset.x,
				pos.z * noiseScale + noiseOffset.y);

			if (noise < densityThreshold)
				continue;

			Bounds bounds = new(pos, size);

			Bounds expanded = new(
				bounds.center,
				bounds.size + Vector3.one * minimumGap);

			bool overlap = false;

			foreach (Bounds b in placedBounds)
			{
				if (expanded.Intersects(b))
				{
					overlap = true;
					break;
				}
			}

			if (overlap)
				continue;

			GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

			cube.transform.position = pos;
			cube.transform.localScale = size;
			cube.transform.parent = obstacleParent ? obstacleParent : transform;
			cube.name = $"Obstacle_{created}";

			Renderer r = cube.GetComponent<Renderer>();

			Material mat = new(Shader.Find("Universal Render Pipeline/Lit"));

			Color c = colorGradient.Evaluate(Random.value);

			if (randomBrightness)
				c *= Random.Range(0.8f, 1.2f);

			mat.color = c;
			r.material = mat;

			placedBounds.Add(bounds);
			created++;
		}

		await UniTask.WaitForEndOfFrame();

		Debug.Log($"Generated {created} obstacles with seed {seed}");

		// Build the NavMesh
		Debug.Log("Building NavMesh...");
		NavMeshSurface navMesh = GetComponent<NavMeshSurface>();
		navMesh.collectObjects = CollectObjects.Volume;
		// set the size of the volume to match the area size
		navMesh.size = new Vector3(areaSize.x, 1, areaSize.y);

		navMesh.BuildNavMesh();

		Debug.Log("NavMesh built successfully.");
	}

	void ClearExisting()
	{
		placedBounds.Clear();

		Transform parent = obstacleParent ? obstacleParent : transform;

		for (int i = parent.childCount - 1; i >= 0; i--)
		{
#if UNITY_EDITOR
			if (!Application.isPlaying)
				DestroyImmediate(parent.GetChild(i).gameObject);
			else
#endif
				Destroy(parent.GetChild(i).gameObject);
		}
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(Vector3.zero,
			new Vector3(areaSize.x, 0.05f, areaSize.y));

		Vector3 startZone = new(
			-areaSize.x / 2 + safeZoneRadius,
			0,
			-areaSize.y / 2 + safeZoneRadius);

		Vector3 endZone = new(
			areaSize.x / 2 - safeZoneRadius,
			0,
			areaSize.y / 2 - safeZoneRadius);

		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(startZone, safeZoneRadius);

		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(endZone, safeZoneRadius);
	}
}
