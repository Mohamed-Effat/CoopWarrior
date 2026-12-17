using System.Runtime.InteropServices;

namespace CoopWarrior.Core;

/// <summary>Keeps bound mouse buttons from reaching the game, and reports them as held to the engine.</summary>
/// <remarks>
/// A low-level mouse hook on its own thread removes the button messages and the async key state of a
/// swallowed click. Programs that read Raw Input still see it: on the dev PC a Raw Input reader got a click
/// the hook had removed.
/// </remarks>
sealed unsafe partial class MouseButtonBlock : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    struct HookData
    {
        public int X, Y;
        public uint MouseData, Flags, Time;
        public IntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Msg
    {
        public IntPtr Hwnd;
        public uint Message;
        public IntPtr WParam, LParam;
        public uint Time;
        public int X, Y;
    }

    delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetWindowsHookEx(int id, HookProc proc, IntPtr module, uint threadId);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool UnhookWindowsHookEx(IntPtr hook);

    [LibraryImport("user32.dll")]
    private static partial IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll", EntryPoint = "GetMessageW")]
    private static partial int GetMessage(out Msg msg, IntPtr hwnd, uint min, uint max);

    [LibraryImport("user32.dll", EntryPoint = "PostThreadMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostThreadMessage(uint threadId, uint msg, IntPtr wParam, IntPtr lParam);

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr GetModuleHandle(string? name);

    [LibraryImport("kernel32.dll")]
    private static partial uint GetCurrentThreadId();

    const int WH_MOUSE_LL = 14;
    const uint WM_QUIT = 0x0012;

    readonly HookProc proc;
    readonly Thread thread;
    readonly ManualResetEventSlim started = new();
    uint threadId;
    volatile bool blocking;
    volatile int bound;
    volatile int held;
    int swallowed;

    /// <summary>False when Windows refused the hook; clicks then reach the game as before.</summary>
    public bool Available { get; private set; }

    public MouseButtonBlock()
    {
        proc = Hook;
        thread = new Thread(Run) { IsBackground = true, Name = "CoopWarriorMouseBlock" };
        thread.Start();
        started.Wait(1000);
    }

    /// <summary>Sets whether to swallow clicks now, and which buttons, as a set of virtual-key codes.</summary>
    public void Set(bool block, IEnumerable<int> mouseKeys)
    {
        int mask = 0;
        foreach (int vk in mouseKeys) mask |= Bit(vk);
        bound = mask;
        blocking = block;
    }

    /// <summary>Whether a swallowed mouse button is held. Swallowed buttons do not show in GetAsyncKeyState.</summary>
    public bool Held(int vk) => (held & Bit(vk)) != 0;

    static int Bit(int vk) => vk switch { 1 => 1, 2 => 2, 4 => 4, 5 => 8, 6 => 16, _ => 0 };

    void Run()
    {
        threadId = GetCurrentThreadId();
        IntPtr hook = SetWindowsHookEx(WH_MOUSE_LL, proc, GetModuleHandle(null), 0);
        Available = hook != IntPtr.Zero;
        started.Set();
        if (!Available) return;
        // Windows calls the hook from inside GetMessage, so this thread does nothing but wait in it.
        while (GetMessage(out Msg msg, IntPtr.Zero, 0, 0) > 0) { }
        UnhookWindowsHookEx(hook);
    }

    IntPtr Hook(int code, IntPtr wParam, IntPtr lParam)
    {
        if (!blocking) held = 0;
        if (code >= 0)
        {
            int bit = ButtonBit((uint)wParam, ((HookData*)lParam)->MouseData, out bool down);
            if (bit != 0)
            {
                if (down && blocking && (bound & bit) != 0)
                {
                    swallowed |= bit;
                    held |= bit;
                    return 1;
                }
                // A release is swallowed exactly when its press was, so the game never sees half a click.
                if (!down && (swallowed & bit) != 0)
                {
                    swallowed &= ~bit;
                    held &= ~bit;
                    return 1;
                }
            }
        }
        return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
    }

    static int ButtonBit(uint message, uint mouseData, out bool down)
    {
        down = message is 0x0201 or 0x0204 or 0x0207 or 0x020B;
        return message switch
        {
            0x0201 or 0x0202 => 1,
            0x0204 or 0x0205 => 2,
            0x0207 or 0x0208 => 4,
            0x020B or 0x020C => (mouseData >> 16) == 1 ? 8 : 16,
            _ => 0,
        };
    }

    public void Dispose()
    {
        blocking = false;
        if (threadId != 0) PostThreadMessage(threadId, WM_QUIT, IntPtr.Zero, IntPtr.Zero);
        thread.Join(1000);
        started.Dispose();
    }
}
