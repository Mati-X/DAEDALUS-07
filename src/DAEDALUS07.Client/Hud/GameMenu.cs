using SadConsole;
using SadRogue.Primitives;

namespace DAEDALUS07.Client.Hud;

public class GameMenu : IHudMenu
{
    public void Render(ICellSurface surface)
    {
        surface.Print(2, 0, " [CYBERDECK] ", Color.Yellow);
    }
}