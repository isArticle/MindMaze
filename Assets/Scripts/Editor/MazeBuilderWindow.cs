using System;
using UnityEditor;
using UnityEngine;

public class MazeBuilderWindow : EditorWindow
{
    private const string LayoutPath = "Assets/Scripts/Editor/MazeLayout.txt";
    private const string BarMaterialPath = "Assets/Materials/IronBar.mat";
    private static readonly string[] GeneratedNames = { "Floor", "Wall", "Narrow", "Ceiling", "Bar", "BarTop", "RewardSpot", "Gate", "Hiding" };

    [SerializeField] private TextAsset layout;
    [SerializeField] private Material wallMaterial;
    [SerializeField] private Material floorMaterial;
    [SerializeField] private Material barMaterial;
    [SerializeField] private float wallThickness = 3f;
    [SerializeField] private float pathWidth = 3f;
    [SerializeField] private float mazeHeight = 8f;
    [SerializeField] private float narrowGap = 1.6f;
    [Tooltip("Tünel tavanının ve parmaklığın yüksekliği.")]
    [SerializeField] private float openingHeight = 3f;

    private string[] rows;

    [MenuItem("Tools/Maze Builder")]
    private static void Open() // Tools > Maze Builder penceresini açar
    {
        GetWindow<MazeBuilderWindow>("Maze Builder");
    }

    private void OnEnable() // boş alanları haritadan ve sahnedeki mevcut labirentten doldurur
    {
        layout = layout != null ? layout : AssetDatabase.LoadAssetAtPath<TextAsset>(LayoutPath);
        wallMaterial = wallMaterial != null ? wallMaterial : MaterialOf("Wall");
        floorMaterial = floorMaterial != null ? floorMaterial : MaterialOf("Floor");
        barMaterial = barMaterial != null ? barMaterial : GetOrCreateBarMaterial();
    }

    private void OnGUI() // pencerenin alanlarını ve Build düğmesini çizer
    {
        layout = (TextAsset)EditorGUILayout.ObjectField("Layout", layout, typeof(TextAsset), false);
        wallMaterial = (Material)EditorGUILayout.ObjectField("Wall Material", wallMaterial, typeof(Material), false);
        floorMaterial = (Material)EditorGUILayout.ObjectField("Floor Material", floorMaterial, typeof(Material), false);
        barMaterial = (Material)EditorGUILayout.ObjectField("Bar Material", barMaterial, typeof(Material), false);
        wallThickness = EditorGUILayout.FloatField("Wall Thickness", wallThickness);
        pathWidth = EditorGUILayout.FloatField("Path Width", pathWidth);
        mazeHeight = EditorGUILayout.FloatField("Wall Height", mazeHeight);
        narrowGap = EditorGUILayout.FloatField("Narrow Gap", narrowGap);
        openingHeight = EditorGUILayout.FloatField("Tunnel / Bar Height", openingHeight);

        if (GUILayout.Button("Build Maze") && layout != null)
        {
            Build();
        }
    }

    private void Build() // haritayı okuyup labirenti var olan Maze objesinin içine yeniden kurar (NavMeshSurface ve elle eklenenler kalır)
    {
        rows = layout.text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Transform root = FindOrCreateMaze();
        ClearGenerated(root);

        float width = Offset(rows[0].Length);
        float depth = Offset(rows.Length);
        MazeParts.Box("Floor", root, Vector3.down * 0.5f, new Vector3(width, 1f, depth), floorMaterial);

        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
            {
                BuildCell(root, row, col);
            }
        }

