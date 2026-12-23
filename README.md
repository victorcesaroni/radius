# radius

A simple CPU multi thread render made in Windows Forms with C#. Inspired by CUDA kernels, but in CPU.

## GIF

![GIF](<./anim.gif>)

## Usage

Select the pattern to render in realtime in CPU in the combobox menu.

## Developer

If you are curious about the patterns you can look at `RedGreenBlue.cs`, for example.

```C#
public override void kernel(Vec3 blockIdx, Vec3 blockDim, Vec3 threadIdx, int threadId)
{
    int i = blockIdx.y * blockDim.y + threadIdx.y;
    int j = blockIdx.x * blockDim.x + threadIdx.x;

    if (j < width && i < height)
    {
        int pixelIndex = (i * width + j) * 4;

        if (i % blockDim.y == 0)
        {
            // red columns
            output[pixelIndex + 0] = (byte)(255);
            output[pixelIndex + 1] = (byte)(0);
            output[pixelIndex + 2] = (byte)(0);
        }
        else if (j % blockDim.x == 0)
        {
            // blue rows
            output[pixelIndex + 0] = (byte)(0);
            output[pixelIndex + 1] = (byte)(0);
            output[pixelIndex + 2] = (byte)(255);
        }
        else
        {
            // checkerboard green pattern
            output[pixelIndex + 0] = (byte)(0);
            output[pixelIndex + 1] = (byte)(i ^ j);
            output[pixelIndex + 2] = (byte)(0);
        }

        output[pixelIndex + 3] = (byte)(255);
    }
}
```

### Known problems

#### Race conditions

Code developed as a fun experiment, so it may have hidden race conditions while switching kernels and resizing and may crash. Maybe I am looking at it in future.

#### Low CPU usage

Besides having threads the CPU usage is not 100%, not sure why yet.
