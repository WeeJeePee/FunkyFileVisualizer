using UnityEngine;

public class ReadButton : MonoBehaviour
{
    public TMPro.TMP_InputField InputField;
    public SpawnFileCubes SpawnFileCubes;

    public void SpawnFileCubesButton() => SpawnFileCubes.Spawn(InputField.text);
}