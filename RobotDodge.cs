using SplashKitSDK;

public class RobotDodge
{
    private Player _Player;
    private Window _GameWindow;
    private List<Robot> _Robots;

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
        _Robots = new List<Robot>();
    }

    public void HandleInput()
    {
        _Player.HandleInput();
        _Player.StayOnWindow(_GameWindow);
    }

    public void Draw()
    {
        SplashKit.ClearScreen(Color.White);
        for (int i = 0; i < _Robots.Count; i++)
        {
            _Robots[i].Draw();
        }
        _Player.Draw();
        SplashKit.RefreshScreen(60);
    }

    public void Update()
    {
        for (int i = 0; i < _Robots.Count; i++)
        {
            _Robots[i].Update();
        }

        if (SplashKit.Rnd() < 0.1)
            _Robots.Add(RandomRobot(_Player));

        CheckCollisions();
    }

    public Robot RandomRobot(Player player)
    {
        Robot RamdomRobot = new Robot(_GameWindow, player);
        return RamdomRobot;
    }

    private void CheckCollisions()
    {
        List<Robot> newList = new List<Robot>();

        for (int i = 0; i < _Robots.Count; i++)
        {
            if (_Player.CollidedWith(_Robots[i]) || _Robots[i].IsOffscreen(_GameWindow))
            {
                newList.Add(_Robots[i]);
            }
        }

        for (int i = 0; i < newList.Count; i++)
        {
            _Robots.Remove(newList[i]);
        }
    }
}