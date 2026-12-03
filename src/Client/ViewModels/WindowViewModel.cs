using ProcessMonitor.Client.ViewModels.Base;
using System.Windows;

namespace ProcessMonitor.Client.ViewModels;

/// <summary>
///  the ViewModel that provides the basic control for the main window such as:
/// resizing, shadowing, layout etc.
/// </summary>
public class WindowViewModel : BaseViewModel
{
    /// <summary>
    /// Captures the state of the main window that the view model attempts to change
    /// </summary>
    private Window _window;

    /// <summary>
    /// Initializes a new view model for the main window
    /// </summary>
    /// <param name="window">the actual window object passed from the code behind</param>
    /// <remarks>
    /// Example:
    /// <example>
    /// <code>
    /// DataContext = new WindowViewModel(this);
    /// </code>
    /// </example>
    /// </remarks>
    public WindowViewModel(Window window)
    {
        _window = window;
    }
}