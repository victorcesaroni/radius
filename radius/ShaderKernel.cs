using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace radius
{
    internal unsafe class ShaderKernel
    {
        public ShaderKernel(int width, int height, int depth, byte* output)
        {
            this.width = width;
            this.height = height;
            this.depth = depth;
            this.output = output;
        }

        public int width = 0;
        public int height = 0;
        public int depth = 0;
        public byte* output = null;

        public int param1 = 0;
        public int param2 = 0;
        public double param3 = 0;

        public virtual void kernel(Vec3 blockIdx, Vec3 blockDim, Vec3 threadIdx, int threadId)
        {
            // This method should be overridden in derived classes
        }
    }
}
