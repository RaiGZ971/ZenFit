using System;
using ZenFit.src.models;

namespace ZenFit.src.modules
{
    internal class Workout
    {
        public string ID { get; set; }
        public PlanItem[] Plan { get; set; }
        public string Difficulty { get; set; }
    }
}
