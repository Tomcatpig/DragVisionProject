using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Shared.Helper
{
    public static class TimeSpanHelper
    {
        public static long GetTimeSpan(this Action action)
        {
            Stopwatch stopwatch = new Stopwatch();
            action?.Invoke();
            stopwatch.Stop();
            return stopwatch.ElapsedMilliseconds;
        }
    }
}
