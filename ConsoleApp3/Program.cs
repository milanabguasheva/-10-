using System;
using System.Threading;

class Program
{
    // Создаем "сигнализацию", которая сработает, если игрок врежется в край экрана
    public delegate void OutOfBoundsHandler(int eventX, int eventY);
    public event OutOfBoundsHandler OnOutOfBounds;

    static void Main(string[] args)
    {
        Program action = new Program();

        // Настраиваем, что именно делать при "сигнализации":
        action.OnOutOfBounds += (errX, errY) =>
        {
            Console.SetCursorPosition(0, 0); // Прыгаем в начало строки
            Console.ForegroundColor = ConsoleColor.Red; // Красим текст в красный
            Console.Write($"!!! ВЫХОД ЗА ГРАНИЦЫ !!! Координаты: X:{errX}, Y:{errY}  ");
            Console.ResetColor(); // Возвращаем обычный цвет
            Thread.Sleep(500); // Замираем на полсекунды, чтобы игрок успел прочитать
        };

        // Задаем переменные: можно ли идти (да/нет) и где стоит игрок (X, Y)
        bool up = true, left = true, right = true, down = true;
        int x = 15, y = 15;

        // Главный цикл игры (повторяется бесконечно)
        while (true)
        {
            Console.Clear(); // Стираем всё старое с экрана

            // Рисуем все стены и заодно проверяем, не стоим ли мы вплотную к ним
            action.Draw(x, y, ref up, ref left, ref right, ref down);

            // Запрещаем идти дальше, если уперлись в края самого окна консоли
            if (x >= 78) right = false;
            if (x <= 1) left = false;
            if (y <= 1) up = false;
            if (y >= 23) down = false;

            // Рисуем нашего персонажа — звездочку
            Console.SetCursorPosition(x, y);
            Console.Write("*");

            // Ждем, пока игрок нажмет на любую стрелочку
            ConsoleKey key = Console.ReadKey(true).Key;

            // Если игрок жмет "вверх", а идти уже некуда — включаем "сигнализацию"
            if (key == ConsoleKey.UpArrow && y <= 1) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.DownArrow && y >= 23) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.LeftArrow && x <= 1) action.OnOutOfBounds?.Invoke(x, y);
            if (key == ConsoleKey.RightArrow && x >= 78) action.OnOutOfBounds?.Invoke(x, y);

            // Само движение: если нажата клавиша И путь свободен — меняем координату
            switch (key)
            {
                case ConsoleKey.UpArrow: if (up) y--; break;
                case ConsoleKey.DownArrow: if (down) y++; break;
                case ConsoleKey.LeftArrow: if (left) x--; break;
                case ConsoleKey.RightArrow: if (right) x++; break;
                case ConsoleKey.Escape: return; // Выход из программы на кнопку Esc
            }

            // Сбрасываем запреты, чтобы на следующем шаге снова проверить их заново
            up = true; left = true; right = true; down = true;
        }
    }

    // Инструмент для рисования горизонтальных стен (слева направо)
    void DrawHLine(int x, int y, int from, int to, int yLine, ref bool up, ref bool down)
    {
        for (int i = from; i <= to; i++)
        {
            // Если стена прямо под нами — запрещаем идти вниз
            if ((y - yLine == -1) && (x >= from) && (x <= to)) down = false;
            // Если стена прямо над нами — запрещаем идти вверх
            if ((y - yLine == 1) && (x >= from) && (x <= to)) up = false;

            Console.SetCursorPosition(i, yLine);
            Console.Write("#"); // Рисуем кирпичик стены
        }
    }

    // Инструмент для рисования вертикальных стен (сверху вниз)
    void DrawVLine(int x, int y, int from, int to, int xLine, ref bool left, ref bool right)
    {
        for (int i = from; i <= to; i++)
        {
            // Если стена справа от нас — запрещаем идти вправо
            if ((x - xLine == -1) && (y >= from) && (y <= to)) right = false;
            // Если стена слева от нас — запрещаем идти влево
            if ((x - xLine == 1) && (y >= from) && (y <= to)) left = false;

            Console.SetCursorPosition(xLine, i);
            Console.Write("#");
        }
    }

    // Здесь мы просто говорим, где именно нарисовать линии нашего лабиринта
    void Draw(int x, int y, ref bool up, ref bool left, ref bool right, ref bool down)
    {
        DrawHLine(x, y, 10, 30, 5, ref up, ref down);
        DrawVLine(x, y, 5, 10, 30, ref left, ref right);
        DrawHLine(x, y, 30, 43, 10, ref up, ref down);
        // ... и так далее, строим коридоры
        DrawVLine(x, y, 5, 10, 40, ref left, ref right);
        DrawHLine(x, y, 40, 45, 5, ref up, ref down);
        DrawVLine(x, y, 5, 16, 45, ref left, ref right);
        DrawVLine(x, y, 18, 20, 45, ref left, ref right); // Тут оставлена дырка (проход)
        DrawHLine(x, y, 10, 45, 20, ref up, ref down);
        DrawVLine(x, y, 5, 15, 10, ref left, ref right);
        DrawVLine(x, y, 17, 20, 10, ref left, ref right);
    }
}
