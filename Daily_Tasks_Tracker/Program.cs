using DailyTaskTracker.Models;

namespace DailyTaskTracker
{
    internal class Program
    {
        static List<TaskItem> tasks = new List<TaskItem>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("    Welcome to Daily Task Tracker");
            Console.WriteLine("=================================");

            Console.Write("\nWhat's your name? ");
            string userName = Console.ReadLine() ?? "User";

            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = "User";
            }

            Console.WriteLine($"\nHey {userName}! Let's get some tasks done.");

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========== MAIN MENU ==========");
                Console.WriteLine("1. Add a Task");
                Console.WriteLine("2. View All Tasks");
                Console.WriteLine("3. Update a Task");
                Console.WriteLine("4. Delete a Task");
                Console.WriteLine("5. Search Task by ID");
                Console.WriteLine("6. Search Task by Title");
                Console.WriteLine("7. Exit");
                Console.WriteLine("===============================");

                Console.Write("\nChoose an option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;

                    case "2":
                        ViewTasks();
                        break;

                    case "3":
                        UpdateTask();
                        break;

                    case "4":
                        DeleteTask();
                        break;

                    case "5":
                        SearchTaskById();
                        break;

                    case "6":
                        SearchTaskByTitle();
                        break;

                    case "7":
                        Console.WriteLine("\nSee you next time!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("\nOops! Please choose between 1 and 7.");
                        break;
                }
            }
        }

        // Add a new task
        static void AddTask()
        {
            Console.WriteLine("\n--- Add New Task ---");

            Console.Write("Task title: ");
            string title = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Task title can't be empty!");
                return;
            }

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            TaskItem newTask = new TaskItem
            {
                Id = nextId,
                Title = title,
                Description = description,
                Status = "Pending"
            };

            tasks.Add(newTask);
            nextId++;

            Console.WriteLine("\nNice! Your task has been added.");
        }

        // View all saved tasks
        static void ViewTasks()
        {
            Console.WriteLine("\n--- Your Tasks ---");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add one to get started!");
                return;
            }

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine($"\nTask ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Status: {task.Status}");
                Console.WriteLine("-------------------------");
            }
        }

        // Update an existing task
        static void UpdateTask()
        {
            Console.WriteLine("\n--- Update Task ---");

            Console.Write("Enter task ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Please enter a valid number.");
                return;
            }

            TaskItem? task = tasks.Find(t => t.Id == id);

            if (task == null)
            {
                Console.WriteLine("Couldn't find that task.");
                return;
            }

            Console.WriteLine($"\nCurrent task: {task.Title}");
            Console.WriteLine("1. Mark as Completed");
            Console.WriteLine("2. Mark as Pending");
            Console.WriteLine("3. Change Title");
            Console.WriteLine("4. Change Description");

            Console.Write("\nChoose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    task.Status = "Completed";
                    Console.WriteLine("Task marked as completed!");
                    break;

                case "2":
                    task.Status = "Pending";
                    Console.WriteLine("Task marked as pending!");
                    break;

                case "3":
                    Console.Write("New title: ");
                    string newTitle = Console.ReadLine() ?? "";

                    if (!string.IsNullOrWhiteSpace(newTitle))
                    {
                        task.Title = newTitle;
                        Console.WriteLine("Title updated!");
                    }
                    else
                    {
                        Console.WriteLine("Title can't be empty.");
                    }
                    break;

                case "4":
                    Console.Write("New description: ");
                    task.Description = Console.ReadLine() ?? "";
                    Console.WriteLine("Description updated!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }

        // Delete a task
        static void DeleteTask()
        {
            Console.WriteLine("\n--- Delete Task ---");

            Console.Write("Enter task ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Please enter a valid number.");
                return;
            }

            TaskItem? task = tasks.Find(t => t.Id == id);

            if (task == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }

            tasks.Remove(task);

            Console.WriteLine("\nTask deleted successfully!");
        }

        // Search for a task using its ID
        static void SearchTaskById()
        {
            Console.WriteLine("\n--- Search Task by ID ---");

            Console.Write("Enter task ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Please enter a valid number.");
                return;
            }

            TaskItem? task = tasks.Find(t => t.Id == id);

            if (task == null)
            {
                Console.WriteLine("Sorry, couldn't find that task.");
                return;
            }

            Console.WriteLine("\nTask found!");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {task.Status}");
        }

        // Search tasks using their title
        static void SearchTaskByTitle()
        {
            Console.WriteLine("\n--- Search Task by Title ---");

            Console.Write("Enter task title: ");
            string title = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Please enter something to search.");
                return;
            }

            var foundTasks = tasks.FindAll(t =>
                t.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (foundTasks.Count == 0)
            {
                Console.WriteLine("No matching tasks found.");
                return;
            }

            Console.WriteLine($"\nFound {foundTasks.Count} task(s):");

            foreach (TaskItem task in foundTasks)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine($"ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Status: {task.Status}");
            }
        }
    }
}