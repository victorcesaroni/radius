using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace radius
{
    internal unsafe class Mandelbrot : ShaderKernel
    {
        public Mandelbrot() : base(0, 0, 0, null)
        {

        }

        public Mandelbrot(int width, int height, int depth, byte* output) : base(width, height, depth, output)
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
                int zoomProgress = param1;
                double zoom = Math.Pow(32.0, zoomProgress / 180.0);
                double real = (param2 / 100.0f / (double)param3 - 0.7f) + (((j + 0.5) / (double)width) - 0.5) * 3.5 / zoom;
                double imaginary = (0.5 - (i + 0.5) / (double)height) * 3.5 * height / width / zoom;
                double zReal = 0.0;
                double zImaginary = 0.0;
                double magnitudeSquared = 0.0;
                int maxIterations = 120 + zoomProgress;
                int iteration = 0;

                while (magnitudeSquared <= 4.0 && iteration < maxIterations)
                {
                    double nextReal = zReal * zReal - zImaginary * zImaginary + real;
                    zImaginary = 2.0 * zReal * zImaginary + imaginary;
                    zReal = nextReal;
                    magnitudeSquared = zReal * zReal + zImaginary * zImaginary;
                    iteration++;
                }

                int pixelIndex = (i * width + j) * 4;
                if (iteration == maxIterations)
                {
                    output[pixelIndex] = 12;
                    output[pixelIndex + 1] = 6;
                    output[pixelIndex + 2] = 20;
                }
                else
                {
                    float smoothIteration = iteration + 1.0f
                        - (float)Math.Log(Math.Log(Math.Sqrt(magnitudeSquared))) / (float)Math.Log(2.0);
                    float colorPhase = smoothIteration * 0.12f;
                    output[pixelIndex] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(colorPhase + 4.18879f)));
                    output[pixelIndex + 1] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(colorPhase + 0.09440f)));
                    output[pixelIndex + 2] = (byte)(255.0f * (0.5f + 0.5f * Math.Cos(colorPhase)));
                }

                output[pixelIndex + 3] = 255;
            }
        }
    }
}
