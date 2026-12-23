using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace radius
{
    class ThreadWorkData
    {
        public Vec3 blockIdx;
        public Vec3 blockDim;
    }

    class MyMath
    {
        public static int DivUp(int a, int b)
        {
            // This function divides a by b and rounds up to the nearest integer.
            return (a + b - 1) / b;
        }
    }

    internal unsafe class BMPShaderBGRA
    {
        public BMPShaderBGRA(Form1 form)
        {
            this.form = form;

            SetNumThreads(System.Environment.ProcessorCount);
            SetBlockSize(8);
        }

        public void SetNumThreads(int num)
        {
            WaitForCompletion();

            num = Math.Max(1, num);

            if (threadPool != null)
            {
                lock (threadWorkerDatas)
                {
                    killSignal = true;
                    threadWorkerDatas.Clear();
                    Monitor.PulseAll(threadWorkerDatas);
                }

                for (int i = 0; i < NUM_THREADS; i++)
                {
                    threadPool[i].Join();
                    threadPool[i] = null;
                }
            }

            NUM_THREADS = num;
            killSignal = false;

            threadPool = new Thread[NUM_THREADS];
            for (int i = 0; i < NUM_THREADS; i++)
            {
                int threadId = i;
                var thread = new Thread(() => worker(threadId));
                thread.IsBackground = true;
                threadPool[i] = thread;
                thread.Start();
            }
        }

        public void SetBlockSize(int blockSize)
        {
            WaitForCompletion();

            BLOCK_SIZE = blockSize;
        }

        public void SetShaderKernel(ShaderKernel shaderKernel)
        {
            WaitForCompletion();

            lock (shaderKernelLock)
            {
                this.shaderKernel = shaderKernel;
            }
        }

        void worker(int threadId)
        {
            while (true)
            {
                ThreadWorkData threadData;

                lock (threadWorkerDatas)
                {
                    while (threadWorkerDatas.Count <= 0)
                    {
                        if (killSignal)
                        {
                            return;
                        }

                        Monitor.Wait(threadWorkerDatas);
                    }

                    if (killSignal)
                    {
                        return;
                    }

                    threadData = threadWorkerDatas.Dequeue();
                }

                workerStep(threadData, threadId);
            }
        }

        void workerStep(ThreadWorkData threadData, int threadId)
        {
            //int nThreads = NUM_THREADS;
            //int totalBlocks = threadData.nBlocks.x * threadData.nBlocks.y * threadData.nBlocks.z;
            //int blocksPerThread = MyMath.DivUp(totalBlocks, nThreads);

            //for (int flat_block_idx = threadData.flatennedBlockIdx; flat_block_idx < threadData.flatennedBlockIdx + blocksPerThread; flat_block_idx++)
            //{
            //    int bx = flat_block_idx % threadData.nBlocks.x;
            //    int by = (flat_block_idx / threadData.nBlocks.x) % threadData.nBlocks.y;
            //    int bz = flat_block_idx / (threadData.nBlocks.x * threadData.nBlocks.y);

            //    var blockIdx = new Vec3(bx, by, bz);

            //    for (int flat_tidx = 0; flat_tidx < threadData.blockDim.x * threadData.blockDim.y * threadData.blockDim.z; flat_tidx++)
            //    {
            //        int tidx_z = flat_tidx / (threadData.blockDim.x * threadData.blockDim.y);
            //        int tidx_y = (flat_tidx / threadData.blockDim.x) % threadData.blockDim.y;
            //        int tidx_x = flat_tidx % threadData.blockDim.x;

            //        shaderKernel.kernel(new Vec3(bx, by, bz), threadData.blockDim, new Vec3(tidx_x, tidx_y, tidx_z), threadId);
            //    }

            //    lock (progressInfoLock)
            //    {
            //        processedBlocks += 1;
            //        Monitor.PulseAll(progressInfoLock);
            //    }
            //}

            //Parallel.For(0, threadData.blockDim.x * threadData.blockDim.y * threadData.blockDim.z, flat_tidx =>
            //{
            ShaderKernel kernel;
            lock (shaderKernelLock)
            {
                kernel = shaderKernel;
            }

            if (kernel == null)
            {
                return;
            }

            for (int flat_tidx = 0; flat_tidx < threadData.blockDim.x * threadData.blockDim.y * threadData.blockDim.z; flat_tidx++)
            {
                int tidx_z = flat_tidx / (threadData.blockDim.x * threadData.blockDim.y);
                int tidx_y = (flat_tidx / threadData.blockDim.x) % threadData.blockDim.y;
                int tidx_x = flat_tidx % threadData.blockDim.x;

                kernel.kernel(threadData.blockIdx, threadData.blockDim, new Vec3(tidx_x, tidx_y, tidx_z), threadId);
            }

            lock (progressInfoLock)
            {
                processedBlocks += 1;
                Monitor.PulseAll(progressInfoLock);
            }
        }

        public void dispatchRender()
        {
            WaitForCompletion();

            ShaderKernel kernel;
            lock (shaderKernelLock)
            {
                kernel = shaderKernel;
            }

            if (kernel == null)
            {
                throw new InvalidOperationException("A shader kernel must be set before dispatching a render.");
            }

            int width = kernel.width;
            int height = kernel.height;
            int depth = kernel.depth;
            int blockSize = BLOCK_SIZE;

            int nBlocksX = (int)MyMath.DivUp(width, blockSize);
            int nBlocksY = (int)MyMath.DivUp(height, blockSize);
            int nBlocksZ = (int)MyMath.DivUp(depth, blockSize);

            int expectedBlocks = nBlocksX * nBlocksY * nBlocksZ;

            lock (progressInfoLock)
            {
                processedBlocks = 0;
                totalExpectedBlocks = expectedBlocks;
                Monitor.PulseAll(progressInfoLock);
            }

            //for (int i = 0; i < nBlocksX * nBlocksY * nBlocksZ; i += blocksPerThread)
            //{
            //    var threadData = new ThreadWorkData();
            //    threadData.blockDim = new Vec3(blockSize, blockSize, blockSize);
            //    threadData.nBlocks = new Vec3(nBlocksX, nBlocksY, nBlocksZ);
            //    threadData.flatennedBlockIdx = i;

            //    lock (threadWorkerDatas)
            //    {
            //        threadWorkerDatas.Add(threadData);
            //        Monitor.Pulse(threadWorkerDatas);
            //    }
            //}

            lock (threadWorkerDatas)
            {
                threadWorkerDatas.Clear();

                for (int i = 0; i < expectedBlocks; i += 1)
                {
                    var threadData = new ThreadWorkData();
                    threadData.blockDim = new Vec3(blockSize, blockSize, blockSize);
                    threadData.blockIdx = new Vec3(i % nBlocksX, (i / nBlocksX) % nBlocksY, i / (nBlocksX * nBlocksY));
                    threadWorkerDatas.Enqueue(threadData);
                }

                Monitor.PulseAll(threadWorkerDatas);
            }

            //for (int i = 0; i < threadWorkerDatas.Count; i++)
            //{
            //    workerStep(threadWorkerDatas[i], 0);

            //    form.Invoke((Action)(() =>
            //    {
            //        form.progressBar1.Value = Math.Min(100, (int)((processedBlocks / (float)totalExpectedBlocks) * 100));
            //        form.progressBar1.Refresh();
            //    }));
            //}
        }

        public int RenderingProgress()
        {
            lock (progressInfoLock)
            {
                if (totalExpectedBlocks <= 0)
                {
                    return 100;
                }

                return Math.Min(100, (processedBlocks * 100 / totalExpectedBlocks));
            }
        }

        public bool IsRenderingCompleted()
        {
            lock (progressInfoLock)
            {
                return totalExpectedBlocks <= 0 || processedBlocks >= totalExpectedBlocks;
            }
        }
        public void WaitForCompletion()
        {
            lock (progressInfoLock)
            {
                while (processedBlocks < totalExpectedBlocks)
                {
                    Monitor.Wait(progressInfoLock);
                }
            }
        }

        public void WaitForCompletion(int timeoutMs, int sleepMs)
        {
            var curTime = DateTime.Now;

            bool finished = false;

            do
            {
                lock (progressInfoLock)
                {
                    finished = processedBlocks >= totalExpectedBlocks;
                }

                if (finished || (DateTime.Now - curTime).TotalMilliseconds >= timeoutMs)
                {
                    break;
                }
                else
                {
                    if (sleepMs > 0)
                    {
                        Thread.Sleep(sleepMs);
                    }
                }
            } while (!finished);
        }

        readonly object progressInfoLock = new object();
        volatile int processedBlocks = 0;
        int totalExpectedBlocks = 0;

        public int NUM_THREADS = 1;
        public int BLOCK_SIZE = 8;
        volatile public bool killSignal = false;

        private Form1 form;

        public ShaderKernel shaderKernel = null;
        readonly object shaderKernelLock = new object();

        Thread[] threadPool;
        readonly Queue<ThreadWorkData> threadWorkerDatas = new Queue<ThreadWorkData>();
    }
}
