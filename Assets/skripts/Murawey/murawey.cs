using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class murawey : MonoBehaviour
{
    public Grid grid;  // Ссылка на объект Grid
    public int x, y;    // Позиция муравья на сетке
    public enum Direction { Up, Right, Down, Left }
    public Direction direction = Direction.Up;
    public float moveInterval = 0.1f; // Скорость муравья
    private float timer = 0f;
    public float startDelay = 0.1f; // Задержка перед стартом муравья

    void Start()
    {
        StartCoroutine(DelayedStart());

        grid = FindObjectOfType<Grid>();
    }

    IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(startDelay); // Ждем, пока Grid точно создастся

        if (grid == null)
        {
            grid = GameObject.FindObjectOfType<Grid>();
            if (grid == null)
            {
                Debug.LogError("Не найден объект Grid в сцене!");
                enabled = false; // Отключаем скрипт, чтобы избежать ошибок
                yield break; // Завершаем корутину
            }
        }
        x = grid.width / 2;  // Начальная позиция (центр сетки)
        y = grid.height / 2;
        transform.position = new Vector3(x, y, -1); // Отображаем муравья над сеткой
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= moveInterval)
        {
            timer = 0f;
            Move();
        }
    }

    void Move()
    {
        int cellState = grid.GetCellState(x, y);

        // Правила муравья Лэнгтона
        if (cellState == 0)  // White cell
        {
            direction = (Direction)(((int)direction + 1) % 4); // Поворот направо
            grid.SetCellState(x, y, 1);                     // Перекрасить в черный
        }
        else // Black cell
        {
            direction = (Direction)(((int)direction + 3) % 4); // Поворот налево
            grid.SetCellState(x, y, 0);                     // Перекрасить в белый
        }

        // Перемещение муравья
        switch (direction)
        {
            case Direction.Up: y++; break;
            case Direction.Right: x++; break;
            case Direction.Down: y--; break;
            case Direction.Left: x--; break;
        }

        // Обработка выхода за границы (зацикливание)
        if (x < 0) x = grid.width - 1;
        if (x >= grid.width) x = 0;
        if (y < 0) y = grid.height - 1;
        if (y >= grid.height) y = 0;

        transform.position = new Vector3(x, y, -1); // Обновляем позицию муравья
    }
}
