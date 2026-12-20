using System.Diagnostics;

int[] threadCounts = { 1, 2, 4, 8, 16 };
int maxLogical = Environment.ProcessorCount;

Console.WriteLine($"Логических процессоров в системе: {maxLogical}");

foreach (int count in threadCounts)
{
    if (count > 8 && maxLogical < 8) break;

    Console.WriteLine($"\n--- Тест на {count} поток(ах) ---");
    Console.WriteLine("Открой Диспетчер задач (ЦП) и нажми Enter для старта (тест идёт 5 сек)...");
    Console.ReadLine();

    Thread[] threads = new Thread[count];
    for (int i = 0; i < count; i++)
    {
        threads[i] = new Thread(() =>
        {
            long result = 0;
            Stopwatch timer = Stopwatch.StartNew();
            while (timer.Elapsed.TotalSeconds < 5)
            {
                for (int j = 0; j < 1_000_000; j++)
                {
                    result += j * j;
                }
            }
        });
        threads[i].Start();
    }

    foreach (Thread thread in threads)
    {
        thread.Join();
    }

    Console.WriteLine($"Готово ({count} поток/ов). Запиши % загрузки CPU и частоту.");
}

Console.WriteLine("\nВсе эксперименты завершены.");
