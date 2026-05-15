using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);

    static void Main()
    {
        string myFullName = "Гончаревич Ксения Романовна";
        MessageBox(IntPtr.Zero, myFullName, "Мое ФИО", 0);
    }
}