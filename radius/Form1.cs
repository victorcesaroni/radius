using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace radius
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Bitmap[] _frames;
        int frameShowing = 0;
        int renderFrame = 0;
        BMPShaderBGRA shader;
        Dictionary<string, ShaderKernel> kernels;
        volatile bool exiting = false;


        private unsafe void Form1_Load(object sender, EventArgs e)
        {
            _frames = new Bitmap[3] {
                new Bitmap(pictureBox1.Width, pictureBox1.Height, PixelFormat.Format32bppArgb),
                new Bitmap(pictureBox1.Width, pictureBox1.Height, PixelFormat.Format32bppArgb),
                new Bitmap(pictureBox1.Width, pictureBox1.Height, PixelFormat.Format32bppArgb)
            };

            kernels = new Dictionary<string, ShaderKernel>
            {
                { "Mandelbrot", new Mandelbrot() },
                { "Kaleido", new Kaleido() },
                { "Test", new Test() },
                { "RedGreenBlue", new RedGreenBlue() },
                { "TestAlpha", new TestAlpha() },
            };

            comboBoxShader.Items.Clear();

            for (int i = 0; i < kernels.Count; i++)
            {
                comboBoxShader.Items.Add(kernels.ElementAt(i).Key);
            }

            comboBoxShader.Text = comboBoxShader.Items[0].ToString();

            shader = new BMPShaderBGRA(this);
            shader.SetShaderKernel(kernels[comboBoxShader.Text]);

            numericUpDownBlockSize.Value = shader.BLOCK_SIZE;
            numericUpDownThreads.Value = shader.NUM_THREADS;

            RenderPixels();
            pictureBox1.Image = _frames[frameShowing];

            backgroundWorker1.RunWorkerAsync();
        }

        private void RenderTask()
        {
            var timeNow = DateTime.Now;

            RenderPixels();

            var elapsed = DateTime.Now - timeNow;

            Invoke((Action)(() =>
            {
                labelFPS.Text = String.Format("FPS: {0:F2}", 1.0 / elapsed.TotalSeconds);
            }));
        }

        private unsafe void RenderPixels()
        {
            for (int i = 0; i < _frames.Length; i++)
            {
                if (i != frameShowing)
                {
                    if (pictureBox1.Width != _frames[i].Width || pictureBox1.Height != _frames[i].Height)
                    {
                        _frames[i].Dispose();
                        _frames[i] = new Bitmap(pictureBox1.Width, pictureBox1.Height, PixelFormat.Format32bppArgb);
                    }
                }
            }

            var frame = _frames[renderFrame];

            //ClearFrame(frame);

            var rect = new Rectangle(0, 0, frame.Width, frame.Height);
            var data = frame.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            shader.shaderKernel.output = (byte*)data.Scan0;
            shader.shaderKernel.width = frame.Width;
            shader.shaderKernel.height = frame.Height;
            shader.shaderKernel.depth = 1;

            Invoke((Action)(() =>
            {
                //progressBar1.SetValueInstant(0);
                shader.shaderKernel.param1 = trackBarTime.Value;
                shader.shaderKernel.param2 = trackBarBottom.Value;
                shader.shaderKernel.param3 = (double)numericUpDownMultiplierBottom.Value;
            }));

            shader.dispatchRender();

            while (!shader.IsRenderingCompleted() && !backgroundWorker1.CancellationPending && !exiting)
            {
                //shader.WaitForCompletion();

                shader.WaitForCompletion(1000 / 30, 1);
                try
                {
                    Invoke((Action)(() =>
                    {
                        progressBar1.SetValueInstant(shader.RenderingProgress());
                        //MessageBox.Show("Rendering progress: " + shader.RenderingProgress() + "%");
                    }));
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
            }

            frame.UnlockBits(data);

            try
            {
                Invoke((Action)(() =>
                {
                    pictureBox1.Image = _frames[renderFrame];
                    pictureBox1.Invalidate();
                }));
            }
            catch
            {

            }

            frameShowing = renderFrame;
            renderFrame = (renderFrame + 1) % _frames.Length;
        }

        private unsafe void ClearFrame(Bitmap frame)
        {
            var rect = new Rectangle(0, 0, frame.Width, frame.Height);
            var data = frame.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            for (int i = 0; i < frame.Height; i++)
            {
                for (int j = 0; j < frame.Width; j++)
                {
                    int idx = i * data.Width*4 + j * 4;
                    byte* p = &((byte*)(data.Scan0))[idx];
                    *p = (byte)(0);
                    *(p + 1) = (byte)(0);
                    *(p + 2) = (byte)(255);
                    *(p + 3) = (byte)(255);
                }
            }

            frame.UnlockBits(data);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void trackBarTime_Scroll(object sender, EventArgs e)
        {
            if (trackBarTime.Value == trackBarTime.Maximum)
            {
                int delta = 1;
                trackBarTime.Maximum += delta;
                trackBarTime.Minimum += delta;
            }
            else if (trackBarTime.Value == trackBarTime.Minimum)
            {
                int delta = 1;
                trackBarTime.Maximum -= delta;
                trackBarTime.Minimum -= delta;
            }
        }

        private void trackBarBottom_Scroll(object sender, EventArgs e)
        {
            if (trackBarBottom.Value == trackBarBottom.Maximum)
            {
                int delta = 1;
                trackBarBottom.Maximum += delta;
                trackBarBottom.Minimum += delta;
            }
            else if (trackBarBottom.Value == trackBarBottom.Minimum)
            {
                int delta = 1;
                trackBarBottom.Maximum -= delta;
                trackBarBottom.Minimum -= delta;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void comboBoxShader_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (shader != null)
            {
                shader.SetShaderKernel(kernels[comboBoxShader.Text]);
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            while (!IsDisposed && IsHandleCreated && !backgroundWorker1.CancellationPending)
            {
                RenderTask();
            }

            Invoke((Action)(() =>
            {
                exiting = true;
            }));
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!exiting)
            {
                backgroundWorker1.CancelAsync();
            }
            else
            {
                
            }
        }

        private void numericUpDownThreads_ValueChanged(object sender, EventArgs e)
        {
            shader.SetNumThreads((int)numericUpDownThreads.Value);
        }

        private void numericUpDownBlockSize_ValueChanged(object sender, EventArgs e)
        {
            shader.SetBlockSize((int)numericUpDownBlockSize.Value);
        }

        private void numericUpDownMultiplierBottom_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}




