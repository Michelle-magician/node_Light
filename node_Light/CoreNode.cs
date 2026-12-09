using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;

namespace node_Light
{
    internal class Ports
    {
        public double Value { get; set; }
        public Nodes Owner { get; set; }
        public Ports(Nodes owner)
        {
            Owner = owner;
        }
    }
    internal class Wires
    {
        public Ports FromPort { get; set; }
        public Ports ToPort { get; set; }
        public Wires(Ports fromPort, Ports toPort)
        {
            FromPort = fromPort;
            ToPort = toPort;
        }
        public void Move()
        {
            ToPort.Value = FromPort.Value;
        }
    }
    internal class Nodes
    {
        public List<Ports> Inputs { get; set; } = new List<Ports>();
        public List<Ports> Outputs { get; set; } = new List<Ports>();
        public virtual void Execute(CoreTime time)
        {
            // Default nothing
        }
    }

    internal class NodeRun
    {
        public List<Nodes> Nodes { get; set; } = new List<Nodes>();
        public List<Wires> Wires { get; set; } = new List<Wires>();

        public void Run(CoreTime time)
        {
            Dictionary<Nodes, int> waitCount = new Dictionary<Nodes, int>();
            Queue<Nodes> queue = new Queue<Nodes>();
            foreach (var node in Nodes)
            {
                waitCount[node] = 0;
            }
            foreach (var wire in Wires)
            {
                waitCount[wire.ToPort.Owner] += 1;
            }
            foreach (var node in Nodes)
            {
                if (waitCount[node] == 0)
                {
                    queue.Enqueue(node);
                }
            }
            while (queue.Count > 0)
            {
                Nodes current = queue.Dequeue();
                current.Execute(time);
                foreach (var wire in Wires)
                {
                    if (wire.FromPort.Owner == current)
                    {
                        wire.Move();
                        waitCount[wire.ToPort.Owner] -= 1;
                        if (waitCount[wire.ToPort.Owner] == 0)
                        {
                            queue.Enqueue(wire.ToPort.Owner);
                        }
                    }
                }
            }
        }
    }
}
