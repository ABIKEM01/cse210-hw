using System;
using System.Collections.Generic;
using System.IO;

class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        int choice = 0;
        while (choice != 6)
        {
            Console.Clear();
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("\nSelect a choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: SaveGoals(); break;
                case 4: LoadGoals(); break;
                case 5: RecordEvent(); break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"You have {_score} points.");
        int level = _score / 500 + 1;
        Console.WriteLine($"Your Level: {level}");
        Console.ResetColor();
    }

    public void CreateGoal()
    {
        Console.Clear();
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Select a type: ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string desc = Console.ReadLine();

        Console.Write("Enter goal points: ");
        int points = int.Parse(Console.ReadLine());

        Goal goal = null;

        if (type == 1)
            goal = new SimpleGoal(name, desc, points);
        else if (type == 2)
            goal = new EternalGoal(name, desc, points);
        else if (type == 3)
        {
            Console.Write("Enter target times: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("Enter bonus points: ");
            int bonus = int.Parse(Console.ReadLine());
            goal = new ChecklistGoal(name, desc, points, target, bonus);
        }

        _goals.Add(goal);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nGoal created successfully!");
        Console.ResetColor();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    public void ListGoalDetails()
    {
        Console.Clear();
        Console.WriteLine("Your Goals:\n");
        int i = 1;
        foreach (Goal g in _goals)
        {
            Console.WriteLine($"{i}. {g.GetDetailsString()}");
            i++;
        }
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    public void RecordEvent()
    {
        Console.Clear();
        Console.WriteLine("Select the goal you accomplished:\n");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
        Console.Write("\nEnter choice: ");
        int choice = int.Parse(Console.ReadLine()) - 1;

        if (choice >= 0 && choice < _goals.Count)
        {
            int earned = _goals[choice].RecordEvent();
            _score += earned;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nYou earned {earned} points! Total Score: {_score}");

            if (_score % 500 < earned)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("🎉 You leveled up! Keep going! 🎉");
            }

            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }

        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    public void SaveGoals()
    {
        using (StreamWriter output = new StreamWriter("goals.txt"))
        {
            output.WriteLine(_score);
            foreach (Goal g in _goals)
            {
                output.WriteLine(g.GetStringRepresentation());
            }
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nGoals saved to 'goals.txt'");
        Console.ResetColor();
        Console.ReadLine();
    }

    public void LoadGoals()
    {
        _goals.Clear();
        string[] lines = File.ReadAllLines("goals.txt");
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string type = parts[0];
            string[] details = parts[1].Split(",");

            Goal g = null;

            if (type == "SimpleGoal")
                g = new SimpleGoal(details[0], details[1], int.Parse(details[2]), bool.Parse(details[3]));
            else if (type == "EternalGoal")
                g = new EternalGoal(details[0], details[1], int.Parse(details[2]));
            else if (type == "ChecklistGoal")
                g = new ChecklistGoal(details[0], details[1], int.Parse(details[2]),
                    int.Parse(details[3]), int.Parse(details[4]), int.Parse(details[5]));

            _goals.Add(g);
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nGoals loaded successfully!");
        Console.ResetColor();
        Console.ReadLine();
    }
}
