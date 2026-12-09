using System;
using System.Collections.Generic;
using System.Text;

namespace node_Light
{
    internal class TestNode : Nodes
    {
        public TestNode()
        {
            Inputs.Add(new Ports(this));
            Outputs.Add(new Ports(this));
        }
        public override void Execute()
        {
            if (Inputs[0].Value >= 0)
            {
                Outputs[0].Value = Inputs[0].Value / 2;
            }
            else
            {
                Outputs[0].Value = Inputs[0].Value * 2;
            }
        }
    }
    internal class Consolenode : Nodes
    {
        public Consolenode()
        {
            Inputs.Add(new Ports(this));
        }
        public override void Execute()
        {
            System.Diagnostics.Debug.WriteLine(Inputs[0].Value);
        }
    }
}
