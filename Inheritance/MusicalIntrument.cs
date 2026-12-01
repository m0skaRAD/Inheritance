using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance
{
    internal class MusicalIntrument
    {
        protected string _name;
        protected string _characteristics;

        public MusicalIntrument(string name, string characteristics)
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
        public virtual void History()
        {
            Console.WriteLine("Base history");
        }

    }
    internal class Violin : MusicalIntrument
    {
        public Violin(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("Vouvouvou");
        }
        public override void Show()
        {
            Console.WriteLine(_name);
        }
        public override void Desc()
        {
            Console.WriteLine($"Very interesting. {_characteristics}");
        }
        public override void History()
        {
            Console.WriteLine("Was made a lot ov years ago");
        }
    }
    internal class Trombone : MusicalIntrument
    {
        public Trombone(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("BooBooBoo");
        }
        public override void Show()
        {
            Console.WriteLine(_name);
        }
        public override void Desc()
        {
            Console.WriteLine($"Very fascinating. {_characteristics}");
        }
        public override void History()
        {
            Console.WriteLine("Was made yesterday");
        }
    }
    internal class Ukulele : MusicalIntrument
    {
        public Ukulele(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("BriBriBri");
        }
        public override void Show()
        {
            Console.WriteLine(_name);
        }
        public override void Desc()
        {
            Console.WriteLine($"Very amazing. {_characteristics}");
        }
        public override void History()
        {
            Console.WriteLine("Was made 2 days ago");
        }
    }
    internal class Cello : MusicalIntrument
    {
        public Cello(string name, string characteristics) : base(name, characteristics)
        {
        }

        public override void Sound()
        {
            Console.WriteLine("BluBluBlu");
        }
        public override void Show()
        {
            Console.WriteLine(_name);
        }
        public override void Desc()
        {
            Console.WriteLine($"Very great. {_characteristics}");
        }
        public override void History()
        {
            Console.WriteLine("Was made 15 years ago");
        }
    }

}
