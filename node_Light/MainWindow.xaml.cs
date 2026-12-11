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
        List<NodeView> nodeViews = new List<NodeView>();
        private MatrixTransform canvasTransform = new MatrixTransform();
        private bool isPanning = false;
        private Point lastMousePos;
        public MainWindow()
        {
            InitializeComponent();
            NodeCanvas.RenderTransform = canvasTransform;
            ViewPort.MouseRightButtonDown += (s, e) =>
            {
                isPanning = true;
                lastMousePos = e.GetPosition(ViewPort);
                ViewPort.CaptureMouse();
            };
            ViewPort.MouseMove += (s, e) =>
            {
                if (isPanning)
                {
                    Point pos = e.GetPosition(ViewPort);
                    Matrix matrix = canvasTransform.Matrix;
                    matrix.Translate(pos.X - lastMousePos.X, pos.Y - lastMousePos.Y);
                    canvasTransform.Matrix = matrix;
                    lastMousePos = pos;
                }
            };
            ViewPort.MouseRightButtonUp += (s, e) =>
            {
                isPanning = false;
                ViewPort.ReleaseMouseCapture();
            };
            ViewPort.MouseWheel += (s, e) =>
            {
                Point pos = e.GetPosition(ViewPort);
                double scale = e.Delta > 0 ? 1.1 : 1.0 / 1.1;
                Matrix matrix = canvasTransform.Matrix;
                matrix.ScaleAt(scale, scale, pos.X, pos.Y);
                canvasTransform.Matrix = matrix;
                ZoomStatusText.Text = $"Zoom: {matrix.M11 * 100:0}%";
            };

            var timerNode = new Timernode();
            var consoleNode = new Consolenode();
            runtime.Nodes.Add(timerNode);
            runtime.Nodes.Add(consoleNode);
            runtime.Wires.Add(new Wires(runtime.Nodes[0].Outputs[0], runtime.Nodes[1].Inputs[0]));
            var timerNodeView = new NodeView(timerNode, NodeCanvas, "Timer");
            var consoleNodeView = new NodeView(consoleNode, NodeCanvas, "Console");
            NodeCanvas.Children.Add(timerNodeView);
            NodeCanvas.Children.Add(consoleNodeView);
            nodeViews.Add(timerNodeView);
            nodeViews.Add(consoleNodeView);

            var wireView = new WireView(timerNodeView.OutputPortViews[0], consoleNodeView.InputPortViews[0], NodeCanvas);
            NodeCanvas.Children.Add(wireView.Line);
            timerNodeView.Moved += wireView.UpdatePosition;
            consoleNodeView.Moved += wireView.UpdatePosition;
            this.Loaded += (s, e) =>
            {
                wireView.UpdatePosition();
            };

            coreTime.TimerStart();

            CompositionTarget.Rendering += OnRender;
            runtime.Build();
        }
        private void OnRender(object sender, EventArgs e)
        {
            coreTime.TimerUpdate();
            runtime.Run(coreTime);
            foreach (NodeView nodeView in nodeViews)
            {
                nodeView.UpdateView();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}