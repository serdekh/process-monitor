using ProcessMonitor.Client.ViewModels.Base;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shell;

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
    /// Represents how big the distance is that a user can hover on and drag.
    /// It goes from the corners towards the center and by default uses the
    /// ↔ ↕ ⤢ ⤡ ✥ symbols on Windows. This value is raw and is used by the
    /// `ResizeBorderThickness` property that actually gets bound to the control
    /// so that there is no value converter involved
    /// </summary>
    public int ResizeBorder { get; set; } = 5;

    /// <summary>
    /// Represents how thick is the distance from the window edges towards its contents.
    /// Under the hood it sums up the values of the `ResizeBorder` and `OuterMarginSize` properties. 
    /// <remarks>
    /// Example:
    /// <example>
    /// <code>
    /// ResizeBorderThickness = "{Binding ResizeBorderThickness}"
    /// </code>
    /// </example>
    /// </remarks>
    /// </summary>
    public Thickness ResizeBorderThickness => new(ResizeBorder + OuterMarginSize);

    /// <summary>
    /// Specifies how big the space is between the border with its contents and the end of the window.
    /// That space is empty and is utilized for adding shadowing all over the outer frame of the border.
    /// </summary>
    private int _outerMarginSize = 10;

    /// <summary>
    /// Specifies how big the space is between the borders with its contents and the outer most part of the application frame.
    /// This space is used to add shadowing effect around the borders. Note that this is only true if the window is not maximized.
    /// Otherwise, the OuterMarginSize's return value is 0.
    /// </summary>
    public int OuterMarginSize
    {
        get
        {
            return _window.WindowState == WindowState.Minimized ? 0 : _outerMarginSize;
        }
        set
        {
            if (value > 0) _outerMarginSize = value;
        }
    }

    /// <summary>
    /// Returns the value of the `OuterMarginSize` property wrapped into 
    /// an object of type `Thickness`. Primary used as a target for binding. 
    /// </summary>
    public Thickness OuterMarginSizeThickness => new(ResizeBorder);

    /// <summary>
    /// Specifies the radius of all the window edges
    /// </summary>
    private int _windowRadius = 10;

    /// <summary>
    /// Specifies how curly the corners are on the window borders. Note that this is only true if the window is not maximized.
    /// Otherwise, the WindowRadius's return value is 0.
    /// </summary>
    public int WindowRadius
    {
        get
        {
            return _window.WindowState == WindowState.Minimized ? 0 : _windowRadius;
        }
        set
        {
            if (value > 0) _windowRadius = value;
        }
    }

    /// <summary>
    /// Returns the value of the `WindowRadius` property wrapped into 
    /// an object of type `CornerRadius`. Primary used as a target for binding. 
    /// </summary>
    public CornerRadius WindowCornerRadius => new(WindowRadius);

    /// <summary>
    /// Specifies how tall the window caption is
    /// </summary>
    public int TitleHeight { get; set; } = 40;

    /// <summary>
    /// Bindable property that specifies how big the title of the main window is
    /// </summary>
    public GridLength TitleHeightGridLength => new GridLength(TitleHeight + ResizeBorder);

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

        _window.StateChanged += OnWindowStateChanged;

        MinimizeCommand = new RelayCommand(() => { _window.WindowState = WindowState.Minimized; });
        MaximizeCommand = new RelayCommand(() => { _window.WindowState ^= WindowState.Maximized; });
        CloseCommand = new RelayCommand(() => { _window.Close(); });
        MenuCommand = new RelayCommand(() => { SystemCommands.ShowSystemMenu(_window, _window.PointToScreen(Mouse.GetPosition(_window))); });
    }

    /// <summary>
    /// Self explainatory
    /// </summary>
    public ICommand MinimizeCommand { get; set; }

    /// <summary>
    /// Self explainatory
    /// </summary>
    public ICommand MaximizeCommand { get; set; }

    /// <summary>
    /// Self explainatory
    /// </summary>
    public ICommand CloseCommand { get; set; }

    /// <summary>
    /// Shows a menu when clicking on a header button
    /// </summary>
    public ICommand MenuCommand { get; set; }

    /// <summary>
    /// Specifies a default handler for any window state change occurences
    /// </summary>
    private void OnWindowStateChanged(object? sender, System.EventArgs e)
    {
        OnPropertyChanged(nameof(ResizeBorderThickness));
        OnPropertyChanged(nameof(OuterMarginSize));
        OnPropertyChanged(nameof(OuterMarginSizeThickness));
        OnPropertyChanged(nameof(WindowRadius));
        OnPropertyChanged(nameof(WindowCornerRadius));
    }
}