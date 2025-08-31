using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class Program
    {
        public static void Main()
        {

            Window gameWindow = new Window("My First Game", 600, 600);
            Player player = new Player(gameWindow);

            while (!gameWindow.CloseRequested && !player.Quit)
            {
                SplashKit.ProcessEvents();
                player.HandleInput();
                player.StayOnWindow(gameWindow);
                SplashKit.ClearScreen(Color.White);
                player.Draw();
                SplashKit.RefreshScreen(60);
            }
        }
    }
}
