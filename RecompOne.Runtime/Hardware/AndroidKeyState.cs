namespace RecompOne.Runtime.Hardware;

/// <summary>
/// Tracks Android key events as a PSX active-low button state. This is a fallback for
/// keyboard-style controllers that Android does not expose to SDL as game controllers.
/// </summary>
public sealed class AndroidKeyState
{
    static readonly Dictionary<string, ushort> DefaultBindings = new(StringComparer.OrdinalIgnoreCase)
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

        // DirectInput-style Android devices can expose only numbered buttons. This is the
        // conventional SDL order and provides a complete layout before custom remapping.
        ["Button1"] = Controller.Cross,
        ["Button2"] = Controller.Circle,
        ["Button3"] = Controller.Square,
        ["Button4"] = Controller.Triangle,
        ["Button5"] = Controller.L1,
        ["Button6"] = Controller.R1,
        ["Button7"] = Controller.L2,
        ["Button8"] = Controller.R2,
        ["Button9"] = Controller.Select,
        ["Button10"] = Controller.Start,
        ["Button11"] = Controller.L3,
        ["Button12"] = Controller.R3,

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

    static readonly Dictionary<ushort, string> PreferredDefaults = new()
    {
        [Controller.Up] = "DpadUp",
        [Controller.Right] = "DpadRight",
        [Controller.Down] = "DpadDown",
        [Controller.Left] = "DpadLeft",
        [Controller.Cross] = "ButtonA",
        [Controller.Circle] = "ButtonB",
        [Controller.Square] = "ButtonX",
        [Controller.Triangle] = "ButtonY",
        [Controller.L1] = "ButtonL1",
        [Controller.R1] = "ButtonR1",
        [Controller.L2] = "ButtonL2",
        [Controller.R2] = "ButtonR2",
        [Controller.Select] = "ButtonSelect",
        [Controller.Start] = "ButtonStart",
        [Controller.L3] = "ButtonThumbl",
        [Controller.R3] = "ButtonThumbr",
    };

    readonly Dictionary<string, ushort> _customBindings = new(StringComparer.OrdinalIgnoreCase);
    ushort _keyState = 0xFFFF;
    ushort _axisState = 0xFFFF;

    public ushort State => (ushort)(_keyState & _axisState);

    public bool Set(string keyName, bool pressed)
    {
        if (!_customBindings.TryGetValue(keyName, out ushort bit)
            && !DefaultBindings.TryGetValue(keyName, out bit))
            return false;

        _keyState = pressed
            ? unchecked((ushort)(_keyState & ~bit))
            : unchecked((ushort)(_keyState | bit));
        return true;
    }

    public void SetDirectionalAxes(float horizontal, float vertical)
    {
        const float threshold = 0.5f;
        ushort state = 0xFFFF;
        if (horizontal <= -threshold) state = (ushort)(state & ~Controller.Left);
        if (horizontal >= threshold) state = (ushort)(state & ~Controller.Right);
        if (vertical <= -threshold) state = (ushort)(state & ~Controller.Up);
        if (vertical >= threshold) state = (ushort)(state & ~Controller.Down);
        _axisState = state;
    }

    public void Bind(string keyName, ushort button)
    {
        if (string.IsNullOrWhiteSpace(keyName) || button == 0) return;

        foreach (string key in _customBindings
                     .Where(pair => pair.Value == button
                                 || pair.Key.Equals(keyName, StringComparison.OrdinalIgnoreCase))
                     .Select(pair => pair.Key)
                     .ToArray())
            _customBindings.Remove(key);

        _customBindings[keyName] = button;
        Reset();
    }

    public string BindingFor(ushort button)
    {
        string? custom = _customBindings.FirstOrDefault(pair => pair.Value == button).Key;
        if (!string.IsNullOrEmpty(custom)) return custom;
        return PreferredDefaults.TryGetValue(button, out string? key) ? key : "Unassigned";
    }

    public string SerializeBindings() => string.Join(";", _customBindings
        .OrderBy(pair => pair.Value)
        .ThenBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
        .Select(pair => $"{pair.Value}={pair.Key}"));

    public void LoadBindings(string? serialized)
    {
        _customBindings.Clear();
        if (!string.IsNullOrWhiteSpace(serialized))
        {
            foreach (string entry in serialized.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                int separator = entry.IndexOf('=');
                if (separator <= 0
                    || !ushort.TryParse(entry[..separator], out ushort button)
                    || button == 0)
                    continue;

                string key = entry[(separator + 1)..];
                if (!string.IsNullOrWhiteSpace(key)) Bind(key, button);
            }
        }
        Reset();
    }

    public void ClearBindings()
    {
        _customBindings.Clear();
        Reset();
    }

    public void Reset()
    {
        _keyState = 0xFFFF;
        _axisState = 0xFFFF;
    }
}
