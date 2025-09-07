using SplashKitSDK;

public class RobotDodge
{
    private Player _Player;
    private Window _GameWindow;
    private List<Robot> _Robots;

    //List of bullets
    private List<Bullet> _Bullets;

    private SplashKitSDK.Timer _Timer;

    private int _LastScoreSeconds = 0;

    private const double BULLET_SPEED = 8.0;

    public bool Quit
    {
        get
        {
            return _Player.Quit || _Player.Lives <= 0; ;
        }
    }

    public RobotDodge(Window window)
    {
        _GameWindow = window;
        _Player = new Player(window);
        _Robots = new List<Robot>();

        //Instance of Bullet list
        _Bullets = new List<Bullet>();

        // Timer para el score
        _Timer = SplashKit.CreateTimer("Timer");
        _Timer.Start();
    }

    public void HandleInput()
    {
        _Player.HandleInput();
        _Player.StayOnWindow(_GameWindow);
        
        // Check if the player clicked the left mouse button
        if (SplashKit.MouseClicked(MouseButton.LeftButton))
        {
            // Get the mouse position on the window
            Point2D mouse = SplashKit.MousePosition();

            // Calculate the center of the player (so the bullet comes from the middle)
            double cx = _Player.X + _Player.Width / 2.0;
            double cy = _Player.Y + _Player.Height / 2.0;

            // Direction vector from player center to mouse position
            double dx = mouse.X - cx;
            double dy = mouse.Y - cy;

            // Calculate the length (magnitude) of the direction vector
            double len = System.Math.Sqrt(dx * dx + dy * dy);

            // Avoid dividing by zero (if mouse clicked exactly on player position)
            if (len <= 0.0001) len = 1.0;

            // Normalize the direction vector and scale by BULLET_SPEED
            double vx = (dx / len) * BULLET_SPEED;
            double vy = (dy / len) * BULLET_SPEED;

            // Create a velocity vector for the bullet
            Vector2D vel = new Vector2D();
            vel.X = vx;
            vel.Y = vy;

            _Bullets.Add(new Bullet(cx, cy, vel));
        }
    }

    public void Draw()
    {
        SplashKit.ClearScreen(Color.White);
        //Draw robots
        for (int i = 0; i < _Robots.Count; i++)
        {
            _Robots[i].Draw();
        }

        //Draw bullets
        for (int i = 0; i < _Bullets.Count; i++)
        {
            _Bullets[i].Draw();
        }

        _Player.Draw();

        DisplayGameInfo();
        SplashKit.RefreshScreen(60);
    }

    public void Update()
    {
        for (int i = 0; i < _Robots.Count; i++)
        {
            _Robots[i].Update();
        }

        //Move bullets
        for (int i = 0; i < _Bullets.Count; i++)
        {
            _Bullets[i].Update();
        }

        if (SplashKit.Rnd() < 0.02)
            _Robots.Add(RandomRobot(_Player));

        int seconds = (int)(SplashKit.TimerTicks(_Timer) / 1000);

        if (seconds > _LastScoreSeconds)
        {
            _Player.Score += (seconds - _LastScoreSeconds);
            _LastScoreSeconds = seconds;
        }

        CheckCollisions();
    }

    public Robot RandomRobot(Player player)
    {
        return new Robot(_GameWindow, player);
    }

    private void CheckCollisions()
    {
        List<Robot> robotsToRemove = new List<Robot>();
        List<Bullet> bulletsToRemove = new List<Bullet>();

        for (int i = 0; i < _Robots.Count; i++)
        {
            Robot r = _Robots[i];

            if (r.IsOffscreen(_GameWindow))
            {
                robotsToRemove.Add(r);
                continue;
            }

            if (_Player.CollidedWith(r))
            {
                robotsToRemove.Add(r);
                _Player.Lives = _Player.Lives - 1;
            }
        }

        for (int i = 0; i < _Bullets.Count; i++)
        {
            Bullet b = _Bullets[i];

            if (b.IsOffscreen(_GameWindow))
            {
                bulletsToRemove.Add(b);
                continue;
            }

            for (int j = 0; j < _Robots.Count; j++)
            {
                Robot r = _Robots[j];
                if (robotsToRemove.Contains(r)) continue;

                if (SplashKit.CirclesIntersect(b.CollisionCircle, r.CollisionCircle))
                {
                    robotsToRemove.Add(r);
                    bulletsToRemove.Add(b);
                    break;
                }
            }
        }

        for (int i = 0; i < robotsToRemove.Count; i++)
        {
            _Robots.Remove(robotsToRemove[i]);
        }
        for (int i = 0; i < bulletsToRemove.Count; i++)
        {
            _Bullets.Remove(bulletsToRemove[i]);
        }
    }

    private void DisplayGameInfo()
    {
        // Draw score on top-left
        SplashKit.DrawText("Score: " + _Player.Score, Color.Black, 10, 10);

        int spacing = 20;
        int y = 22;
        int startX = _GameWindow.Width - (_Player.Lives * spacing) - 10;

        for (int i = 0; i < _Player.Lives; i++)
        {
            int x = startX + i * spacing;
            SplashKit.FillCircle(Color.Red, x, y, 8);
            SplashKit.DrawCircle(Color.Black, x, y, 8);
        }
    }
}