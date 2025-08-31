using System;
using SplashKitSDK;

namespace RobotDodge
{
    public class Program
    {
        public static void Main()
        {

            Window gameWindow = new Window("WindowGame", 800, 600);
            Player player = new Player(gameWindow);
            SplashKit.ClearScreen(Color.White);
            player.Draw();
            SplashKit.RefreshScreen(60);

            SplashKit.Delay(5000);
            gameWindow.Close();
        }
    }
}
