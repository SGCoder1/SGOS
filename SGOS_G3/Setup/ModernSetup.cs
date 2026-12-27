using Cosmos.Extensions;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Storage;
using SGOS_G3.GUI;
using SGOS_G3.GUI.Internal;
using System.Drawing;

namespace SGOS_G3.Setup
{
    internal sealed class ModernSetup : OverridingKernelGraphicObject
    {
        private const int OpacityIncrement = 30;
        private _FrameState m_internalState;
        private bool m_pageChanged;
        private readonly Color m_background = Color.DarkCyan;
        private Button? m_nextButton;
        private Button? m_backButton;
        private Button? m_crtPartButton;
        private ButtonScrollableFrame? m_scrButtons;
        private TextBox? m_textBox;
        private List<Partition> m_partitions;

        internal ModernSetup()
        {
            m_partitions = [];

            IReadOnlyList<IBlockDevice> devices = StorageManager.Devices;
            for (int i = 0; i < devices?.Count; i++)
            {
                IBlockDevice device = devices[i];
                if (device.Name.StartsWith("cdrom") || device.Name.StartsWith("usb"))
                {
                    continue;
                }

                m_partitions.AddRange(StorageManager.GetPartitions(device));
            }

            m_internalState.cstate = _RenderState.Start;
        }

        internal override RenderTickResult RenderTick(Canvas canvas)
        {
            if (m_internalState.cstate == _RenderState.Start)
            {
                m_internalState.cstate = _RenderState.FadingIn;
                m_internalState.opacity = 0;

                int cw = canvas.Width;
                int ch = canvas.Height;
                Point scrollPos = new(canvas.Width / 2 - 200, 200);
                Size scrollSize = new(400, 200);

                m_nextButton = new(canvas) { BackgroundColor = m_background, Text = "Next", Location = new(cw - 150, ch - 75), Font = Constants.RadlushReg, FontSize = 32 };
                m_backButton = new(canvas) { BackgroundColor = m_background, Text = "Back", Location = new(cw - 200, ch - 75), Font = Constants.RadlushReg, FontSize = 32 };
                m_scrButtons = new(canvas) { 
                    BackgroundColor = m_background, 
                    ObjectColor = Color.White, 
                    Location = scrollPos, 
                    Size = scrollSize, 
                    Font = Constants.RadlushReg, 
                    FontSize = 32 };

                m_crtPartButton = new(canvas) {
                    BackgroundColor = m_background,
                    Text = "Create Partition",
                    Location = new(scrollPos.X, scrollPos.Y + scrollSize.Height + 10),
                    Size = new(120, 40),
                    Font = Constants.RadlushReg,
                    FontSize = 16 };

                m_textBox = new(canvas) {
                    BackgroundColor = m_background,
                    Location = new(m_crtPartButton.Location.X, m_crtPartButton.Location.Y - 40),
                    Size = new(240, 40),
                    Font = Constants.RadlushReg,
                    FontSize = 32,
                    AllowCharTypes = TextBoxCharTypes.Numbers };
                
                m_nextButton.Click += this.NextButton_Click;
                m_backButton.Click += this.BackButton_Click;
                m_crtPartButton.Click += this.CrtPartButton_Click;

                for (int i = 0; i < m_partitions?.Count; i++)
                {
                    m_scrButtons.AddButton(m_partitions[i].Name);
                }
            }

            if (m_internalState.cstate == _RenderState.FadingIn)
            {
                if (m_internalState.opacity >= 255)
                {
                    m_internalState.cstate = _RenderState.OnPage;
                    m_internalState.page = 0;
                }

                canvas.DrawFilledRectangle(m_background, 0, 0, canvas.Width, canvas.Height, m_internalState.opacity);
                m_internalState.opacity += OpacityIncrement;
                return RenderTickResult.Continue;
            }

            if (m_internalState.cstate == _RenderState.FadingOut)
            {
                if (m_internalState.opacity <= 0)
                {
                    m_internalState.cstate = _RenderState.None;
                }

                canvas.DrawFilledRectangle(m_background, 0, 0, canvas.Width, canvas.Height, m_internalState.opacity);
                m_internalState.opacity -= OpacityIncrement;
                return RenderTickResult.Continue;
            }

            if (m_internalState.cstate != m_internalState.lstate)
            {
                canvas.Clear(m_background);
                m_internalState.lstate = m_internalState.cstate;
            }

            if (m_internalState.cstate == _RenderState.OnPage)
            {
                if (m_nextButton is null || m_backButton is null || m_scrButtons is null || m_crtPartButton is null)
                {
                    throw new InvalidOperationException("Elements should have been initialized already.");
                }

                if (m_pageChanged)
                {
                    canvas.Clear(m_background);
                    m_pageChanged = false;

                    if (m_nextButton.IsRendered)
                    {
                        m_nextButton.Clear();
                    }
                }

                switch (m_internalState.page)
                {
                    case 0:
                        canvas.DrawStringCentered("Welcome", Constants.RadlushReg, 96, Color.White, 40);
                        canvas.DrawStringCentered("Thanks for installing SGOS! Click next to continue.", Constants.RadlushReg, 32, Color.White, 120);
                        m_nextButton.Render();
                        return RenderTickResult.Continue;
                    case 1:
                        canvas.DrawStringCentered("Install Location", Constants.RadlushReg, 96, Color.White, 40);
                        canvas.DrawStringCentered("Select where to install SGOS.", Constants.RadlushReg, 32, Color.White, 120);
                        m_scrButtons.Render();
                        m_crtPartButton.Render();
                        return RenderTickResult.Continue;
                }
            }

            if (m_internalState.cstate == _RenderState.PartCrt)
            {
                m_crtPartButton?.Clear();
                m_textBox?.Render();
                return RenderTickResult.Continue;
            }

            return RenderTickResult.End;
        }

