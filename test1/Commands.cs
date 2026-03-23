using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using System.Drawing;
using System.Windows.Forms.Integration;
using test1.Services;
using test1.View;

namespace test1.Commands
{
    public class Commands
    {
        private static PaletteSet _ps;

        [CommandMethod("SHOWPALETTE")]
        public void ShowPalette()
        {
            if (_ps == null)
            {
                _ps = new PaletteSet("Shape Tool");
                _ps.Size = new Size(300, 400);

                var host = new ElementHost();
                host.Dock = System.Windows.Forms.DockStyle.Fill;
                host.Child = new test1.View.ShapeView();

                _ps.Add("Shapes", host);
            }

            _ps.Visible = true;
        }
        [CommandMethod("DRAW_SQUARE")]
        public void CmdDrawSquare()
        {
            DrawService.DrawSquare();
        }

        [CommandMethod("DRAW_CIRCLE")]
        public void CmdDrawCircle()
        {
            DrawService.DrawCircle();
        }

        [CommandMethod("DRAW_TRIANGLE")]
        public void CmdDrawTriangle()
        {
            DrawService.DrawTriangle();
        }

        [CommandMethod("DRAW_RECT")]
        public void CmdDrawRect()
        {
            DrawService.DrawRectangle();
        }

    }
}