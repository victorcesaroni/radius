using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace radius
{
    internal unsafe class Test : ShaderKernel
    {
        public Test() : base(0, 0, 0, null)
        {

        }

        public Test(int width, int height, int depth, byte* output) : base(width, height, depth, output)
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
                int pixelIndex = (i * width + j) * 4;

                output[pixelIndex + 0] = (byte)(threadColors[threadId % threadColors.Count()].x);
                output[pixelIndex + 1] = (byte)(threadColors[threadId % threadColors.Count()].y);
                output[pixelIndex + 2] = (byte)(threadColors[threadId % threadColors.Count()].z);
                output[pixelIndex + 3] = 255;

                if (i == param1)
                {
                    output[pixelIndex + 0] = (byte)(0);
                    output[pixelIndex + 1] = (byte)(0);
                    output[pixelIndex + 2] = (byte)(0);
                }
                if (j == param2)
                {
                    output[pixelIndex + 0] = (byte)(0);
                    output[pixelIndex + 1] = (byte)(0);
                    output[pixelIndex + 2] = (byte)(0);
                }
            }
        }

        Vec3[] threadColors = new Vec3[]
        {
            new Vec3(230, 25, 75),
            new Vec3(0, 130, 200),
            new Vec3(255, 225, 25),
            new Vec3(60, 180, 75),
            new Vec3(245, 130, 48),
            new Vec3(145, 30, 180),
            new Vec3(70, 240, 240),
            new Vec3(240, 50, 230),
            new Vec3(210, 245, 60),
            new Vec3(0, 128, 128)
        };
    }
}
