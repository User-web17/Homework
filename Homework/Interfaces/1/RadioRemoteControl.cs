using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Homework.Interfaces._1
{
    public class RadioRemoteControl : IRemoteControl
    {
        public string Name { get; set; }
        public bool State { get; set; }
        public int Channel { set; get; }
        public RadioRemoteControl(string name, bool state, int channel)
        {
            Name = name;
            State = state;
            Channel = channel;
        }

        public void TurnOn()
        {
            Console.WriteLine("Radio is on!");
            State = true;
        }
        public void TurnOff()
        {
            Console.WriteLine("Radio is off!");
            State = false;
        }
        public void SetChannel(int channel)
        {
            Console.WriteLine($"Radio channel was set to: {channel}");
            Channel = channel;
        }

        public override string ToString()
        {
            return $"Name: {Name}\nChannel: {Channel}";
        }

    }
}
