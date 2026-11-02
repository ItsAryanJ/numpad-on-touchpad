using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TouchpadNumpad.UI.Pages;
using System.Windows.Forms;

namespace TouchpadNumpad.UI
{
    public partial class MainFlyout : Form
    {
        public MainFlyout()
        {
            InitializeComponent();

            OpenPage(new HomePage());
        }

        private void OpenPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
        }
    }
}
