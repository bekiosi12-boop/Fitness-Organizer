using Fitness_Organizer.Controllers;
using Fitness_Organizer.Data.Models;
using Fitness_Organizer.Data;
using Fitness_Organizer.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Presentation
{
    /// <summary>
    /// Provides a console-based user interface for managing exercises, including listing, adding, updating, fetching,
    /// and deleting exercise records.
    /// </summary>
    /// <remarks>This class interacts with an exercise controller to perform CRUD operations on exercises. It
    /// displays menus and prompts for user input via the console. The class is intended for use in console applications
    /// and is not thread-safe.</remarks>
    public class ExerciseDisplay : IDisplay
    {
        private int closeOperationId = 6;
        private IController<Exercise> exerciseController = new ExerciseController();

        public ExerciseDisplay()
        {
            Input();
        }

        public ExerciseDisplay(IController<Exercise> exerciseController)
        {
            this.exerciseController = exerciseController;
            Input();
        }

        /// <summary>
        /// Displays the main menu of available exercise options to the console.
        /// </summary>
        /// <remarks>Call this method to present users with a list of actions they can perform related to
        /// exercises. The menu includes options for listing, adding, updating, fetching, and deleting
        /// exercises.</remarks>
        public void ShowMenu()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string(' ', 12) + "MENU EXERCISES" + new string(' ', 12));
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("1. List all exercises");
            Console.WriteLine("2. Add new exercise");
            Console.WriteLine("3. Update exercise");
            Console.WriteLine("4. Fetch exercise by ID");
            Console.WriteLine("5. Delete exercise by ID");
            Console.WriteLine("6. Menu");
        }
        /// <summary>
        /// Displays an interactive menu in the console and processes user input to perform various operations until the
        /// exit option is selected.
        /// </summary>
        /// <remarks>This method repeatedly prompts the user to select an operation from a menu, executing
        /// the corresponding action based on the user's choice. The loop continues until the user selects the exit
        /// option. Invalid selections are handled with an appropriate message.</remarks>
        public void Input()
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
                            ListAll();
                            break;
                        case 2:
                            Add();
                            break;
                        case 3:
                            Update();
                            break;
                        case 4:
                            Fetch();
                            break;
                        case 5:
                            Delete();
                            break;
                        default:
                            if (operation != closeOperationId)
                                Console.WriteLine("Invalid operation");
                            break;
                    }
                    if (operation != 6)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }
            } while (operation != 6);
        }
        /// <summary>
        /// Prompts the user to enter exercise details and adds a new exercise to the database.
        /// </summary>
        /// <remarks>This method interacts with the console to collect exercise information from the user,
        /// including exercise ID, name, sets, reps, and associated workout plan ID. Input is validated before the
        /// exercise is added. If an error occurs during input or addition, the exception message is displayed to the
        /// user.</remarks>
        public void Add()
        {
            try
            {
                Exercise newExercise = new Exercise();
                do
                {
                    Console.WriteLine("Enter exercise Id: ");
                    newExercise.Id = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(newExercise.Id));

                do
                {
                    Console.WriteLine("Enter exercise name: ");
                    newExercise.Name = Console.ReadLine();
                }
                while (Validators.IsStringNoValid(newExercise.Name));

                Console.WriteLine("Enter sets count: ");
                newExercise.Sets = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter reps count: ");
                newExercise.Reps = int.Parse(Console.ReadLine());

                do
                {
                    Console.WriteLine("Enter Workout Plan Id: ");
                    newExercise.PlanId = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(newExercise.PlanId));

                exerciseController.Add(newExercise);
                Console.WriteLine("Exercise added to database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Deletes an exercise based on the user-provided exercise ID.
        /// </summary>
        /// <remarks>Prompts the user to enter the ID of the exercise to delete and validates the input
        /// before performing the deletion. Displays a confirmation message upon successful deletion or an error message
        /// if an exception occurs.</remarks>

        public void Delete()
        {
            try
            {
                Exercise findExercise = new Exercise();
                do
                {
                    Console.WriteLine("Enter exercise Id to delete: ");
                    findExercise.Id = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(findExercise.Id));

                exerciseController.Delete(findExercise);
                Console.WriteLine("Done.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Prompts the user to enter an exercise ID and displays the details of the corresponding exercise.
        /// </summary>
        /// <remarks>If the specified exercise is not found or an error occurs during retrieval, an error
        /// message is displayed to the user. The method validates user input to ensure a valid integer ID is
        /// provided.</remarks>
        public void Fetch()
        {
            try
            {
                Exercise findExercise = new Exercise();
                do
                {
                    Console.WriteLine("Enter exercise Id to fetch: ");
                    findExercise.Id = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(findExercise.Id));

                Exercise exercise = exerciseController.Get(findExercise);
                Console.WriteLine(new string('-', 40));
                Console.WriteLine("ID: " + exercise.Id);
                Console.WriteLine("Name: " + exercise.Name);
                Console.WriteLine("Sets: " + exercise.Sets);
                Console.WriteLine("Reps: " + exercise.Reps);
                if (exercise.WorkoutPlan != null)
                {
                    Console.WriteLine("Workout Plan: " + exercise.WorkoutPlan.Name);
                }
                Console.WriteLine(new string('-', 40));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Prompts the user to update the details of an existing exercise and applies the changes.
        /// </summary>
        /// <remarks>This method interacts with the user via the console to collect updated information
        /// for an exercise, including its ID, name, sets, reps, and associated workout plan ID. Input is validated
        /// before updating the exercise. If an error occurs during the process, an error message is
        /// displayed.</remarks>
        public void Update()
        {
            try
            {
                Exercise findExercise = new Exercise();
                do
                {
                    Console.WriteLine("Enter exercise Id to update: ");
                    findExercise.Id = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(findExercise.Id));

                do
                {
                    Console.WriteLine("Enter new name: ");
                    findExercise.Name = Console.ReadLine();
                }
                while (Validators.IsStringNoValid(findExercise.Name));

                Console.WriteLine("Enter new sets count: ");
                findExercise.Sets = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter new reps count: ");
                findExercise.Reps = int.Parse(Console.ReadLine());

                do
                {
                    Console.WriteLine("Enter new Workout Plan Id: ");
                    findExercise.PlanId = int.Parse(Console.ReadLine());
                }
                while (Validators.IsIntNoValid(findExercise.PlanId));

                exerciseController.Update(findExercise);
                Console.WriteLine("Exercise updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Displays a formatted list of all exercises to the console.
        /// </summary>
        /// <remarks>This method retrieves all exercises from the underlying controller and writes their
        /// details to the standard output. It is intended for use in console applications where a visual listing of
        /// exercises is required. Any exceptions encountered during execution are caught and their messages are
        /// displayed to the console.</remarks>
        public void ListAll()
        {
            try
            {
                Console.WriteLine(new string('-', 40));
                Console.WriteLine(new string(' ', 15) + "EXERCISES" + new string(' ', 15));
                Console.WriteLine(new string('-', 40));
                var exercises = exerciseController.ListAll();
                foreach (var ex in exercises)
                {
                    Console.WriteLine($"ID: {ex.Id} | Name: {ex.Name} | {ex.Sets}x{ex.Reps} | Plan ID: {ex.PlanId}");
                }
                Console.WriteLine(new string('-', 40));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
