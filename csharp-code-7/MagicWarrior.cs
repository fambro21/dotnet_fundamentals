using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
  // Now we will inherit from Warrior and add on the additional
  // ability of teleporting using our Teleports interface
  class MagicWarrior : Warrior
  {
    // The bigger the number the more likely the change
    // of successfully teleporting (100 Max Value)
    int teleportChange = 0;

    // Add interface functionality 
    CanTeleport teleportType = new CanTeleport();

    public MagicWarrior(string name = "Warrior",
        double health = 0,
        double attkMax = 0,
        double blockMax = 0,
        int teleportChange = 0) : base(name, health, attkMax, blockMax)
    {
      this.teleportChange = teleportChange;
    }

    // We'll inherit all properties and methods in the Warrior
    // class but we'll override block
    public override double Block()
    {
      // Generate a random alue from 1 to 100
      Random rnd = new Random();
      int rndDodge = rnd.Next(1, 100);

      // Decide if teleport works based on percent assigned to teleportChance
      if (rndDodge < this.teleportChange)
      {
        Console.WriteLine($"{Name} {teleportType.teleport()}");
        return 10000;
      } else
      {
        // Call the block method in the super class
        return base.Block();
      }
    }


  }
}