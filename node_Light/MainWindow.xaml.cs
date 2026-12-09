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
            Runtime runtime = new Runtime();
            runtime.Nodes.Add(new TestNode());
            runtime.Nodes.Add(new Consolenode());
            runtime.Nodes.Add(new TestNode());
            runtime.Wires.Add(new Wires(runtime.Nodes[0].Outputs[0], runtime.Nodes[1].Inputs[0]));
            runtime.Wires.Add(new Wires(runtime.Nodes[2].Outputs[0], runtime.Nodes[0].Inputs[0]));
            runtime.Nodes[2].Inputs[0].Value = -20;
            runtime.Run();
        }
    }
}