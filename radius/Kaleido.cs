using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace radius
{
    internal unsafe class Kaleido : ShaderKernel
    {
        public Kaleido() : base(0, 0, 0, null)
        {

        }

        public Kaleido(int width, int height, int depth, byte* output) : base(width, height, depth, output)
        {

        }

        public override void kernel(Vec3 blockIdx, Vec3 blockDim, Vec3 threadIdx, int threadId)
        {
            if (null == output)
            {
                // not ready yet
                return;
            }

            int i = blockIdx.y * blockDim.y + threadIdx.y;
            int j = blockIdx.x * blockDim.x + threadIdx.x;
            int k = blockIdx.z * blockDim.z + threadIdx.z;

            if (j < width && i < height && k < depth)
            {
                float px = ((j + 0.5f) / width - 0.5f) * width / height;
                float py = (i + 0.5f) / height - 0.5f;
                float radius = (float)Math.Sqrt(px * px + py * py);
                float angle = (float)Math.Atan2(py, px);
                float segmentAngle = (float)(2.0 * Math.PI / 8.0);
                angle %= segmentAngle;
                if (angle < 0.0f)
                {
                    angle += segmentAngle;
                }
                angle = Math.Abs(angle - segmentAngle * 0.5f);

                float kaleidoX = (float)Math.Cos(angle) * radius;
                float t = param1 * 60;
                float pattern = (float)Math.Sin(radius * 50.0f - t * 4.0f)
                    + (float)Math.Sin(kaleidoX * 35.0f);
                int pixelIndex = i * (width * 4) + (j * 4);

                output[pixelIndex] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(4.18879f + pattern)));
                output[pixelIndex + 1] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(2.09440f + pattern)));
                output[pixelIndex + 2] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(pattern)));
                output[pixelIndex + 3] = 255;
            }
        }
    }
}
