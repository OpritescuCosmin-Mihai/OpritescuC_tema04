using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System;
using System.Drawing;

namespace FallingObjects
{
    /// <summary>
    /// Reprezinta un grid 3D in scena.
    /// </summary>
    class Grid
    {
        private readonly Color4 colorisation;
        private bool visibility;

        private readonly Color4 GRIDCOLOR = Color4.WhiteSmoke;
        private const int GRIDSTEP = 10;
        private const int UNITS = 50;
        private const int POINT_OFFSET = GRIDSTEP * UNITS;
        private const int MICRO_OFFSET = 1;

        /// <summary>
        /// Constructor pentru clasa Grid.
        /// </summary>
        public Grid()
        {
            colorisation = GRIDCOLOR;
            visibility = true;
        }

        /// <summary>
        /// Face grid-ul vizibil.
        /// </summary>
        public void Show()
        {
            visibility = true;
        }

        /// <summary>
        /// Face grid-ul invizibil.
        /// </summary>
        public void Hide()
        {
            visibility = false;
        }

        /// <summary>
        /// Comuta vizibilitatea grid-ului.
        /// </summary>
        public void ToggleVisibility()
        {
            visibility = !visibility;
        }

        /// <summary>
        /// Deseneaza grid-ul in scena.
        /// </summary>
        public void Draw()
        {
            if (visibility)
            {
                GL.Begin(PrimitiveType.Lines);
                GL.Color3(colorisation.R, colorisation.G, colorisation.B);
                for (int i = -1 * GRIDSTEP * UNITS; i <= GRIDSTEP * UNITS; i += GRIDSTEP)
                {
                    GL.Vertex3(i + MICRO_OFFSET, 0, POINT_OFFSET);
                    GL.Vertex3(i + MICRO_OFFSET, 0, -1 * POINT_OFFSET);

                    GL.Vertex3(POINT_OFFSET, 0, i + MICRO_OFFSET);
                    GL.Vertex3(-1 * POINT_OFFSET, 0, i + MICRO_OFFSET);
                }
                GL.End();
            }
        }
    }
}