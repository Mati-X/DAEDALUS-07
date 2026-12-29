using SadConsole;
using SadConsole.Configuration;

Settings.WindowTitle = "DAEDALUS-07 - ROOM STUDIO [HOT-RELOAD]";
Settings.AllowWindowResize = true;
Settings.ResizeMode = Settings.WindowResizeOptions.Fit;

Builder configuration = new Builder()
    .SetWindowSizeInCells(120, 50)
    .OnStart(Startup);

Game.Create(configuration);
Game.Instance.Run();
Game.Instance.Dispose();

void Startup(object? sender, GameHost host)
{
    var customFont = host.LoadFont("Fonts/IBM16x16.font");
    var font8x8 = host.LoadFont("Fonts/IBM8x8.font");
    GameHost.Instance.DefaultFont = font8x8;

    string rootDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
    string previewFilePath = Path.Combine(rootDir, "preview_room.txt");

    if (!File.Exists(previewFilePath))
    {
        previewFilePath = Path.Combine(Directory.GetCurrentDirectory(), "preview_room.txt");
    }

    var root = new ScreenObject();
    var studio = new RoomStudioSurface(120, 50, previewFilePath, font8x8, customFont);
    root.Children.Add(studio);
    Game.Instance.Screen = root;
}