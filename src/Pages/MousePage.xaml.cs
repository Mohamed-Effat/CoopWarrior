using CoopWarrior.Core;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CoopWarrior.Pages;

public sealed partial class MousePage : Page
{
    static readonly double[] HoldChoices = [0.5, 1, 2, 5, double.PositiveInfinity];

    readonly DispatcherQueueTimer saveTimer;
    bool loading = true;
    string lastHint = "";

    public MousePage()
    {
        InitializeComponent();

        MouseSettings m = App.Profile.Mouse;
        MoveToggle.IsOn = m.Stick != MouseStick.Off;
        StickBox.SelectedIndex = m.Stick == MouseStick.Left ? 1 : 0;
        SensitivitySlider.Value = m.Sensitivity;
        DeadzoneSlider.Value = Math.Round(m.Deadzone * 100);
        InvertToggle.IsOn = m.InvertY;
        LockToggle.IsOn = m.LockCursor;
        StickyToggle.IsOn = m.StickyAim;
        HoldBox.SelectedIndex = ClosestHold(m.StickyAimHold);
        ButtonsToggle.IsOn = m.Buttons;
        BlockToggle.IsOn = m.BlockButtons;
        MoveExpander.IsExpanded = MoveToggle.IsOn;
        ShowValues();
        loading = false;

        // Sliders change many times a second while dragged; the file is written once they settle.
        saveTimer = DispatcherQueue.CreateTimer();
        saveTimer.Interval = TimeSpan.FromMilliseconds(400);
        saveTimer.IsRepeating = false;
        saveTimer.Tick += (_, _) => App.Profile.Save();

        Loaded += (_, _) => { if (App.Window != null) App.Window.Tick += OnTick; OnTick(); };
        Unloaded += (_, _) =>
        {
            if (App.Window != null) App.Window.Tick -= OnTick;
            if (saveTimer.IsRunning)
            {
                saveTimer.Stop();
                App.Profile.Save();
            }
        };
    }

    /// <remarks>A hand-written profile can hold any number of seconds; the list shows the nearest choice.</remarks>
    static int ClosestHold(double seconds)
    {
        if (double.IsInfinity(seconds)) return HoldChoices.Length - 1;
        int best = 0;
        for (int i = 1; i < HoldChoices.Length - 1; i++)
            if (Math.Abs(HoldChoices[i] - seconds) < Math.Abs(HoldChoices[best] - seconds)) best = i;
        return best;
    }

    void ShowValues()
    {
        SensitivityText.Text = SensitivitySlider.Value.ToString("0.#");
        DeadzoneText.Text = DeadzoneSlider.Value.ToString("0") + "%";
        HoldCard.IsEnabled = StickyToggle.IsOn;
        BlockCard.IsEnabled = ButtonsToggle.IsOn;
    }

    void Changed(object sender, object e)
    {
        if (loading) return;
        ShowValues();
        if (ReferenceEquals(sender, MoveToggle) && MoveToggle.IsOn) MoveExpander.IsExpanded = true;
        App.Profile.Mouse = new MouseSettings(
            MoveToggle.IsOn ? (StickBox.SelectedIndex == 1 ? MouseStick.Left : MouseStick.Right) : MouseStick.Off,
            SensitivitySlider.Value,
            DeadzoneSlider.Value / 100,
            InvertToggle.IsOn,
            ButtonsToggle.IsOn,
            LockToggle.IsOn,
            StickyToggle.IsOn,
            HoldBox.SelectedIndex >= 0 ? HoldChoices[HoldBox.SelectedIndex] : 1,
            BlockToggle.IsOn);
        App.Engine.Apply(App.Profile);
        saveTimer.Stop();
        saveTimer.Start();
    }

    void OnTick()
    {
        Engine engine = App.Engine;
        Pad.Show(engine.Running ? engine.Current : default);
        Pad.Opacity = engine.Running && !engine.Paused ? 1.0 : 0.5;
        UnavailableBar.IsOpen = engine.Running && !engine.MouseAvailable;

        string hint = !engine.Running ? "Turn your keyboard into a controller on the Dashboard, then move your mouse here to try these settings."
            : !MoveToggle.IsOn ? "Turn on \"Mouse moves a stick\" below, then move your mouse."
            : StickyToggle.IsOn ? "Move your mouse and watch the stick. It keeps pointing the way you moved until you move another way, or until it lets go."
            : "Move your mouse and watch the stick. The faster you move the mouse, the further the stick tilts.";
        if (hint != lastHint) HeroDetail.Text = lastHint = hint;
    }

    void Bindings_Click(object sender, RoutedEventArgs e) => App.Window?.Navigate("Bindings");
}
