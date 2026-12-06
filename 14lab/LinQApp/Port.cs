using System.Collections.Generic;
using ShipLibrary;

namespace LinQApp
{
    // Порт содержит список кораблей, приписанных к нему.
    public class Port
    {
        public string Name { get; set; }
        public List<Ship> Ships { get; set; }

        public Port(string name)
        {
            Name = name;
            Ships = new List<Ship>();
        }

        public override string ToString()
        {
            return Name + " (кораблей: " + Ships.Count + ")";
        }
    }
}
