using System.Collections.ObjectModel;
using TodoApp.Models;

namespace TodoApp.ViewModels;

public class MainViewModel : BindableObject
{
    public ObservableCollection<TodoItem> Tasks { get; }
        = new ObservableCollection<TodoItem>();

    private string newTask = "";

    public string NewTask
    {
        get
        {
            return newTask;
        }

        set
        {
            newTask = value;
            OnPropertyChanged();
        }
    }

    public Command AddCommand { get; }

    public Command<TodoItem> DeleteCommand { get; }

    public MainViewModel()
    {
        AddCommand = new Command(AddTask);

        DeleteCommand = new Command<TodoItem>(DeleteTask);
    }

    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTask))
        {
            return;
        }

        TodoItem item = new TodoItem();

        item.Title = NewTask.Trim();
        item.IsDone = false;

        Tasks.Add(item);

        NewTask = "";
    }

    private void DeleteTask(TodoItem item)
    {
        Tasks.Remove(item);
    }
}