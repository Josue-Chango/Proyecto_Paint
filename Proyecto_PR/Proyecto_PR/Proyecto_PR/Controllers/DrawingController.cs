using System;
using System.Drawing;
using System.Windows.Forms;
using Proyecto_PR.Models;

namespace Proyecto_PR.Controllers
{
    public class DrawingController
    {
        private readonly DrawingModel _model;
        private float _panOffsetX = 0;
        private float _panOffsetY = 0;
        private bool _draggingControlPoint = false;
        private int _draggedControlPointIndex = -1;
        private bool _isSelecting = false;
        private PointF _selectionStart;
        private PointF _selectionEnd;

        public DrawingModel Model => _model;
        public float PanOffsetX => _panOffsetX;
        public float PanOffsetY => _panOffsetY;

        public event Action CanvasChanged;
        public event Action MoveModeChanged;

        public DrawingController(DrawingModel model)
        {
            _model = model;
        }

        public void SetTool(ToolType tool)
        {
            _model.CurrentTool = tool;
            _model.DeselectAll();
            _model.CurrentDrawing = null;
            _model.IsDrawing = false;
            _isSelecting = false;
            _draggingControlPoint = false;
            if (_model.IsMoveMode)
            {
                _model.IsMoveMode = false;
                MoveModeChanged?.Invoke();
            }
            NotifyCanvasChanged();
        }

        public void SetLineColor(Color color)
        {
            _model.CurrentLineColor = color;
        }

        public void SetFillColor(Color color)
        {
            _model.CurrentFillColor = color;
        }

        public void UpdateCanvasSize(int width, int height)
        {
            if (width > 0 && height > 0)
            {
                _model.CanvasWidth = width;
                _model.CanvasHeight = height;
            }
        }

        public void SetThickness(float thickness)
        {
            _model.CurrentThickness = Math.Max(0.5f, thickness);
        }

        public void ClearCanvas()
        {
            _model.Clear();
            NotifyCanvasChanged();
        }

        public void OnMouseDown(PointF canvasPoint, MouseButtons button)
        {
            if (button != MouseButtons.Left) return;

            float x = canvasPoint.X - _panOffsetX;
            float y = canvasPoint.Y - _panOffsetY;

            switch (_model.CurrentTool)
            {
                case ToolType.Pencil:
                case ToolType.Eraser:
                    StartFreehand(new PointF(x, y));
                    break;

                case ToolType.Line:
                case ToolType.Rectangle:
                case ToolType.Ellipse:
                case ToolType.Triangle:
                case ToolType.Curve:
                    StartShape(new PointF(x, y));
                    break;

                case ToolType.Fill:
                    ApplyFill(new Point((int)x, (int)y));
                    break;

                case ToolType.Select:
                    for (int i = _model.Shapes.Count - 1; i >= 0; i--)
                    {
                        if (_model.Shapes[i] is CurveShape cv)
                        {
                            int cp = cv.GetControlPointAt(new PointF(x, y));
                            if (cp >= 0)
                            {
                                _model.DeselectAll();
                                cv.IsSelected = true;
                                _model.SelectedShapeIds.Add(cv.Id);
                                _draggingControlPoint = true;
                                _draggedControlPointIndex = cp;
                                NotifyCanvasChanged();
                                return;
                            }
                        }
                    }
                    _isSelecting = true;
                    _selectionStart = new PointF(x, y);
                    _selectionEnd = new PointF(x, y);
                    break;
            }
        }

