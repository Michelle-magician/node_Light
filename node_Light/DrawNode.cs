using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace node_Light
{
    class NodeView : Border
    {
        protected Nodes Model { get; }
        protected StackPanel BodyPanel { get; } = new StackPanel();
        private Canvas parentCanvas;
        private bool isDragging = false;
        private Point clickOffset;
        public NodeView(Nodes model, Canvas canvas, string title)
        {
            Model = model;
            parentCanvas = canvas;
            StackPanel stackPanel = new StackPanel();
            this.Child = stackPanel;
            this.MinWidth = 140;
            this.Background = System.Windows.Media.Brushes.LightGray;
            this.BorderBrush = System.Windows.Media.Brushes.Black;
            this.BorderThickness = new System.Windows.Thickness(1);
            this.CornerRadius = new System.Windows.CornerRadius(6,6,0,0);
            Border header = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(45, 45, 48)),
                Child = new TextBlock { Text = title, Foreground = Brushes.White, Margin = new Thickness(6, 3, 6, 3) }
            };
            stackPanel.Children.Add(header);
            stackPanel.Children .Add(BodyPanel);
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
                }
            };
            header.MouseLeftButtonUp += (s, e) =>
            {
                isDragging = false;
                header.ReleaseMouseCapture();
            };
        }
        public virtual void UpdateView() { }
    }
}
