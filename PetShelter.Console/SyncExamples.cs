namespace PetShelter.ConsoleApp;

/// <summary>Приклади використання примітивів синхронізації.</summary>
public static class SyncExamples
{
    // lock: лише один потік одночасно виконує код у блоці
    public static void ShowLock()
    {
        const int donations = 100_000;
        var locker = new object();
        var unsafeSum = 0;
        var safeSum = 0;

        Parallel.For(0, donations, _ =>
        {
            unsafeSum++; // помилка навмисна: потоки перезаписують результати один одного

            lock (locker)
            {
                safeSum++;
            }
        });

        Console.WriteLine($"Очікувана сума:  {donations}");
        Console.WriteLine($"Без lock:        {unsafeSum}");
        Console.WriteLine($"З lock:          {safeSum}");
    }

    // Interlocked: атомарна операція над числом без блокування
    public static void ShowInterlocked()
    {
        var counter = 0;
        Parallel.For(0, 100_000, _ => Interlocked.Increment(ref counter));
        Console.WriteLine($"Лічильник: {counter}");
    }

    // Semaphore: одночасно працює обмежена кількість потоків
    public static void ShowSemaphore()
    {
        const int vets = 3;
        using var semaphore = new Semaphore(initialCount: vets, maximumCount: vets);
        var locker = new object();
        var inside = 0;
        var maxInside = 0;

        var threads = Enumerable.Range(1, 9).Select(_ => new Thread(() =>
        {
            semaphore.WaitOne(); // чекаємо вільного ветеринара
            try
            {
                lock (locker)
                {
                    inside++;
                    maxInside = Math.Max(maxInside, inside);
                }

                Thread.Sleep(50); // огляд тварини

                lock (locker)
                {
                    inside--;
                }
            }
            finally
            {
                semaphore.Release(); // ветеринар звільнився
            }
        })).ToList();

        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());

        Console.WriteLine($"Тварин: {threads.Count}, ветеринарів: {vets}, найбільше оглядів одночасно: {maxInside}");
    }

    // AutoResetEvent: один потік подає сигнал іншому; після пробудження подія скидається сама
    public static void ShowAutoResetEvent()
    {
        using var bowlFilled = new AutoResetEvent(false);
        using var bowlEmpty = new AutoResetEvent(false);

        var dog = new Thread(() =>
        {
            for (var i = 1; i <= 3; i++)
            {
                bowlFilled.WaitOne(); // чекаємо на їжу
                Console.WriteLine($"  Собака поїв, порція {i}");
                bowlEmpty.Set();
            }
        });
        dog.Start();

        for (var i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Волонтер наповнив миску, порція {i}");
            bowlFilled.Set();
            bowlEmpty.WaitOne(); // чекаємо, поки миска спорожніє
        }

        dog.Join();
    }

    // ManualResetEventSlim: один сигнал пропускає одразу всі потоки, що чекають
    public static void ShowManualResetEvent()
    {
        using var gate = new ManualResetEventSlim(false);
        var visitors = 0;

        var threads = Enumerable.Range(1, 5).Select(_ => new Thread(() =>
        {
            gate.Wait(); // чекаємо відкриття притулку
            Interlocked.Increment(ref visitors);
        })).ToList();
        threads.ForEach(t => t.Start());

        Console.WriteLine($"До відкриття зайшло: {Volatile.Read(ref visitors)}");
        gate.Set();
        threads.ForEach(t => t.Join());
        Console.WriteLine($"Після відкриття зайшло: {visitors}");
    }
}
