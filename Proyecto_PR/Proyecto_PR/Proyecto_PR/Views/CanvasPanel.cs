using System;
using System.Drawing;
using System.Windows.Forms;
using Proyecto_PR.Controllers;

namespace Proyecto_PR.Views
{
    public class CanvasPanel : Panel
    {
        private readonly DrawingController _controller;

        public CanvasPanel(DrawingController controller)
        {
            _controller = controller;
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Cursor = Cursors.Cross;

            this.MouseDown += OnMouseDown;
            this.MouseMove += OnMouseMove;
            this.MouseUp += OnMouseUp;
            this.Paint += OnPaint;
            this.Resize += OnResize;

            _controller.CanvasChanged += Invalidate;
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            _controller.OnMouseDown(e.Location, e.Button);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            _controller.OnMouseMove(e.Location, e.Button);
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            _controller.OnMouseUp(e.Location, e.Button);
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            _controller.Render(e.Graphics);
        }

        private void OnResize(object sender, EventArgs e)
        {
            _controller.UpdateCanvasSize(this.Width, this.Height);
        }
    }
}
