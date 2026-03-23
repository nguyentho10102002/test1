using System.Windows.Input;
using test1.Utils;
using test1.Services;
using Autodesk.AutoCAD.ApplicationServices;

namespace test1.ViewModel
{
    public class ShapeViewModel
    {
        public ICommand DrawSquareCommand { get; }
        public ICommand DrawCircleCommand { get; }
        public ICommand DrawTriangleCommand { get; }
        public ICommand DrawRectangleCommand { get; }

        public ShapeViewModel()
        {
            DrawSquareCommand = new RelayCommand(_ =>
            {
                Application.DocumentManager.MdiActiveDocument.SendStringToExecute("DRAW_SQUARE ", true, false, false);
            });

            DrawCircleCommand = new RelayCommand(_ =>
            {
                Application.DocumentManager.MdiActiveDocument.SendStringToExecute("DRAW_CIRCLE ", true, false, false);
            });

            DrawTriangleCommand = new RelayCommand(_ =>
            {
                Application.DocumentManager.MdiActiveDocument.SendStringToExecute("DRAW_TRIANGLE ", true, false, false);
            });

            DrawRectangleCommand = new RelayCommand(_ =>
            {
                Application.DocumentManager.MdiActiveDocument.SendStringToExecute("DRAW_RECT ", true, false, false);
            });
        }
    }
}