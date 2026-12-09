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
        NodeRun runtime = new NodeRun();
        CoreTime coreTime = new CoreTime();
        public MainWindow()
        {
            InitializeComponent();
            runtime.Nodes.Add(new Timernode());
            runtime.Nodes.Add(new Consolenode());
            runtime.Wires.Add(new Wires(runtime.Nodes[0].Outputs[0], runtime.Nodes[1].Inputs[0]));

            coreTime.TimerStart();
            CompositionTarget.Rendering += OnRender;
            runtime.Build();

            Rectangle box = new Rectangle { Width = 100,
                Height = 100,
                Fill = Brushes.Red
            };
            NodeCanvas.Children.Add(box);
        }
        private void OnRender(object sender, EventArgs e)
        {
            coreTime.TimerUpdate();
            runtime.Run(coreTime);
        }
    }
}