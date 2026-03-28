using Fitness_Organizer.Presentation;
/// <summary>
/// Provides the main user interface for navigating and managing workout plans and exercises in the application.
/// </summary>
/// <remarks>The Display class presents a console-based menu that allows users to access workout plan management,
/// exercise management, or exit the application. Instantiating this class starts the main menu loop and handles user
/// input until the exit option is selected.</remarks>
public class Display
{
    private int closeOperationId = 3;

    public Display()
    {
        Input();
    }

    private void ShowMenu()
    {
        Console.WriteLine(new string('-', 40));
        Console.WriteLine(new string(' ', 15) + "MAIN MENU" + new string(' ', 15));
        Console.WriteLine(new string('-', 40));
        Console.WriteLine("1. Workout Plans Management");
        Console.WriteLine("2. Exercises Management");
        Console.WriteLine("3. Exit");
        Console.Write("Select option: ");
    }

    /// <summary>
    /// Displays the main menu and processes user input to navigate between available options until the exit command is
    /// selected.
    /// </summary>
    /// <remarks>This method repeatedly prompts the user for input, clearing the console and displaying the
    /// menu on each iteration. The loop continues until the user selects the option to exit. Invalid input is handled
    /// by displaying an error message.</remarks>
    private void Input()
    {
        var operation = -1;
        do
        {
            Console.Clear();
            ShowMenu();
            if (int.TryParse(Console.ReadLine(), out operation))
            {
                switch (operation)
                {
                    case 1:
                        WorkoutDisplay workoutDisplay = new WorkoutDisplay();
                        break;
                    case 2:
                        ExerciseDisplay exerciseDisplay = new ExerciseDisplay();
                        break;
                    case 3:
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        } while (operation != closeOperationId);
    }
}

