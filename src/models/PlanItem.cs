using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZenFit.src.models
{
    internal class PlanItem
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string BodyPart { get; set; }
        public string Target { get; set; }
        public string Equipment { get; set; }
        public string[] SecondaryMuscles { get; set; }
        public string Difficulty { get; set; }
        public string Category { get; set; }

    }
}
