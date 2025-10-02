using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZenFit.src.models
{
    internal class BodyStatusSelection
    {
        public string ID { get; set; }
        public string Body_Type { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }
        public string Classification { get; set; }
        public string Goal { get; set; }
    }
}
