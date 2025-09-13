using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList;
    internal class TodoTask
    {
    private string _title;
    private string _description;
    private bool _isCompleted = false;

    public TodoTask(string title, string description)
    {
        if (string.IsNullOrEmpty(title))
        {
            Console.WriteLine("Task title cannot be null or empty"); 

        }
       _title = title;

       _description = description;
    }
    public string Title
    {
        get
        {
            return _title;
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Task title cannot be null or empty");

            }
            _title = value;
        }
    }
    public string Description
    {
        get
        {
            return _description;
        }
        set
        {
            _description = value;

        }
    }
    public bool IsCompleted
    {
        get
        {
            return _isCompleted;
        }
    }
    public void MarkAsCompleted()
    {
        _isCompleted = true;
    }
    public void MarkNotCompleted()
    {
        _isCompleted = false;
    }

}

