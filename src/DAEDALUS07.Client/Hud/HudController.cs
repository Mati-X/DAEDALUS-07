using SadConsole;
using SadRogue.Primitives;

namespace DAEDALUS07.Client.Hud;

public class HudController : SadConsole.Console
{
    private IHudMenu? _currentMenu;
    private IHudMenu? _lastMenu;
    public bool IsPaused => _currentMenu is PauseMenu;
    public HudController(int width, int height, IFont font) : base(width, height)
    {
        Position = new Point(57, 0);
        Font = font;
        SetMenu(new GameMenu());
    }   
    
    public void SetMenu(IHudMenu menu)
    {
        _currentMenu = menu;
        Surface.Clear();
        Surface.DrawBox(new Rectangle(0, 0, Width, Height), ShapeParameters.CreateStyledBox(
            ICellSurface.ConnectedLineThin,
            new ColoredGlyph(Color.DarkSlateGray, Color.Black)
            ));
        menu.Render(Surface);
        IsDirty = true;
    }

    public void ToggleMenu()
    {
        if (_currentMenu is not PauseMenu)
        {
            _lastMenu = _currentMenu;
            SetMenu(new PauseMenu());
        }
        else
        {
            SetMenu(_lastMenu ?? new GameMenu());
        }
    }
    public override void Update(TimeSpan delta)
    {
        if (GameHost.Instance.Keyboard.IsKeyPressed(SadConsole.Input.Keys.Escape))
        {
            ToggleMenu();
        }
        base.Update(delta);
    }
    
}