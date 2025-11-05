using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Extensions;

public static class GameWindowExtensions
{
    public static Vector2 Center(this GameWindow gameWindow)
        => new(gameWindow.ClientBounds.Width * 0.5f, gameWindow.ClientBounds.Height * 0.5f);
}