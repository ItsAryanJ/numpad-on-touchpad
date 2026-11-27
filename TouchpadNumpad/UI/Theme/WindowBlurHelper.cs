using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TouchpadNumpad.UI.Theme;

public static class WindowBlurHelper
{
    [DllImport("dwmapi.dll")]
    public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

    [StructLayout(LayoutKind.Sequential)]
    public struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    [DllImport("dwmapi.dll")]
    public static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

    [DllImport("user32.dll")]
    public static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

    [StructLayout(LayoutKind.Sequential)]
    public struct AccentPolicy
    {
        public int AccentState;
        public int AccentFlags;
        public int GradientColor; // AABBGGRR
        public int AnimationId;
    }

    public enum AccentState
    {
        ACCENT_DISABLED = 0,
        ACCENT_ENABLE_GRADIENT = 1,
        ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
        ACCENT_ENABLE_BLURBEHIND = 3,
        ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
        ACCENT_ENABLE_HOSTBACKDROP = 5
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    public const int DWMWA_BORDER_COLOR = 34;
    public const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

    public const int DWMWCP_ROUND = 2;
    public const int DWMSBT_TRANSIENTWINDOW = 3; // Acrylic

    public static bool ApplyAcrylicBackdrop(IntPtr handle, Color tintColor)
    {
        IntPtr policyPtr = IntPtr.Zero;
        try
        {
            // 1. Windows 11 DWM Rounded corners (build 22000+)
            if (Environment.OSVersion.Version.Build >= 22000)
            {
                int round = DWMWCP_ROUND;
                DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));

                // 2. Windows 11 DWM Acrylic Backdrop (build 22621+)
                if (Environment.OSVersion.Version.Build >= 22621)
                {
                    int backdrop = DWMSBT_TRANSIENTWINDOW;
                    DwmSetWindowAttribute(handle, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
                }
            }

            // 3. Extend DWM frame into entire client area
            var margins = new MARGINS { cxLeftWidth = -1, cxRightWidth = -1, cyTopHeight = -1, cyBottomHeight = -1 };
            int frameResult = DwmExtendFrameIntoClientArea(handle, ref margins);

            // 4. SetWindowCompositionAttribute with Acrylic blur behind (compatible with Win10 and Win11)
            int alpha = tintColor.A;
            int r = tintColor.R;
            int g = tintColor.G;
            int b = tintColor.B;
            int gradientColor = (alpha << 24) | (b << 16) | (g << 8) | r;

            var policy = new AccentPolicy
            {
                AccentState = (int)AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND,
                AccentFlags = 2,
                GradientColor = gradientColor
            };

            int size = Marshal.SizeOf(policy);
            policyPtr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(policy, policyPtr, false);

            var data = new WindowCompositionAttributeData
            {
                Attribute = 19, // WCA_ACCENT_POLICY
                Data = policyPtr,
                SizeOfData = size
            };

            int compositionResult = SetWindowCompositionAttribute(handle, ref data);
            return frameResult == 0 && compositionResult != 0;
        }
        catch (Exception ex)
        {
            Program.DiagLog($"WindowBlurHelper.ApplyAcrylicBackdrop error: {ex.Message}");
            return false;
        }
        finally
        {
            if (policyPtr != IntPtr.Zero)
                Marshal.FreeHGlobal(policyPtr);
        }
    }
}