        public void OnMouseMove(PointF canvasPoint, MouseButtons button)
        {
            float x = canvasPoint.X - _panOffsetX;
            float y = canvasPoint.Y - _panOffsetY;

            if (button == MouseButtons.Left && _draggingControlPoint)
            {
                var selected = _model.GetSelectedShape();
                if (selected is CurveShape draggedCurve)
                {
                    draggedCurve.SetControlPoint(_draggedControlPointIndex, new PointF(x, y));
                    NotifyCanvasChanged();
                    _model.CurrentPoint = new PointF(x, y);
                    return;
                }
            }

            if (button == MouseButtons.Left && _isSelecting)
            {
                _selectionEnd = new PointF(x, y);
                NotifyCanvasChanged();
                _model.CurrentPoint = new PointF(x, y);
                return;
            }

            if (button == MouseButtons.Left && _model.IsDrawing && _model.CurrentDrawing != null)
            {
                switch (_model.CurrentTool)
                {
                    case ToolType.Pencil:
                    case ToolType.Eraser:
                        ContinueFreehand(new PointF(x, y));
                        break;

                    case ToolType.Line:
                    case ToolType.Rectangle:
                    case ToolType.Ellipse:
                    case ToolType.Triangle:
                    case ToolType.Curve:
                        UpdateShape(new PointF(x, y));
                        break;
                }
            }

            _model.CurrentPoint = new PointF(x, y);
        }

        public void OnMouseUp(PointF canvasPoint, MouseButtons button)
        {
            if (button != MouseButtons.Left) return;
            _draggingControlPoint = false;
            _draggedControlPointIndex = -1;

            if (_isSelecting)
            {
                _isSelecting = false;
                float dx = Math.Abs(_selectionEnd.X - _selectionStart.X);
                float dy = Math.Abs(_selectionEnd.Y - _selectionStart.Y);
                if (dx < 5 && dy < 5)
                {
                    _model.SelectShapeAt(_selectionStart);
                }
                else
                {
                    float rx = Math.Min(_selectionStart.X, _selectionEnd.X);
                    float ry = Math.Min(_selectionStart.Y, _selectionEnd.Y);
                    _model.SelectShapesInRect(new RectangleF(rx, ry, dx, dy));
                }
                NotifyCanvasChanged();
            }

            EndDrawing();
        }

        public void ApplyTransformation(TransformType type, float value)
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0) return;

            foreach (var shape in selected)
            {
                switch (type)
                {
                    case TransformType.TranslateX:
                        shape.Translate(value, 0);
                        break;
                    case TransformType.TranslateY:
                        shape.Translate(0, value);
                        break;
                    case TransformType.Rotate:
                        shape.Rotate(value);
                        break;
                    case TransformType.Scale:
                        shape.ScaleShape(value, value);
                        break;
                }
            }

