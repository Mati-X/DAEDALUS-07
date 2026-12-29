using SadConsole;
using SadRogue.Primitives;

namespace DAEDALUS07.Client.Hud;

public class PauseMenu : IHudMenu
{
    public void Render(ICellSurface surface)
    {
        surface.Print(2, 0, " [PAUSE] ", Color.Yellow);
    }
}