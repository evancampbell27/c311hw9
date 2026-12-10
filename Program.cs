using System;
using System.Threading;

public class HW8_1
{
    public static void Main()
    {
        First first;
        Last last;
        HW.println("------HW8-1-----");
        first = new First();
        last = new Last();
        HW.println("Start");
        (new Thread(new ThreadStart(last.run))).Start();
        (new Thread(new ThreadStart(first.run))).Start();
        HW.println("Finish");
        Console.ReadKey();
    }
}


class First
{
    public void run()
    {
        // CHANGE THIS OUTPUT TO YOUR NAME
        HW.print("E");
        HW.print("v");
        HW.print("a");
        HW.println("n");
    }
}

class Last
{
    public void run()
    {
        // CHANGE THIS OUTPUT TO YOUR NAME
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