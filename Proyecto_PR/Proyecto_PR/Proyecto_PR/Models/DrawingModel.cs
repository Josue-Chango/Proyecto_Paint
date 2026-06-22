using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Proyecto_PR.Models
{
    public enum ToolType
    {
        Pencil,
        Line,
        Rectangle,
        Ellipse,
        Triangle,
        Curve,
        Eraser,
        Fill,
        Select
    }

    [Serializable]
    public class DrawingModel
    {
        public List<DrawingObject> Shapes { get; set; } = new List<DrawingObject>();
        public Color CurrentLineColor { get; set; } = Color.Black;
        public Color CurrentFillColor { get; set; } = Color.Transparent;
        public float CurrentThickness { get; set; } = 2f;
        public ToolType CurrentTool { get; set; } = ToolType.Pencil;
        public int CanvasWidth { get; set; } = 800;
        public int CanvasHeight { get; set; } = 600;
        public bool IsDrawing { get; set; } = false;
        public PointF StartPoint { get; set; }
        public PointF CurrentPoint { get; set; }
        public List<Guid> SelectedShapeIds { get; set; } = new List<Guid>();
        public bool IsMoveMode { get; set; } = false;

        [NonSerialized]
        public DrawingObject CurrentDrawing;

        public DrawingObject GetSelectedShape()
        {
            if (SelectedShapeIds.Count == 0) return null;
            return Shapes.Find(s => s.Id == SelectedShapeIds[0]);
        }

        public List<DrawingObject> GetSelectedShapes()
        {
            var result = new List<DrawingObject>();
            foreach (var id in SelectedShapeIds)
            {
                var shape = Shapes.Find(s => s.Id == id);
                if (shape != null) result.Add(shape);
            }
            return result;
        }

        public void SelectShapeAt(PointF p)
        {
            for (int i = Shapes.Count - 1; i >= 0; i--)
            {
                if (!Shapes[i].IsEraserStroke && Shapes[i].Contains(p))
                {
                    DeselectAll();
                    Shapes[i].IsSelected = true;
                    SelectedShapeIds.Add(Shapes[i].Id);
                    return;
                }
            }
            DeselectAll();
        }

        public void SelectShapesInRect(RectangleF rect)
        {
            DeselectAll();
            foreach (var shape in Shapes)
            {
                if (!shape.IsEraserStroke && shape.GetBounds().IntersectsWith(rect))
                {
                    shape.IsSelected = true;
                    SelectedShapeIds.Add(shape.Id);
                }
            }
        }

        public void DeselectAll()
        {
            foreach (var s in Shapes)
                s.IsSelected = false;
            SelectedShapeIds.Clear();
        }

        public void Clear()
        {
            Shapes.Clear();
            DeselectAll();
            CurrentDrawing = null;
            IsDrawing = false;
        }

        public Bitmap RenderToBitmap()
        {
            Bitmap bmp = new Bitmap(CanvasWidth, CanvasHeight);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                foreach (var shape in Shapes)
                {
                    shape.Draw(g);
                }
            }
            return bmp;
        }

        public void SaveProject(string filePath)
        {
            var formatter = new BinaryFormatter();
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(stream, this);
            }
        }

        public static DrawingModel LoadProject(string filePath)
        {
            var formatter = new BinaryFormatter();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                return (DrawingModel)formatter.Deserialize(stream);
            }
        }

        public void SaveAsImage(string filePath)
        {
            using (Bitmap bmp = RenderToBitmap())
            {
                bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
}
