using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FallingObjects
{
    /// <summary>
    /// Reprezinta un obiect 3D in scena.
    /// </summary>
    class Objectoid
    {
        private bool visibility;
        private bool isGravityBound;
        private Color4 color;
        private List<Vector3> coordList;
        private Randomizer rando;

        private const int GRAVITY_OFFSET = 1;

        /// <summary>
        /// Creaza un nou obiect 3D cu o culoare aleatoare si pozitie initiala.
        /// </summary>
        /// <param name="gravity_status"></param>
        public Objectoid(bool gravity_status)
        {
            rando = new Randomizer();
            color = rando.GenerateColor();

            visibility = true;
            isGravityBound = gravity_status;

            int size_offset = rando.RandomInt(3, 7);
            int height_offset = rando.RandomInt(30, 80);
            int radial_offset_x = rando.RandomInt(-30, 30);
            int radial_offset_y = rando.RandomInt(-30, 30);

            coordList = new List<Vector3>();
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 1 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 0 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(1 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 1 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(1 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 0 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(1 * size_offset + radial_offset_x, 1 * size_offset + height_offset, 1 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(1 * size_offset + radial_offset_x, 1 * size_offset + height_offset, 0 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 1 * size_offset + height_offset, 1 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 1 * size_offset + height_offset, 0 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 1 * size_offset + radial_offset_y));
            coordList.Add(new Vector3(0 * size_offset + radial_offset_x, 0 * size_offset + height_offset, 0 * size_offset + radial_offset_y));
        }

        /// <summary>
        /// Rendeaza obiectul in scena.
        /// </summary>
        public void Draw()
        {
            if (visibility)
            {
                GL.Color4(color);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (Vector3 c in coordList)
                {
                    GL.Vertex3(c);
                }
                GL.End();
            }
        }

        /// <summary>
        /// Updateaza pozitia obiectului in functie de starea gravitatiei.
        /// </summary>
        /// <param name="gravity_status"></param>
        public void UpdatePosition(bool gravity_status)
        {
            if (visibility && gravity_status && !GroundCollisionDetected())
            {
                for (int i = 0; i < coordList.Count; i++)
                {
                    coordList[i] = new Vector3(coordList[i].X, coordList[i].Y - GRAVITY_OFFSET, coordList[i].Z);
                }
            }
        }

        /// <summary>
        /// Verifica daca obiectul a atins solul (Y <= 0).
        /// </summary>
        /// <returns></returns>
        public bool GroundCollisionDetected()
        {
            foreach (Vector3 c in coordList)
            {
                if (c.Y <= 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Comuta vizibilitatea obiectului.
        /// </summary>
        public void ToggleVisibility()
        {
            visibility = !visibility;
        }
    }
}
