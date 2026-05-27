using UnityEngine;

public class FileCube : MonoBehaviour
{
    public VisualFileData fileData;
    
    public void Initialize(VisualFileData fileData)
    {
        this.fileData = fileData;
        gameObject.GetComponent<Renderer>().material.color = fileData.FileColor;
        // lerp the scale of the cube based on the file size, with a minimum size of 0.05f and a maximum size of 5f for files of 5 gb or larger
        float scale = Mathf.Lerp(0.05f, 5f, fileData.FileSize / (5f * 1024 * 1024 * 1024));
        gameObject.transform.localScale = new Vector3(scale, scale, scale);
    }
}
