using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public int width = 100;
    public int height = 100;
    public GameObject cellPrefab;
    private int[,] grid;
    private GameObject[,] cellObjects;

    void Start()
    {
        grid = new int[width, height];  // 0 - white, 1 - black
        cellObjects = new GameObject[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject cell = Instantiate(cellPrefab, new Vector3(x, y, 0), Quaternion.identity);
                cell.transform.SetParent(transform); // Организуем иерархию в Unity
                cellObjects[x, y] = cell;
            }
        }
    }

    public int GetCellState(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return grid[x, y];
        }
        return -1; // Или другое значение, чтобы обозначить выход за границы
    }

    public void SetCellState(int x, int y, int state)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            grid[x, y] = state;
            // Обновляем визуальное представление клетки (например, меняем цвет)
            UpdateCellColor(x, y);
        }
    }

    void UpdateCellColor(int x, int y)
    {
        if (cellObjects[x, y] != null)
        {
            Renderer rend = cellObjects[x, y].GetComponent<Renderer>();
            if (rend != null)
            {
                if (grid[x, y] == 0)
                    rend.material.color = Color.white;
                else
                    rend.material.color = Color.black;
            }
        }
    }
}
