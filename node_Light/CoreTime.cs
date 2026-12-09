using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace node_Light
{
    internal class CoreTime
    {
        Stopwatch mainTimer = new Stopwatch();
        public double TotalTime { get; private set; }
        public double DeltaTime { get; private set; }
        public double Bpm { get; set; } = 120;
        public double BeatTime => TotalTime * (Bpm / 60.0);
        public void TimerStart()
        {
            mainTimer.Start();
        }
        public void TimerReset()
        {
            mainTimer.Restart();
            TotalTime = 0;
            DeltaTime = 0;
        }
        public void TimerStop()
        {
            mainTimer.Stop();
        }
        public void TimerUpdate()
        {
            double current = mainTimer.Elapsed.TotalSeconds;
            DeltaTime = current - TotalTime;
            TotalTime = current;
        }

    }
}
