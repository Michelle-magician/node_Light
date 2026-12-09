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
        public override void Execute(CoreTime time)
        {
            if (Inputs[0].Value >= 0)
            {
                Outputs[0].Value = Inputs[0].Value + time.DeltaTime;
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
        public override void Execute(CoreTime time)
        {
            System.Diagnostics.Debug.WriteLine(Inputs[0].Value);
        }
    }
    internal class Timernode : Nodes
    {
        public Timernode()
        {
            Outputs.Add(new Ports(this));
        }
        public override void Execute(CoreTime time)
        {
            Outputs[0].Value = time.TotalTime;
        }
    }
}
