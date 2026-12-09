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
        public virtual void Execute()
        {
            // Default nothing
        }
    }

}
