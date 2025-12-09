using MY_PRIORITY_QUEUE_6;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REQUEST
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество шагов N добавления заявок в приоритетную очередь: ");
            int N = int.Parse(Console.ReadLine());

            MyPriorityQueue<Request> queue = new MyPriorityQueue<Request>();

            Random random = new Random();

            int requestCount = 0;     
            int currentStep = 1;        

            int maxWaitTime = -1;
            Request maxWaitRequest = null;


            using (StreamWriter logFile = new StreamWriter("log.txt"))
            {

                for (; currentStep <= N; currentStep++)
                {
                    int requestsToAdd = random.Next(1, 11);

                    for (int i = 0; i < requestsToAdd; i++)
                    {
                        requestCount++;
                        int priority = random.Next(1, 6);
                        Request request = new Request(requestCount, priority, currentStep);
                        queue.Add(request);

                        logFile.WriteLine($"ADD {request.Id} {request.Priority} {currentStep}");
                    }

                    if (!queue.IsEmpty())
                    {
                        Request removed = queue.Poll();
                        int waitTime = currentStep - removed.StepAdded;

                        if (waitTime > maxWaitTime)
                        {
                            maxWaitTime = waitTime;
                            maxWaitRequest = removed;
                        }

                        logFile.WriteLine($"REMOVE {removed.Id} {removed.Priority} {currentStep}");
                    }
                }

                while (!queue.IsEmpty())
                {
                    currentStep++;
                    Request removed = queue.Poll();
                    int waitTime = currentStep - removed.StepAdded;

                    if (waitTime > maxWaitTime)
                    {
                        maxWaitTime = waitTime;
                        maxWaitRequest = removed;
                    }

                    logFile.WriteLine($"REMOVE {removed.Id} {removed.Priority} {currentStep}");
                }
            }

            Console.WriteLine("\n                               ПРОВЕРКА РАБОТЫ ЗАЯВОК");
            Console.WriteLine($"\nКоличество обработанных заявок: {requestCount}");
            Console.WriteLine($"Количество выполненных шагов: {currentStep - 1}");

            if (maxWaitRequest != null)
            {
                Console.WriteLine($"\nМаксимальное время ожидания: {maxWaitTime} шагов");
                Console.WriteLine($"Заявка с максимальным временем ожидания:");
                Console.WriteLine($"  Номер заявки: {maxWaitRequest.Id}");
                Console.WriteLine($"  Приоритет: {maxWaitRequest.Priority}");
                Console.WriteLine($"  Добавлена на шаге: {maxWaitRequest.StepAdded}");
                Console.WriteLine($"  Удалена на шаге: {maxWaitRequest.StepAdded + maxWaitTime}");
            }
            else
            {
                Console.WriteLine("Не обработано ни одной заявки.");
            }

            Console.WriteLine($"\nЛог записан в файл: log.txt");
            Console.WriteLine("\nПервые 20 строк лога:");

            string[] logLines = File.ReadAllLines("log.txt");
            for (int i = 0; i < Math.Min(20, logLines.Length); i++)
            {
                Console.WriteLine(logLines[i]);
            }

            Console.ReadLine();
        }
    }
}

