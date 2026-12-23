using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace radius
{
    public static class ProgressBarExtensions
    {
        public static void SetValueInstant(this ProgressBar pb, int value)
        {
            if (value < pb.Minimum || value > pb.Maximum)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value == pb.Maximum)
            {
                // Temporarily increase Maximum so we can step backward into the true Maximum
                pb.Maximum = value + 1;
                pb.Value = value + 1;
                pb.Maximum = value;
            }
            else
            {
                // Step 1 past the target, then drop back down to trigger an instant redraw
                pb.Value = value + 1;
            }

            pb.Value = value;

            //pb.Refresh();
        }
    }
}
