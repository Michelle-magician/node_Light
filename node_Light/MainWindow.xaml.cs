using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;

namespace node_Light
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            TestNode testn1 = new TestNode();
            TestNode testn2 = new TestNode();
            Consolenode consolenode = new Consolenode();

            testn1.Inputs[0].Value = -50;
            
            Wires wire1 = new Wires(testn1.Outputs[0], testn2.Inputs[0]);
            Wires wire2 = new Wires(testn2.Outputs[0], consolenode.Inputs[0]);

            testn1.Execute();
            wire1.Move();
            testn2.Execute();
            wire2.Move();
            consolenode.Execute();
        }
    }
}