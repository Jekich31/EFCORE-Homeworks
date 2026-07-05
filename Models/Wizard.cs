using System;
using System.Collections.Generic;

namespace ConsoleApp4.Models
{

    public partial class Wizard
    {
        public int WizardId { get; set; }

        public string Name { get; set; } = null!;

        public string House { get; set; } = null!;

        public string? BloodStatus { get; set; }

        public virtual ICollection<HousePoint> HousePoints { get; set; } = new List<HousePoint>();
        public Wand Wand { get; set; }
        public int PowerLevel { get; set; }
    }
}