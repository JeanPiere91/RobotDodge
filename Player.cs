using SplashKitSDK;

public class Player
{
    private Bitmap _PlayerBitmap;
    public double X { get; set; }
    public double Y { get; set; }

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
    }

    public void Draw()
    {
        _PlayerBitmap.Draw(X, Y);
    }
}