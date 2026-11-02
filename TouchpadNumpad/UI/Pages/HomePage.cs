using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TouchpadNumpad.UI.Controls;

namespace TouchpadNumpad.UI.Pages
{
    public partial class HomePage : UserControl
    {
        public HomePage()
        {
            InitializeComponent();

            NumpadIllustration illustration = new();

            illustration.Dock = DockStyle.Fill;

            navigationCardCustomize.ContentPanel.Controls.Add(illustration);
        }
    }
}
