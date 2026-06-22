using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class TriangleShape : DrawingObject
    {
        public PointF Point1 { get; set; }
        public PointF Point2 { get; set; }
        public PointF Point3 { get; set; }

        public TriangleShape() { }

        public TriangleShape(PointF start, PointF end)
        {
            float x1 = start.X;
            float y1 = end.Y;
            float x2 = (start.X + end.X) / 2f;
            float y2 = start.Y;
            float x3 = end.X;
            float y3 = end.Y;

            if (start.Y < end.Y)
            {
                y2 = start.Y;
                y1 = end.Y;
                y3 = end.Y;
            }
            else
            {
                y2 = end.Y;
                y1 = start.Y;
                y3 = start.Y;
            }

            Point1 = new PointF(x1, y1);
            Point2 = new PointF(x2, y2);
            Point3 = new PointF(x3, y3);
        }

        private PointF[] GetPoints()
        {
            return new[] { Point1, Point2, Point3 };
        }

        public override void Draw(Graphics g)
        {
            GraphicsState state = g.Save();
            ApplyTransform(g);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(GetPoints());

                if (FillColor != Color.Transparent && FillColor != Color.Empty)
                {
                    using (Brush brush = new SolidBrush(FillColor))
                    {
                        g.FillPath(brush, path);
                    }
                }

                using (Pen pen = new Pen(LineColor, Thickness))
                {
                    g.DrawPath(pen, path);
                }
            }

            g.Restore(state);

            if (IsSelected)
                DrawSelectionHandles(g);
        }

        public override bool Contains(PointF p)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(GetPoints());
                return path.IsVisible(p);
            }
        }

        public override void Translate(float dx, float dy)
        {
            Point1 = new PointF(Point1.X + dx, Point1.Y + dy);
            Point2 = new PointF(Point2.X + dx, Point2.Y + dy);
            Point3 = new PointF(Point3.X + dx, Point3.Y + dy);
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
            float minX = Math.Min(Point1.X, Math.Min(Point2.X, Point3.X));
            float minY = Math.Min(Point1.Y, Math.Min(Point2.Y, Point3.Y));
            float maxX = Math.Max(Point1.X, Math.Max(Point2.X, Point3.X));
            float maxY = Math.Max(Point1.Y, Math.Max(Point2.Y, Point3.Y));
            return new RectangleF(minX, minY, maxX - minX, maxY - minY);
        }

        public override DrawingObject Clone()
        {
            return new TriangleShape(Point1, Point3)
            {
                Point1 = this.Point1,
                Point2 = this.Point2,
                Point3 = this.Point3,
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
                float s = 4;
                foreach (var pt in GetPoints())
                    g.DrawRectangle(pen, pt.X - s / 2, pt.Y - s / 2, s, s);
                g.DrawPolygon(pen, GetPoints());
            }
        }
    }
}
