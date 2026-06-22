using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class PencilStroke : DrawingObject
    {
        public List<PointF> Points { get; set; } = new List<PointF>();

        public PencilStroke() { }

        public PencilStroke(PointF start)
        {
            Points.Add(start);
        }

        public override void Draw(Graphics g)
        {
            if (Points.Count < 2) return;

            GraphicsState state = g.Save();
            ApplyTransform(g);

            using (Pen pen = new Pen(LineColor, Thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                for (int i = 1; i < Points.Count; i++)
                {
                    g.DrawLine(pen, Points[i - 1], Points[i]);
                }
            }

            g.Restore(state);

            if (IsSelected)
                DrawSelectionHandles(g);
        }

        public override bool Contains(PointF p)
        {
            for (int i = 1; i < Points.Count; i++)
            {
                float dist = DistanceToSegment(p, Points[i - 1], Points[i]);
                if (dist <= Math.Max(Thickness + 3, 5))
                    return true;
            }
            return false;
        }

        public override void Translate(float dx, float dy)
        {
            for (int i = 0; i < Points.Count; i++)
                Points[i] = new PointF(Points[i].X + dx, Points[i].Y + dy);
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
            if (Points.Count == 0) return RectangleF.Empty;
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            foreach (var pt in Points)
            {
                minX = Math.Min(minX, pt.X);
                minY = Math.Min(minY, pt.Y);
                maxX = Math.Max(maxX, pt.X);
                maxY = Math.Max(maxY, pt.Y);
            }
            return new RectangleF(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        public override DrawingObject Clone()
        {
            var clone = new PencilStroke();
            clone.Points.AddRange(this.Points);
            clone.LineColor = this.LineColor;
            clone.Thickness = this.Thickness;
            clone.Rotation = this.Rotation;
            clone.ScaleX = this.ScaleX;
            clone.ScaleY = this.ScaleY;
            return clone;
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
                RectangleF bounds = GetBounds();
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }
        }
    }
}
