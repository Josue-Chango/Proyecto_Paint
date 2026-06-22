using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class LineShape : DrawingObject
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }

        public LineShape() { }

        public LineShape(PointF start, PointF end)
        {
            StartPoint = start;
            EndPoint = end;
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(LineColor, Thickness))
            {
                GraphicsState state = g.Save();
                ApplyTransform(g);
                g.DrawLine(pen, StartPoint, EndPoint);
                g.Restore(state);
            }

            if (IsSelected)
                DrawSelectionHandles(g);
        }

        public override bool Contains(PointF p)
        {
            float dist = DistanceToSegment(p, StartPoint, EndPoint);
            return dist <= Math.Max(Thickness + 3, 5);
        }

        public override void Translate(float dx, float dy)
        {
            StartPoint = new PointF(StartPoint.X + dx, StartPoint.Y + dy);
            EndPoint = new PointF(EndPoint.X + dx, EndPoint.Y + dy);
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
            float x = Math.Min(StartPoint.X, EndPoint.X);
            float y = Math.Min(StartPoint.Y, EndPoint.Y);
            float w = Math.Abs(EndPoint.X - StartPoint.X);
            float h = Math.Abs(EndPoint.Y - StartPoint.Y);
            if (w < 1) w = 1;
            if (h < 1) h = 1;
            return new RectangleF(x, y, w, h);
        }

        public override DrawingObject Clone()
        {
            return new LineShape(StartPoint, EndPoint)
            {
                LineColor = this.LineColor,
                Thickness = this.Thickness,
                Rotation = this.Rotation,
                ScaleX = this.ScaleX,
                ScaleY = this.ScaleY
            };
        }

        private float DistanceToSegment(PointF p, PointF a, PointF b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            float lenSq = dx * dx + dy * dy;
            if (lenSq == 0) return Distance(p, a);

            float t = Math.Max(0, Math.Min(1, ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lenSq));
            float projX = a.X + t * dx;
            float projY = a.Y + t * dy;
            return Distance(p, new PointF(projX, projY));
        }

        private float Distance(PointF a, PointF b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private void DrawSelectionHandles(Graphics g)
        {
            using (Pen pen = new Pen(Color.Blue, 1) { DashStyle = DashStyle.Dash })
            {
                g.DrawRectangle(pen, StartPoint.X - 3, StartPoint.Y - 3, 6, 6);
                g.DrawRectangle(pen, EndPoint.X - 3, EndPoint.Y - 3, 6, 6);
            }
        }
    }
}
