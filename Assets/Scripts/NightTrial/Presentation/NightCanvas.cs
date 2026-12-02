using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace NightTrial
{
    internal sealed class NightCanvas
    {
        private const int CircleSegments = 36;
        private const int ArcSegments = 26;
        private readonly Matrix4x4[] _matrices = new Matrix4x4[5];
        private readonly float[] _opacities = new float[5];
        private MeshGenerationContext _context;
        private Painter2D _painter;
        private Matrix4x4 _matrix;
        private int _stackDepth;
        private float _scale;

        internal float Opacity { get; set; }

        internal void Begin(MeshGenerationContext context, float scale, Vector2 offset)
        {
            _context = context;
            _painter = context.painter2D;
            _painter.lineJoin = LineJoin.Miter;
            _painter.lineCap = LineCap.Butt;
            _painter.miterLimit = 10;
            _matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            _scale = scale;
            _stackDepth = 0;
            Opacity = 1;
        }

        internal void End()
        {
            _context = null;
            _painter = null;
        }

        internal void Save()
        {
            _matrices[_stackDepth] = _matrix;
            _opacities[_stackDepth++] = Opacity;
        }

        internal void Restore()
        {
            _matrix = _matrices[--_stackDepth];
            Opacity = _opacities[_stackDepth];
        }

        internal void Translate(double x, double y) => _matrix *= Matrix4x4.Translate(new Vector3((float)x, (float)y, 0));
        internal void Scale(double x, double y) => _matrix *= Matrix4x4.Scale(new Vector3((float)x, (float)y, 1));
        internal void Rotate(double radians) => _matrix *= Matrix4x4.Rotate(Quaternion.AngleAxis((float)(radians * Mathf.Rad2Deg), Vector3.forward));

        internal void SkewX(double amount)
        {
            var skew = Matrix4x4.identity;
            skew.m01 = (float)amount;
            _matrix *= skew;
        }

        internal void Texture(Texture2D texture, float width, float height)
        {
            var mesh = _context.Allocate(4, 6, texture);
            mesh.SetNextVertex(VertexAt(0, 0, Color.white, new Vector2(0, 1)));
            mesh.SetNextVertex(VertexAt(width, 0, Color.white, new Vector2(1, 1)));
            mesh.SetNextVertex(VertexAt(width, height, Color.white, new Vector2(1, 0)));
            mesh.SetNextVertex(VertexAt(0, height, Color.white, new Vector2(0, 0)));
            mesh.SetNextIndex(0);
            mesh.SetNextIndex(1);
            mesh.SetNextIndex(2);
            mesh.SetNextIndex(2);
            mesh.SetNextIndex(3);
            mesh.SetNextIndex(0);
        }

        internal void Polygon(uint fill, ReadOnlySpan<Vector2> points, uint stroke = 0, double width = 1)
        {
            Path(points, true);
            if (fill != 0)
            {
                _painter.fillColor = Tint(fill);
                _painter.Fill(FillRule.NonZero);
            }
            if (stroke != 0)
                Stroke(stroke, width);
        }

        internal void Line(double x, double y, double endX, double endY, uint color, double width = 1)
        {
            _painter.BeginPath();
            _painter.MoveTo(ToCanvas(Point(x, y)));
            _painter.LineTo(ToCanvas(Point(endX, endY)));
            Stroke(color, width);
        }

        internal void Rectangle(double x, double y, double width, double height, uint fill) =>
            Polygon(fill, stackalloc Vector2[] { Point(x, y), Point(x + width, y), Point(x + width, y + height), Point(x, y + height) });

        internal void Ellipse(double x, double y, double radiusX, double radiusY, uint fill, uint stroke = 0, double width = 1)
        {
            Span<Vector2> points = stackalloc Vector2[CircleSegments];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = i * 2 * Math.PI / points.Length;
                points[i] = Point(x + Math.Cos(angle) * radiusX, y + Math.Sin(angle) * radiusY);
            }
            Polygon(fill, points, stroke, width);
        }

        internal void Glow(double x, double y, double radius, uint fill)
        {
            const int segments = 36;
            const int rings = 3;
            var mesh = _context.Allocate(1 + segments * rings, segments * (1 + (rings - 1) * 2) * 3);
            var tint = Tint(fill);
            mesh.SetNextVertex(VertexAt(x, y, GlowTint(tint, 1), default));
            bool clockwise = _matrix.m00 * _matrix.m11 - _matrix.m01 * _matrix.m10 >= 0;
            for (int ring = 1; ring <= rings; ring++)
            {
                float distance = (float)ring / rings;
                Color color = GlowTint(tint, 1 - distance);
                int offset = 1 + (ring - 1) * segments;
                for (int i = 0; i < segments; i++)
                {
                    double angle = i * 2 * Math.PI / segments;
                    mesh.SetNextVertex(VertexAt(
                        x + Math.Cos(angle) * radius * distance,
                        y + Math.Sin(angle) * radius * distance, color, default));
                    int a = offset + i;
                    int b = offset + (i + 1) % segments;
                    if (ring == 1)
                        Triangle(mesh, 0, a, b, clockwise);
                    else
                    {
                        Triangle(mesh, a - segments, a, b, clockwise);
                        Triangle(mesh, a - segments, b, b - segments, clockwise);
                    }
                }
            }
        }

        private static Color GlowTint(Color color, float strength)
        {
            // 原版渐变同时把 RGB 与 Alpha 淡到透明黑。按场地中间色补偿 Unity 的线性混合。
            const float stoneGray = 48 / 255f;
            color *= strength;
            float bright = Math.Max(color.r, Math.Max(color.g, color.b));
            float background = Mathf.GammaToLinearSpace(stoneGray);
            float span = Mathf.GammaToLinearSpace(bright) - background;
            if (Math.Abs(span) > .0001f)
            {
                float blended = Mathf.GammaToLinearSpace(Mathf.Lerp(stoneGray, bright, color.a));
                color.a = Mathf.Clamp01((blended - background) / span);
            }
            return color;
        }

        private static void Triangle(MeshWriteData mesh, int center, int a, int b, bool clockwise)
        {
            mesh.SetNextIndex((ushort)center);
            mesh.SetNextIndex((ushort)(clockwise ? a : b));
            mesh.SetNextIndex((ushort)(clockwise ? b : a));
        }

        internal void FloorDisc(NightPoint center, double radius, uint fill, uint stroke = 0, double width = 1)
        {
            var point = NightGeometry.Project(center);
            Ellipse(point.X, point.Y, radius, radius * .60, fill, stroke, width);
        }

        internal void FloorSector(NightPoint center, double radius, double start, double end, uint fill, uint stroke = 0, double width = 1)
        {
            Span<Vector2> points = stackalloc Vector2[ArcSegments + 2];
            points[0] = Point(NightGeometry.Project(center));
            MakeArc(points[1..], center, radius, start, end);
            Polygon(fill, points, stroke, width);
        }

        internal void FloorArc(NightPoint center, double radius, double start, double end, uint color, double width)
        {
            Span<Vector2> points = stackalloc Vector2[ArcSegments + 1];
            MakeArc(points, center, radius, start, end);
            Path(points, false);
            Stroke(color, width);
        }

        internal void Slash(NightArc arc)
        {
            double life = Math.Clamp((double)arc.Ttl / arc.Life, 0, 1);
            double radiusScale = .82 + (1 - life) * .18;
            Span<Vector2> points = stackalloc Vector2[(ArcSegments + 1) * 2];
            var outer = points[..(ArcSegments + 1)];
            MakeArc(outer, arc.Position, arc.Radius * radiusScale, arc.Start, arc.End);
            MakeArc(points[(ArcSegments + 1)..], arc.Position, arc.Radius * (radiusScale - .27), arc.End, arc.Start);

            Save();
            Opacity = (float)life * .90f;
            Polygon(WithAlpha(arc.Color, .35), points);
            Path(outer, false);
            Opacity = (float)life;
            Stroke(WithAlpha(arc.Color, .065), arc.Thick ? 28 : 16);
            Stroke(WithAlpha(arc.Color, .11), arc.Thick ? 17 : 10);
            Stroke(WithAlpha(arc.Color, .22), arc.Thick ? 9 : 5);
            Stroke(arc.Color, arc.Thick ? 5 : 3);
            Restore();
        }

        private void Path(ReadOnlySpan<Vector2> points, bool close)
        {
            _painter.BeginPath();
            _painter.MoveTo(ToCanvas(points[0]));
            for (int i = 1; i < points.Length; i++)
                _painter.LineTo(ToCanvas(points[i]));
            if (close)
                _painter.ClosePath();
        }

        private void Stroke(uint color, double width)
        {
            if (width <= 0 || Opacity <= 0)
                return;
            _painter.strokeColor = Tint(color);
            float horizontalScale = new Vector2(_matrix.m00, _matrix.m10).magnitude;
            _painter.lineWidth = (float)width * (horizontalScale > 0 ? horizontalScale : _scale);
            _painter.Stroke();
        }

        private static void MakeArc(Span<Vector2> points, NightPoint center, double radius, double start, double end)
        {
            for (int i = 0; i < points.Length; i++)
            {
                double angle = start + (end - start) * i / (points.Length - 1);
                points[i] = Point(NightGeometry.Project(center + NightPoint.Unit(angle) * radius));
            }
        }

        private Vertex VertexAt(double x, double y, Color tint, Vector2 uv)
        {
            Vector2 point = ToCanvas(Point(x, y));
            return new Vertex { position = new Vector3(point.x, point.y, Vertex.nearZ), tint = tint, uv = uv };
        }

        private Vector2 ToCanvas(Vector2 point) => _matrix.MultiplyPoint3x4(point);

        private Color Tint(uint color)
        {
            Color result = ColorOf(color);
            result.a *= Opacity;
            return result;
        }

        internal static Vector2 Point(double x, double y) => new((float)x, (float)y);
        internal static Vector2 Point(NightPoint point) => Point(point.X, point.Y);
        internal static Color ColorOf(uint rgba) => new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
        internal static uint WithAlpha(uint color, double alpha) => (color & 0xffffff00u) | (uint)Math.Clamp((int)Math.Round(alpha * 255), 0, 255);
    }
}
