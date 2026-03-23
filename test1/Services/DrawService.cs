using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.EditorInput;

namespace test1.Services
{
    public static class DrawService
    {
        // Hàm lấy điểm bằng chuột
        private static Point3d GetPoint(Editor ed)
        {
            PromptPointResult res = ed.GetPoint("\nChọn điểm: ");
            return res.Status == PromptStatus.OK ? res.Value : Point3d.Origin;
        }

        public static void DrawSquare()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var db = doc.Database;
            var ed = doc.Editor;

            var p = GetPoint(ed);

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                double size = 100;

                Polyline pl = new Polyline();
                pl.AddVertexAt(0, new Point2d(p.X, p.Y), 0, 0, 0);
                pl.AddVertexAt(1, new Point2d(p.X + size, p.Y), 0, 0, 0);
                pl.AddVertexAt(2, new Point2d(p.X + size, p.Y + size), 0, 0, 0);
                pl.AddVertexAt(3, new Point2d(p.X, p.Y + size), 0, 0, 0);
                pl.Closed = true;

                btr.AppendEntity(pl);
                tr.AddNewlyCreatedDBObject(pl, true);

                tr.Commit();
            }
        }

        public static void DrawCircle()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var db = doc.Database;
            var ed = doc.Editor;

            var p = GetPoint(ed);

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                Circle c = new Circle(p, Vector3d.ZAxis, 50);

                btr.AppendEntity(c);
                tr.AddNewlyCreatedDBObject(c, true);

                tr.Commit();
            }
        }

        public static void DrawTriangle()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var db = doc.Database;
            var ed = doc.Editor;

            var p = GetPoint(ed);

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                Polyline pl = new Polyline();
                pl.AddVertexAt(0, new Point2d(p.X, p.Y), 0, 0, 0);
                pl.AddVertexAt(1, new Point2d(p.X + 100, p.Y), 0, 0, 0);
                pl.AddVertexAt(2, new Point2d(p.X + 50, p.Y + 100), 0, 0, 0);
                pl.Closed = true;

                btr.AppendEntity(pl);
                tr.AddNewlyCreatedDBObject(pl, true);

                tr.Commit();
            }
        }

        public static void DrawRectangle()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var db = doc.Database;
            var ed = doc.Editor;

            var p = GetPoint(ed);

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                Polyline pl = new Polyline();
                pl.AddVertexAt(0, new Point2d(p.X, p.Y), 0, 0, 0);
                pl.AddVertexAt(1, new Point2d(p.X + 150, p.Y), 0, 0, 0);
                pl.AddVertexAt(2, new Point2d(p.X + 150, p.Y + 80), 0, 0, 0);
                pl.AddVertexAt(3, new Point2d(p.X, p.Y + 80), 0, 0, 0);
                pl.Closed = true;

                btr.AppendEntity(pl);
                tr.AddNewlyCreatedDBObject(pl, true);

                tr.Commit();
            }
        }
    }
}