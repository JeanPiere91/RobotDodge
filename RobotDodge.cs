using SplashKitSDK;

public class RobotDodge
{
    private Player _Player;
    private Window _GameWindow;
    private Robot _TestRobot;

    public bool Quit
    {
        get
        {
            return _Player.Quit;
        }
    }

    public RobotDodge(Window window)
    {
        _GameWindow = window;
        _Player = new Player(window);
        _TestRobot = RandomRobot();
    }

    public void HandleInput()
    {
        _Player.HandleInput();
        _Player.StayOnWindow(_GameWindow);
    }

    public void Draw()
    {
        SplashKit.ClearScreen(Color.White);
        _TestRobot.Draw();
        _Player.Draw();
        SplashKit.RefreshScreen(60);
    }

    public void Update()
    {
        if (_Player.CollidedWith(_TestRobot))
        {
            _TestRobot = RandomRobot();
        }
    }

    public Robot RandomRobot()
    {
        Robot RamdomRobot = new Robot(_GameWindow);
        return RamdomRobot;
    }
}