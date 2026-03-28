using Fitness_Organizer.Controllers;
using Fitness_Organizer.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Presentation
{
    /// <summary>
    /// Provides a console-based user interface for managing workout plans, including listing, adding, updating,
    /// fetching, and deleting plans.
    /// </summary>
    /// <remarks>This class interacts with a controller to perform CRUD operations on workout plans and
    /// displays results to the user via the console. It is intended for use in console applications and handles user
    /// input and output for workout plan management. The class implements the IDisplay interface.</remarks>
    public class WorkoutDisplay : IDisplay
    {
        private int closeOperationId = 6;
        private IController<WorkoutPlan> workoutController = new WorkoutController();

        /// <summary>
        /// Initializes a new instance of the WorkoutDisplay class and performs input initialization.
        /// </summary>
        /// <remarks>This constructor automatically calls the input initialization routine upon creation
        /// of a WorkoutDisplay instance. Use this constructor to ensure the display is ready for user interaction
        /// immediately after instantiation.</remarks>
        public WorkoutDisplay() { Input(); }

        /// <summary>
        /// Displays the workout plans menu options to the console.
        /// </summary>
        /// <remarks>Call this method to present the available actions for managing workout plans. The
        /// menu includes options to list, add, update, fetch, or delete plans, as well as to return to the main
        /// menu.</remarks>
        public void ShowMenu()
        {
            Console.WriteLine(new string('-', 40));
            Console.WriteLine(new string(' ', 10) + "WORKOUT PLANS" + new string(' ', 10));
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("1. List all plans");
            Console.WriteLine("2. Add new plan");
            Console.WriteLine("3. Update plan");
            Console.WriteLine("4. Fetch plan by ID");
            Console.WriteLine("5. Delete plan by ID");
            Console.WriteLine("6. Back to Main Menu");
        }

        /// <summary>
        /// List operation on console.
        /// </summary>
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
                        case 1: ListAll(); break;
                        case 2: Add(); break;
                        case 3: Update(); break;
                        case 4: Fetch(); break;
                        case 5: Delete(); break;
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
        /// Add exercise to database. ID, Name and Difficulty are required fields. Validations are performed on user input to ensure data integrity.
        /// </summary>
        public void Add()
        {
            try
            {
                WorkoutPlan plan = new WorkoutPlan();
                do { Console.Write("Enter ID: "); plan.Id = int.Parse(Console.ReadLine()); } while (Validators.IsIntNoValid(plan.Id));
                do { Console.Write("Enter Name: "); plan.Name = Console.ReadLine(); } while (Validators.IsStringNoValid(plan.Name));
                Console.Write("Enter Difficulty: "); plan.Difficulty = Console.ReadLine();

                workoutController.Add(plan);
                Console.WriteLine("Workout Plan added to database.");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        /// <summary>
        /// Displays all available workout plans to the console.
        /// </summary>
        /// <remarks>Each workout plan is printed with its ID, name, and difficulty. This method is
        /// intended for console applications and writes output directly to the standard output stream.</remarks>
        public void ListAll()
        {
            try
            {
                var plans = workoutController.ListAll();
                foreach (var p in plans)
                    Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Difficulty: {p.Difficulty}");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
        /// <summary>
        /// Displays the details of a workout plan specified by its ID, including its name, difficulty, and associated
        /// exercises.
        /// </summary>
        
        public void Fetch()
        {
            try
            {
                Console.Clear();
                Console.Write("Enter Workout Plan ID to fetch: ");
                int id = int.Parse(Console.ReadLine());

                
                var plan = workoutController.Get(new WorkoutPlan { Id = id });

                Console.WriteLine(new string('=', 40));
                Console.WriteLine($"Workout: {plan.Name.ToUpper()}");
                Console.WriteLine($"Difficulty: {plan.Difficulty}");
                Console.WriteLine(new string('-', 40));

               
                if (plan.Exercises != null && plan.Exercises.Count > 0)
                {
                    Console.WriteLine("LIST OF EXERCISES:");
                    int count = 1;
                    foreach (var ex in plan.Exercises)
                    {
                        Console.WriteLine($"{count}. {ex.Name} - {ex.Sets} sets x {ex.Reps} reps");
                        count++;
                    }
                }
                else
                {
                    Console.WriteLine("No exercises added to this plan yet.");
                }

                Console.WriteLine(new string('=', 40));
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("ERROR: " + ex.Message);
                
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Prompts the user to update an existing workout plan by entering new values and applies the changes.
        /// </summary>
        /// <remarks>This method interacts with the console to collect updated information for a workout
        /// plan and then updates the plan using the associated controller. If an error occurs during the update
        /// process, the error message is displayed to the user.</remarks>
        public void Update()
        {
            try
            {
                WorkoutPlan plan = new WorkoutPlan();
                Console.Write("Enter ID to update: "); plan.Id = int.Parse(Console.ReadLine());
                Console.Write("New Name: "); plan.Name = Console.ReadLine();
                Console.Write("New Difficulty: "); plan.Difficulty = Console.ReadLine();
                workoutController.Update(plan);
                Console.WriteLine("Update successful!");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        /// <summary>
        /// Deletes a workout plan based on the user-provided identifier.
        /// </summary>
        /// <remarks>Prompts the user to enter the ID of the workout plan to delete. Displays a
        /// confirmation message upon successful deletion or an error message if the operation fails.</remarks>
        public void Delete()
        {
            try
            {
                Console.Write("Enter ID to delete: ");
                workoutController.Delete(new WorkoutPlan { Id = int.Parse(Console.ReadLine()) });
                Console.WriteLine("Deleted successfully!");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
    }
}
