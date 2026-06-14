using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure.Systems;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "RogueTris", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 1280, 720,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex != null)
                {
                    throw ex;
                }

                throw new Exception("Failed to create window.");
            }
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
            sdl.RenderSetLogicalSize((Renderer*)renderer, 1280, 720);
        }

        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new Exception("Failed to create renderer.");
        }


        var engine = new GameEngine(sdl);
        var ev = new Event();
        var timer = new Stopwatch();
        timer.Start();

        bool quit = false;
        while (!quit && engine.IsRunning)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                switch (ev.Type)
                {
                    case (uint)EventType.Windowevent:
                        if (ev.Window.Event == (byte)WindowEventID.Close)
                        {
                            quit = true;
                        }
                        break;

                    case (uint)EventType.Keydown:
                        engine.HandleInput((KeyCode)ev.Key.Keysym.Scancode);
                        break;
                }
            }

            double deltaTime = timer.Elapsed.TotalSeconds;
            timer.Restart();
            // bucla principala unde dam call la engine-ul jocului (update la logica + desenare)
            engine.Update(deltaTime);

            unsafe
            {
                engine.Render((Renderer*)renderer);
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
