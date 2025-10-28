using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        DVD dvdA = new DVD();

        public void Setup()
        {
            Window.SetTitle("DVD Test");
            Window.SetSize(800, 600);

            dvdA.Setup();
        }

        public void Update()
        {
            Window.ClearBackground(Color.Black);

            dvdA.Update();
        }
    }

}
