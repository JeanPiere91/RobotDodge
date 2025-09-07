using SplashKitSDK;

public class Player
{
    private Bitmap _PlayerBitmap;
    public double X { get; set; }
    public double Y { get; set; }
    public bool Quit { get; private set; }
    public int Lives { get; set; } = 5;
    public int Score { get; set; } = 0;

    public int Width
    {
        get
        {
            return _PlayerBitmap.Width;
        }
    }

    public int Height
    {
        get
        {
            return _PlayerBitmap.Height;
        }
    }
    public Player(Window gameWindow)
    {
        _PlayerBitmap = new Bitmap("Player", "./Resources/images/Player.png");
        X = (gameWindow.Width - Width) / 2;
        Y = (gameWindow.Height - Height) / 2;

        Quit = false;
    }

    public void Draw()
    {
        _PlayerBitmap.Draw(X, Y);
    }

    public void HandleInput()
    {
        const int Speed = 5;

        if (SplashKit.KeyDown(KeyCode.LeftKey)) X -= Speed;
        if (SplashKit.KeyDown(KeyCode.RightKey)) X += Speed;
        if (SplashKit.KeyDown(KeyCode.UpKey)) Y -= Speed;
        if (SplashKit.KeyDown(KeyCode.DownKey)) Y += Speed;

        if (SplashKit.KeyTyped(KeyCode.EscapeKey))
        {
            Quit = true;
        }
    }

    /*Player with Limitation*/
    public void StayOnWindow(Window limit)
    {
        const int GAP = 10;

        if (X < GAP)
        {
            X = GAP;
        }
        else if (X + Width > limit.Width - GAP)
        {
            X = limit.Width - Width - GAP;
        }

        if (Y < GAP)
        {
            Y = GAP;
        }
        else if (Y + Height > limit.Height - GAP)
        {
            Y = limit.Height - Height - GAP;
        }
    }

    public bool CollidedWith(Robot other)
    {
        return _PlayerBitmap.CircleCollision(X, Y, other.CollisionCircle);
    }

    /*Player without Limitation*/
    // public void StayOnWindow(Window limit)
    // {
    //     if (X + Width < 0)
    //     {
    //         X = limit.Width;
    //     }
    //     else if (X > limit.Width)
    //     {
    //         X = -Width;
    //     }

    //     if (Y + Height < 0)
    //     {
    //         Y = limit.Height;
    //     }
    //     else if (Y > limit.Height)
    //     {
    //         Y = -Height;
    //     }
    // }
}