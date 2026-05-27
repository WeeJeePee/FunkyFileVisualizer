using System.Collections.Generic;
using UnityEngine;

public class SpawnFileCubes : MonoBehaviour
{
    public GameObject spawnFile;

    public void Spawn(string path)
    {
        List<VisualFileData> files = VisualizerFileReader.GetDirectoryFiles(path);

        for (int i = 0; i < files.Count; i++)
        {
            float randomOffset = Random.Range(0f, 0.5f);
            VisualFileData fileData = files[i];
            GameObject cube = Instantiate(spawnFile);
            cube.transform.SetParent(transform);
            cube.transform.position = new Vector3(randomOffset ,i * 0.2f + randomOffset, randomOffset);
            FileCube fileCube = cube.AddComponent<FileCube>();
            fileCube.Initialize(fileData);
        }
    }

    public void ClearCubes()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);
    }
}
