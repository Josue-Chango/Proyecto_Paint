using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class CurveShape : DrawingObject
    {
        public PointF StartPoint { get; set; }
        public PointF ControlPoint1 { get; set; }
        public PointF ControlPoint2 { get; set; }
        public PointF EndPoint { get; set; }

        public CurveShape() { }

        public CurveShape(PointF start, PointF end)
        {
            StartPoint = start;
            EndPoint = end;

            float dx = end.X - start.X;
            float dy = end.Y - start.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);

            float nx, ny;
            if (len > 0)
            {
                nx = -dy / len;
                ny = dx / len;
            }
            else
            {
                nx = 0; ny = 1;
            }

            float offset = len * 0.3f;
            if (offset < 20) offset = 20;

            ControlPoint1 = new PointF(
                start.X + dx / 3f + nx * offset,
                start.Y + dy / 3f + ny * offset);
            ControlPoint2 = new PointF(
                start.X + 2f * dx / 3f + nx * offset,
                start.Y + 2f * dy / 3f + ny * offset);
        }

        public override void Draw(Graphics g)
        {
            GraphicsState state = g.Save();
            ApplyTransform(g);

            using (Pen pen = new Pen(LineColor, Thickness))
            {
                g.DrawBezier(pen, StartPoint, ControlPoint1, ControlPoint2, EndPoint);
            }

            g.Restore(state);

            if (IsSelected)
            {
                DrawControlPoints(g);
                DrawSelectionHandles(g);
            }
        }

        public override bool Contains(PointF p)
        {
            return DistanceToBezier(p) <= Math.Max(Thickness + 3, 5);
        }

        public override void Translate(float dx, float dy)
        {
            StartPoint = new PointF(StartPoint.X + dx, StartPoint.Y + dy);
            ControlPoint1 = new PointF(ControlPoint1.X + dx, ControlPoint1.Y + dy);
            ControlPoint2 = new PointF(ControlPoint2.X + dx, ControlPoint2.Y + dy);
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
            float minX = Math.Min(StartPoint.X, Math.Min(ControlPoint1.X, Math.Min(ControlPoint2.X, EndPoint.X)));
            float minY = Math.Min(StartPoint.Y, Math.Min(ControlPoint1.Y, Math.Min(ControlPoint2.Y, EndPoint.Y)));
            float maxX = Math.Max(StartPoint.X, Math.Max(ControlPoint1.X, Math.Max(ControlPoint2.X, EndPoint.X)));
            float maxY = Math.Max(StartPoint.Y, Math.Max(ControlPoint1.Y, Math.Max(ControlPoint2.Y, EndPoint.Y)));
            return new RectangleF(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        public override DrawingObject Clone()
        {
            return new CurveShape(StartPoint, EndPoint)
            {
                ControlPoint1 = this.ControlPoint1,
                ControlPoint2 = this.ControlPoint2,
                LineColor = this.LineColor,
                FillColor = this.FillColor,
                Thickness = this.Thickness,
                Rotation = this.Rotation,
                ScaleX = this.ScaleX,
                ScaleY = this.ScaleY
            };
        }

        public int GetControlPointAt(PointF p, float tolerance = 8)
        {
            if (Distance(p, StartPoint) <= tolerance) return 0;
            if (Distance(p, ControlPoint1) <= tolerance) return 1;
            if (Distance(p, ControlPoint2) <= tolerance) return 2;
            if (Distance(p, EndPoint) <= tolerance) return 3;
            return -1;
        }

        public void SetControlPoint(int index, PointF value)
        {
            switch (index)
            {
                case 0: StartPoint = value; break;
                case 1: ControlPoint1 = value; break;
                case 2: ControlPoint2 = value; break;
                case 3: EndPoint = value; break;
            }
        }

        private void DrawControlPoints(Graphics g)
        {
            PointF[] pts = { StartPoint, ControlPoint1, ControlPoint2, EndPoint };
            using (Pen pen = new Pen(Color.FromArgb(180, 100, 100, 100), 1) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, StartPoint, ControlPoint1);
                g.DrawLine(pen, EndPoint, ControlPoint2);
            }

            string[] labels = { "P0", "P1", "P2", "P3" };
            using (Brush fillBrush = new SolidBrush(Color.White))
            using (Pen borderPen = new Pen(Color.DodgerBlue, 2))
            using (Font font = new Font("Arial", 8, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.DodgerBlue))
            {
                for (int i = 0; i < pts.Length; i++)
                {
                    float size = i == 1 || i == 2 ? 8 : 6;
                    g.FillEllipse(fillBrush, pts[i].X - size / 2, pts[i].Y - size / 2, size, size);
                    g.DrawEllipse(borderPen, pts[i].X - size / 2, pts[i].Y - size / 2, size, size);
                    g.DrawString(labels[i], font, textBrush, pts[i].X + 7, pts[i].Y - 7);
                }
            }
        }

        private void DrawSelectionHandles(Graphics g)
        {
            using (Pen pen = new Pen(Color.Blue, 1) { DashStyle = DashStyle.Dash })
            {
                RectangleF bounds = GetBounds();
                g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
            }
        }

        private float DistanceToBezier(PointF p)
        {
            const int steps = 50;
            float minDist = float.MaxValue;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = (float)(Math.Pow(1 - t, 3) * StartPoint.X +
                    3 * Math.Pow(1 - t, 2) * t * ControlPoint1.X +
                    3 * (1 - t) * Math.Pow(t, 2) * ControlPoint2.X +
                    Math.Pow(t, 3) * EndPoint.X);
                float y = (float)(Math.Pow(1 - t, 3) * StartPoint.Y +
                    3 * Math.Pow(1 - t, 2) * t * ControlPoint1.Y +
                    3 * (1 - t) * Math.Pow(t, 2) * ControlPoint2.Y +
                    Math.Pow(t, 3) * EndPoint.Y);
                float d = Distance(p, new PointF(x, y));
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        private float Distance(PointF a, PointF b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
