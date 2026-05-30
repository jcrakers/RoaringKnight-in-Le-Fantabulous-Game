using System.IO;
using HarmonyLib;
using UnityEngine;

namespace RoaringKnight;

public static class LevelExtension
{
    public static GameObject[] platformPrefabs = new GameObject[8];
    private static GameObject platformParent;
    public static GameObject platformWedgeColliderA;
    public static GameObject platformWedgeColliderB;
    public static GameObject platformMainCollider;
    public static GameObject platformSquareColliderA;
    public static GameObject platformSquareColliderB;
    public static GameObject platformHalfA;
    public static GameObject platformHalfB;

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

        platformParent = new GameObject("PlatformParent");
        platformParent.transform.position = new Vector3(0f, 0f, 0f);

        platformWedgeColliderA = ObjParser.LoadCustomProp("Wedge.obj");
        platformWedgeColliderA.GetComponent<MeshRenderer>().enabled = false;
        platformWedgeColliderA.name = "PlatformWedgeColliderA";
        platformWedgeColliderA.transform.parent = platformParent.transform;
        platformWedgeColliderA.transform.localScale = new Vector3(2f, 1f, 2f);
        platformWedgeColliderA.transform.localPosition = new Vector3(-1f, 0f, -1f);

        platformWedgeColliderB = ObjParser.LoadCustomProp("Wedge.obj");
        platformWedgeColliderB.GetComponent<MeshRenderer>().enabled = false;
        platformWedgeColliderB.name = "PlatformWedgeColliderB";
        platformWedgeColliderB.transform.parent = platformParent.transform;
        platformWedgeColliderB.transform.localScale = new Vector3(2f, 1f, 2f);
        platformWedgeColliderB.transform.localPosition = new Vector3(-1f, 0f, -1f);
        platformWedgeColliderB.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        platformMainCollider = new GameObject("PlatformMainCollider");
        platformMainCollider.transform.parent = platformParent.transform;
        platformMainCollider.AddComponent<BoxCollider>();
        platformMainCollider.transform.localPosition = new Vector3(-1f, 0f, -1f);
        platformMainCollider.transform.localScale = new Vector3(4f, 2f, 4f);

        platformSquareColliderA = new GameObject("PlatformSquareColliderA");
        platformSquareColliderA.transform.parent = platformParent.transform;
        platformSquareColliderA.AddComponent<BoxCollider>();

        platformSquareColliderB = new GameObject("PlatformSquareColliderB");
        platformSquareColliderB.transform.parent = platformParent.transform;
        platformSquareColliderB.AddComponent<BoxCollider>();

        platformHalfA = new GameObject("PlatformHalfA");
        platformHalfA.transform.parent = platformParent.transform;
        platformSquareColliderA = new GameObject("PlatformSquareColliderA");
        platformSquareColliderA.transform.parent = platformParent.transform;

        platformHalfB = new GameObject("PlatformHalfB");
        platformHalfB.transform.parent = platformParent.transform;
        platformSquareColliderB = new GameObject("PlatformSquareColliderB");
        platformSquareColliderB.transform.parent = platformParent.transform;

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

        wedge.name = "Wedge";
        wedge.GetComponent<MeshRenderer>().sharedMaterial.mainTexture = sausageTexture;
        platformPrefabs[0] = wedge;
        wedge.transform.parent = platformParent.transform;

        for (int i = 0; i < 7; i++)
        {
            GameObject wedgeInstance = GameObject.Instantiate(wedge) as GameObject;
            wedgeInstance.name = $"Wedge";
            platformPrefabs[i + 1] = wedgeInstance;
            wedgeInstance.transform.parent = platformParent.transform;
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

        // Position and scale the platform parent
        platformParent.transform.position = new Vector3(-110f, 70f, 350f);
        platformParent.transform.localScale = new Vector3(20f, 20f, 20f);
    }
}
