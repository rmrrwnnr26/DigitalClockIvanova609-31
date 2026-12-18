namespace DigitalClockIvanova;

public partial class MainPage : ContentPage
{
    private readonly ClockDrawable _clock = new(); //рисовальщик
    private IDispatcherTimer? _timer;

    public MainPage()
    {
        InitializeComponent();
        ClockView.Drawable = _clock;
    }

    protected override void OnAppearing() //страница появляется на экране
    {
        base.OnAppearing(); //стандартное поведение страницы

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(30);
        _timer.Tick += OnTick;
        _timer.Start();
    }

    protected override void OnDisappearing() //страница исчезает с экрана
    {
        base.OnDisappearing();

        if (_timer != null)
        {
            _timer.Stop();
            _timer.Tick -= OnTick;
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _clock.Time = DateTime.Now;
        ClockView.Invalidate(); //просим холст перерисоваться
    }
}