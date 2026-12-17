using UnityEngine;

/// <summary>
/// This class is responsible for displaying a map on the screen.
/// </summary>
public class LS_MapDisplay : MonoBehaviour
{
    public Renderer textureRender;
    public MeshFilter meshFilter;
    public MeshRenderer meshRenderer;

    public void DrawTexture(Texture2D texture)
    {
       
        //diese funktion erlaubt uns auch die updates an unserer map auch im preview zu sehen statt nur in game
        textureRender.sharedMaterial.mainTexture = texture;
        textureRender.transform.localScale = new Vector3(texture.width, 1, texture.height);
    }
    public void DrawMesh (MeshData meshData)
    {
        meshFilter.sharedMesh = meshData.CreateMesh();

        meshFilter.transform.localScale = Vector3.one * Object.FindAnyObjectByType<LS_MapGenerator>().terrainData.uniformScale;
    }
}
