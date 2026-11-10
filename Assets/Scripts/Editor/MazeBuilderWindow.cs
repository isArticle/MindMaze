using System;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class MazeBuilderWindow : EditorWindow
{
    private const char WallChar = '#';

    [SerializeField] private TextAsset layout;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Material floorMaterial;
    [SerializeField] private float cellSize = 3f;
    [SerializeField] private float wallHeight = 4f;

    private int width;
    private int height;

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
        cellSize = EditorGUILayout.FloatField("Cell Size", cellSize);
        wallHeight = EditorGUILayout.FloatField("Wall Height", wallHeight);

        GUI.enabled = layout != null;

        if (GUILayout.Button("Build Maze"))
        {
            Build();
        }

        GUI.enabled = true;
    }

    private void Build() // haritayı okuyup labirenti sahnede oluşturur
    {
        string[] rows = layout.text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        height = rows.Length;
        width = rows[0].Length;

        GameObject root = new GameObject("Maze");
        Undo.RegisterCreatedObjectUndo(root, "Build Maze");

        CreateFloor(root.transform);

        for (int row = 0; row < height; row++)
        {
            BuildRow(root.transform, rows[row], row);
        }
    }

    private void BuildRow(Transform parent, string line, int row) // bir satırdaki yan yana duvarları tek küpte birleştirir
    {
        int col = 0;

        while (col < line.Length)
        {
            if (line[col] != WallChar)
            {
                col++;
                continue;
            }

            int start = col;

            while (col < line.Length && line[col] == WallChar)
            {
                col++;
            }

            CreateWall(parent, row, start, col - start);
        }
    }

    private void CreateWall(Transform parent, int row, int startCol, int length) // bir duvar küpü oluşturur
    {
        float centerCol = startCol + (length - 1) / 2f;
        Vector3 position = CellToWorld(row, centerCol) + Vector3.up * (wallHeight / 2f);
        Vector3 scale = new Vector3(length * cellSize, wallHeight, cellSize);

        GameObject wall = CreateCube("Wall", parent, position, scale, wallMaterial);
        MakeNotWalkable(wall);
    }

    private void MakeNotWalkable(GameObject wall) // duvarın tepesini NavMesh'ten çıkarır
    {
        NavMeshModifier modifier = wall.AddComponent<NavMeshModifier>();
        modifier.overrideArea = true;
        modifier.area = NavMesh.GetAreaFromName("Not Walkable");
    }

    private void CreateFloor(Transform parent) // labirentin zeminini oluşturur
    {
        Vector3 position = Vector3.down * 0.5f;
        Vector3 scale = new Vector3(width * cellSize, 1f, height * cellSize);

        CreateCube("Floor", parent, position, scale, floorMaterial);
    }

    private GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Material material) // verilen boyut ve materyalle küp oluşturur
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        cube.isStatic = true;

        if (material != null)
        {
            cube.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        return cube;
    }

    private Vector3 CellToWorld(int row, float col) // harita hücresini dünya konumuna çevirir
    {
        float x = (col - (width - 1) / 2f) * cellSize;
        float z = ((height - 1) / 2f - row) * cellSize;
        return new Vector3(x, 0f, z);
    }
}
