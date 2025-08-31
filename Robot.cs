using System;
using System.Collections.Concurrent;
using SplashKitSDK;
public class Robot
{
    private double X { get; set; }
    private double Y { get; set; }
    private Color MainColor { get; set; }
    public Vector2D Velocity { get; set; }

    public int Width
    {
        get
        {
            return 50;
        }
    }

    public int Height
    {
        get
        {
            return 50;
        }
    }

    public Circle CollisionCircle
    {
        get
        {
            return SplashKit.CircleAt(
                X + Width / 2.0,
                Y + Height / 2.0,
                20
            );
        }
    }

    public Robot(Window gameWindow, Player player)
    {
        // Randomly pick ... Top / Bottom or Left / Right
        if (SplashKit.Rnd() < 0.5)
        {
            // Start by picking a random position left to right (X)
            X = SplashKit.Rnd(gameWindow.Width);

            if (SplashKit.Rnd() < 0.5)
                Y = -Height;
            else
                Y = gameWindow.Height;
        }
        else
        {
            Y = SplashKit.Rnd(gameWindow.Height);

            if (SplashKit.Rnd() < 0.5)
                X = -Width;
            else
                X = gameWindow.Width;
        }

        const int SPEED = 4;

        //Get a Point for the robot
        Point2D fromPt = new Point2D()
        {
            X = X,
            Y = Y
        };

        //Get a Point for the Player
        Point2D toPt = new Point2D()
        {
            X = player.X,
            Y = player.Y
        };

        //Calculate the direction to head
        Vector2D dir;
        dir = SplashKit.UnitVector(SplashKit.VectorPointToPoint(fromPt, toPt));

        //Set the speed and assign to the Velocity
        Velocity = SplashKit.VectorMultiply(dir, SPEED);

        MainColor = Color.RandomRGB(200);
    }

    // Public Is Off Screen method
    public bool IsOffscreen(Window screen)
    {
        return X < -Width || X > screen.Width || Y < -Height || Y > screen.Height;
    }

    // Public update method
    public void Update()
    {
        X += Velocity.X;
        Y += Velocity.Y;
    }

    public void Draw()
    {
        double leftX, rightX, eyeY, mouthY;

        leftX = X + 12;
        rightX = X + 27;
        eyeY = Y + 10;
        mouthY = Y + 30;

        SplashKit.FillRectangle(Color.Gray, X, Y, 50, 50);

        SplashKit.FillRectangle(MainColor, leftX, eyeY, 10, 10);
        SplashKit.FillRectangle(MainColor, rightX, eyeY, 10, 10);

        SplashKit.FillRectangle(MainColor, leftX, mouthY, 25, 10);
        SplashKit.FillRectangle(MainColor, leftX + 2, mouthY + 2, 21, 6);
    }
}