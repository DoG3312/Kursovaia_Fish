using UnityEngine;
using System;
using System.Runtime.InteropServices;
using System.Threading;

public class test : MonoBehaviour
{

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT
    {
        public int type;
        public InputUnion u;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct InputUnion
    {
        [FieldOffset(0)]
        public MOUSEINPUT mi;
        [FieldOffset(0)]
        public KEYBDINPUT ki;
        [FieldOffset(0)]
        public HARDWAREINPUT hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public int mouseData;
        public int dwFlags;
        public int time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public int dwFlags;
        public int time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct HARDWAREINPUT
    {
        public int uMsg;
        public short wParamL;
        public short wParamH;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X;
        public int Y;
    }
    const int INPUT_MOUSE = 0;
    const int INPUT_KEYBOARD = 1;
    const int INPUT_HARDWARE = 2;

    const int MOUSEEVENTF_MOVE = 0x0001;
    const int MOUSEEVENTF_LEFTDOWN = 0x0002;
    const int MOUSEEVENTF_RIGHTDOWN = 0x0008; 
    const int MOUSEEVENTF_RIGHTUP = 0x0010; 
    const int MOUSEEVENTF_LEFTUP = 0x0004;
    const int MOUSEEVENTF_ABSOLUTE = 0x8000;

    // ����� ��� ��������� ������� ������� ����
    public static (int x, int y) GetMousePosition()
    {
        POINT point;
        GetCursorPos(out point);
        return (point.X, point.Y);
    }


    // ����� ��� ����������� ���� �� �������� ����������
    public static void MoveMouse(int x, int y)
    {
        INPUT input = new INPUT();
        input.type = INPUT_MOUSE;
        input.u.mi.dx = x;
        input.u.mi.dy = y;
        input.u.mi.dwFlags = MOUSEEVENTF_ABSOLUTE | MOUSEEVENTF_MOVE;
        input.u.mi.mouseData = 0;
        input.u.mi.dwExtraInfo = IntPtr.Zero;
        input.u.mi.time = 0;

        SendInput(1, new INPUT[] { input }, Marshal.SizeOf(input));
    }


    // ����� ��� �������� ������� ������ ����
    public static void MouseClick(int x, int y, bool isLeft)
    {
        MoveMouse(x, y);

        INPUT inputDown = new INPUT();
        inputDown.type = INPUT_MOUSE;
        inputDown.u.mi.dx = x;
        inputDown.u.mi.dy = y;
        inputDown.u.mi.dwFlags = MOUSEEVENTF_ABSOLUTE | (isLeft ? MOUSEEVENTF_LEFTDOWN : MOUSEEVENTF_RIGHTDOWN);
        inputDown.u.mi.mouseData = 0;
        inputDown.u.mi.dwExtraInfo = IntPtr.Zero;
        inputDown.u.mi.time = 0;
        SendInput(1, new INPUT[] { inputDown }, Marshal.SizeOf(inputDown));
        Thread.Sleep(50);

        INPUT inputUp = new INPUT();
        inputUp.type = INPUT_MOUSE;
        inputUp.u.mi.dx = x;
        inputUp.u.mi.dy = y;
        inputUp.u.mi.dwFlags = MOUSEEVENTF_ABSOLUTE | (isLeft ? MOUSEEVENTF_LEFTUP : MOUSEEVENTF_RIGHTUP);
        inputUp.u.mi.mouseData = 0;
        inputUp.u.mi.dwExtraInfo = IntPtr.Zero;
        inputUp.u.mi.time = 0;
        SendInput(1, new INPUT[] { inputUp }, Marshal.SizeOf(inputUp));
    }
    // ����� ��� �������� ������� ����� ������ ����
    public static void LeftMouseClick(int x, int y)
    {
        MouseClick(x, y, true);
    }
    // ����� ��� �������� ������� ������ ������ ����
    public static void RightMouseClick(int x, int y)
    {
        MouseClick(x, y, false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            (int x, int y) pos = GetMousePosition();
            Debug.Log($"X = {pos.x}, Y = {pos.y}");
            LeftMouseClick(pos.x + 100, pos.y + 100);
        }
    }

    private void Start()
    {
        Application.runInBackground = true;
    }
}
