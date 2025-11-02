using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Drawing;

namespace FallingObjects
{
    class Axes
    {
        private bool myVisibility;

        private const int AXIS_LENGTH = 75;

        public Axes()
        {
            myVisibility = true;
        }

        public void Draw()
        {
            if (myVisibility)
            {
                GL.LineWidth(1.0f);

                GL.Begin(PrimitiveType.Lines);
                GL.Color3(Color4.Red.R, Color4.Red.G, Color4.Red.B);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(AXIS_LENGTH, 0, 0);
                GL.Color3(Color4.ForestGreen.R, Color4.ForestGreen.G, Color4.ForestGreen.B);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, AXIS_LENGTH, 0);
                GL.Color3(Color4.RoyalBlue.R, Color4.RoyalBlue.G, Color4.RoyalBlue.B);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, 0, AXIS_LENGTH);
                GL.End();
            }
        }

        public void Show()
        {
            myVisibility = true;
        }

        public void Hide()
        {
            myVisibility = false;
        }

        public void ToggleVisibility()
        {
            myVisibility = !myVisibility;
        }
    }
}