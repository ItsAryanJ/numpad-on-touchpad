namespace TouchpadNumpad.UI.Pages
{
    partial class HomePage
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
            tblMain = new TableLayoutPanel();
            lblTitle = new Label();
            pnlToggle = new Panel();
            pnlProfile = new Panel();
            navigationCardCustomize = new TouchpadNumpad.UI.Controls.NavigationCard();
            navigationCardSettings = new TouchpadNumpad.UI.Controls.NavigationCard();
            tblMain.SuspendLayout();
            SuspendLayout();
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(lblTitle, 0, 0);
            tblMain.Controls.Add(pnlToggle, 0, 1);
            tblMain.Controls.Add(pnlProfile, 0, 2);
            tblMain.Controls.Add(navigationCardCustomize, 0, 3);
            tblMain.Controls.Add(navigationCardSettings, 0, 4);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(24, 24);
            tblMain.Name = "tblMain";
            tblMain.Padding = new Padding(24);
            tblMain.RowCount = 6;
            tblMain.RowStyles.Add(new RowStyle());
            tblMain.RowStyles.Add(new RowStyle());
            tblMain.RowStyles.Add(new RowStyle());
            tblMain.RowStyles.Add(new RowStyle());
            tblMain.RowStyles.Add(new RowStyle());
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(382, 652);
            tblMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(24, 24);
            lblTitle.Margin = new Padding(0, 0, 0, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Touchpad Numpad";
            // 
            // pnlToggle
            // 
            pnlToggle.Dock = DockStyle.Top;
            pnlToggle.Location = new Point(27, 92);
            pnlToggle.Name = "pnlToggle";
            pnlToggle.Size = new Size(328, 56);
            pnlToggle.TabIndex = 1;
            // 
            // pnlProfile
            // 
            pnlProfile.Dock = DockStyle.Top;
            pnlProfile.Location = new Point(27, 154);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(328, 72);
            pnlProfile.TabIndex = 2;
            // 
            // navigationCardCustomize
            // 
            navigationCardCustomize.ArrowGlyph = "";
            navigationCardCustomize.Dock = DockStyle.Fill;
            navigationCardCustomize.Location = new Point(24, 245);
            navigationCardCustomize.Margin = new Padding(0, 16, 0, 0);
            navigationCardCustomize.Name = "navigationCardCustomize";
            navigationCardCustomize.ShowContent = true;
            navigationCardCustomize.Size = new Size(334, 220);
            navigationCardCustomize.Subtitle = "Edit your touchpad layout";
            navigationCardCustomize.TabIndex = 3;
            navigationCardCustomize.Text = "Customize Grid";
            // 
            // navigationCardSettings
            // 
            navigationCardSettings.ArrowGlyph = "";
            navigationCardSettings.Dock = DockStyle.Fill;
            navigationCardSettings.Location = new Point(24, 481);
            navigationCardSettings.Margin = new Padding(0, 16, 0, 0);
            navigationCardSettings.Name = "navigationCardSettings";
            navigationCardSettings.Size = new Size(334, 90);
            navigationCardSettings.Subtitle = "Shortcuts & Profiles";
            navigationCardSettings.TabIndex = 4;
            navigationCardSettings.Text = "Settings";
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(tblMain);
            Name = "HomePage";
            Padding = new Padding(24);
            Size = new Size(430, 700);
            tblMain.ResumeLayout(false);
            tblMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private Label lblTitle;
        private Panel pnlToggle;
        private Panel pnlProfile;
        private Controls.NavigationCard navigationCardCustomize;
        private Controls.NavigationCard navigationCardSettings;
    }
}
