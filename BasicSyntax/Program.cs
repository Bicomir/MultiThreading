namespace BasicSyntax;

public class Program
{
    static void WriteThreadId()
    {
        for (int i = 0; i < 100; i++)
        {
            var tag = $"{Thread.CurrentThread.Name}:{Thread.CurrentThread.ManagedThreadId}";
            Console.WriteLine(tag);
            Thread.Sleep(50);
        }
    }

    public static void Main(string[] args)
    {
        Thread thread1 = new Thread(WriteThreadId);
        Thread thread2 = new Thread(WriteThreadId);

        thread1.Name = "Thread1";
        thread2.Name = "Thread2";
        Thread.CurrentThread.Name = "MainThread";

        thread1.Priority = ThreadPriority.Highest;
        thread2.Priority = ThreadPriority.Lowest;
        Thread.CurrentThread.Priority = ThreadPriority.Normal;

        thread1.Start();
        thread2.Start();

        WriteThreadId();
    }
}
