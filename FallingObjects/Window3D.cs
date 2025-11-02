using System;
using System.Collections.Generic;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace FallingObjects
{
    /// <summary>
    /// Fereastra principala a aplicatiei pentru simularea obiectelor 3D care cad.
    /// </summary>
    public class Window3D : GameWindow
    {
        private Axes axes;
        private Grid grid;
        private Camera3DIsometric camera;
        private List<Objectoid> rainOfObjects;
        private Randomizer randomizer;

        private bool GRAVITY = true;

        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        /// <summary>
        /// Initializeaza o noua instanta a ferestrei 3D.
        /// </summary>
        public Window3D() : base(1200, 800, GraphicsMode.Default, "3D Falling Objects Simulation")
        {
            VSync = VSyncMode.On;

            axes = new Axes();
            grid = new Grid();
            camera = new Camera3DIsometric();
            rainOfObjects = new List<Objectoid>();
            randomizer = new Randomizer();

            DisplayHelp();
        }

        /// <summary>
        /// Setari initiale la incarcarea ferestrei.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);

            GL.Hint(HintTarget.PolygonSmoothHint, HintMode.Nicest);
        }

        /// <summary>
        /// Setari la redimensionarea ferestrei.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            GL.ClearColor(Color4.DarkGray);

            GL.Viewport(0, 0, this.Width, this.Height);

            Matrix4 perspectiva = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float) this.Width / (float) this.Height, 1, 512);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspectiva);

            camera.SetCamera();
        }

        /// <summary>
        /// Actualizari pe frame, inclusiv gestionarea input-ului si logica de simulare.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            KeyboardState currentKeyboard = Keyboard.GetState();
            MouseState currentMouse = Mouse.GetState();

            if (currentKeyboard[Key.Escape])
            {
                Exit();
            }
            if (currentKeyboard[Key.H] && !previousKeyboard[Key.H])
            {
                DisplayHelp();
            }
            if (currentKeyboard[Key.K] && !previousKeyboard[Key.K])
            {
                axes.ToggleVisibility();
            }
            if (currentKeyboard[Key.V] && !previousKeyboard[Key.V])
            {
                grid.ToggleVisibility();
            }
            if (currentKeyboard[Key.B] && !previousKeyboard[Key.B])
            {
                GL.ClearColor(randomizer.GenerateColor());
            }
            if (currentKeyboard[Key.R] && !previousKeyboard[Key.R])
            {
                GL.ClearColor(Color4.Gray);
                axes.Show();
                grid.Show();
            }

            if (currentKeyboard[Key.W])
            {
                camera.MoveForward();
            }
            if (currentKeyboard[Key.S])
            {
                camera.MoveBackward();
            }
            if (currentKeyboard[Key.A])
            {
                camera.MoveLeft();
            }
            if (currentKeyboard[Key.D])
            {
                camera.MoveRight();
            }
            if (currentKeyboard[Key.Q])
            {
                camera.MoveUp();
            }
            if (currentKeyboard[Key.E])
            {
                camera.MoveDown();
            }

            if (currentMouse[MouseButton.Left] && !previousMouse[MouseButton.Left])
            {
                rainOfObjects.Add(new Objectoid(GRAVITY));
            }
            if (currentMouse[MouseButton.Right] && !previousMouse[MouseButton.Right])
            {
                rainOfObjects.Clear();
            }
            if (currentKeyboard[Key.G] && !previousKeyboard[Key.G])
            {
                GRAVITY = !GRAVITY;
            }

            foreach (Objectoid obj in rainOfObjects)
            {
                obj.UpdatePosition(GRAVITY);
            }

            previousKeyboard = currentKeyboard;
            previousMouse = currentMouse;
        }

        /// <summary>
        /// Randeaza scena pe frame.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            grid.Draw();
            axes.Draw();

            foreach (Objectoid obj in rainOfObjects)
            {
                obj.Draw();
            }

            SwapBuffers();
        }

        private void DisplayHelp()
        {
            Console.WriteLine("3D Falling Objects Simulation Controls:");
            Console.WriteLine("H - Meniu");
            Console.WriteLine("ESC - Exit");
            Console.WriteLine("K - Toggle Axes Visibility");
            Console.WriteLine("V - Toggle Grid Visibility");
            Console.WriteLine("B - Change Background Color");
            Console.WriteLine("R - Reset Initial Settings");
            Console.WriteLine("W,A,S,D / Q,E - Move Camera");
            Console.WriteLine("Left Mouse Button - Add Falling Object");
            Console.WriteLine("Right Mouse Button - Clear All Falling Objects");
            Console.WriteLine("G - Toggle Gravity for Objects");
        }
    }
}
