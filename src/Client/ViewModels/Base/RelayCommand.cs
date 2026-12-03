using System;
using System.Windows.Input;

namespace ProcessMonitor.Client.ViewModels.Base;

public class RelayCommand(Action action) : ICommand
{
    private readonly Action _action = action;

    public event EventHandler? CanExecuteChanged = (s, e) => { };

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        _action();
    }
}