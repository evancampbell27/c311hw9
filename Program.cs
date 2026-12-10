using System;
using System.Threading;

public class HW8_3
{
    public static void Main()
    {
        object sharedLock = new object();
        First[] first = new First[15];
        Last[] last = new Last[15];

        HW.println("------HW8-3-----");
        for (int i = 0; i < 15; i++) {
            first[i] = new First(sharedLock); 
            last[i] = new Last(sharedLock); 
        }
        HW.println("Start");
        for (int i = 0; i < 15; i++)
        {
            (new Thread(new ThreadStart(last[i].run))).Start();
            (new Thread(new ThreadStart(first[i].run))).Start();
        }
        
        HW.println("Finish");
        Console.ReadKey();
    }
}


class First
{
    private object sharedLock;

    public First(object sharedLock)
    {
        this.sharedLock = sharedLock;
    }
    
    public void run()
    {
        lock (sharedLock)
        {
            HW.print("E");
            HW.print("v");
            HW.print("a");
            HW.println("n");
        }
        
    }
}

class Last
{
    private object sharedLock;

    public Last(object sharedLock)
    {
        this.sharedLock = sharedLock;
    }
    public void run()
    {
        lock (sharedLock)
        {
            HW.print("C");
            HW.print("a");
            HW.print("m");
            HW.print("p");
            HW.print("b");
            HW.print("e");
            HW.print("l");
            HW.println("l");
        }
        
    }
}

class HW
{
    public static void print(string s)
    {
        Console.Write(s);
        Console.Out.Flush();
        Thread.Sleep(10);
    }

    public static void println(string s)
    {
        Console.Write(s + "\r\n");
        Console.Out.Flush();
        Thread.Sleep(10);
    }
}