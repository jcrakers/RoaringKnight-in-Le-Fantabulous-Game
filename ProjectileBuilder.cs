using UnityEngine;
using System.Collections.Generic;

namespace RoaringKnight;

public class ProjectileBuilder
{
    public static Dictionary<string, GameObject> projectilesPrefabs = new Dictionary<string, GameObject>();

    private static readonly string[] projectileNames = { "Sword1.obj" };

    public static void Initialize()
    {
        foreach (string name in projectileNames)
        {
            GameObject baseObject = ObjParser.LoadCustomProp(name);
            baseObject.name = name;

            Shader unlitColorShader = Shader.Find("Sprites/Default");
            if (unlitColorShader == null)
            {
                RKPlugin.Logger.LogError("Failed to find GUI/Text Shader for projectile: " + name);
            }

            Material blackMaterial = new Material(unlitColorShader);
            blackMaterial.SetColor("_Color", Color.black);
            baseObject.GetComponent<MeshRenderer>().material = blackMaterial;

            GameObject outlineObject = new GameObject(name + "Outline");
            outlineObject.AddComponent<MeshFilter>().mesh = CreateOutlineMesh(baseObject.GetComponent<MeshFilter>().mesh, 0.1f);

            Material whiteMaterial = new Material(unlitColorShader);
            whiteMaterial.SetColor("_Color", Color.white);
            outlineObject.AddComponent<MeshRenderer>().material = whiteMaterial;

            outlineObject.transform.parent = baseObject.transform;

            outlineObject.transform.localPosition = Vector3.zero;
            outlineObject.transform.localRotation = Quaternion.identity;
            outlineObject.transform.localScale = Vector3.one;

            projectilesPrefabs[name] = baseObject;
        }
    }

    public static Mesh CreateOutlineMesh(Mesh baseMesh, float thickness)
    {
        Mesh outlineMesh = new Mesh();
        // Use Instantiation or copy to keep things clean
        outlineMesh.vertices = baseMesh.vertices;
        outlineMesh.normals = baseMesh.normals;
        outlineMesh.triangles = baseMesh.triangles;

        Vector3[] vertices = outlineMesh.vertices;
        Vector3[] normals = outlineMesh.normals;
        int[] triangles = outlineMesh.triangles;

        // CRITICAL FIX: Keep a pristine copy of the original positions for key generation
        Vector3[] originalVertices = baseMesh.vertices; 

        Dictionary<string, Vector3> smoothNormals = new Dictionary<string, Vector3>();

        // Pass 1: Group and add up all normals using original positions
        for (int i = 0; i < originalVertices.Length; i++)
        {
            string key = string.Format("{0:F3},{1:F3},{2:F3}", originalVertices[i].x, originalVertices[i].y, originalVertices[i].z);

            if (!smoothNormals.ContainsKey(key))
            {
                smoothNormals[key] = normals[i];
            }
            else
            {
                smoothNormals[key] += normals[i];
            }
        }

        // Pass 2: Inflate along newly averaged directions using original positions for keys
        for (int i = 0; i < vertices.Length; i++)
        {
            string key = string.Format("{0:F3},{1:F3},{2:F3}", originalVertices[i].x, originalVertices[i].y, originalVertices[i].z);
            Vector3 averagedNormal = smoothNormals[key].normalized;

            // This modifies 'vertices', leaving 'originalVertices' safely untouched!
            vertices[i] += averagedNormal * thickness;
        }

        // Pass 3: Flip everything inside-out using original positions for keys
        for (int i = 0; i < normals.Length; i++)
        {
            string key = string.Format("{0:F3},{1:F3},{2:F3}", originalVertices[i].x, originalVertices[i].y, originalVertices[i].z);
            normals[i] = -smoothNormals[key].normalized; 
        }

        // Pass 4: Reverse triangle winding
        for (int i = 0; i < triangles.Length; i += 3)
        {
            int temp = triangles[i];
            triangles[i] = triangles[i + 2];
            triangles[i + 2] = temp;
        }

        outlineMesh.vertices = vertices;
        outlineMesh.normals = normals;
        outlineMesh.triangles = triangles;
        
        outlineMesh.RecalculateBounds();
        return outlineMesh;
    }
}