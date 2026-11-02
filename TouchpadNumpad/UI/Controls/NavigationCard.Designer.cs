namespace TouchpadNumpad.UI.Controls
{
    partial class NavigationCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            tblHeader = new TableLayoutPanel();
            tblText = new TableLayoutPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblIcon = new Label();
            lblArrow = new Label();
            pnlDivider = new Panel();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            tblHeader.SuspendLayout();
            tblText.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(tblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(382, 78);
            pnlHeader.TabIndex = 0;
            // 
            // tblHeader
            // 
            tblHeader.ColumnCount = 3;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
            tblHeader.Controls.Add(tblText, 1, 0);
            tblHeader.Controls.Add(lblIcon, 0, 0);
            tblHeader.Controls.Add(lblArrow, 2, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(0, 0);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.Padding = new Padding(16, 8, 16, 8);
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblHeader.Size = new Size(382, 78);
            tblHeader.TabIndex = 0;
            // 
            // tblText
            // 
            tblText.ColumnCount = 1;
            tblText.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblText.Controls.Add(lblTitle, 0, 0);
            tblText.Controls.Add(lblSubtitle, 0, 1);
            tblText.Dock = DockStyle.Fill;
            tblText.Location = new Point(55, 11);
            tblText.Name = "tblText";
            tblText.RowCount = 2;
            tblText.RowStyles.Add(new RowStyle());
            tblText.RowStyles.Add(new RowStyle());
            tblText.Size = new Size(290, 56);
            tblText.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Bottom;
            lblTitle.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(284, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TITLE";
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(3, 23);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(284, 47);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "SUBTITLE";
            // 
            // lblIcon
            // 
            lblIcon.AutoSize = true;
            lblIcon.Dock = DockStyle.Fill;
            lblIcon.Font = new Font("Segoe Fluent Icons", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIcon.Location = new Point(16, 8);
            lblIcon.Margin = new Padding(0, 0, 8, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(28, 62);
            lblIcon.TabIndex = 1;
            lblIcon.Text = "ICON";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblArrow
            // 
            lblArrow.AutoSize = true;
            lblArrow.Dock = DockStyle.Fill;
            lblArrow.Font = new Font("Segoe Fluent Icons", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArrow.Location = new Point(351, 8);
            lblArrow.Name = "lblArrow";
            lblArrow.Size = new Size(12, 62);
            lblArrow.TabIndex = 2;
            lblArrow.Text = "Arrow";
            lblArrow.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.Silver;
            pnlDivider.Location = new Point(3, 6);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(382, 1);
            pnlDivider.TabIndex = 1;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlDivider);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 78);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(382, 142);
            pnlContent.TabIndex = 2;
            // 
            // NavigationCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(0);
            Name = "NavigationCard";
            Size = new Size(382, 220);
            pnlHeader.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
            tblText.ResumeLayout(false);
            tblText.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlDivider;
        private Panel pnlContent;
        private TableLayoutPanel tblHeader;
        private TableLayoutPanel tblText;
        private Label lblTitle;
        private Label lblIcon;
        private Label lblSubtitle;
        private Label lblArrow;
    }
}
