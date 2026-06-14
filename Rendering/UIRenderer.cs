using Silk.NET.SDL;

namespace TheAdventure.Rendering;

// AI-generated
public static class UIRenderer
{
    public static unsafe void DrawFramedBox(Sdl sdl, Renderer* renderer, int x, int y, int width, int height, 
                                            byte r, byte g, byte b, string title = "")
    {
        // Background - semi dark grey
        sdl.SetRenderDrawColor(renderer, 25, 25, 35, 255);
        var bg = new Silk.NET.Maths.Rectangle<int>(x, y, width, height);
        sdl.RenderFillRect(renderer, ref bg);

        // Border - Thicker by drawing 3 times
        sdl.SetRenderDrawColor(renderer, r, g, b, 255);
        for(int i = 0; i < 3; i++)
        {
            var border = new Silk.NET.Maths.Rectangle<int>(x - i, y - i, width + (i*2), height + (i*2));
            sdl.RenderDrawRect(renderer, ref border);
        }

        // Inner highlight
        sdl.SetRenderDrawColor(renderer, (byte)(r/2), (byte)(g/2), (byte)(b/2), 255);
        var innerBorder = new Silk.NET.Maths.Rectangle<int>(x + 2, y + 2, width - 4, height - 4);
        sdl.RenderDrawRect(renderer, ref innerBorder);

        // Title
        if (!string.IsNullOrEmpty(title))
        {
            // Title background
            sdl.SetRenderDrawColor(renderer, r, g, b, 255);
            var titleBg = new Silk.NET.Maths.Rectangle<int>(x, y, width, 30);
            sdl.RenderFillRect(renderer, ref titleBg);

            sdl.SetRenderDrawColor(renderer, 10, 10, 15, 255);
            BitmapFont.DrawText(sdl, renderer, title, x + 10, y + 8, 2);
        }
    }
}
// end AI-generated
