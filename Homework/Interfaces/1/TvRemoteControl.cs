using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces._1
{
    public class TvRemoteControl : IRemoteControl
    {
        public string Name { get; set; }
        public bool State { get; set; }
        public int Channel { set; get; }
        public TvRemoteControl(string name, bool state, int channel)
        {
            Name = name;
            State = state;
            Channel = channel;
        }

        public void TurnOn()
        {
            Console.WriteLine("TV is on!");
            State = true;
        }
        public void TurnOff()
        {
            Console.WriteLine("TV is off!");
            State = false;
        }
        public void SetChannel(int channel)
        {
            Console.WriteLine($"TV channel was set to: {channel}");
            Channel = channel;
        }

        public override string ToString()
        {
            return $"Name: {Name}\nChannel: {Channel}";
        }


    }
}
