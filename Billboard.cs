using UnityEngine;
using System.IO;

namespace RoaringKnight;

public class Billboard : MonoBehaviour
{
    private Vector2 spriteScale;
    
    private static Texture2D LoadTexture(string path)
    {
        if (!File.Exists(path))
        {
            RoaringKnightPlugin.Logger.LogWarning($"Texture file not found: {path}");
            return null;
        }
        
        byte[] imageData = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(imageData);
        
        if (texture.LoadImage(imageData))
        {
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            return texture;
        }
        
        return null;
    }

    public static Billboard CreateBillboard(string texturePath, int initialSpriteScaleX = 0, int initialSpriteScaleY = 0)
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Billboard";

        Shader cutoutShader = Shader.Find("Transparent/Cutout/Diffuse");
        
        Material runtimeMaterial = new Material(cutoutShader);
        
        runtimeMaterial.mainTexture = LoadTexture(texturePath);

        Renderer renderer = quad.GetComponent<Renderer>();
        renderer.material = runtimeMaterial;

        Billboard billboard = quad.AddComponent<Billboard>();
        billboard.spriteScale = new Vector2(initialSpriteScaleX, initialSpriteScaleY);

        return billboard;
    }

    void Start()
    {
        if (spriteScale != Vector2.zero)
        {
            Renderer renderer = GetComponent<Renderer>();
            var widthFit = spriteScale.x / renderer.material.mainTexture.width;
            var heightFit = spriteScale.y / renderer.material.mainTexture.height;

            MeshFilter meshFilter = GetComponent<MeshFilter>();
            Vector2[] uvs = meshFilter.mesh.uv;
            for (int i = 0; i < uvs.Length; i++)
            {
                uvs[i] = new Vector2(uvs[i].x * widthFit, uvs[i].y * heightFit);
            }
            meshFilter.mesh.uv = uvs;
        }
    }

    void Update()
    {
        transform.LookAt(Camera.main.transform);
        transform.Rotate(0, 180, 0);
    }
}
