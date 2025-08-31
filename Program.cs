using System;
using SplashKitSDK;

namespace RobotDodge_Proyect
{
    public class Program
    {
        public static void Main()
        {

            Window gameWindow = new Window("My First Game", 600, 600);
            RobotDodge RobotDodge = new RobotDodge(gameWindow);

            while (!gameWindow.CloseRequested && !RobotDodge.Quit)
            {
                SplashKit.ProcessEvents();
                RobotDodge.HandleInput();
                RobotDodge.Update();
                RobotDodge.Draw();
            }
        }
    }
}