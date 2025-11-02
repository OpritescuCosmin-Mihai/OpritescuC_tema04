using OpenTK;
using System;
using System.Drawing;

namespace FallingObjects
{
    /// <summary>
    /// Clasa pentru generarea de valori aleatoare, cum ar fi culori, puncte 3D si numere intregi.
    /// </summary>
    public class Randomizer
    {
        private Random rand;

        private const int LOW_INT_VAL = -25;
        private const int HIGH_INT_VAL = 25;
        private const int LOW_COORD_VAL = -50;
        private const int HIGH_COORD_VAL = 50;

        /// <summary>
        /// Constructorul clasei Randomizer.
        /// </summary>
        public Randomizer()
        {
            rand = new Random();
        }

        /// <summary>
        /// Genereaza o culoare aleatoare.
        /// </summary>
        /// <returns></returns>
        public Color GenerateColor()
        {
            int r = rand.Next(0, 256);
            int g = rand.Next(0, 256);
            int b = rand.Next(0, 256);

            return Color.FromArgb(r, g, b);
        }

        /// <summary>
        /// Genereaza un punct 3D aleator.
        /// </summary>
        /// <returns></returns>
        public Vector3 Random3DPoint()
        {
            int x = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int y = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int z = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);

            return new Vector3(x, y, z);
        }

        /// <summary>
        /// Genereaza un numar intreg aleator intre valorile predefinite.
        /// </summary>
        /// <returns></returns>
        public int RandomInt()
        {
            return rand.Next(LOW_INT_VAL, HIGH_INT_VAL);
        }

        /// <summary>
        /// Genereaza un numar intreg aleator intre valorile specificate.
        /// </summary>
        /// <param name="minval"></param>
        /// <param name="maxval"></param>
        /// <returns></returns>
        public int RandomInt(int minval, int maxval)
        {
            return rand.Next(minval, maxval);
        }

        /// <summary>
        /// Genereaza un numar intreg aleator intre 0 si maxval.
        /// </summary>
        /// <param name="maxval"></param>
        /// <returns></returns>
        public int RandomInt(int maxval)
        {
            return rand.Next(maxval);
        }
    }
}
