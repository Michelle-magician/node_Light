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
        List<WireView> wireViews = new List<WireView>();
        private MatrixTransform canvasTransform = new MatrixTransform();
        private bool isPanning = false;
        private Point lastMousePos;
        private PortView draggingPort = null;
        private Line tempLine = null;
        private void ConnectPorts(PortView fromPort, PortView toPort)
        {
            foreach (var w in wireViews)
            {
                if (w.FromPort == fromPort && w.ToPort == toPort) return;
            }
            WireView oldWire = null;
            foreach (var w in wireViews)
            {
                if (w.ToPort == toPort)
                {
                    oldWire = w;
                    break;
                }
            }
            if (oldWire != null) RemoveWire(oldWire);
            var wireModel = new Wires(fromPort.Model, toPort.Model);
            runtime.Wires.Add(wireModel);
            var wireView = new WireView(wireModel, fromPort, toPort, NodeCanvas);
            NodeCanvas.Children.Add(wireView.Line);
            wireViews.Add(wireView);
            fromPort.OwnerView.Moved += wireView.UpdatePosition;
            toPort.OwnerView.Moved += wireView.UpdatePosition;
            wireView.UpdatePosition();
            runtime.Build();
        }
        private void RemoveWire(WireView wireView)
        {
            runtime.Wires.Remove(wireView.Model);
            NodeCanvas.Children.Remove(wireView.Line);
            wireView.FromPort.OwnerView.Moved -= wireView.UpdatePosition;
            wireView.ToPort.OwnerView.Moved -= wireView.UpdatePosition;
            wireViews.Remove(wireView);
            runtime.Build();
        }
        private void RegisterPorts(NodeView nodeView)
        {
            foreach (var port in nodeView.InputPortViews)
            {
                port.Pressed += OnPortPressed;
                port.Released += OnPortReleased;
                port.RightClicked += OnPortRightClicked;
            }
            foreach (var port in nodeView.OutputPortViews)
            {
                port.Pressed += OnPortPressed;
                port.Released += OnPortReleased;
                port.RightClicked += OnPortRightClicked;
            }
        }
        private void CancelWireDrag()
        {
            if(tempLine != null)
            {
                NodeCanvas.Children.Remove(tempLine);
                tempLine = null;
            }
            draggingPort = null;
        }
        private void OnPortPressed(PortView port)
        {
            draggingPort = port;
            Point start = port.GetCenter(NodeCanvas);
            tempLine = new Line
            {
                X1 = start.X,
                Y1 = start.Y,
                X2 = start.X,
                Y2 = start.Y,
                Stroke = Brushes.White,
                StrokeThickness = 2,
                IsHitTestVisible = false
            };
            NodeCanvas.Children.Add(tempLine);
        }
        private void OnPortReleased(PortView targetPort)
        {
            if (draggingPort == null) return;
            if (draggingPort.IsInput != targetPort.IsInput && draggingPort.OwnerView != targetPort.OwnerView)
            {
                PortView fromPort = draggingPort.IsInput ? targetPort : draggingPort;
                PortView toPort = draggingPort.IsInput ? draggingPort : targetPort;
                ConnectPorts(fromPort, toPort);
            }
            CancelWireDrag();
        }
        private void OnPortRightClicked(PortView port)
        {
            List<WireView> targets = new List<WireView>();
            foreach (var w in wireViews)
            {
                if (w.FromPort == port || w.ToPort == port)
                {
                    targets.Add(w);
                }
            }
            foreach (var w in targets)
            {
                RemoveWire(w);
            }
        }
        private void AddNode(Nodes model, string title, double x, double y)
        {
            runtime.Nodes.Add(model);
            var view = new NodeView(model, NodeCanvas, title);
            Canvas.SetLeft(view, x);
            Canvas.SetTop(view, y);
            NodeCanvas.Children.Add(view);
            nodeViews.Add(view);
            RegisterPorts(view);
            view.DeleteRequested += RemoveNode;
            runtime.Build();
        }
        private void RemoveNode(NodeView nodeView)
        {
            List<WireView> targets = new List<WireView>();
            foreach (var w in wireViews)
            {
                if (w.FromPort.OwnerView == nodeView || w.ToPort.OwnerView == nodeView)
                {
                    //connect delete
                    targets.Add(w);
                }
            }
            foreach (var w in targets)
            {
                //simple to delete
                RemoveWire(w);
            }
            //I need to delete event. So,Im feeling bad.
            foreach (var port in nodeView.InputPortViews)
            {
                port.Pressed -= OnPortPressed;
                port.Released -= OnPortReleased;
                port.RightClicked -= OnPortRightClicked;
            }
            foreach (var port in nodeView.OutputPortViews)
            {
                port.Pressed -= OnPortPressed;
                port.Released -= OnPortReleased;
                port.RightClicked -= OnPortRightClicked;
            }
            //It kill itself. But,it have never been there.
            nodeView.DeleteRequested -= RemoveNode;
            runtime.Nodes.Remove(nodeView.Model);
            NodeCanvas.Children.Remove(nodeView);
            nodeViews.Remove(nodeView);
            runtime.Build();
        }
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
                if (draggingPort != null && tempLine != null)
                {
                    Point pos = e.GetPosition(NodeCanvas);
                    tempLine.X2 = pos.X;
                    tempLine.Y2 = pos.Y;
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
            ViewPort.MouseLeftButtonUp += (s, e) => CancelWireDrag();

            /* add node test
            var timerNode = new Timernode();
            var consoleNode = new Consolenode();
            runtime.Nodes.Add(timerNode);
            runtime.Nodes.Add(consoleNode);
            //runtime.Wires.Add(new Wires(runtime.Nodes[0].Outputs[0], runtime.Nodes[1].Inputs[0]));
            var timerNodeView = new NodeView(timerNode, NodeCanvas, "Timer");
            var consoleNodeView = new NodeView(consoleNode, NodeCanvas, "Console");
            NodeCanvas.Children.Add(timerNodeView);
            NodeCanvas.Children.Add(consoleNodeView);
            nodeViews.Add(timerNodeView);
            nodeViews.Add(consoleNodeView);
            RegisterPorts(timerNodeView);
            RegisterPorts(consoleNodeView);
            */
            /* for test
            var wireView = new WireView(timerNodeView.OutputPortViews[0], consoleNodeView.InputPortViews[0], NodeCanvas);
            NodeCanvas.Children.Add(wireView.Line);
            timerNodeView.Moved += wireView.UpdatePosition;
            consoleNodeView.Moved += wireView.UpdatePosition;
            this.Loaded += (s, e) =>
            {
                wireView.UpdatePosition();
            };
            */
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

        private void Button_Timer(object sender, RoutedEventArgs e)
        {
            AddNode(new Timernode(), "Timer", 100, 100);
        }
        private void Button_Console(object sender, RoutedEventArgs e)
        {
            AddNode(new Consolenode(), "Console", 300, 100);
        }
        private void Button_Test(object sender, RoutedEventArgs e)
        {
            AddNode(new Testnode(), "Test", 500, 100);
        }
        private void Button_Switch(object sender, RoutedEventArgs e)
        {
            AddNode(new Switchnode(), "Switch", 500, 100);
        }
    }
}