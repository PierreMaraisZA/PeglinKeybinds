using System.Collections.Generic;

namespace PeglinKeybinds.Core
{
    /// <summary>Page jumps through the Controls list (LT/RT, Page Up/Page Down).</summary>
    public static class RowPaging
    {
        public const int PageSize = 10;

        /// <summary>
        /// The row to select after jumping <paramref name="step"/> rows from <paramref name="current"/>, stopping at the
        /// first or last row rather than wrapping. <paramref name="current"/> may be -1 (above the list) or
        /// <c>selectable.Count</c> (below it, e.g. on the Back button). If the row landed on can't be selected, the
        /// nearest selectable one back towards <paramref name="current"/> is used, then the nearest one further on.
        /// Returns -1 when there is nowhere to go.
        /// </summary>
        public static int Jump(IReadOnlyList<bool> selectable, int current, int step)
        {
            int count = selectable == null ? 0 : selectable.Count;
            if (count == 0 || step == 0)
            {
                return -1;
            }
            int direction = step > 0 ? 1 : -1;
            if ((direction > 0 && current >= count - 1) || (direction < 0 && current <= 0))
            {
                return -1;
            }

            long wanted = (long)current + step;
            int target = wanted < 0 ? 0 : wanted > count - 1 ? count - 1 : (int)wanted;
            for (int r = target; r != current && r >= 0 && r < count; r -= direction)
            {
                if (selectable[r])
                {
                    return r;
                }
            }
            for (int r = target + direction; r >= 0 && r < count; r += direction)
            {
                if (selectable[r])
                {
                    return r;
                }
            }
            return -1;
        }
    }
}
