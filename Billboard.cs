using UnityEngine;
using System.IO;

namespace RoaringKnight;

public class Billboard : MonoBehaviour
{
    private Vector2 spriteFrameScale;
    
    private static Texture2D LoadTexture(string path)
    {
        if (!File.Exists(path))
        {
            RKPlugin.Logger.LogWarning($"Texture file not found: {path}");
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

    public static Billboard CreateBillboard(string texturePath, int spriteFrameScaleX = 0, int spriteFrameScaleY = 0)
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Billboard";

        Shader cutoutShader = Shader.Find("Transparent/Cutout/Diffuse");
        
        Material runtimeMaterial = new Material(cutoutShader);
        
        runtimeMaterial.mainTexture = LoadTexture(texturePath);

        Renderer renderer = quad.GetComponent<Renderer>();
        renderer.material = runtimeMaterial;

        if (spriteFrameScaleX <= 0) spriteFrameScaleX = runtimeMaterial.mainTexture.width;
        if (spriteFrameScaleY <= 0) spriteFrameScaleY = runtimeMaterial.mainTexture.height;

        float widthFit = (float)spriteFrameScaleX / runtimeMaterial.mainTexture.width;
        float heightFit = (float)spriteFrameScaleY / runtimeMaterial.mainTexture.height;
        renderer.material.mainTextureScale = new Vector2(widthFit, heightFit);

        Billboard billboard = quad.AddComponent<Billboard>();
        billboard.spriteFrameScale = new Vector2(spriteFrameScaleX, spriteFrameScaleY);

        return billboard;
    }

    public void SetFrame(int frame)
    {
        Renderer renderer = GetComponent<Renderer>();
        
        // 1. Get our scales back from the material (or use cached variables)
        float widthFit = renderer.material.mainTextureScale.x;
        float heightFit = renderer.material.mainTextureScale.y;

        // 2. Calculate columns and rows dynamically based on the scale
        int columns = Mathf.RoundToInt(1f / widthFit);
        
        // 3. Find our grid positions
        int frameX = frame % columns;
        int frameY = frame / columns;

        // 4. Translate grid to UV space (incorporating top-down inversion)
        float uOffset = frameX * widthFit;
        float vOffset = 1.0f - (frameY * heightFit) - heightFit;

        // 5. Shift the window
        renderer.material.mainTextureOffset = new Vector2(uOffset, vOffset);
    }

    private void FaceCamera()
    {
        if (Camera.main == null) return;

        Vector3 direction = Camera.main.transform.position - transform.position;

        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
            transform.Rotate(0, 180, 0);
        }
    }

    void LateUpdate()
    {
        FaceCamera();
    }
}
