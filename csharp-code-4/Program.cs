using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
  class Program
  {
    static void Main(string[] args)
    {
      Animal whiskers = new Animal()
      {
        Name = "Whiskers",
        Sound = "Meow"
      };

      Dog grover = new Dog()
      {
        Name = "Grover",
        Sound = "Woof",
        Sound2 = "Grrrrr"
      };

      // Demonstrate changing the protected
      // field sound
      grover.Sound = "Woooooof";

      whiskers.MakeSound();
      grover.MakeSound();

      
    }
  }
}
