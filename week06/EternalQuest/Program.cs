// Exceeding Requirements: 
// 1. Added a leveling and title progression system (Novice Seeker, Adventurer, Quest Master, Eternal Legend) every 500 points, plus a "LEVEL UP!" alert when crossing a level threshold in GoalManager.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}