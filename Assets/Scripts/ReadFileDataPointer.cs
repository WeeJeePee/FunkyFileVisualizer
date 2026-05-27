using UnityEngine;

public class ReadFileDataPointer : MonoBehaviour
{
    private Vector2 mousePosition;
    private string fileDataText;

    void OnGUI()
    {
        if (!string.IsNullOrEmpty(fileDataText))
        {
            Vector2 guiPosition = new (mousePosition.x + 15, Screen.height - mousePosition.y + 15);
            Rect backgroundRect = new (guiPosition.x, guiPosition.y, 240, 70);

            GUIStyle boxStyle = new (GUI.skin.box)
            {
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(8, 8, 6, 6),
                wordWrap = true
            };

            GUI.Box(backgroundRect, fileDataText, boxStyle);
        }
    }

    public void Update()
    {
        // raycast and when we hit a file cube, get the file data from the and display it in an imgui element
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                FileCube fileCube = hit.collider.GetComponent<FileCube>();
                if (fileCube != null)
                {
                    VisualFileData fileData = fileCube.fileData;
                    Debug.Log($"File Name: {fileData.FileName}, File Size: {fileData.FriendlyFileSize}, File Type: {fileData.FileType}");
                    fileDataText = $"File Name: {fileData.FileName}\nFile Size: {fileData.FriendlyFileSize}\nFile Type: {fileData.FileType}";
                    mousePosition = Input.mousePosition;
                }
                else
                {
                    fileDataText = "";
                }
            }
        }
    }
}
