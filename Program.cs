using TodoList;
internal class Program

{
    static void Main(string[] args)
    {
        ApplicationMenu menuItems = new ApplicationMenu("(1) Add New Task\n(2) Edit Task\n(3) Delete Task\n(4) Display All Tasks\n(5) Exit");
        
        string option;
        string continueAdding;

        Console.WriteLine("****** WELCOME TO SIMPLE CONSOLE TODOLIST ******");
  
        TaskList taskList = new TaskList();
        
        do
        {
            menuItems.ShowMenu();
            option = Console.ReadLine();
            Console.Clear();
            switch (option)
            {
                case "1":
                    continueAdding = "yes";
                    while (continueAdding.ToLower() == "yes")
                    {
                        Console.WriteLine("Enter task title please: ");
                        string taskTitle = Console.ReadLine();
                        Console.WriteLine("Enter task description please: ");
                        string taskDescription = Console.ReadLine();
                        TodoTask task = new TodoTask(taskTitle, taskDescription);
                        taskList.AddNewTask(task);
                        
                        Console.WriteLine("do you want to add another task? (yes/ no) ");
                        continueAdding = Console.ReadLine();
                        Console.Clear();
                    }
                     break;
                case "2":
                    if (taskList.Count == 0)
                    {
                        Console.WriteLine("No task available");
                    }
                    else
                    {
                        taskList.DisplayAllTasks();
                        Console.WriteLine("Enter the number of task you want to edit: ");
                        int taskNumber = Int32.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new title please: ");
                        string editedTaskTitle = Console.ReadLine();
                        Console.WriteLine("Enter new description please: ");
                        string editedTaskDescription = Console.ReadLine();
                        Console.WriteLine("Enter new status of the task: (true/false)");
                        bool editedStatus = bool.Parse(Console.ReadLine());
                        taskList.EditTask(taskNumber - 1, editedTaskTitle, editedTaskDescription, editedStatus);
                        Console.Clear();
                    }
                    break;
                case "3":
                    if (taskList.Count == 0)
                    {
                        Console.WriteLine("No task available");
                    }
                    else
                    {
                        taskList.DisplayAllTasks();
                        Console.WriteLine("Enter the number of task you want to delete: ");
                        int taskNum = Int32.Parse(Console.ReadLine());
                        taskList.DeleteTask(taskNum - 1);
                    }
                    Console.Clear();
                    break;    
                case "4":
                    Console.Clear();
                    if (taskList.Count == 0)
                    {
                        Console.WriteLine("No task available");
                    } else
                    {
                        taskList.DisplayAllTasks();
                    }
                    break;
            }
        } while (option != "5");
    }
}