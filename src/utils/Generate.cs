using System;

namespace ZenFit.src.utils
{
    internal class Generate
    {
        public static string ID()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
