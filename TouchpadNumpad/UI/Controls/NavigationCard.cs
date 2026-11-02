using System;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TouchpadNumpad.UI.Theme;

namespace TouchpadNumpad.UI.Controls
{

    public partial class NavigationCard : UserControl
    {
        #region Constructor

        public NavigationCard()
        {
            InitializeComponent();

            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Padding = new Padding(8);
            Text = "Title";
            Subtitle = "Subtitle";

            IconGlyph = string.Empty;
            ArrowGlyph = FluentIcons.ChevronRight;

            SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);
            ShowContent = false;
        }

        #endregion

        #region Constants

        private const int HeaderHeight = 72;
        private const int ExpandedHeight = 220;

        #endregion

        #region Properties

        private GraphicsPath CreateRoundedRectangle(
        Rectangle rectangle,
        float radius)
        {
            GraphicsPath path = new();

            float diameter = radius * 2;

            path.AddArc(rectangle.X, rectangle.Y,
                diameter, diameter, 180, 90);

            path.AddArc(rectangle.Right - diameter,
                rectangle.Y,
                diameter, diameter, 270, 90);

            path.AddArc(rectangle.Right - diameter,
                rectangle.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(rectangle.X,
                rectangle.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = ClientRectangle;
            rect.Inflate(-1, -1);

            using GraphicsPath path = CreateRoundedRectangle(rect, 10);

            using Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1f);

            using SolidBrush brush = new(Color.White);

            e.Graphics.FillPath(brush, path);

            e.Graphics.DrawPath(pen, path);
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("Title")]
        public override string Text
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("Subtitle")]
        public string Subtitle
        {
            get => lblSubtitle.Text;
            set => lblSubtitle.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string IconGlyph
        {
            get => lblIcon.Text;
            set => lblIcon.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string ArrowGlyph
        {
            get => lblArrow.Text;
            set => lblArrow.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Panel ContentPanel => pnlContent;

        [Browsable(true)]
        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool ShowContent
        {
            get => pnlContent.Visible;
            set
            {
                pnlContent.Visible = value;
                pnlDivider.Visible = value;

                Height = value
                    ? ExpandedHeight
                    : HeaderHeight;
            }
        }

        #endregion
    }
}