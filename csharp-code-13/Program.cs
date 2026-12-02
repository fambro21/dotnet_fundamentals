using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace ConsoleApp13
{
  // With threads you can execute multiple
  // pieces of code that share resources
  // and data without corrupting it

  // You can't guarantee when a thread
  // executes. You also must lock resources
  // until a thread is done with them
  // or you could corrupt them

  class Program
  {
    // Simple Thread Example
    // static void Main(string[] args)
    // {
    //   // We will randomly print 1 or 0
    //   // Create a thread and start it
    //   Thread t = new Thread(Print1);
    //   t.Start();
    // }

    // Sleep Example
    // With sleep() the thread is suspended
    // for the designated amount of time
    // static void Main(string[] args)
    // {
    //   int num = 1;
    //   for (int i = 0; i < 10; i++)
    //   {
    //     Console.WriteLine(num);

    //     // Pause for 1 second
    //     Thread.Sleep(1000);
    //     num++;
    //   }

    //   Console.WriteLine("Thread Ends");

    //   Console.ReadLine();
    // }

    // Lock Example
    // lock keeps other threads from entering
    // a statment block until another thread
    // leaves
    static void Main(string[] args)
    {
      BankAcct acct = new BankAcct(10);
      Thread[] threads = new Thread[15];

      // CurrentThread gets you the current
      // executing thread
      Thread.CurrentThread.Name = "main";

      // Create 15 threads that will call for
      // IssueWithdraw to execute
      for (int i = 0; i < 15; i++)
      {
        // You can only point at methods
        // without arguments and that return
        // nothing
        Thread t = new Thread(new ThreadStart(acct.IssueWithdraw));
        t.Name = i.ToString();
        threads[i] = t;
      }
    }

    static void Print1()
    {
      for (int i = 0; i < 1000; i++)
          Console.Write(1);
    }
  }
}