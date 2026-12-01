using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance
{
    internal class Device
    {
        protected string _name;
        protected string _characteristics;

        public Device(string name, string characteristics)
        {
            _name = name;
            _characteristics = characteristics;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Base sound");
        }

        public virtual void Show()
        {
            Console.WriteLine(_name);
        }

        public virtual void Desc()
        {
            Console.WriteLine(_characteristics);
        }
    }

    internal class Kettle : Device
    {
        public Kettle(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine($"{_name} made a sound psshhhh");
        }

        public override void Desc()
        {
            Console.WriteLine($"Very fascinating {_name}. {_characteristics}");
        }
    }

    internal class Microwave : Device
    {
        public Microwave(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine($"{_name} made a sound pip pip pip");
        }

        public override void Desc()
        {
            Console.WriteLine($"Very amazing {_name}. {_characteristics}");
        }
    }

    internal class Car : Device
    {
        public Car(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine($"{_name} made a sound wrum wrum");
        }

        public override void Desc()
        {
            Console.WriteLine($"Very great {_name}. {_characteristics}");
        }
    }

    internal class Steamship : Device
    {
        public Steamship(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine($"{_name} made a sound wshwshwsh");
        }

        public override void Desc()
        {
            Console.WriteLine($"Very interesting {_name}. {_characteristics}");
        }
    }
}
