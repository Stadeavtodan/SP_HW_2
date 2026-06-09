//Console.WriteLine("Threads");
//static void ThreadMethod()
//{
//    int maxCounter = 10;
//    while (true)
//    {
//        Console.WriteLine("Thread II");
//        Thread.Sleep(500);
//        maxCounter--;
//        if (maxCounter == 0)
//        {
//            Console.WriteLine("Thread II is finished");
//            break;
//        }
//    }
//}

//var thread2 = new Thread(ThreadMethod);
//thread2.IsBackground = true;

//var thread3 = new Thread(() => {
//    int maxCounter = 25;
//    while (true)
//    {
//        Console.WriteLine("Thread 3");
//        Thread.Sleep(250);
//        maxCounter--;
//        if (maxCounter == 0)
//        {
//            Console.WriteLine("Thread 3 is finished");
//            break;
//        }
//    }
//});
//thread3.IsBackground = true;

//thread2.Start();
//thread3.Start();


//Console.WriteLine("Main thread");

//thread2.Join();
//thread3.Join();

//Console.WriteLine("All threads are finished");


/*
 * Створіть 2 потоки, які в свою чергу сворюють по 2 потоки. 
 * Виведіть на екран інформацію про кожен потік (ідентифікатор, ім'я, стан).
 * Кожен поток виводить на екран кождну секунду інформацію про себе (ідентифікатор, ім'я, стан) та кількість секунд, що він працює.
 * 
 * Кожен поток працює випадковий час від 5 до 10 секунд, після чого завершується.
 * Після завершення потоків виводиться інформація про те, що всі потоки завершили свою роботу.
 * 
 * 
 * 
 */


//var thread1 = new Thread(() =>
//{
//    Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread1" +
//                $" State: {Thread.CurrentThread.ThreadState}");
//    var thread1_1 = new Thread(() =>
//    {
//        Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread1_1" +
//                $" State: {Thread.CurrentThread.ThreadState}");
//        int workTime = Random.Shared.Next(5, 11);

//        for (int i = 1; i <= workTime; i++)
//        {
//            Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread1_1" +
//                $" State: {Thread.CurrentThread.ThreadState} worked: {i} seconds");
//            Thread.Sleep(500);
//        }
//        Console.WriteLine("Thread1_1 is finished");
//    });

//    var thread1_2 = new Thread(() =>
//    {
//        Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread1_2" +
//                $" State: {Thread.CurrentThread.ThreadState}");
//        int workTime = Random.Shared.Next(5, 11);

//        for (int i = 1; i <= workTime; i++)
//        {
//            Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread1_2" +
//                $" State: {Thread.CurrentThread.ThreadState} worked: {i} seconds");
//            Thread.Sleep(500);
//        }
//        Console.WriteLine("Thread1_2 is finished");
//    });

//    thread1_1.Start();
//    thread1_2.Start();

//    thread1_1.Join();
//    thread1_2.Join();

//    Console.WriteLine("Thread1 is finished");
//});


//var thread2 = new Thread(() =>
//{
//    Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread2" +
//                $" State: {Thread.CurrentThread.ThreadState}");
//    var thread2_1 = new Thread(() =>
//    {
//        Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread2_1" +
//                $" State: {Thread.CurrentThread.ThreadState}");
//        int workTime = Random.Shared.Next(5, 11);

//        for (int i = 1; i <= workTime; i++)
//        {
//            Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread2_1" +
//                $" State: {Thread.CurrentThread.ThreadState} worked: {i} seconds");
//            Thread.Sleep(500);
//        }
//        Console.WriteLine("Thread2_1 is finished");
//    });

//    var thread2_2 = new Thread(() =>
//    {
//        Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread2_2" +
//                $" State: {Thread.CurrentThread.ThreadState}\n");
//        int workTime = Random.Shared.Next(5, 11);

//        for (int i = 1; i <= workTime; i++)
//        {
//            Console.WriteLine($"Id: {Thread.CurrentThread.ManagedThreadId} Name: Thread2_2" +
//                $" State: {Thread.CurrentThread.ThreadState} worked: {i} seconds");
//            Thread.Sleep(500);
//        }
//        Console.WriteLine("Thread2_2 is finished");
//    });

//    thread2_1.Start();
//    thread2_2.Start();

//    thread2_1.Join();
//    thread2_2.Join();

//    Console.WriteLine("Thread2 is finished");
//});

//thread1.Start();
//thread2.Start();

//thread1.Join();
//thread2.Join();

//Console.WriteLine("Done");


/*
 * Створіть консольний прогресбар
 * 
 * [=====>                  ] 15%
 * 
 * який зростає кожну секунду на 1% і завершується, коли досягає 100%
 * 
 */

//var thread = new Thread(() =>
//{
//    int percents = 0;
//    int width = 20;
//    while (true)
//    {
//        int filled = percents * width / 100;
//        Console.Write($"\r[{new string('=', filled)}>{new string(' ', width - filled)}] {percents}%");
//        Thread.Sleep(1000);
//        percents++;
//        if (percents > 100)
//        {
//            Console.WriteLine("Done");
//            break;
//        }
//    }
//});



//*Вивести на екрані 5 таких прогресбарів, які зростають з різною швидкістю 
//* (1 ра секунду, 2 рази на секунду, 3 рази на секунду, 4 рази на секунду, 5 разів на секунду) 
//* і завершується, коли всі досягають 100%
//* 
//* [=====>                  ] 25 %
//* [=========>              ] 45 %
//* [=====>                  ] 25 %
//* [=>                      ]  5 %
//* [=====>                  ] 25 %



object lockObj = new object();
void Run(int row, int speed)
{
    int percent = 0;
    int width = 20;

    while(percent <= 100)
    {
        int filled = percent * width / 100;

        lock (lockObj)
        {
            Console.SetCursorPosition(0, row);
            Console.Write($"\r[{new string('=', filled)}>{new string(' ', width - filled)}] {percent}%");
        }

        Thread.Sleep(speed);
        percent++;
    }
}

var t1 = new Thread(() => Run(0, 100));
var t2 = new Thread(() => Run(1, 200));
var t3 = new Thread(() => Run(2, 300));
var t4 = new Thread(() => Run(3, 400));
var t5 = new Thread(() => Run(4, 500));

t1.Start();
t2.Start();
t3.Start();
t4.Start();
t5.Start();