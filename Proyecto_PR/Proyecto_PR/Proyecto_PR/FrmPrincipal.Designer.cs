using System.Drawing;
using System.Windows.Forms;
using Proyecto_PR.Models;

namespace Proyecto_PR
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private ToolStrip toolStripTools;
        private ToolStripButton toolStripBtnPencil;
        private ToolStripButton toolStripBtnLine;
        private ToolStripButton toolStripBtnRect;
        private ToolStripButton toolStripBtnEllipse;
        private ToolStripButton toolStripBtnTriangle;
        private ToolStripButton toolStripBtnCurve;
        private ToolStripButton toolStripBtnFill;
        private ToolStripButton toolStripBtnSelect;
        private ToolStripButton toolStripBtnEraser;

        private Panel panelOptions;
        private Button btnLineColor;
        private Button btnFillColor;
        private Label lblColors;
        private Label lblThickness;
        private NumericUpDown numThickness;
        private Button btnClear;
        private Button btnTranslate;
        private Button btnRotate;
        private Button btnScale;
        private Button btnScaleDown;
        private Label lblTransform;
        private Button btnExit;

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem newMenuItem;
        private ToolStripSeparator fileSep1;
        private ToolStripMenuItem saveImageMenuItem;
        private ToolStripMenuItem saveProjectMenuItem;
        private ToolStripMenuItem openProjectMenuItem;
        private ToolStripSeparator fileSep2;
        private ToolStripMenuItem exitMenuItem;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusTool;
        private ToolStripStatusLabel toolStripStatusShapes;

        private ToolStripSeparator sepTools1;
        private ToolStripSeparator sepTools2;

        private TableLayoutPanel tlpOptions;
        private Panel panelColors;
        private FlowLayoutPanel flpPalette;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new MenuStrip();
            this.fileMenu = new ToolStripMenuItem();
            this.newMenuItem = new ToolStripMenuItem();
            this.fileSep1 = new ToolStripSeparator();
            this.saveImageMenuItem = new ToolStripMenuItem();
            this.saveProjectMenuItem = new ToolStripMenuItem();
            this.openProjectMenuItem = new ToolStripMenuItem();
            this.fileSep2 = new ToolStripSeparator();
            this.exitMenuItem = new ToolStripMenuItem();

            this.toolStripTools = new ToolStrip();
            this.toolStripBtnPencil = new ToolStripButton();
            this.toolStripBtnLine = new ToolStripButton();
            this.toolStripBtnRect = new ToolStripButton();
            this.toolStripBtnEllipse = new ToolStripButton();
            this.toolStripBtnTriangle = new ToolStripButton();
            this.toolStripBtnCurve = new ToolStripButton();
            this.sepTools1 = new ToolStripSeparator();
            this.toolStripBtnFill = new ToolStripButton();
            this.toolStripBtnSelect = new ToolStripButton();
            this.toolStripBtnEraser = new ToolStripButton();
            this.sepTools2 = new ToolStripSeparator();

            this.panelOptions = new Panel();
            this.tlpOptions = new TableLayoutPanel();

            this.lblColors = new Label();
            this.btnLineColor = new Button();
            this.btnFillColor = new Button();
            this.lblThickness = new Label();
            this.numThickness = new NumericUpDown();
            this.btnClear = new Button();
            this.lblTransform = new Label();
            this.btnTranslate = new Button();
            this.btnRotate = new Button();
            this.btnScale = new Button();
            this.btnScaleDown = new Button();
            this.btnExit = new Button();

            this.panelColors = new Panel();
            this.flpPalette = new FlowLayoutPanel();

            this.statusStrip = new StatusStrip();
            this.toolStripStatusTool = new ToolStripStatusLabel();
            this.toolStripStatusShapes = new ToolStripStatusLabel();

            this.menuStrip.SuspendLayout();
            this.toolStripTools.SuspendLayout();
            this.panelOptions.SuspendLayout();
            this.tlpOptions.SuspendLayout();
            this.panelColors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.BackColor = Color.FromArgb(235, 235, 235);
            this.menuStrip.Items.AddRange(new ToolStripItem[] { this.fileMenu });
            this.menuStrip.Location = new Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new Padding(6, 3, 0, 3);
            this.menuStrip.Size = new Size(1100, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";

            // fileMenu
            this.fileMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.newMenuItem,
                this.fileSep1,
                this.saveImageMenuItem,
                this.saveProjectMenuItem,
                this.openProjectMenuItem,
                this.fileSep2,
                this.exitMenuItem
            });
            this.fileMenu.Text = "Archivo";

            this.newMenuItem.Text = "Nuevo";
            this.newMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            this.newMenuItem.Click += this.BtnNewProject_Click;

            this.saveImageMenuItem.Text = "Guardar como imagen...";
            this.saveImageMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            this.saveImageMenuItem.Click += this.BtnSaveImage_Click;

            this.saveProjectMenuItem.Text = "Guardar proyecto...";
            this.saveProjectMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            this.saveProjectMenuItem.Click += this.BtnSaveProject_Click;

            this.openProjectMenuItem.Text = "Abrir proyecto...";
            this.openProjectMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
            this.openProjectMenuItem.Click += this.BtnOpenProject_Click;

            this.exitMenuItem.Text = "Salir";
            this.exitMenuItem.Click += this.BtnExit_Click;

            // toolStripTools
            this.toolStripTools.BackColor = Color.FromArgb(233, 233, 233);
            this.toolStripTools.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStripTools.Renderer = new ToolStripProfessionalRenderer(new PaintColorTable());
            this.toolStripTools.Items.AddRange(new ToolStripItem[] {
                this.toolStripBtnPencil,
                this.toolStripBtnLine,
                this.toolStripBtnRect,
                this.toolStripBtnEllipse,
                this.toolStripBtnTriangle,
                this.toolStripBtnCurve,
                this.sepTools1,
                this.toolStripBtnFill,
                this.toolStripBtnSelect,
                this.toolStripBtnEraser,
                this.sepTools2
            });
            this.toolStripTools.Location = new Point(0, 28);
            this.toolStripTools.Name = "toolStripTools";
            this.toolStripTools.Padding = new Padding(6, 2, 1, 2);
            this.toolStripTools.Size = new Size(1100, 38);
            this.toolStripTools.TabIndex = 1;
            this.toolStripTools.Text = "Herramientas";

            void StyleToolButton(ToolStripButton btn, string text)
            {
                btn.Text = text;
                btn.DisplayStyle = ToolStripItemDisplayStyle.Image;
                btn.ImageScaling = ToolStripItemImageScaling.None;
                btn.AutoSize = false;
                btn.Size = new Size(38, 34);
                btn.TextAlign = ContentAlignment.MiddleCenter;
            }

            StyleToolButton(toolStripBtnPencil, "Lápiz");
            StyleToolButton(toolStripBtnLine, "Línea");
            StyleToolButton(toolStripBtnRect, "Rectángulo");
            StyleToolButton(toolStripBtnEllipse, "Elipse");
            StyleToolButton(toolStripBtnTriangle, "Triángulo");
            StyleToolButton(toolStripBtnCurve, "Curva");
            StyleToolButton(toolStripBtnFill, "Relleno");
            StyleToolButton(toolStripBtnSelect, "Seleccionar");
            StyleToolButton(toolStripBtnEraser, "Borrador");

            this.sepTools1.AutoSize = false;
            this.sepTools1.Size = new Size(6, 34);
            this.sepTools2.AutoSize = false;
            this.sepTools2.Size = new Size(6, 34);

            // panelOptions
            this.panelOptions.BackColor = Color.FromArgb(245, 245, 245);
            this.panelOptions.BorderStyle = BorderStyle.None;
            this.panelOptions.Controls.Add(this.tlpOptions);
            this.panelOptions.Dock = DockStyle.Top;
            this.panelOptions.Location = new Point(0, 66);
            this.panelOptions.Name = "panelOptions";
            this.panelOptions.Size = new Size(1100, 42);
            this.panelOptions.TabIndex = 2;

            // tlpOptions
            this.tlpOptions.BackColor = Color.Transparent;
            this.tlpOptions.ColumnCount = 15;
            this.tlpOptions.RowCount = 1;
            this.tlpOptions.Dock = DockStyle.Fill;
            this.tlpOptions.Padding = new Padding(10, 0, 10, 0);

            this.tlpOptions.ColumnStyles.Clear();
            for (int i = 0; i < 15; i++)
                this.tlpOptions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            this.tlpOptions.Controls.Add(this.lblColors, 0, 0);
            this.tlpOptions.Controls.Add(this.btnLineColor, 1, 0);
            this.tlpOptions.Controls.Add(this.btnFillColor, 2, 0);
            this.tlpOptions.Controls.Add(CreateSeparator(), 3, 0);
            this.tlpOptions.Controls.Add(this.lblThickness, 4, 0);
            this.tlpOptions.Controls.Add(this.numThickness, 5, 0);
            this.tlpOptions.Controls.Add(CreateSeparator(), 6, 0);
            this.tlpOptions.Controls.Add(this.btnClear, 7, 0);
            this.tlpOptions.Controls.Add(CreateSeparator(), 8, 0);
            this.tlpOptions.Controls.Add(this.lblTransform, 9, 0);
            this.tlpOptions.Controls.Add(this.btnTranslate, 10, 0);
            this.tlpOptions.Controls.Add(this.btnRotate, 11, 0);
            this.tlpOptions.Controls.Add(this.btnScale, 12, 0);
            this.tlpOptions.Controls.Add(this.btnScaleDown, 13, 0);
            this.tlpOptions.Controls.Add(this.btnExit, 14, 0);

            this.tlpOptions.Location = new Point(0, 0);
            this.tlpOptions.Name = "tlpOptions";
            this.tlpOptions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpOptions.Size = new Size(1100, 42);
            this.tlpOptions.TabIndex = 0;

            // lblColors
            this.lblColors.Text = "Colores";
            this.lblColors.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblColors.ForeColor = Color.FromArgb(64, 64, 64);
            this.lblColors.TextAlign = ContentAlignment.MiddleCenter;
            this.lblColors.AutoSize = true;
            this.lblColors.Anchor = AnchorStyles.None;
            this.lblColors.Margin = new Padding(2, 0, 4, 0);

            // btnLineColor
            this.btnLineColor.BackColor = Color.Black;
            this.btnLineColor.FlatStyle = FlatStyle.Flat;
            this.btnLineColor.FlatAppearance.BorderColor = Color.FromArgb(140, 140, 140);
            this.btnLineColor.FlatAppearance.BorderSize = 1;
            this.btnLineColor.Size = new Size(28, 24);
            this.btnLineColor.Anchor = AnchorStyles.None;
            this.btnLineColor.Margin = new Padding(0, 0, 2, 0);
            this.btnLineColor.Click += this.BtnLineColor_Click;

            // btnFillColor
            this.btnFillColor.BackColor = Color.White;
            this.btnFillColor.FlatStyle = FlatStyle.Flat;
            this.btnFillColor.FlatAppearance.BorderColor = Color.FromArgb(140, 140, 140);
            this.btnFillColor.FlatAppearance.BorderSize = 1;
            this.btnFillColor.Size = new Size(28, 24);
            this.btnFillColor.Anchor = AnchorStyles.None;
            this.btnFillColor.Margin = new Padding(0, 0, 2, 0);
            this.btnFillColor.Click += this.BtnFillColor_Click;

            // lblThickness
            this.lblThickness.Text = "Grosor";
            this.lblThickness.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblThickness.ForeColor = Color.FromArgb(64, 64, 64);
            this.lblThickness.TextAlign = ContentAlignment.MiddleCenter;
            this.lblThickness.AutoSize = true;
            this.lblThickness.Anchor = AnchorStyles.None;
            this.lblThickness.Margin = new Padding(2, 0, 4, 0);

            // numThickness
            this.numThickness.Size = new Size(54, 22);
            this.numThickness.Anchor = AnchorStyles.None;
            this.numThickness.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numThickness.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numThickness.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numThickness.ValueChanged += this.NumThickness_ValueChanged;
            this.numThickness.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // btnClear
            this.btnClear.Text = "Limpiar";
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnClear.Size = new Size(72, 26);
            this.btnClear.Anchor = AnchorStyles.None;
            this.btnClear.Click += this.BtnClear_Click;

            // lblTransform
            this.lblTransform.Text = "Transformar";
            this.lblTransform.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.lblTransform.ForeColor = Color.FromArgb(64, 64, 64);
            this.lblTransform.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTransform.AutoSize = true;
            this.lblTransform.Anchor = AnchorStyles.None;
            this.lblTransform.Margin = new Padding(2, 0, 4, 0);

            // btnTranslate
            this.btnTranslate.Text = "Mover";
            this.btnTranslate.FlatStyle = FlatStyle.Flat;
            this.btnTranslate.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnTranslate.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnTranslate.Size = new Size(56, 26);
            this.btnTranslate.Anchor = AnchorStyles.None;
            this.btnTranslate.Margin = new Padding(0, 0, 3, 0);
            this.btnTranslate.Click += this.BtnTranslate_Click;

            // btnRotate
            this.btnRotate.Text = "Rotar";
            this.btnRotate.FlatStyle = FlatStyle.Flat;
            this.btnRotate.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnRotate.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnRotate.Size = new Size(56, 26);
            this.btnRotate.Anchor = AnchorStyles.None;
            this.btnRotate.Margin = new Padding(0, 0, 3, 0);
            this.btnRotate.Click += this.BtnRotate_Click;

            // btnScale
            this.btnScale.Text = "+";
            this.btnScale.FlatStyle = FlatStyle.Flat;
            this.btnScale.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnScale.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnScale.Size = new Size(32, 26);
            this.btnScale.Anchor = AnchorStyles.None;
            this.btnScale.Margin = new Padding(0, 0, 2, 0);
            this.btnScale.Click += this.BtnScale_Click;

            // btnScaleDown
            this.btnScaleDown.Text = "-";
            this.btnScaleDown.FlatStyle = FlatStyle.Flat;
            this.btnScaleDown.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnScaleDown.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnScaleDown.Size = new Size(32, 26);
            this.btnScaleDown.Anchor = AnchorStyles.None;
            this.btnScaleDown.Margin = new Padding(0, 0, 4, 0);
            this.btnScaleDown.Click += this.BtnScaleDown_Click;

            // btnExit
            this.btnExit.Text = "Salir";
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);
            this.btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnExit.Size = new Size(56, 26);
            this.btnExit.Anchor = AnchorStyles.None;
            this.btnExit.Click += this.BtnExit_Click;

            // panelColors
            this.panelColors.BackColor = Color.FromArgb(245, 245, 245);
            this.panelColors.BorderStyle = BorderStyle.None;
            this.panelColors.Controls.Add(this.flpPalette);
            this.panelColors.Dock = DockStyle.Top;
            this.panelColors.Location = new Point(0, 108);
            this.panelColors.Name = "panelColors";
            this.panelColors.Padding = new Padding(8, 3, 8, 3);
            this.panelColors.Size = new Size(1100, 34);
            this.panelColors.TabIndex = 4;

            // flpPalette
            this.flpPalette.BackColor = Color.Transparent;
            this.flpPalette.Dock = DockStyle.Fill;
            this.flpPalette.Name = "flpPalette";
            this.flpPalette.TabIndex = 0;

            // statusStrip
            this.statusStrip.BackColor = Color.FromArgb(235, 235, 235);
            this.statusStrip.Items.AddRange(new ToolStripItem[] {
                this.toolStripStatusTool,
                this.toolStripStatusShapes
            });
            this.statusStrip.Location = new Point(0, 680);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new Size(1100, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;

            this.toolStripStatusTool.Text = "Herramienta: Lápiz";
            this.toolStripStatusShapes.Text = "Figuras: 0";

            // FrmPrincipal
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 702);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelColors);
            this.Controls.Add(this.panelOptions);
            this.Controls.Add(this.toolStripTools);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "FrmPrincipal";
            this.Text = "MiPaint - Editor de Dibujo";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(235, 235, 235);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStripTools.ResumeLayout(false);
            this.toolStripTools.PerformLayout();
            this.panelOptions.ResumeLayout(false);
            this.tlpOptions.ResumeLayout(false);
            this.tlpOptions.PerformLayout();
            this.panelColors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numThickness)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static Label CreateSeparator()
        {
            return new Label
            {
                Text = "│",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                ForeColor = Color.FromArgb(170, 170, 170),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(6, 0, 6, 0)
            };
        }
    }
}
