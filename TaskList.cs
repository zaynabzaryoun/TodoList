using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList
{
    internal class TaskList
    {
        private List<TodoTask> _taskList = new List<TodoTask>();

        public int Count
        {
            get { return _taskList.Count; }
        }
        public void AddNewTask(TodoTask newTask)
        {
            _taskList.Add(newTask);
        }

        public void EditTask(int id, string editedTitle, string editedDescription, bool editedStatus)
        {
            TodoTask task = _taskList[id];
            task.Title = editedTitle;
            task.Description = editedDescription;
            if (editedStatus)
            {
                task.MarkAsCompleted();
            }
            else
            {
                task.MarkNotCompleted();
            }
        }

        public void DeleteTask(int id)
        {
            
            _taskList.RemoveAt(id);
        }
        public void DisplayAllTasks()
        {
            for (int i = 0; i < _taskList.Count; i++)
            {
                Console.WriteLine($"TASK {i + 1}");
                Console.WriteLine($"Title: {_taskList[i].Title}");
                Console.WriteLine($"Description: {_taskList[i].Description}");
                Console.WriteLine($"Is Completed: {_taskList[i].IsCompleted}");
            }
        }
    }


}
