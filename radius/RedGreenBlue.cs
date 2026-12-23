using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace radius
{
    internal unsafe class RedGreenBlue : ShaderKernel
    {
        public RedGreenBlue() : base(0, 0, 0, null)
        {

        }

        public RedGreenBlue(int width, int height, int depth, byte* output) : base(width, height, depth, output)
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

                if (i % blockDim.y == 0)
                {
                    output[pixelIndex + 0] = (byte)(255);
                    output[pixelIndex + 1] = (byte)(0);
                    output[pixelIndex + 2] = (byte)(0);
                }
                else if (j % blockDim.x == 0)
                {
                    output[pixelIndex + 0] = (byte)(0);
                    output[pixelIndex + 1] = (byte)(0);
                    output[pixelIndex + 2] = (byte)(255);
                }
                else
                {
                    output[pixelIndex + 0] = (byte)(0);
                    output[pixelIndex + 1] = (byte)(i ^ j);
                    output[pixelIndex + 2] = (byte)(0);
                }

                output[pixelIndex + 3] = (byte)(255);
            }
        }
    }
}
