using test1.ViewModel;
using System.Windows.Controls;


namespace test1.View
{
    public partial class ShapeView : UserControl
    {
        public ShapeView()
        {
            InitializeComponent();
            DataContext = new ShapeViewModel();
        }
    }
}