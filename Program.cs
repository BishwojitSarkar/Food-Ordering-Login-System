using System;
using System.Windows.Forms;

namespace Lab09
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new LoginForm());
        }
    }

    // Small helper so every form creates controls the same way
    static class Ui
    {
        public static T Add<T>(Form form, string text, int x, int y, int width) where T : Control, new()
        {
            T control = new T();
            control.Text = text;
            control.SetBounds(x, y, width, 28);
            form.Controls.Add(control);
            return control;
        }

        public static void Setup(Form form, string title, int width, int height)
        {
            form.Text = title;
            form.ClientSize = new System.Drawing.Size(width, height);
            form.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
