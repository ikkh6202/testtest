using System;
using System.Drawing;
using System.Windows.Forms;

namespace StereoBalanceApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TrackBar trackLeft;
        private TrackBar trackRight;
        private TrackBar trackMaster;

        private Label lblLeft;
        private Label lblRight;
        private Label lblLeftValue;
        private Label lblRightValue;
        private Label lblMaster;
        private Label lblMasterValue;
        private Label lblOutput;
        private Label lblStatus;

        private ComboBox comboOutput;

        private Panel panelMain;
        private Panel panelStereo;
        private Panel panelMaster;

        private TableLayoutPanel stereoLayout;
        private TableLayoutPanel masterLayout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ================= THEME =================
            Color bgMain = Color.FromArgb(28, 28, 28);
            Color bgPanel = Color.FromArgb(45, 45, 48);
            Color accent = Color.FromArgb(0, 122, 204);
            Color text = Color.White;

            // ================= FORM =================
            this.Text = "북북판판";
            this.ClientSize = new Size(720, 460);
            this.MinimumSize = new Size(640, 420);
            this.BackColor = bgMain;
            this.ForeColor = text;
            this.Font = new Font("Segoe UI", 9F);
            this.DoubleBuffered = true;

            // ================= MAIN =================
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                BackColor = bgMain
            };

            // ================= STEREO =================
            panelStereo = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                BackColor = bgPanel
            };

            stereoLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };

            stereoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            stereoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            stereoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            stereoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            stereoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

            // ================= LEFT =================
            lblLeft = CreateHeader("LEFT");
            trackLeft = CreateVerticalTrack();
            lblLeftValue = CreateValue("100%");

            // ================= RIGHT =================
            lblRight = CreateHeader("RIGHT");
            trackRight = CreateVerticalTrack();
            lblRightValue = CreateValue("100%");

            stereoLayout.Controls.Add(lblLeft, 0, 0);
            stereoLayout.Controls.Add(lblRight, 1, 0);
            stereoLayout.Controls.Add(trackLeft, 0, 1);
            stereoLayout.Controls.Add(trackRight, 1, 1);
            stereoLayout.Controls.Add(lblLeftValue, 0, 2);
            stereoLayout.Controls.Add(lblRightValue, 1, 2);

            panelStereo.Controls.Add(stereoLayout);

            // ================= MASTER =================
            panelMaster = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 170,
                Padding = new Padding(16),
                BackColor = bgPanel
            };

            masterLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3
            };

            masterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            masterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60));
            masterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));

            masterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            masterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            masterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            lblMaster = new Label
            {
                Text = "MASTER VOLUME",
                ForeColor = accent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            lblMasterValue = new Label
            {
                Text = "100%",
                ForeColor = accent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            trackMaster = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 100,
                TickStyle = TickStyle.None,
                Dock = DockStyle.Fill
            };

            lblOutput = new Label
            {
                Text = "Output Device",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            comboOutput = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = text
            };

            lblStatus = new Label
            {
                Text = "Ready",
                Dock = DockStyle.Fill,
                ForeColor = Color.LightGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // MASTER ADD
            masterLayout.Controls.Add(lblMaster, 0, 0);
            masterLayout.Controls.Add(lblMasterValue, 1, 0);
            masterLayout.SetColumnSpan(lblMaster, 2);

            masterLayout.Controls.Add(trackMaster, 0, 1);
            masterLayout.SetColumnSpan(trackMaster, 3);

            masterLayout.Controls.Add(lblOutput, 0, 2);
            masterLayout.Controls.Add(comboOutput, 2, 2);
            masterLayout.Controls.Add(lblStatus, 1, 2);

            panelMaster.Controls.Add(masterLayout);

            // ================= EVENTS =================
            trackLeft.Scroll += (s, e) => lblLeftValue.Text = $"{trackLeft.Value}%";
            trackRight.Scroll += (s, e) => lblRightValue.Text = $"{trackRight.Value}%";
            trackMaster.Scroll += (s, e) => lblMasterValue.Text = $"{trackMaster.Value}%";

            // ================= ADD =================
            panelMain.Controls.Add(panelStereo);
            panelMain.Controls.Add(panelMaster);
            this.Controls.Add(panelMain);
        }

        // ============== HELPERS ==============
        private TrackBar CreateVerticalTrack()
        {
            return new TrackBar
            {
                Minimum = 0,
                Maximum = 200,
                Value = 100,
                Orientation = Orientation.Vertical,
                TickStyle = TickStyle.None,
                Dock = DockStyle.Fill
            };
        }

        private Label CreateHeader(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gainsboro
            };
        }

        private Label CreateValue(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }
    }
}
