using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TouchpadNumpad.UI.Layout
{
    public partial class PageHeader : UserControl
    {
        public PageHeader()
        {
            InitializeComponent();
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DefaultValue("Page Title")]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DefaultValue("Description")]
        public string Subtitle
        {
            get => lblSubtitle.Text;
            set => lblSubtitle.Text = value;
        }
    }
}
