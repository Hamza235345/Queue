using System.Diagnostics.Metrics;

class circularqueue
{
    private int[] queue = new int[5];
    private int frontpoint = 0;
    private int rearpoint = -1;
    private int count = 0;

    public bool IsEmpty()
    {
        return count == 0;
    }

    public bool IsFull()
    {
        return count == queue.Length;
    }

    public void EnQueue(int value)
    {
        if (!IsFull())
        {
            rearpoint = (rearpoint + 1) % queue.Length;
            queue[rearpoint] = value;
            count++;
        }
        else
        {
            Console.WriteLine("Queue is full");
        }
    }

    public void DeQueue(int value)
    {
        if (!IsEmpty())
        {
            frontpoint = (frontpoint + 1) % queue.Length;
            count--;
        }
        else
        {
            Console.WriteLine("Queue is empty");
        }
    }

    public void Peek()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Queue is empty");
        }
        else
        {
            Console.WriteLine(queue[frontpoint]);
        }
    }

}