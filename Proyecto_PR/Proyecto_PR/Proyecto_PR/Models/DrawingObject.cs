using System;
using System.Drawing;

namespace Proyecto_PR.Models
{
    [Serializable]
    public abstract class DrawingObject
    {
        public Color LineColor { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Transparent;
        public float Thickness { get; set; } = 2f;
        public float Rotation { get; set; } = 0f;
        public float ScaleX { get; set; } = 1f;
        public float ScaleY { get; set; } = 1f;
        public Guid Id { get; set; } = Guid.NewGuid();
        public bool IsSelected { get; set; } = false;
        public bool IsEraserStroke { get; set; } = false;

        public abstract void Draw(Graphics g);
        public abstract bool Contains(PointF p);
        public abstract void Translate(float dx, float dy);
        public abstract void Rotate(float angleDeg);
        public abstract void ScaleShape(float sx, float sy);
        public abstract RectangleF GetBounds();
        public abstract DrawingObject Clone();

        protected void ApplyTransform(Graphics g)
        {
            RectangleF bounds = GetBounds();
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            g.TranslateTransform(cx, cy);
            g.RotateTransform(Rotation);
            g.ScaleTransform(ScaleX, ScaleY);
            g.TranslateTransform(-cx, -cy);
        }

        protected PointF GetCenter()
        {
            RectangleF bounds = GetBounds();
            return new PointF(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f);
        }
    }
}
