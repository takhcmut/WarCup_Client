using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
public class MapScanner : MonoBehaviour
{
    public Vector3 cornerA = new Vector3(0, 0, 0);
    public Vector3 cornerB = new Vector3(10, 0, 10);

    public float cellSize = 1f;

    [ContextMenu("Export 3D Map Grid by Raycast")]
    public void ExportMap3D()
    {
        float scanMinX = Mathf.Min(cornerA.x, cornerB.x);
        float scanMaxX = Mathf.Max(cornerA.x, cornerB.x);

        float scanMinZ = Mathf.Min(cornerA.z, cornerB.z);   
        float scanMaxZ = Mathf.Max(cornerA.z, cornerB.z);

        int width = Mathf.RoundToInt((scanMaxX - scanMinX) / cellSize);
        int height = Mathf.RoundToInt((scanMaxZ - scanMinZ) / cellSize);

        int[] flatGrid = new int[width * height];

        for (int z = 0; z < height; z++)
        {
            float worldZ = scanMaxZ - (z * cellSize) - (cellSize / 2f);
            
            for (int x = 0; x < width; x++)
            {
                float worldX = scanMinX + (x * cellSize) + (cellSize / 2f);

                float rayHeight = 100f;
                Vector3 rayOrigin = new Vector3(worldX, rayHeight, worldZ);
                Ray ray = new Ray(rayOrigin, Vector3.down);
                
                bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, 200f);
                int value = (hit && hitInfo.collider != null) ? 0 : 1; // 0: occupied, 1: empty
                
                flatGrid[x + z * width] = value;
            }
        }

        ExportGrid export = new ExportGrid
        {
            CornerA = cornerA,
            CornerB = cornerB,
            cellsize = cellSize,
            width = width,
            height = height,
            data = flatGrid
        };

        string sceneName = SceneManager.GetActiveScene().name;
        string fileName = $"Assets/Resources/Maps/{sceneName}.json";

        string json = JsonUtility.ToJson(export, true);
        File.WriteAllText(fileName, json);
        AssetDatabase.Refresh();

        Debug.Log($"[3D Export] Done. Grid size: {width} x {height} to {fileName}");
    }
}
#endif


[System.Serializable]
public class ExportGrid
{
    public Vector3 CornerA, CornerB;
    public float cellsize;
    public int width;
    public int height;
    public int[] data;
}
