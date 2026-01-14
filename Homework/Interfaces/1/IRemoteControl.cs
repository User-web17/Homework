using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces._1
{
    public interface IRemoteControl
    {
        string Name { get; set; }
        bool State { get; set; }
        int Channel { get; set; }

        void TurnOn();
        void TurnOff();
        void SetChannel(int channel);
    }
}
