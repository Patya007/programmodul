using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба
{
    public class Animal
    {
        public string Name { get; set;}
        public int Age { get; set; }

        public virtual string Speak()
        {
            return "Animal sound";
        }
    }
    public class Dog: Animal
    {
        public override string Speak()
        {
            return "Woof!";
        }
    }
    public class Cat: Animal
    {
        public override string Speak()
        {
            return "Meow!";
        }
    }


}
