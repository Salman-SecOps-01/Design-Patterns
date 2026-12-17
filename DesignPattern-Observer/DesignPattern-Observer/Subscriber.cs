using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_Observer
{
    class Subscriber : IObserver
    {
        private string name;

        public Subscriber(string name)
        {
            this.name = name;
        }

        public void Update(string video)
        {
            Console.WriteLine(
            name + " received notification: " + video
            );
        }
    }
}