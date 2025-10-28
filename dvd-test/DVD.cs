using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace MohawkGame2D
{
    public class DVD
    {
        Vector2 position;
        Vector2 velocity;

        Vector2 collisionRect = new Vector2(120, 70);

        Color color;

        public void Setup()
        {
            position = new Vector2(300, 300);
            velocity = Random.Vector2() * 150;

            color = Random.Color();
        }

        public void Update()
        {
            Physics();
            Collision();
            DrawDVD();
        }

        bool Collision()
        {
            float halfX = collisionRect.X / 2.0f;
            float halfY = collisionRect.Y / 2.0f;

            float leftEdge = position.X - halfX;
            float rightEdge = position.X + halfX;
            float topEdge = position.Y - halfY;
            float bottomEdge = position.Y + halfY;

            bool collision = false;
            if (leftEdge < 0)
            {
                collision = true;
                velocity.X *= -1;
                position.X = 0 + halfX;
            }
            if (rightEdge > Window.Width)
            {
                collision = true;
                velocity.X *= -1;
                position.X = Window.Width - halfX;
            }
            if (topEdge < 0)
            {
                collision = true;
                velocity.Y *= -1 + halfY;
                position.Y = 0 + halfY;
            }
            if (bottomEdge > Window.Height)
            {
                collision = true;
                velocity.Y *= -1;
                position.Y = Window.Height - halfY;
            }
            return collision;
        }

        void Physics()
        {
            position += velocity * Time.DeltaTime;
        }

        void DrawDVD()
        {
            /*
            Draw.LineSize = 1;
            Draw.LineColor = new Color("0FFF50");
            Draw.FillColor = Color.Clear;
            Draw.Rectangle(position - collisionRect / 2.0f, collisionRect);
            */

            Draw.FillColor = color;
            Draw.Ellipse(position + new Vector2(0, 15), new Vector2(100, 20));

            Draw.FillColor = Color.Black;
            Draw.Ellipse(position + new Vector2(0, 15), new Vector2(30, 5));

            Text.Color = Color.White;
            Text.Draw("DVD", new Vector2(position.X - 25, position.Y - 30));

        }
    }
}
