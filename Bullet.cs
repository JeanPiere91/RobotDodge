using SplashKitSDK;

public class Bullet
{
    private double X { get; set; }
    private double Y { get; set; }
    public Vector2D Velocity { get; set; }

    public double Radius { get; } = 6;

    public Bullet(double startX, double startY, Vector2D velocity)
    {
        X = startX;
        Y = startY;
        Velocity = velocity;
    }

    public Circle CollisionCircle
    {
        get
        {
            Circle c = new Circle();
            c.Center = new Point2D();
            c.Center.X = X;
            c.Center.Y = Y;
            c.Radius = Radius;
            return c;
        }
    }

    public void Update()
    {
        X += Velocity.X;
        Y += Velocity.Y;
    }

    public void Draw()
    {
        Circle c = CollisionCircle;
        SplashKit.FillCircle(Color.Blue, c);
        SplashKit.DrawCircle(Color.Black, c);
    }

    public bool IsOffscreen(Window screen)
    {
        return X < -Radius || X > screen.Width + Radius || Y < -Radius || Y > screen.Height + Radius;
    }
}