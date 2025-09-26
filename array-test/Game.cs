// Include the namespaces (code libraries) you need below.
using System;
using System.Net.Http.Headers;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        int count = 100;

        // makes empty array for x/y with 100 total slots
        float[] xCoords;
        float[] yCoords;

        // Place your variables here:


        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("TITLE DO BE TITLE-ING");
            Window.SetSize(400, 400);
            Window.TargetFPS = 60;

            // says that the arrays exist but not what they are
            xCoords = new float[count];
            yCoords = new float[count];

            for (int i = 0; i < count; i++)
            {
                xCoords[i] = Random.Float(0, 400);
                yCoords[i] = Random.Float(0, 400);
            }
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.White);

            for (int i = 0; i < count; i++)
            {
                Draw.FillColor = Color.Blue;

                float x = xCoords[i];
                float y = yCoords[i];

                Draw.Circle(x, y, 25);
            }
            // ball array

            /*
            // creates a point at the assigned position
            int[] xCoords = [25, 75, 125];
            int[] yCoords = [300, 200, 100];

            // color array
            Color[] colors = [Color.Red, Color.Yellow, Color.Green];

            // loops 3 times
            for (int i = 0; i < count; i++)
            {
                //Draw.FillColor = colors[i];
                Draw.FillColor = Color.Blue;

                // takes the x/y coords for the current index (0/1/2 = 25/75/125 for x)
                float x = xCoords[i];
                float y = yCoords[i];

                Draw.Circle(x, y, 25);
            }








            // pastel circle loop

            // loops 10 times (0-9)
            for (int i = 0;  i < 10; i++)
            {
                // x =  loop # times 40 
                int x = i * 40;

                int r = 165 + i * 10;
                int g = 255;
                int b = 255 - i * 10;
                Color newColor = new(r, g, b);
                Draw.FillColor = newColor;

                // makes a circle at 20 more than the current x and 200 y and 
                Draw.Circle(x + 20, 200, 10);

                Text.Color = Color.White;
                Text.Draw($"{i}", x + 10, 200 - 40);
            } */
        }
    }

}