        Debug.Log("Labirent kuruldu. Environment/Maze üzerindeki NavMeshSurface'te Bake'e bas.");
    }

    private void BuildCell(Transform root, int row, int col) // karedeki harfe göre duvar, dar geçit, tünel, parmaklık, kayan duvar, saklanma dolabı ya da ödül noktası kurar
    {
        Vector3 ground = CellCenter(row, col);
        Vector3 cell = new Vector3(Offset(col + 1) - Offset(col), 0f, Offset(row + 1) - Offset(row));
        bool openAlongZ = IsOpen(row - 1, col) && IsOpen(row + 1, col);

        switch (rows[row][col])
        {
            case '#':
                MazeParts.Solid("Wall", root, ground, cell, 0f, mazeHeight, wallMaterial);
                break;
            case 'n':
                MazeParts.Narrow(root, ground, cell, openAlongZ, narrowGap, mazeHeight, wallMaterial);
                break;
            case 't':
                MazeParts.Solid("Ceiling", root, ground, cell, openingHeight, mazeHeight, wallMaterial);
                break;
            case 'p':
                MazeParts.Bars(root, ground, cell, openAlongZ, openingHeight, mazeHeight, wallMaterial, barMaterial);
                break;
            case 'h':
                MazeHidingParts.Build(root, ground, TowardWall(row, col), cell.x / 2f);
                break;
            case 'r':
                MazeParts.Reward(root, ground);
                break;
            case 'k':
                MazeGateParts.Build<SealGate>(root, ground, openAlongZ, openAlongZ ? cell.x : cell.z, mazeHeight);
                break;
            case 'z':
                MazeGateParts.Build<TimedGate>(root, ground, openAlongZ, openAlongZ ? cell.x : cell.z, mazeHeight);
                break;
            case 'g':
                MazeGateParts.Build<NightmareGate>(root, ground, openAlongZ, openAlongZ ? cell.x : cell.z, mazeHeight);
                break;
        }
    }

    private bool IsOpen(int row, int col) // kare harita içinde ve yürünebilir mi (parmaklık geçilmez sayılır)
    {
        bool inside = row >= 0 && row < rows.Length && col >= 0 && col < rows[row].Length;
        return inside && rows[row][col] != '#' && rows[row][col] != 'p';
    }

    private Vector3 TowardWall(int row, int col) // dolabın sırtını vereceği duvarın yönü; çıkmaz sokakta girişin karşısındaki duvar
    {
        Vector2Int[] sides = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        Vector2Int[] open = Array.FindAll(sides, side => IsOpen(row + side.y, col + side.x));
        Vector2Int wall = open.Length == 1 ? -open[0] : Array.Find(sides, side => !IsOpen(row + side.y, col + side.x));
        return new Vector3(wall.x, 0f, -wall.y);
    }

    private Vector3 CellCenter(int row, int col) // karenin zemindeki orta noktasını verir (harita merkezde)
    {
        float x = (Offset(col) + Offset(col + 1)) / 2f - Offset(rows[row].Length) / 2f;
        float z = Offset(rows.Length) / 2f - (Offset(row) + Offset(row + 1)) / 2f;
        return new Vector3(x, 0f, z);
    }

    private float Offset(int index) // indeksin başladığı mesafeyi verir; çift indeks duvar, tek indeks yol
    {
        int walls = (index + 1) / 2;
        int paths = index / 2;
        return walls * wallThickness + paths * pathWidth;
    }

    private static Transform FindOrCreateMaze() // sahnedeki Maze objesini verir, yoksa oluşturur
    {
        GameObject maze = GameObject.Find("Maze");

        if (maze == null)
        {
            maze = new GameObject("Maze");
            Undo.RegisterCreatedObjectUndo(maze, "Build Maze");
        }

        return maze.transform;
    }

    private static void ClearGenerated(Transform root) // önceki kurulumdan kalan parçaları siler
    {
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            GameObject child = root.GetChild(i).gameObject;

            if (Array.IndexOf(GeneratedNames, child.name) >= 0)
            {
                Undo.DestroyObjectImmediate(child);
            }
        }

        Undo.RegisterFullObjectHierarchyUndo(root.gameObject, "Build Maze");
    }

    private static Material MaterialOf(string childName) // sahnedeki labirentin bu adlı parçasının materyalini verir
    {
        GameObject maze = GameObject.Find("Maze");
        Transform part = maze != null ? maze.transform.Find(childName) : null;
        return part != null ? part.GetComponent<MeshRenderer>().sharedMaterial : null;
    }

    private static Material GetOrCreateBarMaterial() // parmaklık için koyu metal materyali verir, yoksa oluşturur
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(BarMaterialPath);

        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = new Color(0.12f, 0.1f, 0.09f);
            AssetDatabase.CreateAsset(material, BarMaterialPath);
        }

        return material;
    }
}
