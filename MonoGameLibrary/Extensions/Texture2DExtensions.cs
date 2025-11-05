using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Extensions;

public static class Texture2DExtensions
{
    public static Vector2 Center(this Texture2D tex)
        => new(tex.Width * 0.5f, tex.Height * 0.5f);
}
