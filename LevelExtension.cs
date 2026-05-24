using System.IO;
using HarmonyLib;
using UnityEngine;

namespace RoaringKnight;

public static class LevelExtension
{
    public static GameObject[] platformPrefabs = new GameObject[8];
    private static GameObject platform;
    private static GameObject platformPartA;
    private static GameObject platformPartB;

    public static void LoadLevelExtension()
    {
        ProjectileBuilder.Initialize();
        CreatePlatform();
        
        Billboard roaringKnight = Billboard.CreateBillboard(Path.Combine(RKPlugin.imagesPath, "RK.png"), 145, 145);
        roaringKnight.name = "RoaringKnight";
        roaringKnight.transform.localScale = new Vector3(7.5f, 7.5f, 7.5f);
        roaringKnight.transform.position = new Vector3(-135f, 50f, 110f);
        roaringKnight.SetFrame(35);
    }

    public static void CreatePlatform()
    {
        GameObject wedge = ObjParser.LoadCustomProp("Wedge.obj");
        if (wedge == null) return;

        platformPartA = new GameObject("PlatformPartA");
        platformPartA.transform.parent = platform.transform;

        platformPartB = new GameObject("PlatformPartB");
        platformPartB.transform.parent = platform.transform;

        Texture2D sausageTexture = null;
        Texture2D[] allTextures = Resources.FindObjectsOfTypeAll<Texture2D>();
        
        foreach (Texture2D tex in allTextures)
        {
            if (tex.name == "sausagetext")
            {
                sausageTexture = tex;
                break;
            }
        }

        if (sausageTexture == null)
        {
            RKPlugin.Logger.LogError("Could not find base game texture: sausagetext");
            return;
        }

        platform = new GameObject("Platform");
        platform.transform.position = new Vector3(0f, 0f, 0f);

        wedge.name = "Wedge";
        wedge.AddComponent<Rigidbody>().isKinematic = true;
        wedge.GetComponent<MeshRenderer>().sharedMaterial.mainTexture = sausageTexture;
        platformPrefabs[0] = wedge;
        wedge.transform.parent = platform.transform;

        for (int i = 0; i < 7; i++)
        {
            GameObject wedgeInstance = GameObject.Instantiate(wedge) as GameObject;
            wedgeInstance.name = $"Wedge";
            platformPrefabs[i + 1] = wedgeInstance;
            wedgeInstance.transform.parent = platform.transform;
        }

        // Rotate and position the platform prefabs to create a square
        platformPrefabs[1].transform.Rotate(0f, 180f, 0f);
        platformPrefabs[2].transform.Rotate(0f, -90f, 0f);
        platformPrefabs[2].transform.position = new Vector3(-2f, 0f, 0f);
        platformPrefabs[3].transform.Rotate(0f, 90f, 0f);
        platformPrefabs[3].transform.position = new Vector3(-2f, 0f, 0f);
        platformPrefabs[4].transform.Rotate(0f, 180f, 0f);
        platformPrefabs[4].transform.position = new Vector3(-2f, 0f, -2f);
        platformPrefabs[5].transform.position = new Vector3(-2f, 0f, -2f);
        platformPrefabs[6].transform.Rotate(0f, 90f, 0f);
        platformPrefabs[6].transform.position = new Vector3(0f, 0f, -2f);
        platformPrefabs[7].transform.Rotate(0f, -90f, 0f);
        platformPrefabs[7].transform.position = new Vector3(0f, 0f, -2f);
    }
}
