using DailyTaskTracker.Models;
using System.Globalization;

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
                userName = "User";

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
                Console.WriteLine("7. Sort Tasks by Priority");
                Console.WriteLine("8. Sort Tasks by Deadline");
                Console.WriteLine("9. Exit");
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
                        SortByPriority();
                        break;

                    case "8":
                        SortByDeadline();
                        break;

                    case "9":
                        Console.WriteLine("\nSee you next time!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("\nOops! Please choose between 1 and 9.");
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

            Console.WriteLine("\nChoose priority:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");
            Console.Write("Your choice: ");

            string priorityChoice = Console.ReadLine() ?? "";
            string priority;

            switch (priorityChoice)
            {
                case "1":
                    priority = "Low";
                    break;

                case "2":
                    priority = "Medium";
                    break;

                case "3":
                    priority = "High";
                    break;

                default:
                    Console.WriteLine("Invalid choice. Setting priority to Medium.");
                    priority = "Medium";
                    break;
            }

            Console.Write("\nEnter deadline (yyyy-MM-dd): ");
            string deadlineInput = Console.ReadLine() ?? "";

            if (!DateTime.TryParseExact(
                deadlineInput,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime deadline))
            {
                Console.WriteLine("Invalid date format. Task not added.");
                return;
            }

            TaskItem newTask = new TaskItem
            {
                Id = nextId,
                Title = title,
                Description = description,
                Status = "Pending",
                Priority = priority,
                Deadline = deadline
            };

            tasks.Add(newTask);
            nextId++;

            Console.WriteLine("\nNice! Your task has been added.");
        }

        // Display task details
        static void DisplayTask(TaskItem task)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {task.Status}");
            Console.WriteLine($"Priority: {task.Priority}");
            Console.WriteLine($"Deadline: {task.Deadline:yyyy-MM-dd}");
        }

        // View all tasks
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
                DisplayTask(task);
            }
        }

        // Update a task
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
            Console.WriteLine("5. Change Priority");
            Console.WriteLine("6. Change Deadline");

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

                case "5":
                    Console.WriteLine("1. Low");
                    Console.WriteLine("2. Medium");
                    Console.WriteLine("3. High");
                    Console.Write("Choose new priority: ");

                    string newPriority = Console.ReadLine() ?? "";

                    if (newPriority == "1")
                        task.Priority = "Low";
                    else if (newPriority == "2")
                        task.Priority = "Medium";
                    else if (newPriority == "3")
                        task.Priority = "High";
                    else
                    {
                        Console.WriteLine("Invalid priority.");
                        return;
                    }

                    Console.WriteLine("Priority updated!");
                    break;

                case "6":
                    Console.Write("New deadline (yyyy-MM-dd): ");
                    string newDate = Console.ReadLine() ?? "";

                    if (DateTime.TryParseExact(
                        newDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime updatedDeadline))
                    {
                        task.Deadline = updatedDeadline;
                        Console.WriteLine("Deadline updated!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid date format.");
                    }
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

        // Search by ID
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
            DisplayTask(task);
        }

        // Search by title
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
                DisplayTask(task);
            }
        }

        // Sort tasks by priority: High, Medium, Low
        static void SortByPriority()
        {
            Console.WriteLine("\n--- Tasks Sorted by Priority ---");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks to sort yet!");
                return;
            }

            List<TaskItem> sortedTasks = new List<TaskItem>(tasks);

            sortedTasks.Sort((a, b) =>
                GetPriorityValue(b.Priority).CompareTo(
                    GetPriorityValue(a.Priority)));

            foreach (TaskItem task in sortedTasks)
            {
                DisplayTask(task);
            }
        }

        // Give each priority a number for sorting
        static int GetPriorityValue(string priority)
        {
            switch (priority)
            {
                case "High":
                    return 3;

                case "Medium":
                    return 2;

                case "Low":
                    return 1;

                default:
                    return 0;
            }
        }

        // Sort tasks by deadline: earliest first
        static void SortByDeadline()
        {
            Console.WriteLine("\n--- Tasks Sorted by Deadline ---");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks to sort yet!");
                return;
            }

            List<TaskItem> sortedTasks = new List<TaskItem>(tasks);

            sortedTasks.Sort((a, b) =>
                a.Deadline.CompareTo(b.Deadline));

            foreach (TaskItem task in sortedTasks)
            {
                DisplayTask(task);
            }
        }
    }
}