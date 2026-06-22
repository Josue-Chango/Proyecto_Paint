using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Proyecto_PR.Controllers;
using Proyecto_PR.Models;
using Proyecto_PR.Views;

namespace Proyecto_PR
{
    public partial class FrmPrincipal : Form
    {
        private readonly DrawingModel _model;
        private readonly DrawingController _controller;
        private readonly CanvasPanel _canvas;
        private readonly ToolTip _toolTip = new ToolTip();

        public FrmPrincipal()
        {
            InitializeComponent();

            _model = new DrawingModel();
            _controller = new DrawingController(_model);
            _canvas = new CanvasPanel(_controller);

            _canvas.Dock = DockStyle.Fill;
            this.Controls.Add(_canvas);
            _canvas.BringToFront();

            this.Text = "MiPaint - Editor de Dibujo";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.DoubleBuffered = true;
            this.KeyDown += FrmPrincipal_KeyDown;

            UpdateStatusBar();
            _controller.CanvasChanged += UpdateStatusBar;
            _controller.MoveModeChanged += UpdateMoveModeUI;

            SetupToolButton(toolStripBtnPencil, ToolType.Pencil, "Lápiz");
            SetupToolButton(toolStripBtnLine, ToolType.Line, "Línea");
            SetupToolButton(toolStripBtnRect, ToolType.Rectangle, "Rectángulo");
            SetupToolButton(toolStripBtnEllipse, ToolType.Ellipse, "Elipse");
            SetupToolButton(toolStripBtnTriangle, ToolType.Triangle, "Triángulo");
            SetupToolButton(toolStripBtnCurve, ToolType.Curve, "Curva");
            SetupToolButton(toolStripBtnFill, ToolType.Fill, "Relleno");
            SetupToolButton(toolStripBtnSelect, ToolType.Select, "Seleccionar");
            SetupToolButton(toolStripBtnEraser, ToolType.Eraser, "Borrador");

            UpdateColorButtons();
            UpdateToolSelection();
            CreateColorPalette();
        }

        private static Image CreateToolIcon(ToolType tool, int width, int height)
        {
            var bmp = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var pen = new Pen(Color.FromArgb(72, 72, 72), 2);

                switch (tool)
                {
                    case ToolType.Pencil:
                        g.DrawLine(pen, 6, height - 4, width - 6, 4);
                        g.DrawEllipse(new Pen(Color.FromArgb(72, 72, 72), 1.5f), width - 8, 2, 5, 5);
                        break;

                    case ToolType.Line:
                        g.DrawLine(pen, 4, height - 4, width - 4, 4);
                        break;

                    case ToolType.Rectangle:
                        g.DrawRectangle(pen, 3, 3, width - 7, height - 7);
                        break;

                    case ToolType.Ellipse:
                        g.DrawEllipse(pen, 3, 3, width - 7, height - 7);
                        break;

                    case ToolType.Triangle:
                        g.DrawPolygon(pen, new[]
                        {
                            new Point(width / 2, 3),
                            new Point(3, height - 3),
                            new Point(width - 3, height - 3)
                        });
                        break;

                    case ToolType.Curve:
                        g.DrawBezier(pen,
                            new Point(3, height - 4),
                            new Point(8, 4),
                            new Point(width - 8, height - 4),
                            new Point(width - 3, 4));
                        break;

                    case ToolType.Fill:
                        using (var fillBrush = new SolidBrush(Color.FromArgb(72, 72, 72)))
                        {
                            var pts = new[]
                            {
                                new Point(width / 2 - 5, 3),
                                new Point(width / 2 + 5, 3),
                                new Point(width - 4, height - 6),
                                new Point(4, height - 6)
                            };
                            g.DrawPolygon(pen, pts);
                            g.FillEllipse(fillBrush, width / 2 - 2, height - 9, 4, 5);
                        }
                        break;

                    case ToolType.Select:
                        using (var dashPen = new Pen(Color.FromArgb(72, 72, 72), 2) { DashStyle = DashStyle.Dash })
                            g.DrawRectangle(dashPen, 3, 3, width - 7, height - 7);
                        break;

                    case ToolType.Eraser:
                        int s = 9;
                        int ex = (width - s) / 2, ey = (height - s) / 2;
                        using (var eraseBrush = new SolidBrush(Color.FromArgb(192, 192, 192)))
                            g.FillRectangle(eraseBrush, ex, ey, s, s);
                        g.DrawRectangle(pen, ex, ey, s, s);
                        break;
                }

                pen.Dispose();
            }
            return bmp;
        }

        private void SetupToolButton(ToolStripButton btn, ToolType tool, string tooltip)
        {
            btn.Tag = tool;
            btn.Image = CreateToolIcon(tool, 28, 28);
            btn.Click += (s, e) =>
            {
                _controller.SetTool(tool);
                UpdateToolSelection();
            };
        }

