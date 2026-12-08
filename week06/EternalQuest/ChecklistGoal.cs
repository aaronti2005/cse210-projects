using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = 0;
    }

    public override int GetPoints()
{
    int basePoints = base.GetPoints();
    if (_amountCompleted == _target)
    {
        return basePoints + _bonus;
    }
    return basePoints;
}

    public override void RecordEvent()
    {
        _amountCompleted += 1;
        Console.WriteLine("");
        Console.WriteLine($"Congratulations! You have earned {GetPoints()} points!");
    }

    public override bool IsComplete()
    {
        if (_amountCompleted >= _target)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override string GetDetailsString()
    { 
        return $"{base.GetDetailsString()} -- Currently completed: {_amountCompleted}/{_target}";     
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetShortName()},{GetDescription()},{GetBasePoints()},{_bonus},{_target},{_amountCompleted}";        
    }
}