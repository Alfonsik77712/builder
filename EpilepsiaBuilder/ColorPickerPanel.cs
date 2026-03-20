using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace EpilepsiaBuilder
{
	// Token: 0x02000004 RID: 4
	public class ColorPickerPanel : Panel
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000026 RID: 38 RVA: 0x0000A2D8 File Offset: 0x000084D8
		// (remove) Token: 0x06000027 RID: 39 RVA: 0x0000A310 File Offset: 0x00008510
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler ColorChanged;

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000A348 File Offset: 0x00008548
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000A371 File Offset: 0x00008571
		public Color SelectedColor
		{
			get
			{
				return ColorPickerPanel.HSBToRGB(this.hue, this.saturation, this.brightness);
			}
			set
			{
				ColorPickerPanel.RGBToHSB(value, out this.hue, out this.saturation, out this.brightness);
				this.UpdateColorSurface();
				base.Invalidate();
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000A39C File Offset: 0x0000859C
		public ColorPickerPanel()
		{
			this.DoubleBuffered = true;
			base.Size = new Size(310, 230);
			this.UpdateColorSurface();
			this.CreateHueBar();
			base.MouseDown += this.OnMouseDown;
			base.MouseMove += this.OnMouseMove;
			base.MouseUp += this.OnMouseUp;
			base.Paint += this.OnPaint;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000A464 File Offset: 0x00008664
		private void OnPaint(object sender, PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			bool flag = this.colorSurface != null;
			if (flag)
			{
				graphics.DrawImage(this.colorSurface, 0, 0);
			}
			bool flag2 = this.hueBar != null;
			if (flag2)
			{
				graphics.DrawImage(this.hueBar, 280, 0);
			}
			int num = (int)(this.saturation * 275.0);
			int num2 = (int)((1.0 - this.brightness) * 225.0);
			using (Pen pen = new Pen((this.brightness > 0.5) ? Color.Black : Color.White, 2f))
			{
				graphics.DrawEllipse(pen, num - 5, num2 - 5, 10, 10);
			}
			int num3 = (int)(this.hue * 225.0);
			using (Pen pen2 = new Pen(Color.Black, 2f))
			{
				graphics.DrawLine(pen2, 275, num3, 310, num3);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000A59C File Offset: 0x0000879C
		private void OnMouseDown(object sender, MouseEventArgs e)
		{
			bool flag = e.X >= 0 && e.X < 275 && e.Y >= 0 && e.Y < 225;
			if (flag)
			{
				this.isDraggingSurface = true;
				this.UpdateSaturationBrightness(e.X, e.Y);
			}
			else
			{
				bool flag2 = e.X >= 280 && e.X < 310 && e.Y >= 0 && e.Y < 225;
				if (flag2)
				{
					this.isDraggingHue = true;
					this.UpdateHue(e.Y);
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000A648 File Offset: 0x00008848
		private void OnMouseMove(object sender, MouseEventArgs e)
		{
			bool flag = this.isDraggingSurface && e.X >= 0 && e.X < 275 && e.Y >= 0 && e.Y < 225;
			if (flag)
			{
				this.UpdateSaturationBrightness(e.X, e.Y);
			}
			else
			{
				bool flag2 = this.isDraggingHue && e.X >= 280 && e.X < 310 && e.Y >= 0 && e.Y < 225;
				if (flag2)
				{
					this.UpdateHue(e.Y);
				}
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000A6F6 File Offset: 0x000088F6
		private void OnMouseUp(object sender, MouseEventArgs e)
		{
			this.isDraggingSurface = false;
			this.isDraggingHue = false;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000A708 File Offset: 0x00008908
		private void UpdateSaturationBrightness(int x, int y)
		{
			this.saturation = Math.Max(0.0, Math.Min(1.0, (double)x / 275.0));
			this.brightness = Math.Max(0.0, Math.Min(1.0, 1.0 - (double)y / 225.0));
			base.Invalidate();
			EventHandler colorChanged = this.ColorChanged;
			if (colorChanged != null)
			{
				colorChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000A79C File Offset: 0x0000899C
		private void UpdateHue(int y)
		{
			this.hue = Math.Max(0.0, Math.Min(1.0, (double)y / 225.0));
			this.UpdateColorSurface();
			base.Invalidate();
			EventHandler colorChanged = this.ColorChanged;
			if (colorChanged != null)
			{
				colorChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000A800 File Offset: 0x00008A00
		private void UpdateColorSurface()
		{
			bool flag = this.colorSurface != null;
			if (flag)
			{
				this.colorSurface.Dispose();
			}
			this.colorSurface = new Bitmap(275, 225);
			Color color = ColorPickerPanel.HSBToRGB(this.hue, 1.0, 1.0);
			for (int i = 0; i < 225; i++)
			{
				for (int j = 0; j < 275; j++)
				{
					double num = (double)j / 275.0;
					double num2 = 1.0 - (double)i / 225.0;
					int red = (int)((double)color.R * num * num2 + 255.0 * (1.0 - num) * num2);
					int green = (int)((double)color.G * num * num2 + 255.0 * (1.0 - num) * num2);
					int blue = (int)((double)color.B * num * num2 + 255.0 * (1.0 - num) * num2);
					this.colorSurface.SetPixel(j, i, Color.FromArgb(red, green, blue));
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000A958 File Offset: 0x00008B58
		private void CreateHueBar()
		{
			bool flag = this.hueBar != null;
			if (flag)
			{
				this.hueBar.Dispose();
			}
			this.hueBar = new Bitmap(30, 225);
			for (int i = 0; i < 225; i++)
			{
				double h = (double)i / 225.0;
				Color color = ColorPickerPanel.HSBToRGB(h, 1.0, 1.0);
				for (int j = 0; j < 30; j++)
				{
					this.hueBar.SetPixel(j, i, color);
				}
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000A9F8 File Offset: 0x00008BF8
		private static Color HSBToRGB(double h, double s, double b)
		{
			h *= 360.0;
			double num = b * s;
			double num2 = num * (1.0 - Math.Abs(h / 60.0 % 2.0 - 1.0));
			double num3 = b - num;
			bool flag = h >= 0.0 && h < 60.0;
			double num4;
			double num5;
			double num6;
			if (flag)
			{
				num4 = num;
				num5 = num2;
				num6 = 0.0;
			}
			else
			{
				bool flag2 = h >= 60.0 && h < 120.0;
				if (flag2)
				{
					num4 = num2;
					num5 = num;
					num6 = 0.0;
				}
				else
				{
					bool flag3 = h >= 120.0 && h < 180.0;
					if (flag3)
					{
						num4 = 0.0;
						num5 = num;
						num6 = num2;
					}
					else
					{
						bool flag4 = h >= 180.0 && h < 240.0;
						if (flag4)
						{
							num4 = 0.0;
							num5 = num2;
							num6 = num;
						}
						else
						{
							bool flag5 = h >= 240.0 && h < 300.0;
							if (flag5)
							{
								num4 = num2;
								num5 = 0.0;
								num6 = num;
							}
							else
							{
								num4 = num;
								num5 = 0.0;
								num6 = num2;
							}
						}
					}
				}
			}
			return Color.FromArgb((int)((num4 + num3) * 255.0), (int)((num5 + num3) * 255.0), (int)((num6 + num3) * 255.0));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		private static void RGBToHSB(Color color, out double h, out double s, out double b)
		{
			double num = (double)color.R / 255.0;
			double num2 = (double)color.G / 255.0;
			double num3 = (double)color.B / 255.0;
			double num4 = Math.Max(num, Math.Max(num2, num3));
			double num5 = Math.Min(num, Math.Min(num2, num3));
			double num6 = num4 - num5;
			b = num4;
			s = ((num4 == 0.0) ? 0.0 : (num6 / num4));
			bool flag = num6 == 0.0;
			if (flag)
			{
				h = 0.0;
			}
			else
			{
				bool flag2 = num4 == num;
				if (flag2)
				{
					h = (num2 - num3) / num6 % 6.0 / 6.0;
				}
				else
				{
					bool flag3 = num4 == num2;
					if (flag3)
					{
						h = ((num3 - num) / num6 + 2.0) / 6.0;
					}
					else
					{
						h = ((num - num2) / num6 + 4.0) / 6.0;
					}
				}
			}
			bool flag4 = h < 0.0;
			if (flag4)
			{
				h += 1.0;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000ACFC File Offset: 0x00008EFC
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				Bitmap bitmap = this.colorSurface;
				if (bitmap != null)
				{
					bitmap.Dispose();
				}
				Bitmap bitmap2 = this.hueBar;
				if (bitmap2 != null)
				{
					bitmap2.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000061 RID: 97
		private double hue = 0.0;

		// Token: 0x04000062 RID: 98
		private double saturation = 1.0;

		// Token: 0x04000063 RID: 99
		private double brightness = 1.0;

		// Token: 0x04000064 RID: 100
		private Bitmap colorSurface;

		// Token: 0x04000065 RID: 101
		private Bitmap hueBar;

		// Token: 0x04000066 RID: 102
		private bool isDraggingSurface = false;

		// Token: 0x04000067 RID: 103
		private bool isDraggingHue = false;
	}
}
