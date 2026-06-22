using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Serialization;

namespace Proyecto_PR.Models
{
    [Serializable]
    public class FloodFillShape : DrawingObject
    {
        [NonSerialized]
        private Bitmap _fillRegionBitmap;
        private byte[] _serializedBitmap;
        private Point _seedPoint;
        private Color _fillColor;
        private int _canvasWidth;
        private int _canvasHeight;
        private bool _initialized = false;
        private Point _regionLocation;

        public FloodFillShape() { }

        public FloodFillShape(Point seed, Color fillColor)
        {
            _seedPoint = seed;
            _fillColor = fillColor;
            LineColor = fillColor;
            FillColor = fillColor;
        }

        public void Initialize(Bitmap canvasState, Point seed, Color fillColor)
        {
            _seedPoint = seed;
            _fillColor = fillColor;
            _canvasWidth = canvasState.Width;
            _canvasHeight = canvasState.Height;

            int w = _canvasWidth;
            int h = _canvasHeight;

            BitmapData data = canvasState.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            int stride = data.Stride;
            IntPtr ptr = data.Scan0;
            byte[] origPixels = new byte[stride * h];
            System.Runtime.InteropServices.Marshal.Copy(ptr, origPixels, 0, origPixels.Length);
            canvasState.UnlockBits(data);

            byte[] fillPixels = (byte[])origPixels.Clone();
            Color target = Color.FromArgb(BitConverter.ToInt32(origPixels, seed.Y * stride + seed.X * 4));
            if (ColorsEqual(target, fillColor)) return;

            int targetArgb = target.ToArgb();
            int fillArgb = fillColor.ToArgb();

            int minX = w, minY = h, maxX = 0, maxY = 0;

            bool IsTarget(int x, int y)
            {
                int index = y * stride + x * 4;
                int argb = BitConverter.ToInt32(fillPixels, index);
                return argb == targetArgb;
            }

            void SetPixelFill(int x, int y)
            {
                int index = y * stride + x * 4;
                fillPixels[index] = fillColor.B;
                fillPixels[index + 1] = fillColor.G;
                fillPixels[index + 2] = fillColor.R;
                fillPixels[index + 3] = fillColor.A;
                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }

            Queue<Point> queue = new Queue<Point>();
            queue.Enqueue(seed);

            while (queue.Count > 0)
            {
                Point p = queue.Dequeue();
                int x = p.X;
                int y = p.Y;

                if (x < 0 || x >= w || y < 0 || y >= h) continue;
                if (!IsTarget(x, y)) continue;

                SetPixelFill(x, y);

                queue.Enqueue(new Point(x - 1, y));
                queue.Enqueue(new Point(x + 1, y));
                queue.Enqueue(new Point(x, y - 1));
                queue.Enqueue(new Point(x, y + 1));
            }

            if (minX <= maxX && minY <= maxY)
            {
                int rw = maxX - minX + 1;
                int rh = maxY - minY + 1;
                _regionLocation = new Point(minX, minY);
                _fillRegionBitmap = new Bitmap(rw, rh, PixelFormat.Format32bppArgb);
                BitmapData rData = _fillRegionBitmap.LockBits(new Rectangle(0, 0, rw, rh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                int rStride = rData.Stride;
                IntPtr rPtr = rData.Scan0;
                byte[] rPixels = new byte[rStride * rh];

                for (int y = 0; y < rh; y++)
                {
                    int srcIdx = (minY + y) * stride + minX * 4;
                    int dstIdx = y * rStride;
                    Buffer.BlockCopy(fillPixels, srcIdx, rPixels, dstIdx, rw * 4);
                }

                System.Runtime.InteropServices.Marshal.Copy(rPixels, 0, rPtr, rPixels.Length);
                _fillRegionBitmap.UnlockBits(rData);
            }

            _initialized = true;
        }

        public override void Draw(Graphics g)
        {
            if (!_initialized || _fillRegionBitmap == null) return;
            GraphicsState state = g.Save();
            ApplyTransform(g);
            g.DrawImage(_fillRegionBitmap, _regionLocation.X, _regionLocation.Y);
            g.Restore(state);
        }

        public override bool Contains(PointF p)
        {
            if (!_initialized || _fillRegionBitmap == null) return false;
            float lx = p.X - _regionLocation.X;
            float ly = p.Y - _regionLocation.Y;
            if (lx < 0 || ly < 0 || lx >= _fillRegionBitmap.Width || ly >= _fillRegionBitmap.Height)
                return false;
            Color c = _fillRegionBitmap.GetPixel((int)lx, (int)ly);
            return ColorDistance(c, _fillColor) < 30;
        }

        public override void Translate(float dx, float dy)
        {
            _regionLocation = new Point(_regionLocation.X + (int)dx, _regionLocation.Y + (int)dy);
            _seedPoint = new Point(_seedPoint.X + (int)dx, _seedPoint.Y + (int)dy);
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
            if (_fillRegionBitmap == null)
                return new RectangleF(_seedPoint, new SizeF(1, 1));
            return new RectangleF(_regionLocation.X, _regionLocation.Y, _fillRegionBitmap.Width, _fillRegionBitmap.Height);
        }

        public override DrawingObject Clone()
        {
            return new FloodFillShape(_seedPoint, _fillColor)
            {
                LineColor = this.LineColor,
                FillColor = this.FillColor,
                Rotation = this.Rotation,
                ScaleX = this.ScaleX,
                ScaleY = this.ScaleY
            };
        }

        [OnSerializing]
        private void OnSerializing(StreamingContext context)
        {
            if (_fillRegionBitmap != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    _fillRegionBitmap.Save(ms, ImageFormat.Png);
                    _serializedBitmap = ms.ToArray();
                }
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (_serializedBitmap != null && _serializedBitmap.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(_serializedBitmap))
                {
                    _fillRegionBitmap = new Bitmap(ms);
                }
            }
        }

        private bool ColorsEqual(Color a, Color b)
        {
            return a.ToArgb() == b.ToArgb();
        }

        private double ColorDistance(Color a, Color b)
        {
            int dr = a.R - b.R;
            int dg = a.G - b.G;
            int db = a.B - b.B;
            return Math.Sqrt(dr * dr + dg * dg + db * db);
        }
    }
}
