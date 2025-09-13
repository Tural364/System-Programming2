using System;
using System.Threading;

using CancellationTokenSource cts = new CancellationTokenSource();

Console.WriteLine("Загружается... Для отмены нажмите ESC.");

ThreadPool.QueueUserWorkItem(_ => LoadProcess(cts.Token));

while (!cts.IsCancellationRequested)
{
    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
    {
        cts.Cancel();
        break;
    }
    Thread.Sleep(50);
}

Console.ReadLine();

static void LoadProcess(CancellationToken token)
{
    const int total = 100;
    int progress = 0;

    while (progress <= total)
    {
        if (token.IsCancellationRequested)
        {
            Console.WriteLine("Загрузка отменена!");
            return;
        }

        DrawProgressBar(progress, total);

        if (progress == total)
        {
            Console.WriteLine("Загрузка завершена!");
            return;
        }

        progress++;
        Thread.Sleep(100);
    }
}

static void DrawProgressBar(int progress, int total)
{
    int width = 20;
    int filled = progress * width / total;
    string bar = new string('#', filled) + new string('.', width - filled);

    Console.CursorLeft = 0;
    Console.Write($"[{bar}] {progress}%");
}