        private void UpdateToolSelection()
        {
            foreach (ToolStripItem item in toolStripTools.Items)
            {
                if (item is ToolStripButton btn && btn.Tag is ToolType)
                {
                    btn.Checked = ((ToolType)btn.Tag == _model.CurrentTool);
                }
            }
        }

        private void UpdateStatusBar()
        {
            string toolName = _model.CurrentTool.ToString();
            string mode = _model.IsMoveMode ? " [MOVER: flechas]" : "";
            toolStripStatusTool.Text = $"Herramienta: {toolName}{mode}";
            toolStripStatusShapes.Text = $"Figuras: {_model.Shapes.Count}";
        }

        private void UpdateMoveModeUI()
        {
            btnTranslate.BackColor = _model.IsMoveMode ? Color.FromArgb(180, 210, 240) : SystemColors.Control;
            UpdateStatusBar();
        }

        private void FrmPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                _controller.DeleteSelected();
            }
            else if (_model.IsMoveMode)
            {
                int step = 5;
                switch (e.KeyCode)
                {
                    case Keys.A:
                        _controller.MoveSelectedByArrow(-step, 0);
                        e.Handled = true;
                        break;
                    case Keys.D:
                        _controller.MoveSelectedByArrow(step, 0);
                        e.Handled = true;
                        break;
                    case Keys.W:
                        _controller.MoveSelectedByArrow(0, -step);
                        e.Handled = true;
                        break;
                    case Keys.S:
                        _controller.MoveSelectedByArrow(0, step);
                        e.Handled = true;
                        break;
                }
            }
        }

        private void BtnLineColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.Color = _model.CurrentLineColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _controller.SetLineColor(dlg.Color);
                    UpdateColorButtons();
                }
            }
        }

        private void BtnFillColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.Color = _model.CurrentFillColor == Color.Transparent ? Color.White : _model.CurrentFillColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _controller.SetFillColor(dlg.Color);
                    UpdateColorButtons();
                }
            }
        }

        private void UpdateColorButtons()
        {
            btnLineColor.BackColor = _model.CurrentLineColor;
            btnFillColor.BackColor = _model.CurrentFillColor == Color.Transparent ? Color.White : _model.CurrentFillColor;
        }

        private void NumThickness_ValueChanged(object sender, EventArgs e)
        {
            _controller.SetThickness((float)numThickness.Value);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Limpiar todo el lienzo?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _controller.ClearCanvas();
            }
        }

        private void BtnSaveImage_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap|*.bmp";
                dlg.Title = "Guardar como imagen";
                dlg.FileName = "dibujo.png";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _controller.SaveAsImage(dlg.FileName);
                    MessageBox.Show("Imagen guardada correctamente.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnSaveProject_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Proyecto MiPaint|*.mpaint";
                dlg.Title = "Guardar proyecto";
                dlg.FileName = "proyecto.mpaint";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _controller.SaveProject(dlg.FileName);
                    MessageBox.Show("Proyecto guardado correctamente.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnOpenProject_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Proyecto MiPaint|*.mpaint";
                dlg.Title = "Abrir proyecto";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _controller.LoadProject(dlg.FileName);
                        UpdateToolSelection();
                        UpdateColorButtons();
                        numThickness.Value = (decimal)_model.CurrentThickness;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al abrir el proyecto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnNewProject_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Crear un nuevo proyecto? Se perderan los cambios no guardados.", "Nuevo proyecto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _controller.ClearCanvas();
                _controller.SetLineColor(Color.Black);
                _controller.SetFillColor(Color.Transparent);
                _controller.SetThickness(2f);
                numThickness.Value = 2;
                UpdateColorButtons();
                UpdateToolSelection();
            }
        }

        private void BtnTranslate_Click(object sender, EventArgs e)
        {
            bool activated = _controller.ToggleMoveMode();
            if (!activated && !_model.IsMoveMode)
            {
                MessageBox.Show("Selecciona una o mas figuras primero.", "Sin seleccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRotate_Click(object sender, EventArgs e)
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0)
            {
                MessageBox.Show("Selecciona una o mas figuras primero.", "Sin seleccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _controller.ApplyTransformation(TransformType.Rotate, 15);
        }

        private void BtnScale_Click(object sender, EventArgs e)
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0)
            {
                MessageBox.Show("Selecciona una o mas figuras primero.", "Sin seleccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _controller.ApplyTransformation(TransformType.Scale, 1.1f);
        }

        private void BtnScaleDown_Click(object sender, EventArgs e)
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0)
            {
                MessageBox.Show("Selecciona una o mas figuras primero.", "Sin seleccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _controller.ApplyTransformation(TransformType.Scale, 0.9f);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CreateColorPalette()
        {
            var palette = new (Color Color, string Name)[]
            {
                (Color.Black, "Negro"),
                (Color.FromArgb(64, 64, 64), "Gris oscuro"),
                (Color.FromArgb(128, 128, 128), "Gris"),
                (Color.FromArgb(192, 192, 192), "Gris claro"),
                (Color.White, "Blanco"),
                (Color.FromArgb(128, 0, 0), "Rojo oscuro"),
                (Color.Red, "Rojo"),
                (Color.FromArgb(255, 192, 0), "Naranja"),
                (Color.Yellow, "Amarillo"),
                (Color.FromArgb(0, 128, 0), "Verde oscuro"),
                (Color.Lime, "Verde claro"),
                (Color.FromArgb(0, 128, 128), "Teal"),
                (Color.Cyan, "Cian"),
                (Color.FromArgb(0, 0, 128), "Azul oscuro"),
                (Color.Blue, "Azul"),
                (Color.FromArgb(128, 0, 128), "Púrpura"),
                (Color.Magenta, "Magenta"),
                (Color.FromArgb(128, 128, 0), "Oliva"),
                (Color.FromArgb(128, 64, 0), "Marrón"),
                (Color.FromArgb(0, 128, 64), "Verde bosque"),
                (Color.FromArgb(192, 128, 64), "Miel"),
                (Color.FromArgb(64, 128, 128), "Gris azulado"),
                (Color.FromArgb(128, 128, 192), "Lavanda"),
                (Color.FromArgb(192, 192, 255), "Azul pastel"),
                (Color.FromArgb(255, 128, 128), "Salmón"),
                (Color.FromArgb(128, 255, 128), "Verde pastel"),
                (Color.FromArgb(128, 255, 255), "Cielo"),
                (Color.FromArgb(255, 128, 255), "Rosa"),
                (Color.FromArgb(255, 255, 128), "Amarillo pastel"),
                (Color.FromArgb(192, 64, 0), "Terracota"),
            };

            flpPalette.WrapContents = true;

            foreach (var (color, name) in palette)
            {
                var btn = new Button
                {
                    BackColor = color,
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance =
                    {
                        BorderColor = Color.FromArgb(160, 160, 160),
                        BorderSize = 1,
                        MouseOverBackColor = Color.FromArgb(210, 225, 248)
                    },
                    Size = new Size(24, 24),
                    Margin = new Padding(2, 2, 2, 2),
                    Cursor = Cursors.Hand
                };

                _toolTip.SetToolTip(btn, name);

                var capturedColor = color;
                btn.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        _controller.SetLineColor(capturedColor);
                        UpdateColorButtons();
                    }
                    else if (e.Button == MouseButtons.Right)
                    {
                        _controller.SetFillColor(capturedColor);
                        UpdateColorButtons();
                    }
                };

                flpPalette.Controls.Add(btn);
            }
        }

        private class PaintColorTable : ProfessionalColorTable
        {
            public override Color ButtonCheckedGradientBegin => Color.FromArgb(210, 225, 248);
            public override Color ButtonCheckedGradientMiddle => Color.FromArgb(195, 215, 245);
            public override Color ButtonCheckedGradientEnd => Color.FromArgb(180, 205, 240);
            public override Color ButtonSelectedGradientBegin => Color.FromArgb(235, 242, 252);
            public override Color ButtonSelectedGradientMiddle => Color.FromArgb(225, 238, 250);
            public override Color ButtonSelectedGradientEnd => Color.FromArgb(215, 232, 248);
            public override Color ButtonPressedGradientBegin => Color.FromArgb(200, 215, 238);
            public override Color ButtonPressedGradientMiddle => Color.FromArgb(190, 210, 235);
            public override Color ButtonPressedGradientEnd => Color.FromArgb(180, 200, 230);
            public override Color ToolStripGradientBegin => Color.FromArgb(233, 233, 233);
            public override Color ToolStripGradientMiddle => Color.FromArgb(233, 233, 233);
            public override Color ToolStripGradientEnd => Color.FromArgb(233, 233, 233);
            public override Color OverflowButtonGradientBegin => Color.FromArgb(230, 230, 230);
            public override Color OverflowButtonGradientMiddle => Color.FromArgb(230, 230, 230);
            public override Color OverflowButtonGradientEnd => Color.FromArgb(230, 230, 230);
            public override Color SeparatorDark => Color.FromArgb(180, 180, 180);
            public override Color SeparatorLight => Color.FromArgb(220, 220, 220);
            public override Color MenuStripGradientBegin => Color.FromArgb(235, 235, 235);
            public override Color MenuStripGradientEnd => Color.FromArgb(235, 235, 235);
            public override Color StatusStripGradientBegin => Color.FromArgb(235, 235, 235);
            public override Color StatusStripGradientEnd => Color.FromArgb(235, 235, 235);
        }
    }
}
