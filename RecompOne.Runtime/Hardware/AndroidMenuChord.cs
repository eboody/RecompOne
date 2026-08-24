namespace RecompOne.Runtime.Hardware;

/// <summary>
/// Detects the deliberate Select+Start controller chord used by Android hosts to open
/// their native settings menu. The chord fires once and must be fully released before
/// it can fire again.
/// </summary>
public sealed class AndroidMenuChord
{
    bool _latched;

    public bool IsHeld { get; private set; }

    public bool Update(ushort activeLowState)
    {
        IsHeld = (activeLowState & (Controller.Select | Controller.Start)) == 0;
        if (!IsHeld)
        {
            _latched = false;
            return false;
        }

        if (_latched) return false;
        _latched = true;
        return true;
    }
}
