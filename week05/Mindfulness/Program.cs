using System;

// Exceeding Requirements:
// 1. Prevented duplicate prompts and reflection questions from repeating within the same session until all available prompts/questions have been used.
// 2. Added a session counter that tracks and displays how many mindfulness activities the user completed before quitting.

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();

        int completedActivities = 0;
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine($"Completed Activities this session: {completedActivities}\n");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                breathingActivity.Run();
                completedActivities++;
            }
            else if (choice == "2")
            {
                reflectingActivity.Run();
                completedActivities++;
            }
            else if (choice == "3")
            {
                listingActivity.Run();
                completedActivities++;
            }
            else if (choice == "4")
            {
                Console.WriteLine($"\nGreat job! You completed {completedActivities} activity(ies) today. Goodbye!");
            }
            else
            {
                Console.WriteLine("\nInvalid option. Press Enter to try again.");
                Console.ReadLine();
            }
        }
    }
}