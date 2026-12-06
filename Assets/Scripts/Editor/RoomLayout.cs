using System.Collections.Generic;
using System.IO;
using UnityEngine;

public struct RoomInfo
{
    public Vector3 Center;
    public Vector3 Door;
    public Vector3 DoorCell;

    public Vector3 Right => Vector3.Cross(Vector3.up, Door);
}

public static class RoomLayout
{
    private const string LayoutPath = "Assets/Scripts/Editor/MazeLayout.txt";
    private const float CellSize = 3f;

    public static bool TryGetRoom(char letter, Transform maze, out RoomInfo room) // haritadaki harfli odanın merkezini ve kapı yönünü verir
    {
        room = new RoomInfo();
        string[] rows = ReadRows();
        List<Vector2Int> cells = CellsOf(rows, letter);

        if (cells.Count == 0)
        {
            return false;
        }

        Vector2Int min = cells[0];
        Vector2Int max = cells[0];

        foreach (Vector2Int cell in cells)
        {
            min = Vector2Int.Min(min, cell);
            max = Vector2Int.Max(max, cell);
        }

        room.Center = CellCenter(rows, (min.x + max.x) / 2f, (min.y + max.y) / 2f, maze);
        Vector2Int? door = FindDoor(rows, min, max);

        if (door.HasValue)
        {
            room.DoorCell = CellCenter(rows, door.Value.x, door.Value.y, maze);
            room.Door = SnapToAxis(room.DoorCell - room.Center);
        }

        return true;
    }

    public static List<Vector3> FindAll(char letter, Transform maze) // haritada bu harfin geçtiği tüm karelerin dünya konumlarını verir
    {
        string[] rows = ReadRows();
        List<Vector3> result = new List<Vector3>();

        foreach (Vector2Int cell in CellsOf(rows, letter))
        {
            result.Add(CellCenter(rows, cell.x, cell.y, maze));
        }

        return result;
    }

    private static string[] ReadRows() // harita dosyasını satırlara böler
    {
        return File.ReadAllText(LayoutPath).Replace("\r", "").Split('\n', System.StringSplitOptions.RemoveEmptyEntries);
    }

    private static List<Vector2Int> CellsOf(string[] rows, char letter) // harfin geçtiği karelerin (satır, sütun) listesini verir
    {
        List<Vector2Int> cells = new List<Vector2Int>();

        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
            {
                if (rows[row][col] == letter)
                {
                    cells.Add(new Vector2Int(row, col));
                }
            }
        }

        return cells;
    }

    private static Vector2Int? FindDoor(string[] rows, Vector2Int min, Vector2Int max) // odayı çevreleyen halkada duvar olmayan ilk kareyi (kapıyı) bulur
    {
        for (int row = min.x - 1; row <= max.x + 1; row++)
        {
            for (int col = min.y - 1; col <= max.y + 1; col++)
            {
                bool onRing = row == min.x - 1 || row == max.x + 1 || col == min.y - 1 || col == max.y + 1;

                if (onRing && rows[row][col] != '#')
                {
                    return new Vector2Int(row, col);
                }
            }
        }

        return null;
    }

    private static Vector3 CellCenter(string[] rows, float row, float col, Transform maze) // (satır, sütun) karesinin dünyadaki orta noktasını verir; harita merkezde
    {
        float x = CellSize * (col + 0.5f) - CellSize * rows[0].Length / 2f;
        float z = CellSize * rows.Length / 2f - CellSize * (row + 0.5f);
        return maze.TransformPoint(new Vector3(x, 0f, z));
    }

    private static Vector3 SnapToAxis(Vector3 direction) // yönü en yakın eksene (ileri/geri/sağ/sol) yuvarlar
    {
        direction.y = 0f;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.z))
        {
            return new Vector3(Mathf.Sign(direction.x), 0f, 0f);
        }

        return new Vector3(0f, 0f, Mathf.Sign(direction.z));
    }
}
