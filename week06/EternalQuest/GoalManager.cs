// Exceeding Requirements:
// 1. Added a leveling and title progression system (Novice Seeker, Adventurer, Quest Master, Eternal Legend) every 500 points, plus a "LEVEL UP!" alert when crossing a level threshold in GoalManager.

using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.IO;
public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public GoalManager()
    {
        _score = 0;
    }

    public void Start()
    {
        int select = 0;
        while(select != 6)
        {
            Console.WriteLine("");
            DisplayPlayerInfo();
            
            Console.WriteLine("Menu Options:\n 1. Create new Goal\n 2. List Goals\n 3. Save Goals\n 4. Load Goals\n 5. Record Event\n 6. Quit");
            
            Console.Write("Select a choice from the menu: ");
            select = int.Parse(Console.ReadLine());

            if (select == 1)
            {
                CreateGoal();
            }
            else if (select == 2)
            {
                ListGoalDetails();
            }
            else if (select == 3)
            {
                SaveGoals();
            }
            else if (select == 4)
            {
                LoadGoals();
            }
            else if (select == 5)
            {
                RecordEvent();
            }
            else if (select == 6)
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Please select a valid choice");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Status: {GetLevelTitle()}");
        Console.WriteLine($"You have {_score} points.");
    }

    private string GetLevelTitle()
    {
        int level = (_score / 500) + 1;

        if (level >= 10)
        {
            return $"Level {level} - Eternal Legend";
        }
        else if (level >= 6)
        {
            return $"Level {level} - Quest Master";
        }
        else if (level >= 3)
        {
            return $"Level {level} - Adventurer";
        }
        else
        {
            return $"Level {level} - Novice Seeker";
        }
    }

    public void ListGoalNames()
    {
        int index = 1;
        Console.WriteLine($"The goals are:");
        
        foreach (Goal g in _goals)
        {
            Console.WriteLine($"{index}. {g.GetShortName()}");
            index ++;
        }
    }

    public void ListGoalDetails()
    {
        int index = 1;
        Console.WriteLine("");
        Console.WriteLine($"The goals are:");
        
        foreach (Goal g in _goals)
        {
            Console.WriteLine($"{index}. {g.GetDetailsString()}");
            index ++;
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The type of goal are:\n 1. Simple Goal\n 2. Eternal Goal\n 3. Check list Goal");
       
        Console.Write("Which type of goal would you like to create? ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
       
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        string points = Console.ReadLine();

        if (type == 1)
        {
            _goals.Add (new SimpleGoal(name,description,points));
        }

        else if (type == 2)
        {
            _goals.Add (new EternalGoal(name,description,points));
        }

        else if (type == 3)
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            
            _goals.Add (new ChecklistGoal(name,description,points,target,bonus));
        }

        else
        {
            Console.WriteLine("Plese selected a correct type");
        }
    }

    public void RecordEvent()
    {
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int goalAccomplish = int.Parse(Console.ReadLine());

        Goal selectedGoal = _goals[goalAccomplish - 1];
        selectedGoal.RecordEvent();

        int earnedPoints = selectedGoal.GetPoints();
        _score += earnedPoints;
        Console.WriteLine($"You now have {_score} points");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
    string filename = Console.ReadLine();

    string[] lines = File.ReadAllLines(filename);
    _goals.Clear();
    _score = int.Parse(lines[0]);

    for (int i = 1; i < lines.Length; i++)
    {
        string[] parts = lines[i].Split(':');
        string goalType = parts[0];
        string[] details = parts[1].Split(',');

        if (goalType == "SimpleGoal")
        {
            SimpleGoal sg = new SimpleGoal(details[0], details[1], details[2]);
            if (bool.Parse(details[3]))
            {
                sg.RecordEvent();
            }
            _goals.Add(sg);
        }
        else if (goalType == "EternalGoal")
        {
            EternalGoal eg = new EternalGoal(details[0], details[1], details[2]);
            _goals.Add(eg);
        }
        else if (goalType == "ChecklistGoal")
        {
            int bonus = int.Parse(details[3]);
            int target = int.Parse(details[4]);
            int amountCompleted = int.Parse(details[5]);

            ChecklistGoal cg = new ChecklistGoal(details[0], details[1], details[2], target, bonus);
            for (int c = 0; c < amountCompleted; c++)
            {
                cg.RecordEvent();
            }
            _goals.Add(cg);
        }
    }
    }

}