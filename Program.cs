Main();

void Main()
{
    Circularqueue queue = new Circularqueue();
    while (true)
    {
        Console.Write("\nWhat would you like to do\n1. Add item to queue\n2. Remove item from queue\n3. peek\n");
        int choice = Convert.ToInt16(Console.ReadLine());
        switch (choice)
        {
            case 1:
            Console.WriteLine("What would you like to add to the queue");
            int item = Convert.ToInt16(Console.ReadLine());
            queue.EnQueue(item);
            break;

            case 2:
            queue.DeQueue();
            break;

            case 3:
            queue.Peek();
            break;

            case 4:
            queue.Display();
            break;
        }
    }
}
