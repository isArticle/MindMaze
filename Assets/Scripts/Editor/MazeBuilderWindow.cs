using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class MazeBuilderWindow : EditorWindow
{
    [SerializeField] private TextAsset layout;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Material floorMaterial;
    [SerializeField] private float wallThickness = 3f;
    [SerializeField] private float pathWidth = 6f;
    [SerializeField] private float wallHeight = 4f;

    private string[] rows;

    [MenuItem("Tools/Maze Builder")]
    private static void Open() // Tools > Maze Builder penceresini açar
    {
        GetWindow<MazeBuilderWindow>("Maze Builder");
    }

    private void OnGUI() // pencerenin alanlarını ve Build düğmesini çizer
    {
        layout = (TextAsset)EditorGUILayout.ObjectField("Layout", layout, typeof(TextAsset), false);
        wallMaterial = (Material)EditorGUILayout.ObjectField("Wall Material", wallMaterial, typeof(Material), false);
        floorMaterial = (Material)EditorGUILayout.ObjectField("Floor Material", floorMaterial, typeof(Material), false);
        wallThickness = EditorGUILayout.FloatField("Wall Thickness", wallThickness);
        pathWidth = EditorGUILayout.FloatField("Path Width", pathWidth);
        wallHeight = EditorGUILayout.FloatField("Wall Height", wallHeight);

        if (GUILayout.Button("Build Maze") && layout != null)
        {
            Build();
        }
    }

    private void Build() // haritayı okuyup zemini, duvarları ve kareleri oluşturur
    {
        rows = layout.text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

        GameObject root = new GameObject("Maze");
        Undo.RegisterCreatedObjectUndo(root, "Build Maze");

        int last = rows.Length - 1;
        CreateBox("Floor", root.transform, 0, last, 0, last, -1f, floorMaterial);

        Dictionary<char, RectInt> rooms = new Dictionary<char, RectInt>();

        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
            {
                char cell = rows[row][col];

                if (cell == '#')
                {
                    GameObject wall = CreateBox("Wall", root.transform, row, row, col, col, wallHeight, wallMaterial);
                    MakeNotWalkable(wall);
                }
                else if (cell != '.')
                {
                    rooms[cell] = Grow(rooms, cell, row, col);
                }
            }
        }

        foreach (KeyValuePair<char, RectInt> room in rooms)
        {
            CreateRoom(root.transform, room.Key, room.Value);
        }
    }

    private RectInt Grow(Dictionary<char, RectInt> rooms, char letter, int row, int col) // karenin sınırlarını yeni hücreyi içine alacak kadar büyütür
    {
        if (!rooms.TryGetValue(letter, out RectInt area))
        {
            return new RectInt(col, row, 0, 0);
        }

        int minX = Mathf.Min(area.xMin, col);
        int minY = Mathf.Min(area.yMin, row);
        int maxX = Mathf.Max(area.xMax, col);
        int maxY = Mathf.Max(area.yMax, row);
        return new RectInt(minX, minY, maxX - minX, maxY - minY);
    }

    private void CreateRoom(Transform parent, char letter, RectInt area) // kare için sis trigger'ı oluşturur
    {
        GameObject room = CreateBox("Room_" + letter, parent, area.yMin, area.yMax, area.xMin, area.xMax, wallHeight, null);
        DestroyImmediate(room.GetComponent<MeshRenderer>());
        DestroyImmediate(room.GetComponent<MeshFilter>());
        room.GetComponent<BoxCollider>().isTrigger = true;
        room.isStatic = false;
        room.AddComponent<FogZone>();
    }

    private GameObject CreateBox(string name, Transform parent, int rowStart, int rowEnd, int colStart, int colEnd, float height, Material material) // hücre aralığını kaplayan küp oluşturur; eksi yükseklik zemin demek
    {
        float left = Offset(colStart);
        float right = Offset(colEnd + 1);
        float top = Offset(rowStart);
        float bottom = Offset(rowEnd + 1);
        float half = Offset(rows.Length) / 2f;

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.isStatic = true;
        box.transform.SetParent(parent);
        box.transform.localPosition = new Vector3((left + right) / 2f - half, height / 2f, half - (top + bottom) / 2f);
        box.transform.localScale = new Vector3(right - left, Mathf.Abs(height), bottom - top);

        if (material != null)
        {
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        return box;
    }

    private float Offset(int index) // indeksin başladığı mesafeyi verir; çift indeks duvar, tek indeks yol
    {
        int walls = (index + 1) / 2;
        int paths = index / 2;
        return walls * wallThickness + paths * pathWidth;
    }

    private void MakeNotWalkable(GameObject wall) // duvarın tepesini NavMesh'ten çıkarır
    {
        NavMeshModifier modifier = wall.AddComponent<NavMeshModifier>();
        modifier.overrideArea = true;
        modifier.area = NavMesh.GetAreaFromName("Not Walkable");
    }
}
