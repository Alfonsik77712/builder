using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EpilepsiaBuilder
{
	// Token: 0x02000003 RID: 3
	public class CustomProgressBar : ProgressBar
	{
		// Token: 0x06000024 RID: 36 RVA: 0x0000A0E0 File Offset: 0x000082E0
		public CustomProgressBar()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000A0F8 File Offset: 0x000082F8
		protected override void OnPaint(PaintEventArgs e)
		{
			Rectangle clipRectangle = e.ClipRectangle;
			clipRectangle.Width = (int)((double)clipRectangle.Width * ((double)base.Value / (double)base.Maximum)) - 4;
			bool flag = clipRectangle.Width == 0;
			if (flag)
			{
				clipRectangle.Width = 1;
			}
			Graphics graphics = e.Graphics;
			graphics.Clear(Color.FromArgb(40, 40, 40));
			using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Rectangle(0, 0, base.Width, base.Height), Color.FromArgb(46, 204, 113), Color.FromArgb(39, 174, 96), LinearGradientMode.Horizontal))
			{
				graphics.FillRectangle(linearGradientBrush, 2, 2, clipRectangle.Width, clipRectangle.Height - 4);
			}
			using (Pen pen = new Pen(Color.FromArgb(60, 60, 60), 1f))
			{
				graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
			}
			string text = string.Format("{0}%", base.Value);
			using (Font font = new Font("Arial", 9f, FontStyle.Bold))
			{
				using (SolidBrush solidBrush = new SolidBrush(Color.White))
				{
					SizeF sizeF = graphics.MeasureString(text, font);
					PointF point = new PointF(((float)base.Width - sizeF.Width) / 2f, ((float)base.Height - sizeF.Height) / 2f);
					graphics.DrawString(text, font, solidBrush, point);
				}
			}
		}
	}
}