            NotifyCanvasChanged();
        }

        public bool ToggleMoveMode()
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0 && !_model.IsMoveMode)
                return false;

            _model.IsMoveMode = !_model.IsMoveMode;
            MoveModeChanged?.Invoke();
            return _model.IsMoveMode;
        }

        public void MoveSelectedByArrow(int dx, int dy)
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0) return;

            foreach (var shape in selected)
                shape.Translate(dx, dy);
            NotifyCanvasChanged();
        }

        public void DeleteSelected()
        {
            var selected = _model.GetSelectedShapes();
            if (selected.Count == 0) return;

            foreach (var shape in selected)
                _model.Shapes.Remove(shape);
            _model.DeselectAll();
            NotifyCanvasChanged();
        }

        public void Render(Graphics g)
        {
            g.Clear(Color.White);
            g.TranslateTransform(_panOffsetX, _panOffsetY);

            foreach (var shape in _model.Shapes)
            {
                shape.Draw(g);
            }

            if (_isSelecting)
            {
                float rx = Math.Min(_selectionStart.X, _selectionEnd.X);
                float ry = Math.Min(_selectionStart.Y, _selectionEnd.Y);
                float rw = Math.Abs(_selectionEnd.X - _selectionStart.X);
                float rh = Math.Abs(_selectionEnd.Y - _selectionStart.Y);
                using (Pen pen = new Pen(Color.DodgerBlue, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                {
                    g.DrawRectangle(pen, rx, ry, rw, rh);
                }
            }

            g.ResetTransform();
        }

        public Bitmap RenderForSave()
        {
            return _model.RenderToBitmap();
        }

        public void SaveProject(string filePath)
        {
            _model.SaveProject(filePath);
        }

        public void LoadProject(string filePath)
        {
            var loaded = DrawingModel.LoadProject(filePath);
            _model.Clear();
            _model.Shapes = loaded.Shapes;
            _model.CurrentLineColor = loaded.CurrentLineColor;
            _model.CurrentFillColor = loaded.CurrentFillColor;
            _model.CurrentThickness = loaded.CurrentThickness;
            _model.CanvasWidth = loaded.CanvasWidth;
            _model.CanvasHeight = loaded.CanvasHeight;
            NotifyCanvasChanged();
        }

        public void SaveAsImage(string filePath)
        {
            _model.SaveAsImage(filePath);
        }

        public void NotifyCanvasChanged()
        {
            CanvasChanged?.Invoke();
        }

        private void StartFreehand(PointF point)
        {
            _model.IsDrawing = true;
            Color color = _model.CurrentTool == ToolType.Eraser ? Color.White : _model.CurrentLineColor;
            float thickness = _model.CurrentTool == ToolType.Eraser ? _model.CurrentThickness * 4 : _model.CurrentThickness;

            var stroke = new PencilStroke(point)
            {
                LineColor = color,
                Thickness = thickness,
                IsEraserStroke = _model.CurrentTool == ToolType.Eraser
            };
            _model.CurrentDrawing = stroke;
            _model.Shapes.Add(stroke);
        }

        private void ContinueFreehand(PointF point)
        {
            if (_model.CurrentDrawing is PencilStroke stroke)
            {
                stroke.Points.Add(point);
                NotifyCanvasChanged();
            }
        }

        private void StartShape(PointF point)
        {
            _model.IsDrawing = true;
            _model.StartPoint = point;
            _model.CurrentPoint = point;

            DrawingObject shape = CreateShape(_model.CurrentTool, point, point);
            _model.CurrentDrawing = shape;
            _model.Shapes.Add(shape);
        }

        private void UpdateShape(PointF point)
        {
            if (_model.CurrentDrawing == null) return;

            var newShape = CreateShape(_model.CurrentTool, _model.StartPoint, point);
            newShape.LineColor = _model.CurrentDrawing.LineColor;
            newShape.FillColor = _model.CurrentDrawing.FillColor;
            newShape.Thickness = _model.CurrentDrawing.Thickness;

            int idx = _model.Shapes.IndexOf(_model.CurrentDrawing);
            if (idx >= 0)
            {
                _model.Shapes[idx] = newShape;
                _model.CurrentDrawing = newShape;
            }

            _model.CurrentPoint = point;
            NotifyCanvasChanged();
        }

        private void EndDrawing()
        {
            _model.IsDrawing = false;
            _model.CurrentDrawing = null;
        }

        private void ApplyFill(Point point)
        {
            using (Bitmap bmp = _model.RenderToBitmap())
            {
                if (point.X < 0 || point.X >= bmp.Width || point.Y < 0 || point.Y >= bmp.Height)
                    return;

                var fillShape = new FloodFillShape(point, _model.CurrentFillColor);
                fillShape.Initialize(bmp, point, _model.CurrentFillColor);
                _model.Shapes.Add(fillShape);
                NotifyCanvasChanged();
            }
        }

        private DrawingObject CreateShape(ToolType tool, PointF start, PointF end)
        {
            DrawingObject shape;

            switch (tool)
            {
                case ToolType.Line:
                    shape = new LineShape(start, end);
                    break;
                case ToolType.Rectangle:
                    shape = new RectangleShape(start, end);
                    break;
                case ToolType.Ellipse:
                    shape = new EllipseShape(start, end);
                    break;
                case ToolType.Triangle:
                    shape = new TriangleShape(start, end);
                    break;
                case ToolType.Curve:
                    shape = new CurveShape(start, end);
                    break;
                default:
                    shape = new LineShape(start, end);
                    break;
            }

            shape.LineColor = _model.CurrentLineColor;
            shape.FillColor = Color.Transparent;
            shape.Thickness = _model.CurrentThickness;
            return shape;
        }
    }

    public enum TransformType
    {
        TranslateX,
        TranslateY,
        Rotate,
        Scale
    }
}
