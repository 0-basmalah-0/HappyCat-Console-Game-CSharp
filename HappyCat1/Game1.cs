using System;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System.Drawing; //to easy use of colors
namespace CatGameProject
{
    class Game : GameWindow
    {
        float catX = 0.0f;
        float starY = 1.0f;
        float starX = 0.0f;
        int score = 0;
        bool isGameOver = false;

        // ball colors
        float r = 1.0f, g = 1.0f, b = 0.0f;
        bool isBlackBall = false; // is the ball black? 

        Random rand = new Random();
        int messageTimer = 0; //timer for message

        public Game() : base(600, 600)
        {
            Title = "Cat Catcher - Score: 0";
        }
        
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(1.0f, 0.93f, 0.95f, 1.0f);
            ResetStar();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (isGameOver) return; // if lose stopping game

            starY -= 0.02f; // speed of ball

            KeyboardState input = Keyboard.GetState();
            if (input.IsKeyDown(Key.Left) && catX > -0.8f) catX -= 0.04f;
            if (input.IsKeyDown(Key.Right) && catX < 0.8f) catX += 0.04f;

            // when cat thouches the ball
            if (starY < -0.7f && Math.Abs(starX - catX) < 0.2f)
            {
                if (isBlackBall)
                {
                    isGameOver = true;
                    Title = "!!! GAME OVER !!! Final Score: " + score;
                }
                else
                {
                    score++;
                    Title = "Score: " + score;

                    //bravo message in title
                    if (score % 5 == 0)
                    {
                        Title = "⭐ BRAVO! ⭐ Keep Going!";
                        messageTimer = 50; // will be shown to 5o frames
                    }
                    ResetStar();
                }
            }

            // if the ball hit the ground
            if (starY < -1.1f) ResetStar();

            // message timer
            if (messageTimer > 0)
            {
                messageTimer--;
                if (messageTimer == 0) Title = "Score: " + score;
            }
        }
        
        void ResetStar()
        {
            starY = 1.0f;
            starX = (float)rand.NextDouble() * 1.6f - 0.8f;

            // 20% the ball is black
            if (rand.Next(0, 5) == 0)
            {
                isBlackBall = true;
                r = 0.0f; g = 0.0f; b = 0.0f; // black
            }
            else
            {
                isBlackBall = false;
                // random colors
                r = (float)rand.NextDouble();
                g = (float)rand.NextDouble();
                b = 1.0f; // fixed blue to good matching colors
            }
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit);

            if (isGameOver)
            {
                GL.ClearColor(0.2f, 0.0f, 0.0f, 1.0f); // dark red bg when lose
            }

            DrawStar();
            DrawCat();

            SwapBuffers();
        }

        void DrawCat()
        {
            GL.PushMatrix();
            GL.Translate(catX, -0.8f, 0);

            // if lose change cat color
            if (isGameOver) GL.Color3(0.5f, 0.5f, 0.5f);
            else GL.Color3(1.0f, 1.0f, 1.0f);

            DrawCircle(0, 0, 0.18f); // body

            // ears
            GL.Begin(PrimitiveType.Triangles);
            GL.Vertex2(-0.15f, 0.1f); GL.Vertex2(-0.05f, 0.1f); GL.Vertex2(-0.12f, 0.22f);
            GL.Vertex2(0.05f, 0.1f); GL.Vertex2(0.15f, 0.1f); GL.Vertex2(0.12f, 0.22f);
            GL.End();

            //eyes
            GL.Color3(0, 0, 0);
            DrawCircle(-0.06f, 0.05f, 0.025f);
            DrawCircle(0.06f, 0.05f, 0.025f);

            // mouth
            GL.LineWidth(2.0f);
            GL.Begin(PrimitiveType.Lines);
            GL.Vertex2(-0.03f, -0.05f); GL.Vertex2(0.0f, -0.08f);
            GL.Vertex2(0.0f, -0.08f); GL.Vertex2(0.03f, -0.05f);
            GL.End();

            // ribbon
            GL.Color3(1.0f, 0.3f, 0.6f);
            GL.Begin(PrimitiveType.Triangles);
            GL.Vertex2(0.08f, 0.18f); GL.Vertex2(0.08f, 0.12f); GL.Vertex2(0.12f, 0.15f);
            GL.Vertex2(0.16f, 0.18f); GL.Vertex2(0.16f, 0.12f); GL.Vertex2(0.12f, 0.15f);
            GL.End();

            GL.PopMatrix();
        }

        void DrawStar()
        {
            GL.PushMatrix();
            GL.Translate(starX, starY, 0);
            GL.Color3(r, g, b); // random color
            DrawCircle(0, 0, 0.07f);
            GL.PopMatrix();
        }

        void DrawCircle(float cx, float cy, float r)
        {
            GL.Begin(PrimitiveType.Polygon);
            for (int i = 0; i < 360; i++)
            {
                double theta = i * Math.PI / 180;
                GL.Vertex2(cx + Math.Cos(theta) * r, cy + Math.Sin(theta) * r);
            }
            GL.End();
        }
    }
}