        internal override void OnMouseScroll(int delta)
        {
            if (m_scrButtons is not null && m_scrButtons.IsFocused)
            {
                m_scrButtons.Scroll(delta);
            }
        }

        internal override void OnLeftMouseClick()
        {
            if (m_nextButton is not null && m_nextButton.IsRendered)
            {
                m_nextButton.CheckAndInvokeClick();
            }
            
            if (m_backButton is not null && m_backButton.IsRendered)
            {
                m_backButton.CheckAndInvokeClick();
            }

            if (m_crtPartButton is not null && m_crtPartButton.IsRendered)
            {
                m_crtPartButton.CheckAndInvokeClick();
            }
        }

        internal override void OnKeyPress(KeyEvent key)
        {
            if (m_textBox is not null && m_textBox.IsRendered && m_textBox.IsHovered)
            {
                switch (key.Key)
                {
                    case Key.Backspace:
                        m_textBox.RemoveChar();
                        return;
                    case Key.Enter:
                        return;
                    default:
                        m_textBox.InsertChar(key.KeyChar);
                        return;
                }
            }
        }

        private void NextButton_Click(object? sender, EventArgs e)
        {
            if (m_internalState.page < 4)
            {
                m_pageChanged = true;
                m_internalState.page++;
            }
        }
        
        private void BackButton_Click(object? sender, EventArgs e)
        {
            if (m_internalState.page >= 0)
            {
                m_pageChanged = true;
                m_internalState.page--;
            }
        }

        private void CrtPartButton_Click(object? sender, EventArgs e)
        {
            m_internalState.cstate = _RenderState.PartCrt;
        }

        private enum _RenderState
        {
            None,
            Start,
            FadingIn,
            FadingOut,
            OnPage,
            PartCrt,
            PartDel,
        }

        private struct _FrameState
        {
            internal int opacity;
            internal int page;
            internal _RenderState cstate;
            internal _RenderState lstate;
        }
    }
}
