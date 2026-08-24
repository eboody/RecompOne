namespace RecompOne.Runtime.Hardware;

/// <summary>
/// Tracks Android key events as a PSX active-low button state. This is a fallback for
/// keyboard-style controllers that Android does not expose to SDL as game controllers.
/// </summary>
public sealed class AndroidKeyState
{
    static readonly Dictionary<string, ushort> Bindings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["DpadUp"] = Controller.Up,
        ["DpadDown"] = Controller.Down,
        ["DpadLeft"] = Controller.Left,
        ["DpadRight"] = Controller.Right,
        ["DpadCenter"] = Controller.Cross,
        ["ButtonA"] = Controller.Cross,
        ["ButtonB"] = Controller.Circle,
        ["ButtonX"] = Controller.Square,
        ["ButtonY"] = Controller.Triangle,
        ["ButtonL1"] = Controller.L1,
        ["ButtonL2"] = Controller.L2,
        ["ButtonR1"] = Controller.R1,
        ["ButtonR2"] = Controller.R2,
        ["ButtonThumbl"] = Controller.L3,
        ["ButtonThumbr"] = Controller.R3,
        ["ButtonStart"] = Controller.Start,
        ["ButtonSelect"] = Controller.Select,

        // Keyboard-mode handhelds commonly use arrows plus these emulator defaults.
        ["ArrowUp"] = Controller.Up,
        ["ArrowDown"] = Controller.Down,
        ["ArrowLeft"] = Controller.Left,
        ["ArrowRight"] = Controller.Right,
        ["Z"] = Controller.Cross,
        ["X"] = Controller.Circle,
        ["A"] = Controller.Square,
        ["S"] = Controller.Triangle,
        ["Q"] = Controller.L1,
        ["W"] = Controller.R1,
        ["E"] = Controller.L2,
        ["R"] = Controller.R2,
        ["Enter"] = Controller.Start,
        ["Space"] = Controller.Select,
    };

    public ushort State { get; private set; } = 0xFFFF;

    public bool Set(string keyName, bool pressed)
    {
        if (!Bindings.TryGetValue(keyName, out ushort bit)) return false;
        State = pressed
            ? unchecked((ushort)(State & ~bit))
            : unchecked((ushort)(State | bit));
        return true;
    }

    public void Reset() => State = 0xFFFF;
}
