namespace RaceConditionDemo
{
    public class Program
    {
        static void Main(string[] args)
        {
            {
                RaceWorker worker = new RaceWorker();
                Thread[] threads = new Thread[5];

                for (int i = 0; i < 5; i++)
                {
                    threads[i] = new Thread(worker.Increment);
                    threads[i].Start();
                }

                foreach (var t in threads) t.Join();

                Console.WriteLine($"Final counter: {RaceWorker.counter}");
            }
            ;
        }
    }
}
