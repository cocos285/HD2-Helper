namespace HD2_Helper;

internal static class HotkeyPolicy
{
    internal static uint NormalizeKeypad(uint key, uint scanCode, uint flags)
    {
        // Extended navigation keys are dedicated Home/End/arrows, not the keypad.
        if ((flags & 1) != 0) return key;
        return scanCode switch
        {
            0x52 => 0x60, 0x4F => 0x61, 0x50 => 0x62, 0x51 => 0x63,
            0x4B => 0x64, 0x4C => 0x65, 0x4D => 0x66, 0x47 => 0x67,
            0x48 => 0x68, 0x49 => 0x69, 0x53 => 0x6E,
            _ => key
        };
    }

    internal static string?[] MergeSlots(bool automatic, string?[] manual, string?[] detected)
    {
        var slots = (string?[])manual.Clone();
        if (automatic) Array.Copy(detected, slots, 4);
        return slots;
    }
}
