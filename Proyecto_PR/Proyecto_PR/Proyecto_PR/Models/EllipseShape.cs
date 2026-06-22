using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class EllipseShape : DrawingObject
    {
        public RectangleF Bounds { get; set; }

        public EllipseShape() { }

        public EllipseShape(PointF start, PointF end)
        {
            float x = Math.Min(start.X, end.X);
            float y = Math.Min(start.Y, end.Y);
            float w = Math.Abs(end.X - start.X);
            float h = Math.Abs(end.Y - start.Y);
            Bounds = new RectangleF(x, y, w, h);
        }

        public override void Draw(Graphics g)
        {
            GraphicsState state = g.Save();
            ApplyTransform(g);

            if (FillColor != Color.Transparent && FillColor != Color.Empty)
            {
                using (Brush brush = new SolidBrush(FillColor))
                {
                    g.FillEllipse(brush, Bounds);
                }
            }

            using (Pen pen = new Pen(LineColor, Thickness))
            {
                g.DrawEllipse(pen, Bounds);
            }

            g.Restore(state);

            if (IsSelected)
                DrawSelectionHandles(g);
        }

        public override bool Contains(PointF p)
        {
            PointF center = new PointF(Bounds.X + Bounds.Width / 2f, Bounds.Y + Bounds.Height / 2f);
            float rx = Bounds.Width / 2f;
            float ry = Bounds.Height / 2f;
            if (rx == 0 || ry == 0) return false;
            float dx = (p.X - center.X) / rx;
            float dy = (p.Y - center.Y) / ry;
            return (dx * dx + dy * dy) <= 1.0f;
        }

        public override void Translate(float dx, float dy)
        {
            Bounds = new RectangleF(Bounds.X + dx, Bounds.Y + dy, Bounds.Width, Bounds.Height);
        }

        public override void Rotate(float angleDeg)
        {
            Rotation += angleDeg;
        }

        public override void ScaleShape(float sx, float sy)
        {
            ScaleX *= sx;
            ScaleY *= sy;
        }

        public override RectangleF GetBounds()
        {
            return Bounds;
        }

        public override DrawingObject Clone()
        {
            return new EllipseShape(Bounds.Location, new PointF(Bounds.Right, Bounds.Bottom))
            {
                LineColor = this.LineColor,
                FillColor = this.FillColor,
                Thickness = this.Thickness,
                Rotation = this.Rotation,
                ScaleX = this.ScaleX,
                ScaleY = this.ScaleY
            };
        }

        private void DrawSelectionHandles(Graphics g)
        {
            using (Pen pen = new Pen(Color.Blue, 1) { DashStyle = DashStyle.Dash })
            {
                RectangleF r = Bounds;
                float s = 4;
                PointF[] handles = {
                    new PointF(r.X, r.Y), new PointF(r.Right, r.Y),
                    new PointF(r.X, r.Bottom), new PointF(r.Right, r.Bottom),
                    new PointF(r.X + r.Width/2, r.Y), new PointF(r.Right, r.Y + r.Height/2),
                    new PointF(r.X + r.Width/2, r.Bottom), new PointF(r.X, r.Y + r.Height/2)
                };
                foreach (var h in handles)
                    g.DrawRectangle(pen, h.X - s / 2, h.Y - s / 2, s, s);
                g.DrawEllipse(pen, r);
            }
        }
    }
}
