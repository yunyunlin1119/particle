using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Particle.Forms
{
    // 定義狀態枚舉
    public enum LightStatus
    {
        Disconnected, // 斷線 (灰色)
        Connecting,   // 連線中 (橘色)
        Connected,     // 已連線 (綠色)
        Alarm,     // Alarm (紅色)
        Warn     // WARN (黃色)
    }

    public class StatusIndicator : Control
    {
        private LightStatus _status = LightStatus.Disconnected;

        public StatusIndicator()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                          ControlStyles.DoubleBuffer | ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.Size = new Size(24, 24);
            this.BackColor = Color.Transparent;
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public LightStatus Status
        {
            get => _status;
            set { _status = value; this.Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(2, 2, this.Width - 5, this.Height - 5);

            Color mainColor;
            Color centerColor;

            // 根據枚舉決定顏色
            switch (_status)
            {
                case LightStatus.Connected:
                    mainColor = Color.LimeGreen;
                    centerColor = Color.FromArgb(255, 220, 255, 220);
                    break;
                case LightStatus.Connecting:
                    mainColor = Color.Orange;
                    centerColor = Color.FromArgb(255, 255, 230, 180);
                    break;
                case LightStatus.Alarm:
                    // 改為紅色系統
                    mainColor = Color.Red;
                    centerColor = Color.FromArgb(255, 255, 220, 220); // 淺紅/粉色中心
                    break;

                case LightStatus.Warn:
                    // 使用深黃色 (Gold)
                    mainColor = Color.Gold;
                    // 中心色稍微調亮，維持發光感
                    centerColor = Color.FromArgb(255, 255, 250, 220);
                    break;

                default: // Disconnected
                    mainColor = Color.DimGray;
                    centerColor = Color.LightGray;
                    break;
            }

            // 繪製發光效果
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using (PathGradientBrush glowBrush = new PathGradientBrush(path))
                {
                    glowBrush.CenterColor = centerColor;
                    glowBrush.SurroundColors = new Color[] { mainColor };
                    g.FillEllipse(glowBrush, rect);
                }
            }

            // 高光效果
            using (Pen shinePen = new Pen(Color.FromArgb(180, Color.White), 2))
            {
                g.DrawArc(shinePen, rect.X + 4, rect.Y + 4, rect.Width - 10, rect.Height - 10, -20, -120);
            }

            // 外框
            g.DrawEllipse(new Pen(Color.FromArgb(80, Color.Black), 1), rect);
        }
    }
}