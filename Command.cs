using System;
using System.Windows.Input;

namespace AudioPlayer;
public class Command : ICommand
{
    public event EventHandler? CanExecuteChanged;
    private Action<object?> OnCanExecuteChanged;
    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        OnCanExecuteChanged(parameter);
    }
    public Command(Action<object?> onCanExecuteChanged)
    {
        OnCanExecuteChanged = onCanExecuteChanged;
    }
}