namespace TodoApp.Models;

public class TodoItem : BindableObject
{
    public string Title { get; set; } = "";

    private bool isDone;

    public bool IsDone
    {
        get
        {
            return isDone;
        }

        set
        {
            isDone = value;
            OnPropertyChanged();
        }
    }
}