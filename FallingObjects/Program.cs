using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;
using System.Drawing;

namespace FallingObjects
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var window = new Window3D())
            {
                window.Run(60.0);
            }
        }
    }
}
