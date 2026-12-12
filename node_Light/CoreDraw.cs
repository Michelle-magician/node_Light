using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace node_Light
{
    class NodeView : Border
    {
        public Nodes Model { get; }
        protected StackPanel BodyPanel { get; } = new StackPanel();
        private Canvas parentCanvas;
        private bool isDragging = false;
        private Point clickOffset;
        public event Action Moved;
        public event Action<NodeView> DeleteRequested;
        public List<PortView> InputPortViews { get; } = new List<PortView>();
        public List<PortView> OutputPortViews { get; } = new List<PortView>();
        public NodeView(Nodes model, Canvas canvas, string title)
        {
            Model = model;
            parentCanvas = canvas;
            StackPanel stackPanel = new StackPanel();
            this.Child = stackPanel;
            this.MinWidth = 140;
            this.CornerRadius = new System.Windows.CornerRadius(6, 6, 0, 0);
            this.Background = new SolidColorBrush(Color.FromRgb(173, 173, 173));
            Border header = new Border
            {
                CornerRadius = new System.Windows.CornerRadius(6, 6, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(153, 153, 153)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(204, 105, 96)),
                BorderThickness = new System.Windows.Thickness(2),
                Child = new TextBlock { Text = title, Foreground = Brushes.White, Margin = new Thickness(6, 3, 6, 3) }
            };
            stackPanel.Children.Add(header);

            //Grid in Node
            Grid contentGrid = new Grid();
            StackPanel inputPanel = new StackPanel();
            StackPanel outputPanel = new StackPanel();
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star)});
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(inputPanel, 0);
            Grid.SetColumn(BodyPanel, 1);
            Grid.SetColumn(outputPanel, 2);
            contentGrid.Children.Add(inputPanel);
            contentGrid.Children.Add(BodyPanel);
            contentGrid.Children.Add(outputPanel);
            stackPanel.Children.Add(contentGrid);
            
            //Ports in Grid in Node
            foreach (var input in model.Inputs)
            {
                var portView = new PortView(input, true, this);
                inputPanel.Children.Add(portView);
                InputPortViews.Add(portView);
            }
            foreach (var output in model.Outputs)
            {
                var portView = new PortView(output, false, this);
                outputPanel.Children.Add(portView);
                OutputPortViews.Add(portView);
            }

            //Header Move
            header.MouseLeftButtonDown += (s, e) =>
            {
                isDragging = true;
                clickOffset = e.GetPosition(this);
                header.CaptureMouse();
            };
            header.MouseMove += (s, e) =>
            {
                if (isDragging)
                {
                    var position = e.GetPosition(parentCanvas);
                    Canvas.SetLeft(this, position.X - clickOffset.X);
                    Canvas.SetTop(this, position.Y - clickOffset.Y);
                    Moved?.Invoke();
                }
            };
            header.MouseLeftButtonUp += (s, e) =>
            {
                isDragging = false;
                header.ReleaseMouseCapture();
            };

            //Header Menu sys☆ I think ContextMenu is crazy sys
            ContextMenu headerMenu = new ContextMenu();
            MenuItem deleteItem = new MenuItem { Header = "delete" };
            deleteItem.Click += (s, e) =>
            {
                DeleteRequested?.Invoke(this);
            };
            headerMenu.Items.Add(deleteItem);

            //Header Menu Open sys☆
            header.MouseRightButtonDown += (s, e) =>
            {
                e.Handled = true;
                headerMenu.PlacementTarget = header;
                headerMenu.IsOpen = true;
            };
        }
        public virtual void UpdateView() { }
    }
    class PortView : Border
    {
        public Ports Model { get; }
        public bool IsInput { get; }
        public NodeView OwnerView { get; }
        public event Action<PortView> Pressed;
        public event Action<PortView> Released;
        public event Action<PortView> RightClicked;
        public PortView(Ports model, bool isInput, NodeView nodeView)
        {
            Model = model;
            IsInput = isInput;
            OwnerView = nodeView;
            
            this.Margin = isInput ? new Thickness(-6, 4, 4, 4) : new Thickness(4, 4, -6, 4);
            this.Width = 12;
            this.Height = 12;
            this.Background = new SolidColorBrush(Color.FromRgb(204, 105, 96));
            this.CornerRadius = new CornerRadius(6);
            
            this.MouseLeftButtonDown += (s, e) =>
            {
                Pressed?.Invoke(this);
                e.Handled = true;
            };
            this.MouseLeftButtonUp += (s, e) =>
            {
                Released?.Invoke(this);
                e.Handled = true;
            };
            this.MouseRightButtonDown += (s, e) =>
            {
                RightClicked?.Invoke(this);
                e.Handled = true;
            };
        }
        public Point GetCenter(Canvas canvas)
        {
            Point center = new Point(this.ActualWidth / 2, this.ActualHeight / 2);
            return this.TransformToAncestor(canvas).Transform(center);
        }
    }
    class WireView : Border
    {
        public PortView FromPort { get; }
        public PortView ToPort { get; }
        public Line Line { get; } = new Line();
        private Canvas parentCanvas;
        public Wires Model { get; }
        public WireView(Wires model,PortView fromPort, PortView toPort, Canvas canvas)
        {
            Model = model;
            FromPort = fromPort;
            ToPort = toPort;
            parentCanvas = canvas;
            Line.Stroke = new SolidColorBrush(Color.FromRgb(204, 105, 96));
            Line.StrokeThickness = 2;
            Line.IsHitTestVisible = false;
        }
        public void UpdatePosition()
        {
            //to follow my owner Node!
            Point start = FromPort.GetCenter(parentCanvas);
            Point end = ToPort.GetCenter(parentCanvas);
            Line.X1 = start.X;
            Line.Y1 = start.Y;
            Line.X2 = end.X;
            Line.Y2 = end.Y;
        }
    }
}
