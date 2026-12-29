using SadConsole.Input;

namespace DAEDALUS07.Client.Input;

public class KeyBindings
{
    private Dictionary<GameAction, List<Keys>> _actions = new()
    {
        [GameAction.MoveUp] = [Keys.W,Keys.Up],
        [GameAction.MoveDown] = [Keys.S,Keys.Down],
        [GameAction.MoveRight] = [Keys.D,Keys.Right],
        [GameAction.MoveLeft] = [Keys.A,Keys.Left],
        [GameAction.Pause] = [Keys.Escape],
        [GameAction.Dash] =  [Keys.Space],
    };

    public bool IsActionDown(GameAction action, Keyboard keyboard)
    {
        return _actions[action].Any(key => keyboard.IsKeyDown(key));
    }
    public bool IsActionPressed(GameAction action, Keyboard keyboard)
    {
        return _actions[action].Any(key => keyboard.IsKeyPressed(key));
    }
    public IReadOnlyList<Keys> GetKeys(GameAction action)
    {
        return _actions[action].AsReadOnly();
    }
    public void SetKey(GameAction action, int index, Keys key)
    {
        _actions[action][index] = key;
    }
}