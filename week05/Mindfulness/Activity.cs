using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    protected string _name;
    protected string _description;

    protected int _duration;

    public Activity()
    {
        _name = "";
        _description = "";
        _duration = 0;
    }
    public void DisplayStartingMessage()
    {
        Console.Clear();
        string message = $"Welcome to the {_name}\n {_description}\n";
        string durationMessage = "How long, in seconds, would you like for your session?";

        Console.WriteLine(message);
        Console.WriteLine(durationMessage);

        string duration = Console.ReadLine();
        _duration = int.Parse(duration);

        Console.Clear();
        Console.WriteLine("Get Ready...");
        ShowSpinner(5);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);

    }

    public void ShowSpinner(int seconds)
    {
        List<string> animationStrings = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        while (DateTime.Now < endTime)
        {
            foreach(string a in animationStrings)
            {
                Console.Write($"{a}");
                Thread.Sleep(1000);
                Console.Write("\b \b");

                if (DateTime.Now >= endTime)
                {
                    break;    
                }
            }
        }

    }

    public void ShowCountDown(int seconds)
    {
        for (int s = seconds; s > 0; s--)
        {
            Console.Write(s);
            Thread.Sleep(1000);
            if (s >= 10)
            {
                Console.Write("\b\b  \b\b");
            }
            else
            {
                Console.Write("\b \b");
            }
        }
    }
}
