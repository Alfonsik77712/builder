using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace EpilepsiaBuilder
{
	// Token: 0x02000002 RID: 2
	public partial class Form1 : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public Form1()
		{
			this.InitializeComponent();
			this.InitializeCustomComponents();
			this.Log("Готов к работе.");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002280 File Offset: 0x00000480
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(245, 245, 245)))
			{
				graphics.FillRectangle(solidBrush, base.ClientRectangle);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022EC File Offset: 0x000004EC
		private void InitializeCustomComponents()
		{
			this.Text = "HUD Builder";
			base.Size = new Size(1200, 850);
			this.MinimumSize = new Size(800, 600);
			base.StartPosition = FormStartPosition.CenterScreen;
			base.FormBorderStyle = FormBorderStyle.Sizable;
			base.MaximizeBox = true;
			this.BackColor = Color.FromArgb(245, 245, 245);
			base.KeyPreview = true;
			base.KeyDown += this.Form1_KeyDown;
			Panel panel = new Panel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(0),
				BackColor = Color.Transparent
			};
			base.Controls.Add(panel);
			Panel headerPanel = new Panel
			{
				Location = new Point(5, 5),
				Size = new Size(base.ClientSize.Width - 10, 70),
				BackColor = Color.Transparent,
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right)
			};
			headerPanel.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush solidBrush = new SolidBrush(Color.White))
				{
					using (GraphicsPath graphicsPath = new GraphicsPath())
					{
						int num3 = 8;
						graphicsPath.AddArc(0, 0, num3, num3, 180f, 90f);
						graphicsPath.AddArc(headerPanel.Width - num3, 0, num3, num3, 270f, 90f);
						graphicsPath.AddArc(headerPanel.Width - num3, headerPanel.Height - num3, num3, num3, 0f, 90f);
						graphicsPath.AddArc(0, headerPanel.Height - num3, num3, num3, 90f, 90f);
						graphicsPath.CloseFigure();
						e.Graphics.FillPath(solidBrush, graphicsPath);
					}
				}
				using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1f))
				{
					e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
				}
			};
			panel.Controls.Add(headerPanel);
			Label titleLabel = new Label
			{
				Text = "HUD Builder",
				Font = new Font("Segoe UI", 28f, FontStyle.Regular),
				ForeColor = Color.Black,
				AutoSize = true,
				BackColor = Color.Transparent,
				Anchor = AnchorStyles.Top
			};
			headerPanel.Resize += delegate(object s, EventArgs e)
			{
				titleLabel.Location = new Point((headerPanel.Width - titleLabel.Width) / 2, 18);
			};
			titleLabel.Location = new Point((headerPanel.Width - titleLabel.Width) / 2, 18);
			headerPanel.Controls.Add(titleLabel);
			Button fullScreenBtn = new Button
			{
				Text = "⛶",
				Font = new Font("Segoe UI", 20f, FontStyle.Bold),
				Size = new Size(50, 50),
				Location = new Point(headerPanel.Width - 60, 10),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand
			};
			fullScreenBtn.FlatAppearance.BorderSize = 1;
			fullScreenBtn.FlatAppearance.BorderColor = Color.Black;
			fullScreenBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			fullScreenBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			fullScreenBtn.Click += delegate(object s, EventArgs e)
			{
				this.ToggleFullScreen();
			};
			headerPanel.Resize += delegate(object s, EventArgs e)
			{
				fullScreenBtn.Location = new Point(headerPanel.Width - 60, 10);
			};
			headerPanel.Controls.Add(fullScreenBtn);
			Label value = new Label
			{
				Text = "F11 - Полный экран",
				Font = new Font("Segoe UI", 9f, FontStyle.Italic),
				ForeColor = Color.FromArgb(180, 160, 200),
				AutoSize = true,
				Location = new Point(10, 50),
				BackColor = Color.Transparent
			};
			headerPanel.Controls.Add(value);
			TabControl tabControl = new TabControl
			{
				Location = new Point(5, 80),
				Size = new Size(base.ClientSize.Width - 10, base.ClientSize.Height - 85),
				Font = new Font("Arial", 11f, FontStyle.Bold),
				DrawMode = TabDrawMode.OwnerDrawFixed,
				Padding = new Point(20, 8),
				Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right)
			};
			tabControl.DrawItem += delegate(object s, DrawItemEventArgs e)
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				TabPage tabPage = tabControl.TabPages[e.Index];
				Rectangle tabRect = tabControl.GetTabRect(e.Index);
				bool flag = e.State == DrawItemState.Selected;
				bool flag2 = flag;
				if (flag2)
				{
					using (SolidBrush solidBrush = new SolidBrush(Color.White))
					{
						using (GraphicsPath graphicsPath = new GraphicsPath())
						{
							int num3 = 8;
							graphicsPath.AddArc(tabRect.Left, tabRect.Top, num3, num3, 180f, 90f);
							graphicsPath.AddArc(tabRect.Right - num3, tabRect.Top, num3, num3, 270f, 90f);
							graphicsPath.AddLine(tabRect.Right, tabRect.Bottom, tabRect.Left, tabRect.Bottom);
							graphicsPath.CloseFigure();
							graphics.FillPath(solidBrush, graphicsPath);
						}
					}
					using (Pen pen = new Pen(Color.FromArgb(76, 175, 80), 3f))
					{
						graphics.DrawLine(pen, tabRect.Left + 5, tabRect.Bottom - 2, tabRect.Right - 5, tabRect.Bottom - 2);
					}
				}
				else
				{
					using (SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(240, 240, 240)))
					{
						graphics.FillRectangle(solidBrush2, tabRect);
					}
				}
				Color foreColor = flag ? Color.Black : Color.FromArgb(100, 100, 100);
				using (Font font = new Font("Segoe UI", 11f, flag ? FontStyle.Bold : FontStyle.Regular))
				{
					TextRenderer.DrawText(graphics, tabPage.Text, font, tabRect, foreColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
				}
			};
			panel.Controls.Add(tabControl);
			TabPage interfaceTab = new TabPage("⚙ Интерфейс")
			{
				BackColor = Color.FromArgb(240, 240, 240)
			};
			TabPage buildTab = new TabPage("\ud83d\ude80 Создать")
			{
				BackColor = Color.FromArgb(240, 240, 240)
			};
			tabControl.TabPages.Add(interfaceTab);
			tabControl.TabPages.Add(buildTab);
			interfaceTab.AutoScroll = true;
			buildTab.AutoScroll = true;
			interfaceTab.Resize += delegate(object s, EventArgs e)
			{
				Form1.<InitializeCustomComponents>g__ResizePanels|97_5(interfaceTab);
			};
			buildTab.Resize += delegate(object s, EventArgs e)
			{
				Form1.<InitializeCustomComponents>g__ResizePanels|97_5(buildTab);
			};
			int num = 15;
			Panel panel2 = this.CreateStyledPanel("Имущество (цвет фона)", 25, num, 1130, 145);
			this.propertyColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.propertyGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.propertyColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "rgba(0, 0, 0, 0.80)",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button.FlatAppearance.BorderSize = 1;
			button.FlatAppearance.BorderColor = Color.Black;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button.Click += this.ChoosePropertyColor;
			Label label2 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.gradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.gradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.gradientDirectionCombo.SelectedIndex = 0;
			panel2.Controls.AddRange(new Control[]
			{
				this.propertyColorMode,
				this.propertyGradientMode,
				label,
				this.propertyColorEntry,
				button,
				label2,
				this.gradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel2);
			num += 160;
			Panel panel3 = this.CreateStyledPanel("Цвет окон", 25, num, 1130, 145);
			this.windowColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.windowGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label3 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.windowColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button2 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button2.FlatAppearance.BorderSize = 1;
			button2.FlatAppearance.BorderColor = Color.Black;
			button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button2.Click += this.ChooseWindowColor;
			Label label4 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.windowGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.windowGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.windowGradientDirectionCombo.SelectedIndex = 0;
			panel3.Controls.AddRange(new Control[]
			{
				this.windowColorMode,
				this.windowGradientMode,
				label3,
				this.windowColorEntry,
				button2,
				label4,
				this.windowGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel3);
			num += 160;
			Panel panel4 = this.CreateStyledPanel("Чат", 25, num, 1130, 145);
			this.chatColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.chatGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label5 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.chatColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button3 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button3.FlatAppearance.BorderSize = 1;
			button3.FlatAppearance.BorderColor = Color.Black;
			button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button3.Click += this.ChooseChatColor;
			Label label6 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.chatGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.chatGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.chatGradientDirectionCombo.SelectedIndex = 0;
			panel4.Controls.AddRange(new Control[]
			{
				this.chatColorMode,
				this.chatGradientMode,
				label5,
				this.chatColorEntry,
				button3,
				label6,
				this.chatGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel4);
			num += 160;
			Panel panel5 = this.CreateStyledPanel("Трейд", 25, num, 1130, 145);
			this.tradeColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.tradeGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label7 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.tradeColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button4 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button4.FlatAppearance.BorderSize = 1;
			button4.FlatAppearance.BorderColor = Color.Black;
			button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button4.Click += this.ChooseTradeColor;
			Label label8 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.tradeGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.tradeGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.tradeGradientDirectionCombo.SelectedIndex = 0;
			panel5.Controls.AddRange(new Control[]
			{
				this.tradeColorMode,
				this.tradeGradientMode,
				label7,
				this.tradeColorEntry,
				button4,
				label8,
				this.tradeGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel5);
			num += 160;
			Panel panel6 = this.CreateStyledPanel("Инвентарь", 25, num, 1130, 145);
			this.inventoryColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.inventoryGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label9 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.inventoryColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button5 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button5.FlatAppearance.BorderSize = 1;
			button5.FlatAppearance.BorderColor = Color.Black;
			button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button5.Click += this.ChooseInventoryColor;
			Label label10 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.inventoryGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.inventoryGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.inventoryGradientDirectionCombo.SelectedIndex = 0;
			panel6.Controls.AddRange(new Control[]
			{
				this.inventoryColorMode,
				this.inventoryGradientMode,
				label9,
				this.inventoryColorEntry,
				button5,
				label10,
				this.inventoryGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel6);
			num += 160;
			Panel panel7 = this.CreateStyledPanel("Радиальное меню", 25, num, 1130, 145);
			this.radialColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.radialGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label11 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.radialColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button6 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button6.FlatAppearance.BorderSize = 1;
			button6.FlatAppearance.BorderColor = Color.Black;
			button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button6.Click += this.ChooseRadialColor;
			Label label12 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.radialGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.radialGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.radialGradientDirectionCombo.SelectedIndex = 0;
			panel7.Controls.AddRange(new Control[]
			{
				this.radialColorMode,
				this.radialGradientMode,
				label11,
				this.radialColorEntry,
				button6,
				label12,
				this.radialGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel7);
			num += 160;
			Panel panel8 = this.CreateStyledPanel("Меню заправки", 25, num, 1130, 145);
			this.fuelColorMode = new RadioButton
			{
				Text = "Сплошной цвет",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.fuelGradientMode = new RadioButton
			{
				Text = "Градиент",
				Location = new Point(160, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			Label label13 = new Label
			{
				Text = "Цвет:",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.fuelColorEntry = new TextBox
			{
				Location = new Point(80, 77),
				Size = new Size(250, 25),
				Text = "#000000",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button7 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 75),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button7.FlatAppearance.BorderSize = 1;
			button7.FlatAppearance.BorderColor = Color.Black;
			button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button7.Click += this.ChooseFuelColor;
			Label label14 = new Label
			{
				Text = "Направление:",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.fuelGradientDirectionCombo = new ComboBox
			{
				Location = new Point(130, 112),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.fuelGradientDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			this.fuelGradientDirectionCombo.SelectedIndex = 0;
			panel8.Controls.AddRange(new Control[]
			{
				this.fuelColorMode,
				this.fuelGradientMode,
				label13,
				this.fuelColorEntry,
				button7,
				label14,
				this.fuelGradientDirectionCombo
			});
			interfaceTab.Controls.Add(panel8);
			num += 160;
			Panel panel9 = this.CreateStyledPanel("Цвет бонуса x2, x3", 25, num, 1130, 85);
			Label label15 = new Label
			{
				Text = "Цвет (RGBA):",
				Location = new Point(20, 47),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.bonusColorEntry = new TextBox
			{
				Location = new Point(130, 44),
				Size = new Size(200, 25),
				Text = "rgba(0, 0, 0, 1)",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button8 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 42),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button8.FlatAppearance.BorderSize = 1;
			button8.FlatAppearance.BorderColor = Color.Black;
			button8.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button8.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button8.Click += this.ChooseBonusColor;
			panel9.Controls.AddRange(new Control[]
			{
				label15,
				this.bonusColorEntry,
				button8
			});
			interfaceTab.Controls.Add(panel9);
			num += 100;
			Panel panel10 = this.CreateStyledPanel("Цвета прогресс-баров (RGBA с прозрачностью)", 25, num, 1130, 145);
			this.hpColorEntry = this.CreateBarColorRowRGBA(panel10, "HP:", 45);
			this.armourColorEntry = this.CreateBarColorRowRGBA(panel10, "Armour:", 75);
			this.hungerColorEntry = this.CreateBarColorRowRGBA(panel10, "Hunger:", 105);
			interfaceTab.Controls.Add(panel10);
			num += 160;
			Panel panel11 = this.CreateStyledPanel("Цвет обводки радара", 25, num, 1130, 115);
			Label label16 = new Label
			{
				Text = "Цвет (RGBA):",
				Location = new Point(20, 47),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.radarBorderColorEntry = new TextBox
			{
				Location = new Point(130, 44),
				Size = new Size(200, 25),
				Text = "rgba(0, 0, 0, 0)",
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button9 = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(345, 42),
				Size = new Size(120, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button9.FlatAppearance.BorderSize = 1;
			button9.FlatAppearance.BorderColor = Color.Black;
			button9.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button9.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button9.Click += this.ChooseRadarBorderColor;
			Label label17 = new Label
			{
				Text = "Толщина (vh):",
				Location = new Point(20, 82),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.radarBorderWidthControl = new NumericUpDown
			{
				Location = new Point(130, 79),
				Size = new Size(100, 25),
				Minimum = 0m,
				Maximum = 10m,
				DecimalPlaces = 2,
				Increment = 0.05m,
				Value = 0.33m,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.radarBorderWidthControl.ValueChanged += delegate(object s, EventArgs ev)
			{
				this.radarBorderWidth = (float)this.radarBorderWidthControl.Value;
			};
			panel11.Controls.AddRange(new Control[]
			{
				label16,
				this.radarBorderColorEntry,
				button9,
				label17,
				this.radarBorderWidthControl
			});
			interfaceTab.Controls.Add(panel11);
			num += 130;
			int num2 = 15;
			Panel panel12 = this.CreateStyledPanel("Название сборки", 25, num2, 1130, 85);
			this.buildNameEntry = new TextBox
			{
				Font = new Font("Arial", 12f),
				Location = new Point(20, 45),
				Size = new Size(1090, 28),
				TextAlign = HorizontalAlignment.Center,
				Text = "Epilepsia HUD",
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			panel12.Controls.Add(this.buildNameEntry);
			buildTab.Controls.Add(panel12);
			num2 += 100;
			Panel panel13 = this.CreateStyledPanel("Настройка логотипа", 25, num2, 1130, 200);
			Label label18 = new Label
			{
				Text = "Сервер:",
				Location = new Point(20, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.logoSelectCombo = new ComboBox
			{
				Location = new Point(90, 42),
				Size = new Size(150, 25),
				DropDownStyle = ComboBoxStyle.DropDownList,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			for (int i = 1; i <= 21; i++)
			{
				this.logoSelectCombo.Items.Add(string.Format("Сервер {0}", i));
			}
			this.logoSelectCombo.SelectedIndex = 0;
			this.logoSelectCombo.SelectedIndexChanged += this.LogoSelectChanged;
			Label label19 = new Label
			{
				Text = "Ширина (vh):",
				Location = new Point(20, 80),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.logoWidthControl = new NumericUpDown
			{
				Location = new Point(120, 77),
				Size = new Size(100, 25),
				Minimum = 5m,
				Maximum = 50m,
				DecimalPlaces = 2,
				Increment = 0.5m,
				Value = 20.52m,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.logoWidthControl.ValueChanged += delegate(object s, EventArgs ev)
			{
				this.logoWidth = (float)this.logoWidthControl.Value;
				this.UpdateLogoPreviewSize();
			};
			Label label20 = new Label
			{
				Text = "Высота (vh):",
				Location = new Point(20, 115),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.logoHeightControl = new NumericUpDown
			{
				Location = new Point(120, 112),
				Size = new Size(100, 25),
				Minimum = 2m,
				Maximum = 20m,
				DecimalPlaces = 2,
				Increment = 0.2m,
				Value = 6.2m,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			this.logoHeightControl.ValueChanged += delegate(object s, EventArgs ev)
			{
				this.logoHeight = (float)this.logoHeightControl.Value;
				this.UpdateLogoPreviewSize();
			};
			this.logoPreview = new PictureBox
			{
				Location = new Point(280, 35),
				Size = new Size(200, 150),
				BorderStyle = BorderStyle.FixedSingle,
				BackColor = Color.White,
				SizeMode = PictureBoxSizeMode.Zoom
			};
			panel13.Controls.AddRange(new Control[]
			{
				label18,
				this.logoSelectCombo,
				label19,
				this.logoWidthControl,
				label20,
				this.logoHeightControl,
				this.logoPreview
			});
			buildTab.Controls.Add(panel13);
			num2 += 215;
			this.LogoSelectChanged(null, null);
			Panel panel14 = this.CreateStyledPanel("Стиль табло", 25, num2, 1130, 80);
			this.tableDefolt = new RadioButton
			{
				Text = "Стандартный",
				Location = new Point(20, 45),
				AutoSize = true,
				Checked = true,
				ForeColor = Color.Black
			};
			this.tableOld = new RadioButton
			{
				Text = "Старый",
				Location = new Point(180, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			this.tableCustom = new RadioButton
			{
				Text = "Пользовательский",
				Location = new Point(290, 45),
				AutoSize = true,
				ForeColor = Color.Black
			};
			panel14.Controls.AddRange(new Control[]
			{
				this.tableDefolt,
				this.tableOld,
				this.tableCustom
			});
			buildTab.Controls.Add(panel14);
			num2 += 95;
			Panel panel15 = this.CreateStyledPanel("Номер сборки", 25, num2, 1130, 85);
			this.numberEntry = new TextBox
			{
				Font = new Font("Arial", 12f),
				Location = new Point(20, 45),
				Size = new Size(1090, 28),
				TextAlign = HorizontalAlignment.Center,
				Text = "0",
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			panel15.Controls.Add(this.numberEntry);
			buildTab.Controls.Add(panel15);
			num2 += 100;
			this.startButton = new Button
			{
				Text = "ЗАПУСК",
				Font = new Font("Segoe UI", 16f, FontStyle.Regular),
				BackColor = Color.FromArgb(76, 175, 80),
				ForeColor = Color.Black,
				Location = new Point(400, num2),
				Size = new Size(380, 55),
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand
			};
			this.startButton.FlatAppearance.BorderSize = 1;
			this.startButton.FlatAppearance.BorderColor = Color.Black;
			this.startButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 160, 71);
			this.startButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(56, 142, 60);
			this.startButton.Click += this.StartProcessing;
			buildTab.Controls.Add(this.startButton);
			num2 += 70;
			this.progressBar = new CustomProgressBar
			{
				Location = new Point(25, num2),
				Size = new Size(1130, 40),
				Minimum = 0,
				Maximum = 100
			};
			buildTab.Controls.Add(this.progressBar);
			num2 += 55;
			Panel panel16 = this.CreateStyledPanel("\ud83d\udccb Логи", 25, num2, 1130, 250);
			this.logTextBox = new RichTextBox
			{
				Location = new Point(15, 40),
				Size = new Size(1100, 195),
				Font = new Font("Consolas", 10f),
				ReadOnly = true,
				BackColor = Color.FromArgb(250, 250, 250),
				ForeColor = Color.Black,
				BorderStyle = BorderStyle.None
			};
			panel16.Controls.Add(this.logTextBox);
			buildTab.Controls.Add(panel16);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00004D48 File Offset: 0x00002F48
		private Panel CreateStyledPanel(string title, int x, int y, int width, int height)
		{
			Panel panel = new Panel
			{
				Location = new Point(x, y),
				Size = new Size(width, height),
				BackColor = Color.Transparent,
				BorderStyle = BorderStyle.None,
				Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right)
			};
			panel.Paint += delegate(object s, PaintEventArgs e)
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				Rectangle rectangle = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
				using (SolidBrush solidBrush = new SolidBrush(Color.White))
				{
					using (GraphicsPath graphicsPath = new GraphicsPath())
					{
						int num = 10;
						graphicsPath.AddArc(rectangle.Left, rectangle.Top, num, num, 180f, 90f);
						graphicsPath.AddArc(rectangle.Right - num, rectangle.Top, num, num, 270f, 90f);
						graphicsPath.AddArc(rectangle.Right - num, rectangle.Bottom - num, num, num, 0f, 90f);
						graphicsPath.AddArc(rectangle.Left, rectangle.Bottom - num, num, num, 90f, 90f);
						graphicsPath.CloseFigure();
						e.Graphics.FillPath(solidBrush, graphicsPath);
						using (Pen pen = new Pen(Color.FromArgb(220, 220, 220), 1f))
						{
							e.Graphics.DrawPath(pen, graphicsPath);
						}
					}
				}
			};
			Label value = new Label
			{
				Text = title,
				Font = new Font("Segoe UI", 11f, FontStyle.Regular),
				ForeColor = Color.Black,
				BackColor = Color.Transparent,
				Location = new Point(15, 12),
				AutoSize = true
			};
			panel.Controls.Add(value);
			return panel;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00004E2C File Offset: 0x0000302C
		private TextBox CreateBarColorRow(Panel parent, string labelText, int yPos)
		{
			Label label = new Label
			{
				Text = labelText,
				Location = new Point(20, yPos),
				Size = new Size(80, 25),
				TextAlign = ContentAlignment.MiddleLeft,
				ForeColor = Color.Black
			};
			TextBox entry = new TextBox
			{
				Location = new Point(110, yPos),
				Size = new Size(200, 25),
				Text = "#000000",
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(320, yPos - 2),
				Size = new Size(100, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button.FlatAppearance.BorderSize = 1;
			button.FlatAppearance.BorderColor = Color.Black;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button.Click += delegate(object s, EventArgs e)
			{
				this.ChooseBarColor(entry);
			};
			parent.Controls.AddRange(new Control[]
			{
				label,
				entry,
				button
			});
			return entry;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00004FF4 File Offset: 0x000031F4
		private TextBox CreateBarColorRowRGBA(Panel parent, string labelText, int yPos)
		{
			bool flag = labelText == "HP:";
			Color color;
			int num;
			if (flag)
			{
				color = this.selectedHpColor;
				num = this.hpAlpha;
			}
			else
			{
				bool flag2 = labelText == "Armour:";
				if (flag2)
				{
					color = this.selectedArmourColor;
					num = this.armourAlpha;
				}
				else
				{
					color = this.selectedHungerColor;
					num = this.hungerAlpha;
				}
			}
			Label label = new Label
			{
				Text = labelText,
				Location = new Point(20, yPos),
				Size = new Size(80, 25),
				TextAlign = ContentAlignment.MiddleLeft,
				ForeColor = Color.Black
			};
			TextBox entry = new TextBox
			{
				Location = new Point(110, yPos),
				Size = new Size(200, 25),
				Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					color.R,
					color.G,
					color.B,
					((double)num / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				ReadOnly = true,
				BackColor = Color.White,
				ForeColor = Color.Black
			};
			Button button = new Button
			{
				Text = "\ud83c\udfa8 Палитра",
				Location = new Point(320, yPos - 2),
				Size = new Size(100, 30),
				BackColor = Color.White,
				ForeColor = Color.Black,
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				Font = new Font("Segoe UI", 9f, FontStyle.Bold)
			};
			button.FlatAppearance.BorderSize = 1;
			button.FlatAppearance.BorderColor = Color.Black;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 220);
			button.Click += delegate(object s, EventArgs e)
			{
				this.ChooseBarColorRGBA(entry, labelText);
			};
			parent.Controls.AddRange(new Control[]
			{
				label,
				entry,
				button
			});
			return entry;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000529C File Offset: 0x0000349C
		private void ChooseBarColor(TextBox entry)
		{
			ColorDialog colorDialog = new ColorDialog();
			try
			{
				colorDialog.Color = ColorTranslator.FromHtml(entry.Text);
			}
			catch
			{
				colorDialog.Color = Color.Black;
			}
			bool flag = colorDialog.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				entry.Text = this.ColorToHex(colorDialog.Color);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000530C File Offset: 0x0000350C
		private void ChooseBonusColor(object sender, EventArgs e)
		{
			Form colorForm = new Form
			{
				Text = "Выбор цвета бонуса",
				Size = new Size(350, 400),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false
			};
			ColorPickerPanel picker = new ColorPickerPanel
			{
				Location = new Point(15, 10),
				SelectedColor = this.selectedBonusColor
			};
			TextBox colorInput = new TextBox
			{
				Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					this.selectedBonusColor.R,
					this.selectedBonusColor.G,
					this.selectedBonusColor.B,
					((double)this.bonusAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(15, 250),
				Size = new Size(240, 20)
			};
			Label label = new Label
			{
				Text = "Прозрачность:",
				Location = new Point(15, 280),
				AutoSize = true
			};
			TrackBar alphaTrack = new TrackBar
			{
				Location = new Point(110, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = this.bonusAlpha,
				TickFrequency = 25
			};
			Button applyColorBtn = new Button
			{
				Text = "→",
				Location = new Point(260, 248),
				Size = new Size(30, 24)
			};
			applyColorBtn.Click += delegate(object s, EventArgs ev)
			{
				ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(colorInput.Text);
				bool item = valueTuple.Item5;
				if (item)
				{
					picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
					alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
					this.Log("Применён цвет: " + colorInput.Text);
				}
				else
				{
					this.Log("Неверный формат цвета: " + colorInput.Text);
				}
			};
			colorInput.KeyPress += delegate(object s, KeyPressEventArgs ev)
			{
				bool flag = ev.KeyChar == '\r';
				if (flag)
				{
					ev.Handled = true;
					applyColorBtn.PerformClick();
				}
			};
			picker.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Label alphaValue = new Label
			{
				Text = ((double)this.bonusAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(270, 280),
				Size = new Size(50, 20)
			};
			alphaTrack.ValueChanged += delegate(object s, EventArgs ev)
			{
				alphaValue.Text = ((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Button button = new Button
			{
				Text = "Copy",
				Location = new Point(15, 320),
				Size = new Size(70, 30)
			};
			button.Click += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker.SelectedColor;
				int value = alphaTrack.Value;
				this.copiedColorValue = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Скопировано: " + this.copiedColorValue);
			};
			Button button2 = new Button
			{
				Text = "Paste",
				Location = new Point(95, 320),
				Size = new Size(70, 30)
			};
			button2.Click += delegate(object s, EventArgs ev)
			{
				bool flag = !string.IsNullOrEmpty(this.copiedColorValue);
				if (flag)
				{
					ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(this.copiedColorValue);
					bool item = valueTuple.Item5;
					if (item)
					{
						picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
						alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
						this.Log("Вставлено: " + this.copiedColorValue);
					}
				}
			};
			Button button3 = new Button
			{
				Text = "Применить",
				Location = new Point(205, 320),
				Size = new Size(120, 30)
			};
			button3.Click += delegate(object s, EventArgs ev)
			{
				this.selectedBonusColor = picker.SelectedColor;
				this.bonusAlpha = alphaTrack.Value;
				this.bonusColorEntry.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					this.selectedBonusColor.R,
					this.selectedBonusColor.G,
					this.selectedBonusColor.B,
					((double)this.bonusAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Цвет бонуса установлен: " + this.bonusColorEntry.Text);
				colorForm.Close();
			};
			colorForm.Controls.AddRange(new Control[]
			{
				picker,
				colorInput,
				applyColorBtn,
				label,
				alphaTrack,
				alphaValue,
				button,
				button2,
				button3
			});
			colorForm.ShowDialog();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000570C File Offset: 0x0000390C
		private void ChooseBarColorRGBA(TextBox entry, string labelText)
		{
			bool flag = labelText == "HP:";
			Color selectedColor;
			int num;
			if (flag)
			{
				selectedColor = this.selectedHpColor;
				num = this.hpAlpha;
			}
			else
			{
				bool flag2 = labelText == "Armour:";
				if (flag2)
				{
					selectedColor = this.selectedArmourColor;
					num = this.armourAlpha;
				}
				else
				{
					selectedColor = this.selectedHungerColor;
					num = this.hungerAlpha;
				}
			}
			Form colorForm = new Form
			{
				Text = "Выбор цвета прогресс-бара",
				Size = new Size(350, 400),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false
			};
			ColorPickerPanel picker = new ColorPickerPanel
			{
				Location = new Point(15, 10),
				SelectedColor = selectedColor
			};
			TextBox colorInput = new TextBox
			{
				Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)num / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(15, 250),
				Size = new Size(240, 20)
			};
			Label label = new Label
			{
				Text = "Прозрачность:",
				Location = new Point(15, 280),
				AutoSize = true
			};
			TrackBar alphaTrack = new TrackBar
			{
				Location = new Point(110, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = num,
				TickFrequency = 25
			};
			Button applyColorBtn = new Button
			{
				Text = "→",
				Location = new Point(260, 248),
				Size = new Size(30, 24)
			};
			applyColorBtn.Click += delegate(object s, EventArgs ev)
			{
				ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(colorInput.Text);
				bool item = valueTuple.Item5;
				if (item)
				{
					picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
					alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
					this.Log("Применён цвет: " + colorInput.Text);
				}
				else
				{
					this.Log("Неверный формат цвета: " + colorInput.Text);
				}
			};
			colorInput.KeyPress += delegate(object s, KeyPressEventArgs ev)
			{
				bool flag3 = ev.KeyChar == '\r';
				if (flag3)
				{
					ev.Handled = true;
					applyColorBtn.PerformClick();
				}
			};
			picker.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor2 = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor2.R,
					selectedColor2.G,
					selectedColor2.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Label alphaValue = new Label
			{
				Text = ((double)num / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(270, 280),
				Size = new Size(50, 20)
			};
			alphaTrack.ValueChanged += delegate(object s, EventArgs ev)
			{
				alphaValue.Text = ((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor2 = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor2.R,
					selectedColor2.G,
					selectedColor2.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Button button = new Button
			{
				Text = "Copy",
				Location = new Point(15, 320),
				Size = new Size(70, 30)
			};
			button.Click += delegate(object s, EventArgs ev)
			{
				Color selectedColor2 = picker.SelectedColor;
				int value = alphaTrack.Value;
				this.copiedColorValue = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor2.R,
					selectedColor2.G,
					selectedColor2.B,
					((double)value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Скопировано: " + this.copiedColorValue);
			};
			Button button2 = new Button
			{
				Text = "Paste",
				Location = new Point(95, 320),
				Size = new Size(70, 30)
			};
			button2.Click += delegate(object s, EventArgs ev)
			{
				bool flag3 = !string.IsNullOrEmpty(this.copiedColorValue);
				if (flag3)
				{
					ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(this.copiedColorValue);
					bool item = valueTuple.Item5;
					if (item)
					{
						picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
						alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
						this.Log("Вставлено: " + this.copiedColorValue);
					}
				}
			};
			Button button3 = new Button
			{
				Text = "Применить",
				Location = new Point(205, 320),
				Size = new Size(120, 30)
			};
			button3.Click += delegate(object s, EventArgs ev)
			{
				Color selectedColor2 = picker.SelectedColor;
				int value = alphaTrack.Value;
				bool flag3 = labelText == "HP:";
				if (flag3)
				{
					this.selectedHpColor = selectedColor2;
					this.hpAlpha = value;
				}
				else
				{
					bool flag4 = labelText == "Armour:";
					if (flag4)
					{
						this.selectedArmourColor = selectedColor2;
						this.armourAlpha = value;
					}
					else
					{
						bool flag5 = labelText == "Hunger:";
						if (flag5)
						{
							this.selectedHungerColor = selectedColor2;
							this.hungerAlpha = value;
						}
					}
				}
				entry.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor2.R,
					selectedColor2.G,
					selectedColor2.B,
					((double)value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Цвет прогресс-бара установлен: " + entry.Text);
				colorForm.Close();
			};
			colorForm.Controls.AddRange(new Control[]
			{
				picker,
				colorInput,
				applyColorBtn,
				label,
				alphaTrack,
				alphaValue,
				button,
				button2,
				button3
			});
			colorForm.ShowDialog();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00005B60 File Offset: 0x00003D60
		private void ChooseWindowColor(object sender, EventArgs e)
		{
			bool @checked = this.windowColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета окон", this.selectedWindowColor1, this.windowAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedWindowColor1 = valueTuple.Item1;
					this.windowAlpha1 = valueTuple.Item2;
					this.windowColorEntry.Text = this.ColorToHex(this.selectedWindowColor1);
					this.Log("Цвет окон установлен: " + this.windowColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента окон", this.selectedWindowColor1, this.windowAlpha1, this.selectedWindowColor2, this.windowAlpha2, this.windowGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedWindowColor1 = valueTuple2.Item1;
					this.windowAlpha1 = valueTuple2.Item2;
					this.selectedWindowColor2 = valueTuple2.Item3;
					this.windowAlpha2 = valueTuple2.Item4;
					this.windowGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedWindowColor1.R,
						this.selectedWindowColor1.G,
						this.selectedWindowColor1.B,
						((double)this.windowAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedWindowColor2.R,
						this.selectedWindowColor2.G,
						this.selectedWindowColor2.B,
						((double)this.windowAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.windowColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент окон установлен: " + this.windowColorEntry.Text);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00005E0C File Offset: 0x0000400C
		private void ChooseChatColor(object sender, EventArgs e)
		{
			bool @checked = this.chatColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета чата", this.selectedChatColor1, this.chatAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedChatColor1 = valueTuple.Item1;
					this.chatAlpha1 = valueTuple.Item2;
					this.chatColorEntry.Text = this.ColorToHex(this.selectedChatColor1);
					this.Log("Цвет чата установлен: " + this.chatColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента чата", this.selectedChatColor1, this.chatAlpha1, this.selectedChatColor2, this.chatAlpha2, this.chatGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedChatColor1 = valueTuple2.Item1;
					this.chatAlpha1 = valueTuple2.Item2;
					this.selectedChatColor2 = valueTuple2.Item3;
					this.chatAlpha2 = valueTuple2.Item4;
					this.chatGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedChatColor1.R,
						this.selectedChatColor1.G,
						this.selectedChatColor1.B,
						((double)this.chatAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedChatColor2.R,
						this.selectedChatColor2.G,
						this.selectedChatColor2.B,
						((double)this.chatAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.chatColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент чата установлен: " + this.chatColorEntry.Text);
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000060B8 File Offset: 0x000042B8
		private void ChooseTradeColor(object sender, EventArgs e)
		{
			bool @checked = this.tradeColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета трейда", this.selectedTradeColor1, this.tradeAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedTradeColor1 = valueTuple.Item1;
					this.tradeAlpha1 = valueTuple.Item2;
					this.tradeColorEntry.Text = this.ColorToHex(this.selectedTradeColor1);
					this.Log("Цвет трейда установлен: " + this.tradeColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента трейда", this.selectedTradeColor1, this.tradeAlpha1, this.selectedTradeColor2, this.tradeAlpha2, this.tradeGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedTradeColor1 = valueTuple2.Item1;
					this.tradeAlpha1 = valueTuple2.Item2;
					this.selectedTradeColor2 = valueTuple2.Item3;
					this.tradeAlpha2 = valueTuple2.Item4;
					this.tradeGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedTradeColor1.R,
						this.selectedTradeColor1.G,
						this.selectedTradeColor1.B,
						((double)this.tradeAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedTradeColor2.R,
						this.selectedTradeColor2.G,
						this.selectedTradeColor2.B,
						((double)this.tradeAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.tradeColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент трейда установлен: " + this.tradeColorEntry.Text);
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00006364 File Offset: 0x00004564
		private void ChooseInventoryColor(object sender, EventArgs e)
		{
			bool @checked = this.inventoryColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета инвентаря", this.selectedInventoryColor1, this.inventoryAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedInventoryColor1 = valueTuple.Item1;
					this.inventoryAlpha1 = valueTuple.Item2;
					this.inventoryColorEntry.Text = this.ColorToHex(this.selectedInventoryColor1);
					this.Log("Цвет инвентаря установлен: " + this.inventoryColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента инвентаря", this.selectedInventoryColor1, this.inventoryAlpha1, this.selectedInventoryColor2, this.inventoryAlpha2, this.inventoryGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedInventoryColor1 = valueTuple2.Item1;
					this.inventoryAlpha1 = valueTuple2.Item2;
					this.selectedInventoryColor2 = valueTuple2.Item3;
					this.inventoryAlpha2 = valueTuple2.Item4;
					this.inventoryGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedInventoryColor1.R,
						this.selectedInventoryColor1.G,
						this.selectedInventoryColor1.B,
						((double)this.inventoryAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedInventoryColor2.R,
						this.selectedInventoryColor2.G,
						this.selectedInventoryColor2.B,
						((double)this.inventoryAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.inventoryColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент инвентаря установлен: " + this.inventoryColorEntry.Text);
				}
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00006610 File Offset: 0x00004810
		private void ChooseRadialColor(object sender, EventArgs e)
		{
			bool @checked = this.radialColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета радиального меню", this.selectedRadialColor1, this.radialAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedRadialColor1 = valueTuple.Item1;
					this.radialAlpha1 = valueTuple.Item2;
					this.radialColorEntry.Text = this.ColorToHex(this.selectedRadialColor1);
					this.Log("Цвет радиального меню установлен: " + this.radialColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента радиального меню", this.selectedRadialColor1, this.radialAlpha1, this.selectedRadialColor2, this.radialAlpha2, this.radialGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedRadialColor1 = valueTuple2.Item1;
					this.radialAlpha1 = valueTuple2.Item2;
					this.selectedRadialColor2 = valueTuple2.Item3;
					this.radialAlpha2 = valueTuple2.Item4;
					this.radialGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedRadialColor1.R,
						this.selectedRadialColor1.G,
						this.selectedRadialColor1.B,
						((double)this.radialAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedRadialColor2.R,
						this.selectedRadialColor2.G,
						this.selectedRadialColor2.B,
						((double)this.radialAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.radialColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент радиального меню установлен: " + this.radialColorEntry.Text);
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000068BC File Offset: 0x00004ABC
		private void ChooseFuelColor(object sender, EventArgs e)
		{
			bool @checked = this.fuelColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета меню заправки", this.selectedFuelColor1, this.fuelAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedFuelColor1 = valueTuple.Item1;
					this.fuelAlpha1 = valueTuple.Item2;
					this.fuelColorEntry.Text = this.ColorToHex(this.selectedFuelColor1);
					this.Log("Цвет меню заправки установлен: " + this.fuelColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента меню заправки", this.selectedFuelColor1, this.fuelAlpha1, this.selectedFuelColor2, this.fuelAlpha2, this.fuelGradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedFuelColor1 = valueTuple2.Item1;
					this.fuelAlpha1 = valueTuple2.Item2;
					this.selectedFuelColor2 = valueTuple2.Item3;
					this.fuelAlpha2 = valueTuple2.Item4;
					this.fuelGradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedFuelColor1.R,
						this.selectedFuelColor1.G,
						this.selectedFuelColor1.B,
						((double)this.fuelAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedFuelColor2.R,
						this.selectedFuelColor2.G,
						this.selectedFuelColor2.B,
						((double)this.fuelAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.fuelColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент меню заправки установлен: " + this.fuelColorEntry.Text);
				}
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00006B68 File Offset: 0x00004D68
		private void ChoosePropertyColor(object sender, EventArgs e)
		{
			bool @checked = this.propertyColorMode.Checked;
			if (@checked)
			{
				ValueTuple<Color, int, bool> valueTuple = this.ShowSimpleColorDialog("Выбор цвета имущества", this.selectedPropertyColor1, this.propertyAlpha1);
				bool item = valueTuple.Item3;
				if (item)
				{
					this.selectedPropertyColor1 = valueTuple.Item1;
					this.propertyAlpha1 = valueTuple.Item2;
					this.propertyColorEntry.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedPropertyColor1.R,
						this.selectedPropertyColor1.G,
						this.selectedPropertyColor1.B,
						((double)this.propertyAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					this.Log("Цвет имущества установлен: " + this.propertyColorEntry.Text);
				}
			}
			else
			{
				ValueTuple<Color, int, Color, int, int, bool> valueTuple2 = this.ShowGradientDialog("Выбор градиента имущества", this.selectedPropertyColor1, this.propertyAlpha1, this.selectedPropertyColor2, this.propertyAlpha2, this.gradientDirectionCombo);
				bool item2 = valueTuple2.Item6;
				if (item2)
				{
					this.selectedPropertyColor1 = valueTuple2.Item1;
					this.propertyAlpha1 = valueTuple2.Item2;
					this.selectedPropertyColor2 = valueTuple2.Item3;
					this.propertyAlpha2 = valueTuple2.Item4;
					this.gradientDirectionCombo.SelectedIndex = valueTuple2.Item5;
					string text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedPropertyColor1.R,
						this.selectedPropertyColor1.G,
						this.selectedPropertyColor1.B,
						((double)this.propertyAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
					{
						this.selectedPropertyColor2.R,
						this.selectedPropertyColor2.G,
						this.selectedPropertyColor2.B,
						((double)this.propertyAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
					});
					string[] array = new string[]
					{
						"90deg",
						"270deg",
						"0deg",
						"180deg",
						"45deg",
						"135deg",
						"225deg",
						"315deg"
					};
					string text3 = array[valueTuple2.Item5];
					this.propertyColorEntry.Text = string.Concat(new string[]
					{
						"linear-gradient(",
						text3,
						", ",
						text,
						", ",
						text2,
						")"
					});
					this.Log("Градиент имущества установлен: " + this.propertyColorEntry.Text);
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00006E84 File Offset: 0x00005084
		private void ChooseRadarBorderColor(object sender, EventArgs e)
		{
			Form form = new Form
			{
				Text = "Выбор цвета обводки радара",
				Size = new Size(350, 400),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false
			};
			ColorPickerPanel picker = new ColorPickerPanel
			{
				Location = new Point(15, 10),
				SelectedColor = this.selectedRadarBorderColor
			};
			TextBox colorInput = new TextBox
			{
				Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					this.selectedRadarBorderColor.R,
					this.selectedRadarBorderColor.G,
					this.selectedRadarBorderColor.B,
					((double)this.radarBorderAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(15, 250),
				Size = new Size(240, 20)
			};
			Label label = new Label
			{
				Text = "Прозрачность:",
				Location = new Point(15, 280),
				AutoSize = true
			};
			TrackBar alphaTrack = new TrackBar
			{
				Location = new Point(110, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = this.radarBorderAlpha,
				TickFrequency = 25
			};
			Button applyColorBtn = new Button
			{
				Text = "→",
				Location = new Point(260, 248),
				Size = new Size(30, 24)
			};
			applyColorBtn.Click += delegate(object s, EventArgs ev)
			{
				ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(colorInput.Text);
				bool item = valueTuple.Item5;
				if (item)
				{
					picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
					alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
					this.Log("Применён цвет: " + colorInput.Text);
				}
				else
				{
					this.Log("Неверный формат цвета: " + colorInput.Text);
				}
			};
			colorInput.KeyPress += delegate(object s, KeyPressEventArgs ev)
			{
				bool flag2 = ev.KeyChar == '\r';
				if (flag2)
				{
					ev.Handled = true;
					applyColorBtn.PerformClick();
				}
			};
			picker.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Label alphaValue = new Label
			{
				Text = ((double)this.radarBorderAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(270, 280),
				Size = new Size(50, 20)
			};
			alphaTrack.ValueChanged += delegate(object s, EventArgs ev)
			{
				alphaValue.Text = ((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Button button = new Button
			{
				Text = "OK",
				Location = new Point(80, 320),
				Size = new Size(80, 30),
				DialogResult = DialogResult.OK
			};
			Button button2 = new Button
			{
				Text = "Отмена",
				Location = new Point(170, 320),
				Size = new Size(80, 30),
				DialogResult = DialogResult.Cancel
			};
			form.Controls.AddRange(new Control[]
			{
				picker,
				colorInput,
				applyColorBtn,
				label,
				alphaTrack,
				alphaValue,
				button,
				button2
			});
			form.AcceptButton = button;
			form.CancelButton = button2;
			bool flag = form.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				this.selectedRadarBorderColor = picker.SelectedColor;
				this.radarBorderAlpha = alphaTrack.Value;
				this.radarBorderColorEntry.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					this.selectedRadarBorderColor.R,
					this.selectedRadarBorderColor.G,
					this.selectedRadarBorderColor.B,
					((double)this.radarBorderAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Цвет обводки радара установлен: " + this.radarBorderColorEntry.Text);
			}
			form.Dispose();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000072F0 File Offset: 0x000054F0
		private void LogoSelectChanged(object sender, EventArgs e)
		{
			bool flag = this.logoSelectCombo == null || this.logoPreview == null;
			if (!flag)
			{
				int num = this.logoSelectCombo.SelectedIndex + 1;
				string path = Path.Combine(Application.StartupPath, "logo", string.Format("{0}.png", num));
				bool flag2 = File.Exists(path);
				if (flag2)
				{
					try
					{
						using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
						{
							this.logoPreview.Image = Image.FromStream(fileStream);
						}
						this.UpdateLogoPreviewSize();
					}
					catch
					{
						this.logoPreview.Image = null;
					}
				}
				else
				{
					this.logoPreview.Image = null;
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000073D0 File Offset: 0x000055D0
		private void UpdateLogoPreviewSize()
		{
			bool flag = this.logoPreview == null;
			if (!flag)
			{
				int num = (int)(this.logoWidth * 8f);
				int num2 = (int)(this.logoHeight * 8f);
				num = Math.Max(50, Math.Min(400, num));
				num2 = Math.Max(20, Math.Min(300, num2));
				this.logoPreview.Size = new Size(num, num2);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00007444 File Offset: 0x00005644
		private string ColorToHex(Color color)
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00007484 File Offset: 0x00005684
		[return: TupleElementNames(new string[]
		{
			"color",
			"alpha",
			"accepted"
		})]
		private ValueTuple<Color, int, bool> ShowSimpleColorDialog(string title, Color initialColor, int initialAlpha)
		{
			Form colorForm = new Form
			{
				Text = title,
				Size = new Size(350, 400),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false
			};
			ColorPickerPanel picker = new ColorPickerPanel
			{
				Location = new Point(15, 10),
				SelectedColor = initialColor
			};
			TextBox colorInput = new TextBox
			{
				Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					initialColor.R,
					initialColor.G,
					initialColor.B,
					((double)initialAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(15, 250),
				Size = new Size(240, 20)
			};
			Label label = new Label
			{
				Text = "Прозрачность:",
				Location = new Point(15, 280),
				AutoSize = true
			};
			TrackBar alphaTrack = new TrackBar
			{
				Location = new Point(110, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = initialAlpha,
				TickFrequency = 25
			};
			Button applyColorBtn = new Button
			{
				Text = "→",
				Location = new Point(260, 248),
				Size = new Size(30, 24)
			};
			applyColorBtn.Click += delegate(object s, EventArgs ev)
			{
				ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(colorInput.Text);
				bool item = valueTuple.Item5;
				if (item)
				{
					picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
					alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
					this.Log("Применён цвет: " + colorInput.Text);
				}
				else
				{
					this.Log("Неверный формат цвета: " + colorInput.Text);
				}
			};
			colorInput.KeyPress += delegate(object s, KeyPressEventArgs ev)
			{
				bool flag = ev.KeyChar == '\r';
				if (flag)
				{
					ev.Handled = true;
					applyColorBtn.PerformClick();
				}
			};
			picker.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Label alphaValue = new Label
			{
				Text = ((double)initialAlpha / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(270, 280),
				Size = new Size(50, 20)
			};
			alphaTrack.ValueChanged += delegate(object s, EventArgs ev)
			{
				alphaValue.Text = ((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor = picker.SelectedColor;
				colorInput.Text = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alphaTrack.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Button button = new Button
			{
				Text = "Copy",
				Location = new Point(15, 320),
				Size = new Size(70, 30)
			};
			button.Click += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker.SelectedColor;
				int value = alphaTrack.Value;
				this.copiedColorValue = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.Log("Скопировано: " + this.copiedColorValue);
			};
			Button button2 = new Button
			{
				Text = "Paste",
				Location = new Point(95, 320),
				Size = new Size(70, 30)
			};
			button2.Click += delegate(object s, EventArgs ev)
			{
				bool flag = !string.IsNullOrEmpty(this.copiedColorValue);
				if (flag)
				{
					ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(this.copiedColorValue);
					bool item = valueTuple.Item5;
					if (item)
					{
						picker.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
						alphaTrack.Value = (int)(valueTuple.Item4 * 255.0);
						this.Log("Вставлено: " + this.copiedColorValue);
					}
				}
			};
			bool accepted = false;
			Color resultColor = initialColor;
			int resultAlpha = initialAlpha;
			Button button3 = new Button
			{
				Text = "Применить",
				Location = new Point(205, 320),
				Size = new Size(120, 30)
			};
			button3.Click += delegate(object s, EventArgs ev)
			{
				resultColor = picker.SelectedColor;
				resultAlpha = alphaTrack.Value;
				accepted = true;
				colorForm.Close();
			};
			colorForm.Controls.AddRange(new Control[]
			{
				picker,
				colorInput,
				applyColorBtn,
				label,
				alphaTrack,
				alphaValue,
				button,
				button2,
				button3
			});
			colorForm.ShowDialog();
			return new ValueTuple<Color, int, bool>(resultColor, resultAlpha, accepted);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00007894 File Offset: 0x00005A94
		[return: TupleElementNames(new string[]
		{
			"color1",
			"alpha1",
			"color2",
			"alpha2",
			"gradientDirection",
			"accepted"
		})]
		private ValueTuple<Color, int, Color, int, int, bool> ShowGradientDialog(string title, Color initialColor1, int initialAlpha1, Color initialColor2, int initialAlpha2, ComboBox directionCombo)
		{
			Form gradientForm = new Form
			{
				Text = title,
				Size = new Size(700, 470),
				StartPosition = FormStartPosition.CenterParent,
				FormBorderStyle = FormBorderStyle.FixedDialog,
				MaximizeBox = false,
				MinimizeBox = false
			};
			ColorPickerPanel picker1 = new ColorPickerPanel
			{
				Location = new Point(15, 10),
				SelectedColor = initialColor1
			};
			ColorPickerPanel picker2 = new ColorPickerPanel
			{
				Location = new Point(375, 10),
				SelectedColor = initialColor2
			};
			Label label = new Label
			{
				Text = "Направление градиента:",
				Location = new Point(15, 315),
				AutoSize = true
			};
			ComboBox internalDirectionCombo = new ComboBox
			{
				Location = new Point(170, 312),
				Size = new Size(250, 25),
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			internalDirectionCombo.Items.AddRange(new object[]
			{
				"Слева направо",
				"Справа налево",
				"Сверху вниз",
				"Снизу вверх",
				"По диагонали ↗",
				"По диагонали ↖",
				"По диагонали ↙",
				"По диагонали ↘"
			});
			internalDirectionCombo.SelectedIndex = directionCombo.SelectedIndex;
			Label color1Label = new Label
			{
				Text = string.Format("Цвет 1: rgba({0}, {1}, {2}, {3})", new object[]
				{
					initialColor1.R,
					initialColor1.G,
					initialColor1.B,
					((double)initialAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(15, 250),
				Size = new Size(310, 20)
			};
			Label color2Label = new Label
			{
				Text = string.Format("Цвет 2: rgba({0}, {1}, {2}, {3})", new object[]
				{
					initialColor2.R,
					initialColor2.G,
					initialColor2.B,
					((double)initialAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				}),
				Location = new Point(375, 250),
				Size = new Size(310, 20)
			};
			TrackBar alpha1Track = new TrackBar
			{
				Location = new Point(110, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = initialAlpha1,
				TickFrequency = 25
			};
			TrackBar alpha2Track = new TrackBar
			{
				Location = new Point(470, 275),
				Size = new Size(150, 45),
				Minimum = 0,
				Maximum = 255,
				Value = initialAlpha2,
				TickFrequency = 25
			};
			picker1.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker1.SelectedColor;
				color1Label.Text = string.Format("Цвет 1: rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alpha1Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			picker2.ColorChanged += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker2.SelectedColor;
				color2Label.Text = string.Format("Цвет 2: rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alpha2Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Label label2 = new Label
			{
				Text = "Прозрачность 1:",
				Location = new Point(15, 280),
				AutoSize = true
			};
			Label label3 = new Label
			{
				Text = "Прозрачность 2:",
				Location = new Point(375, 280),
				AutoSize = true
			};
			Label alpha1Value = new Label
			{
				Text = ((double)initialAlpha1 / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(270, 280),
				Size = new Size(50, 20)
			};
			Label alpha2Value = new Label
			{
				Text = ((double)initialAlpha2 / 255.0).ToString("F2", CultureInfo.InvariantCulture),
				Location = new Point(630, 280),
				Size = new Size(50, 20)
			};
			alpha1Track.ValueChanged += delegate(object s, EventArgs ev)
			{
				alpha1Value.Text = ((double)alpha1Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor = picker1.SelectedColor;
				color1Label.Text = string.Format("Цвет 1: rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alpha1Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			alpha2Track.ValueChanged += delegate(object s, EventArgs ev)
			{
				alpha2Value.Text = ((double)alpha2Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture);
				Color selectedColor = picker2.SelectedColor;
				color2Label.Text = string.Format("Цвет 2: rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)alpha2Track.Value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
			};
			Button button = new Button
			{
				Text = "Copy",
				Location = new Point(15, 350),
				Size = new Size(70, 30)
			};
			button.Click += delegate(object s, EventArgs ev)
			{
				Color selectedColor = picker1.SelectedColor;
				Color selectedColor2 = picker2.SelectedColor;
				int value = alpha1Track.Value;
				int value2 = alpha2Track.Value;
				int selectedIndex = internalDirectionCombo.SelectedIndex;
				this.copiedGradientDirection = selectedIndex;
				string[] array = new string[]
				{
					"90deg",
					"270deg",
					"0deg",
					"180deg",
					"45deg",
					"135deg",
					"225deg",
					"315deg"
				};
				string text = array[selectedIndex];
				string text2 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor.R,
					selectedColor.G,
					selectedColor.B,
					((double)value / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				string text3 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
				{
					selectedColor2.R,
					selectedColor2.G,
					selectedColor2.B,
					((double)value2 / 255.0).ToString("F2", CultureInfo.InvariantCulture)
				});
				this.copiedColorValue = string.Concat(new string[]
				{
					"linear-gradient(",
					text,
					", ",
					text2,
					", ",
					text3,
					")"
				});
				this.Log("Скопировано: " + this.copiedColorValue);
			};
			Button button2 = new Button
			{
				Text = "Paste",
				Location = new Point(95, 350),
				Size = new Size(70, 30)
			};
			button2.Click += delegate(object s, EventArgs ev)
			{
				bool flag = !string.IsNullOrEmpty(this.copiedColorValue);
				if (flag)
				{
					bool flag2 = this.copiedColorValue.Contains("linear-gradient");
					if (flag2)
					{
						Match match = Regex.Match(this.copiedColorValue, "linear-gradient\\(([^,]+),\\s*rgba?\\s*\\(\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)\\s*(?:,\\s*([\\d.]+))?\\s*\\)\\s*,\\s*rgba?\\s*\\(\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)\\s*(?:,\\s*([\\d.]+))?\\s*\\)");
						bool success = match.Success;
						if (success)
						{
							string value = match.Groups[1].Value.Trim();
							string[] array = new string[]
							{
								"90deg",
								"270deg",
								"0deg",
								"180deg",
								"45deg",
								"135deg",
								"225deg",
								"315deg"
							};
							int num = Array.IndexOf<string>(array, value);
							bool flag3 = num >= 0;
							if (flag3)
							{
								internalDirectionCombo.SelectedIndex = num;
								this.copiedGradientDirection = num;
							}
							int red = int.Parse(match.Groups[2].Value);
							int green = int.Parse(match.Groups[3].Value);
							int blue = int.Parse(match.Groups[4].Value);
							double num2 = match.Groups[5].Success ? double.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture) : 1.0;
							int red2 = int.Parse(match.Groups[6].Value);
							int green2 = int.Parse(match.Groups[7].Value);
							int blue2 = int.Parse(match.Groups[8].Value);
							double num3 = match.Groups[9].Success ? double.Parse(match.Groups[9].Value, CultureInfo.InvariantCulture) : 1.0;
							picker1.SelectedColor = Color.FromArgb(red, green, blue);
							alpha1Track.Value = (int)(num2 * 255.0);
							picker2.SelectedColor = Color.FromArgb(red2, green2, blue2);
							alpha2Track.Value = (int)(num3 * 255.0);
							this.Log("Вставлено: " + this.copiedColorValue);
						}
					}
					else
					{
						ValueTuple<int, int, int, double, bool> valueTuple = this.ParseColor(this.copiedColorValue);
						bool item = valueTuple.Item5;
						if (item)
						{
							picker1.SelectedColor = Color.FromArgb(valueTuple.Item1, valueTuple.Item2, valueTuple.Item3);
							alpha1Track.Value = (int)(valueTuple.Item4 * 255.0);
							this.Log("Вставлено в первый цвет: " + this.copiedColorValue);
						}
					}
				}
			};
			bool accepted = false;
			Color resultColor1 = initialColor1;
			int resultAlpha1 = initialAlpha1;
			Color resultColor2 = initialColor2;
			int resultAlpha2 = initialAlpha2;
			int resultDirection = internalDirectionCombo.SelectedIndex;
			Button button3 = new Button
			{
				Text = "Применить",
				Location = new Point(540, 350),
				Size = new Size(140, 30)
			};
			button3.Click += delegate(object s, EventArgs ev)
			{
				resultColor1 = picker1.SelectedColor;
				resultAlpha1 = alpha1Track.Value;
				resultColor2 = picker2.SelectedColor;
				resultAlpha2 = alpha2Track.Value;
				resultDirection = internalDirectionCombo.SelectedIndex;
				accepted = true;
				gradientForm.Close();
			};
			gradientForm.Controls.AddRange(new Control[]
			{
				picker1,
				picker2,
				color1Label,
				color2Label,
				label2,
				alpha1Track,
				alpha1Value,
				label3,
				alpha2Track,
				alpha2Value,
				label,
				internalDirectionCombo,
				button,
				button2,
				button3
			});
			gradientForm.ShowDialog();
			return new ValueTuple<Color, int, Color, int, int, bool>(resultColor1, resultAlpha1, resultColor2, resultAlpha2, resultDirection, accepted);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00007F50 File Offset: 0x00006150
		private void Log(string msg)
		{
			this.logTextBox.AppendText(string.Format("[{0:HH:mm:ss}] {1}\n", DateTime.Now, msg));
			this.logTextBox.SelectionStart = this.logTextBox.Text.Length;
			this.logTextBox.ScrollToCaret();
			Application.DoEvents();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00007FB0 File Offset: 0x000061B0
		[return: TupleElementNames(new string[]
		{
			"r",
			"g",
			"b",
			"a",
			"success"
		})]
		private ValueTuple<int, int, int, double, bool> ParseColor(string colorValue)
		{
			bool flag = string.IsNullOrWhiteSpace(colorValue);
			ValueTuple<int, int, int, double, bool> result;
			if (flag)
			{
				result = new ValueTuple<int, int, int, double, bool>(0, 0, 0, 1.0, false);
			}
			else
			{
				colorValue = colorValue.Trim();
				Match match = Regex.Match(colorValue, "rgba?\\s*\\(\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)\\s*(?:,\\s*([\\d.]+))?\\s*\\)");
				bool success = match.Success;
				if (success)
				{
					int item = int.Parse(match.Groups[1].Value);
					int item2 = int.Parse(match.Groups[2].Value);
					int item3 = int.Parse(match.Groups[3].Value);
					double item4 = match.Groups[4].Success ? double.Parse(match.Groups[4].Value, CultureInfo.InvariantCulture) : 1.0;
					result = new ValueTuple<int, int, int, double, bool>(item, item2, item3, item4, true);
				}
				else
				{
					Match match2 = Regex.Match(colorValue, "^#?([0-9A-Fa-f]{6}|[0-9A-Fa-f]{3})$");
					bool success2 = match2.Success;
					if (success2)
					{
						string text = match2.Groups[1].Value;
						bool flag2 = text.Length == 3;
						if (flag2)
						{
							text = string.Format("{0}{1}{2}{3}{4}{5}", new object[]
							{
								text[0],
								text[0],
								text[1],
								text[1],
								text[2],
								text[2]
							});
						}
						int item5 = Convert.ToInt32(text.Substring(0, 2), 16);
						int item6 = Convert.ToInt32(text.Substring(2, 2), 16);
						int item7 = Convert.ToInt32(text.Substring(4, 2), 16);
						result = new ValueTuple<int, int, int, double, bool>(item5, item6, item7, 1.0, true);
					}
					else
					{
						result = new ValueTuple<int, int, int, double, bool>(0, 0, 0, 1.0, false);
					}
				}
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000081B4 File Offset: 0x000063B4
		private string GetEmbeddedPrototypeJS()
		{
			string result;
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string text = "EpilepsiaBuilder.prototype.js";
				using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text))
				{
					bool flag = manifestResourceStream == null;
					if (flag)
					{
						this.Log("Встроенный ресурс " + text + " не найден!");
						result = null;
					}
					else
					{
						using (StreamReader streamReader = new StreamReader(manifestResourceStream, Encoding.UTF8))
						{
							result = streamReader.ReadToEnd();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.Log("Ошибка чтения встроенного ресурса prototype.js: " + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00008278 File Offset: 0x00006478
		private string EncodeImage(string path)
		{
			string result;
			try
			{
				byte[] inArray = File.ReadAllBytes(path);
				result = Convert.ToBase64String(inArray);
			}
			catch (Exception ex)
			{
				this.Log("Ошибка кодирования " + path + ": " + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000082CC File Offset: 0x000064CC
		private int GetBuildNumber()
		{
			string text = this.numberEntry.Text.Trim();
			bool flag = string.IsNullOrEmpty(text);
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				int num;
				bool flag2 = int.TryParse(text, out num);
				if (flag2)
				{
					result = ((num >= 0 && num <= 9999) ? num : 0);
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00008320 File Offset: 0x00006520
		private void StartProcessing(object sender, EventArgs e)
		{
			this.Log("Начало обработки...");
			this.ProcessFiles();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00008338 File Offset: 0x00006538
		private void ProcessFiles()
		{
			this.startButton.Enabled = false;
			this.progressBar.Value = 0;
			Application.DoEvents();
			this.Log("Загрузка встроенного шаблона prototype.js...");
			string text = this.GetEmbeddedPrototypeJS();
			bool flag = text == null;
			if (flag)
			{
				this.Log("Не удалось загрузить встроенный шаблон prototype.js!");
				MessageBox.Show("Не удалось загрузить встроенный шаблон prototype.js!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.startButton.Enabled = true;
			}
			else
			{
				this.Log("Шаблон prototype.js успешно загружен из встроенных ресурсов");
				string startupPath = Application.StartupPath;
				string str = string.IsNullOrWhiteSpace(this.buildNameEntry.Text) ? "Epilepsia HUD" : this.buildNameEntry.Text.Trim();
				text = text.Replace("'EPILEPSIA HUD'", "'" + str + "'");
				this.Log("Название сборки: " + str);
				string text2 = this.bonusColorEntry.Text.Trim();
				bool flag2 = !text2.Equals("rgba(0, 0, 0, 1)", StringComparison.OrdinalIgnoreCase);
				if (flag2)
				{
					text = Regex.Replace(text, "rgba\\s*\\(\\s*0\\s*,\\s*0\\s*,\\s*0\\s*,\\s*1\\s*\\)", text2);
					this.Log("Цвет бонуса x2/x3 изменён на: " + text2);
				}
				else
				{
					this.Log("Цвет бонуса: оставлен по умолчанию");
				}
				string text3 = this.windowColorEntry.Text.Trim();
				bool @checked = this.windowColorMode.Checked;
				if (@checked)
				{
					string[] array = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag3 = array.Length >= 972;
					if (flag3)
					{
						int num = 0;
						string text4 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedWindowColor1.R,
							this.selectedWindowColor1.G,
							this.selectedWindowColor1.B,
							((double)this.windowAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num2 = 771;
						while (num2 < 972 && num2 < array.Length)
						{
							int count = Regex.Matches(array[num2], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array[num2] = Regex.Replace(array[num2], "rgba\\(0, 0, 0, 0\\.8\\)", text4);
							num += count;
							num2++;
						}
						bool flag4 = num > 0;
						if (flag4)
						{
							this.Log(string.Format("Заменено {0} вхождений в окнах (771-971): {1}", num, text4));
						}
						text = string.Join(Environment.NewLine, array);
					}
				}
				else
				{
					string[] array2 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag5 = array2.Length >= 972;
					if (flag5)
					{
						int num3 = 0;
						int num4 = 771;
						while (num4 < 972 && num4 < array2.Length)
						{
							int count2 = Regex.Matches(array2[num4], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array2[num4] = Regex.Replace(array2[num4], "rgba\\(0, 0, 0, 0\\.8\\)", text3);
							num3 += count2;
							num4++;
						}
						text = string.Join(Environment.NewLine, array2);
						bool flag6 = num3 > 0;
						if (flag6)
						{
							this.Log(string.Format("Градиент окон применён (771-971): {0}, заменено {1} вхождений", text3, num3));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены окон");
					}
				}
				string text5 = this.chatColorEntry.Text.Trim();
				bool checked2 = this.chatColorMode.Checked;
				if (checked2)
				{
					string[] array3 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag7 = array3.Length >= 1007;
					if (flag7)
					{
						int num5 = 0;
						string text6 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedChatColor1.R,
							this.selectedChatColor1.G,
							this.selectedChatColor1.B,
							((double)this.chatAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num6 = 972;
						while (num6 < 1007 && num6 < array3.Length)
						{
							int count3 = Regex.Matches(array3[num6], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array3[num6] = Regex.Replace(array3[num6], "rgba\\(0, 0, 0, 0\\.8\\)", text6);
							num5 += count3;
							num6++;
						}
						bool flag8 = num5 > 0;
						if (flag8)
						{
							this.Log(string.Format("Заменено {0} вхождений в чате (972-1006): {1}", num5, text6));
						}
						text = string.Join(Environment.NewLine, array3);
					}
				}
				else
				{
					string[] array4 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag9 = array4.Length >= 1007;
					if (flag9)
					{
						int num7 = 0;
						int num8 = 972;
						while (num8 < 1007 && num8 < array4.Length)
						{
							int count4 = Regex.Matches(array4[num8], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array4[num8] = Regex.Replace(array4[num8], "rgba\\(0, 0, 0, 0\\.8\\)", text5);
							num7 += count4;
							num8++;
						}
						text = string.Join(Environment.NewLine, array4);
						bool flag10 = num7 > 0;
						if (flag10)
						{
							this.Log(string.Format("Градиент чата применён (972-1006): {0}, заменено {1} вхождений", text5, num7));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены чата");
					}
				}
				string text7 = this.tradeColorEntry.Text.Trim();
				bool checked3 = this.tradeColorMode.Checked;
				if (checked3)
				{
					string[] array5 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag11 = array5.Length >= 1024;
					if (flag11)
					{
						int num9 = 0;
						string text8 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedTradeColor1.R,
							this.selectedTradeColor1.G,
							this.selectedTradeColor1.B,
							((double)this.tradeAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num10 = 1007;
						while (num10 < 1024 && num10 < array5.Length)
						{
							int count5 = Regex.Matches(array5[num10], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array5[num10] = Regex.Replace(array5[num10], "rgba\\(0, 0, 0, 0\\.8\\)", text8);
							num9 += count5;
							num10++;
						}
						bool flag12 = num9 > 0;
						if (flag12)
						{
							this.Log(string.Format("Заменено {0} вхождений в трейде (1007-1023): {1}", num9, text8));
						}
						text = string.Join(Environment.NewLine, array5);
					}
				}
				else
				{
					string[] array6 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag13 = array6.Length >= 1024;
					if (flag13)
					{
						int num11 = 0;
						int num12 = 1007;
						while (num12 < 1024 && num12 < array6.Length)
						{
							int count6 = Regex.Matches(array6[num12], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array6[num12] = Regex.Replace(array6[num12], "rgba\\(0, 0, 0, 0\\.8\\)", text7);
							num11 += count6;
							num12++;
						}
						text = string.Join(Environment.NewLine, array6);
						bool flag14 = num11 > 0;
						if (flag14)
						{
							this.Log(string.Format("Градиент трейда применён (1007-1023): {0}, заменено {1} вхождений", text7, num11));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены трейда");
					}
				}
				string text9 = this.inventoryColorEntry.Text.Trim();
				bool checked4 = this.inventoryColorMode.Checked;
				if (checked4)
				{
					string[] array7 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag15 = array7.Length >= 1151;
					if (flag15)
					{
						int num13 = 0;
						string text10 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedInventoryColor1.R,
							this.selectedInventoryColor1.G,
							this.selectedInventoryColor1.B,
							((double)this.inventoryAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num14 = 1024;
						while (num14 < 1151 && num14 < array7.Length)
						{
							int count7 = Regex.Matches(array7[num14], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array7[num14] = Regex.Replace(array7[num14], "rgba\\(0, 0, 0, 0\\.8\\)", text10);
							num13 += count7;
							num14++;
						}
						bool flag16 = num13 > 0;
						if (flag16)
						{
							this.Log(string.Format("Заменено {0} вхождений в инвентаре (1024-1150): {1}", num13, text10));
						}
						text = string.Join(Environment.NewLine, array7);
					}
				}
				else
				{
					string[] array8 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag17 = array8.Length >= 1151;
					if (flag17)
					{
						int num15 = 0;
						int num16 = 1024;
						while (num16 < 1151 && num16 < array8.Length)
						{
							int count8 = Regex.Matches(array8[num16], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array8[num16] = Regex.Replace(array8[num16], "rgba\\(0, 0, 0, 0\\.8\\)", text9);
							num15 += count8;
							num16++;
						}
						text = string.Join(Environment.NewLine, array8);
						bool flag18 = num15 > 0;
						if (flag18)
						{
							this.Log(string.Format("Градиент инвентаря применён (1024-1150): {0}, заменено {1} вхождений", text9, num15));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены инвентаря");
					}
				}
				string text11 = this.radialColorEntry.Text.Trim();
				bool checked5 = this.radialColorMode.Checked;
				if (checked5)
				{
					string[] array9 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag19 = array9.Length >= 1223;
					if (flag19)
					{
						int num17 = 0;
						string text12 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedRadialColor1.R,
							this.selectedRadialColor1.G,
							this.selectedRadialColor1.B,
							((double)this.radialAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num18 = 1151;
						while (num18 < 1223 && num18 < array9.Length)
						{
							int count9 = Regex.Matches(array9[num18], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array9[num18] = Regex.Replace(array9[num18], "rgba\\(0, 0, 0, 0\\.8\\)", text12);
							num17 += count9;
							num18++;
						}
						bool flag20 = num17 > 0;
						if (flag20)
						{
							this.Log(string.Format("Заменено {0} вхождений в радиальном меню (1151-1222): {1}", num17, text12));
						}
						text = string.Join(Environment.NewLine, array9);
					}
				}
				else
				{
					string[] array10 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag21 = array10.Length >= 1223;
					if (flag21)
					{
						int num19 = 0;
						int num20 = 1151;
						while (num20 < 1223 && num20 < array10.Length)
						{
							int count10 = Regex.Matches(array10[num20], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array10[num20] = Regex.Replace(array10[num20], "rgba\\(0, 0, 0, 0\\.8\\)", text11);
							num19 += count10;
							num20++;
						}
						text = string.Join(Environment.NewLine, array10);
						bool flag22 = num19 > 0;
						if (flag22)
						{
							this.Log(string.Format("Градиент радиального меню применён (1151-1222): {0}, заменено {1} вхождений", text11, num19));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены радиального меню");
					}
				}
				string text13 = this.fuelColorEntry.Text.Trim();
				bool checked6 = this.fuelColorMode.Checked;
				if (checked6)
				{
					string[] array11 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag23 = array11.Length >= 1292;
					if (flag23)
					{
						int num21 = 0;
						string text14 = string.Format("rgba({0}, {1}, {2}, {3})", new object[]
						{
							this.selectedFuelColor1.R,
							this.selectedFuelColor1.G,
							this.selectedFuelColor1.B,
							((double)this.fuelAlpha1 / 255.0).ToString("F1", CultureInfo.InvariantCulture)
						});
						int num22 = 1223;
						while (num22 < 1292 && num22 < array11.Length)
						{
							int count11 = Regex.Matches(array11[num22], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array11[num22] = Regex.Replace(array11[num22], "rgba\\(0, 0, 0, 0\\.8\\)", text14);
							num21 += count11;
							num22++;
						}
						bool flag24 = num21 > 0;
						if (flag24)
						{
							this.Log(string.Format("Заменено {0} вхождений в меню заправки (1223-1291): {1}", num21, text14));
						}
						text = string.Join(Environment.NewLine, array11);
					}
				}
				else
				{
					string[] array12 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag25 = array12.Length >= 1292;
					if (flag25)
					{
						int num23 = 0;
						int num24 = 1223;
						while (num24 < 1292 && num24 < array12.Length)
						{
							int count12 = Regex.Matches(array12[num24], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array12[num24] = Regex.Replace(array12[num24], "rgba\\(0, 0, 0, 0\\.8\\)", text13);
							num23 += count12;
							num24++;
						}
						text = string.Join(Environment.NewLine, array12);
						bool flag26 = num23 > 0;
						if (flag26)
						{
							this.Log(string.Format("Градиент меню заправки применён (1223-1291): {0}, заменено {1} вхождений", text13, num23));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены меню заправки");
					}
				}
				string text15 = this.hpColorEntry.Text.Trim();
				text = Regex.Replace(text, "rgba\\s*\\(\\s*237\\s*,\\s*46\\s*,\\s*46\\s*,\\s*1\\s*\\)", text15);
				this.Log("Цвет HP изменён на: " + text15);
				string text16 = this.armourColorEntry.Text.Trim();
				text = Regex.Replace(text, "rgba\\s*\\(\\s*82\\s*,\\s*110\\s*,\\s*230\\s*,\\s*1\\s*\\)", text16);
				this.Log("Цвет Armour изменён на: " + text16);
				string text17 = this.hungerColorEntry.Text.Trim();
				text = Regex.Replace(text, "rgba\\s*\\(\\s*255\\s*,\\s*135\\s*,\\s*46\\s*,\\s*1\\s*\\)", text17);
				this.Log("Цвет Hunger изменён на: " + text17);
				string str2 = this.radarBorderColorEntry.Text.Trim();
				string str3 = this.radarBorderWidth.ToString("F2", CultureInfo.InvariantCulture);
				text = Regex.Replace(text, "border:\\s*0\\.65vh\\s+solid\\s+rgba\\s*\\(\\s*0\\s*,\\s*0\\s*,\\s*0\\s*,\\s*0\\s*\\)", "border: " + str3 + "vh solid " + str2);
				this.Log("Обводка радара: " + str3 + "vh, цвет: " + str2);
				string text18 = this.logoWidth.ToString("F2", CultureInfo.InvariantCulture);
				string text19 = this.logoHeight.ToString("F2", CultureInfo.InvariantCulture);
				string[] array13 = text.Split(new string[]
				{
					"\r\n",
					"\r",
					"\n"
				}, StringSplitOptions.None);
				bool flag27 = false;
				for (int i = 0; i < array13.Length; i++)
				{
					bool flag28 = array13[i].Contains(".Old-Fixed-Logo img");
					if (flag28)
					{
						flag27 = true;
					}
					bool flag29 = flag27 && array13[i].Contains("width:") && array13[i].Contains("vh");
					if (flag29)
					{
						array13[i] = Regex.Replace(array13[i], "width:\\s*[\\d.]+vh", "width: " + text18 + "vh");
					}
					bool flag30 = flag27 && array13[i].Contains("height:") && array13[i].Contains("vh");
					if (flag30)
					{
						array13[i] = Regex.Replace(array13[i], "height:\\s*[\\d.]+vh", "height: " + text19 + "vh");
					}
					bool flag31 = flag27 && array13[i].Contains("}");
					if (flag31)
					{
						flag27 = false;
					}
				}
				text = string.Join(Environment.NewLine, array13);
				this.Log(string.Concat(new string[]
				{
					"Размер логотипа: ",
					text18,
					"vh x ",
					text19,
					"vh"
				}));
				string text20 = this.propertyColorEntry.Text.Trim();
				bool checked7 = this.propertyColorMode.Checked;
				if (checked7)
				{
					string[] array14 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag32 = array14.Length >= 771;
					if (flag32)
					{
						int num25 = 0;
						int num26 = 756;
						while (num26 <= 770 && num26 < array14.Length)
						{
							int count13 = Regex.Matches(array14[num26], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array14[num26] = Regex.Replace(array14[num26], "rgba\\(0, 0, 0, 0\\.8\\)", text20);
							num25 += count13;
							num26++;
						}
						text = string.Join(Environment.NewLine, array14);
						bool flag33 = num25 > 0;
						if (flag33)
						{
							this.Log(string.Format("Цвет имущества изменён на: {0}, заменено {1} вхождений", text20, num25));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены имущества");
					}
				}
				else
				{
					string[] array15 = text.Split(new string[]
					{
						"\r\n",
						"\r",
						"\n"
					}, StringSplitOptions.None);
					bool flag34 = array15.Length >= 771;
					if (flag34)
					{
						int num27 = 0;
						int num28 = 756;
						while (num28 <= 770 && num28 < array15.Length)
						{
							int count14 = Regex.Matches(array15[num28], "rgba\\(0, 0, 0, 0\\.8\\)").Count;
							array15[num28] = Regex.Replace(array15[num28], "rgba\\(0, 0, 0, 0\\.8\\)", text20);
							num27 += count14;
							num28++;
						}
						text = string.Join(Environment.NewLine, array15);
						bool flag35 = num27 > 0;
						if (flag35)
						{
							this.Log(string.Format("Градиент имущества применён: {0}, заменено {1} вхождений", text20, num27));
						}
					}
					else
					{
						this.Log("Предупреждение: файл слишком короткий для замены градиента имущества");
					}
				}
				string text21 = this.tableDefolt.Checked ? "DEFOLT" : (this.tableOld.Checked ? "OLD" : "CUSTOM");
				string newValue = Form1.TABLE_STYLES[text21];
				bool flag36 = text.Contains("/* <<CAPTURE_TABLE_PLACEHOLDER>> */");
				if (flag36)
				{
					text = text.Replace("/* <<CAPTURE_TABLE_PLACEHOLDER>> */", newValue);
					this.Log("TABLE CAPTURE: " + text21);
				}
				else
				{
					this.Log("Placeholder таблицы захвата не найден!");
				}
				this.progressBar.Value = 10;
				this.Log("Обработка: auth.png");
				string path = Path.Combine(startupPath, "auth", "auth.png");
				bool flag37 = File.Exists(path);
				if (flag37)
				{
					string text22 = this.EncodeImage(path);
					bool flag38 = text22 != null;
					if (flag38)
					{
						string str4 = "data:image/png;base64," + text22;
						text = text.Replace("url();", "url(" + str4 + ");");
						this.Log("auth.png загружен");
					}
				}
				else
				{
					this.Log("auth.png не найден");
				}
				this.progressBar.Value = 20;
				this.Log("Обработка: icons/");
				string path2 = Path.Combine(startupPath, "icons");
				string[] array16 = new string[]
				{
					"active_wanted",
					"armour",
					"breath",
					"cash",
					"circle",
					"health",
					"hunger",
					"inactive_wanted",
					"wanted_back",
					"weapon_back"
				};
				foreach (string text23 in array16)
				{
					string path3 = Path.Combine(path2, text23 + ".png");
					bool flag39 = File.Exists(path3);
					if (flag39)
					{
						string text24 = this.EncodeImage(path3);
						bool flag40 = text24 != null;
						if (flag40)
						{
							string text25 = "data:image/png;base64," + text24;
							string text26 = "\"" + text23 + "\": \"\"";
							bool flag41 = text.Contains(text26);
							if (flag41)
							{
								text = text.Replace(text26, string.Concat(new string[]
								{
									"\"",
									text23,
									"\": \"",
									text25,
									"\""
								}));
								this.Log("icons/" + text23 + ".png → OK");
							}
							else
							{
								this.Log("icons/" + text23 + ".png → placeholder не найден");
							}
						}
					}
					else
					{
						this.Log("icons/" + text23 + ".png — отсутствует");
					}
				}
				this.progressBar.Value = 40;
				this.Log("Обработка: logo (1–21)");
				string path4 = Path.Combine(startupPath, "logo");
				for (int k = 1; k <= 21; k++)
				{
					string path5 = Path.Combine(path4, string.Format("{0}.png", k));
					bool flag42 = File.Exists(path5);
					if (flag42)
					{
						string text27 = this.EncodeImage(path5);
						bool flag43 = text27 != null;
						if (flag43)
						{
							string arg = "data:image/png;base64," + text27;
							string text28 = string.Format("\"{0}\": \"\"", k);
							bool flag44 = text.Contains(text28);
							if (flag44)
							{
								int startIndex = text.IndexOf(text28);
								text = text.Remove(startIndex, text28.Length).Insert(startIndex, string.Format("\"{0}\": \"{1}\"", k, arg));
								this.Log(string.Format("logo/{0}.png", k));
							}
							else
							{
								this.Log(string.Format("logo/{0}.png → placeholder не найден", k));
							}
						}
					}
					else
					{
						this.Log(string.Format("logo/{0}.png — отсутствует", k));
					}
				}
				this.progressBar.Value = 70;
				this.Log("Обработка: weapon");
				string path6 = Path.Combine(startupPath, "weapon");
				List<string> list = new List<string>();
				for (int l = 0; l <= 20; l++)
				{
					list.Add(l.ToString());
				}
				for (int m = 22; m <= 44; m++)
				{
					list.Add(m.ToString());
				}
				list.Add("46");
				foreach (string text29 in list)
				{
					string path7 = Path.Combine(path6, text29 + ".png");
					bool flag45 = File.Exists(path7);
					if (flag45)
					{
						string text30 = this.EncodeImage(path7);
						bool flag46 = text30 != null;
						if (flag46)
						{
							string text31 = "data:image/png;base64," + text30;
							string text32 = "\"" + text29 + "\": \"\"";
							bool flag47 = text.Contains(text32);
							if (flag47)
							{
								int startIndex2 = text.IndexOf(text32);
								text = text.Remove(startIndex2, text32.Length).Insert(startIndex2, string.Concat(new string[]
								{
									"\"",
									text29,
									"\": \"",
									text31,
									"\""
								}));
								this.Log("weapon/" + text29 + ".png");
							}
							else
							{
								this.Log("weapon/" + text29 + ".png → нет пустого placeholder'а");
							}
						}
						else
						{
							this.Log("weapon/" + text29 + ".png — ошибка кодирования");
						}
					}
					else
					{
						this.Log("weapon/" + text29 + ".png — отсутствует");
					}
				}
				this.Log("Обработка: icons/zone.png");
				string path8 = Path.Combine(path2, "zone.png");
				bool flag48 = File.Exists(path8);
				if (flag48)
				{
					string text33 = this.EncodeImage(path8);
					bool flag49 = text33 != null;
					if (flag49)
					{
						string newValue2 = "data:image/png;base64," + text33;
						text = text.Replace("zzicon.png", newValue2);
						this.Log("icons/zone.png → zzicon.png замена выполнена");
					}
				}
				else
				{
					this.Log("icons/zone.png — отсутствует");
				}
				this.progressBar.Value = 95;
				int buildNumber = this.GetBuildNumber();
				string text34 = string.Format("hud_image_{0:D4}.js", buildNumber);
				string text35 = Path.Combine(startupPath, text34);
				try
				{
					File.WriteAllText(text35, text, Encoding.UTF8);
					this.Log("Файл сохранён: " + text35);
					MessageBox.Show("Файл успешно создан:\n" + text34, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				catch (Exception ex)
				{
					this.Log("Ошибка при сохранении: " + ex.Message);
					MessageBox.Show("Не удалось сохранить файл:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				this.progressBar.Value = 100;
				this.startButton.Enabled = true;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00009E90 File Offset: 0x00008090
		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.F11;
			if (flag)
			{
				this.ToggleFullScreen();
				e.Handled = true;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00009EC0 File Offset: 0x000080C0
		private void ToggleFullScreen()
		{
			bool flag = !this.isFullScreen;
			if (flag)
			{
				this.lastWindowState = base.WindowState;
				this.lastBorderStyle = base.FormBorderStyle;
				this.lastSize = base.Size;
				this.lastLocation = base.Location;
				base.FormBorderStyle = FormBorderStyle.None;
				base.WindowState = FormWindowState.Maximized;
				this.isFullScreen = true;
			}
			else
			{
				base.FormBorderStyle = this.lastBorderStyle;
				base.WindowState = this.lastWindowState;
				bool flag2 = this.lastWindowState == FormWindowState.Normal;
				if (flag2)
				{
					base.Size = this.lastSize;
					base.Location = this.lastLocation;
				}
				this.isFullScreen = false;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000A054 File Offset: 0x00008254
		[CompilerGenerated]
		internal static void <InitializeCustomComponents>g__ResizePanels|97_5(TabPage tab)
		{
			int width = tab.ClientSize.Width - 50;
			foreach (object obj in tab.Controls)
			{
				Control control = (Control)obj;
				Panel panel = control as Panel;
				bool flag = panel != null;
				if (flag)
				{
					panel.Width = width;
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private TextBox buildNameEntry;

		// Token: 0x04000002 RID: 2
		private RadioButton windowColorMode;

		// Token: 0x04000003 RID: 3
		private RadioButton windowGradientMode;

		// Token: 0x04000004 RID: 4
		private ComboBox windowGradientDirectionCombo;

		// Token: 0x04000005 RID: 5
		private Color selectedWindowColor1 = Color.Black;

		// Token: 0x04000006 RID: 6
		private int windowAlpha1 = 204;

		// Token: 0x04000007 RID: 7
		private Color selectedWindowColor2 = Color.Black;

		// Token: 0x04000008 RID: 8
		private int windowAlpha2 = 204;

		// Token: 0x04000009 RID: 9
		private TextBox windowColorEntry;

		// Token: 0x0400000A RID: 10
		private RadioButton chatColorMode;

		// Token: 0x0400000B RID: 11
		private RadioButton chatGradientMode;

		// Token: 0x0400000C RID: 12
		private ComboBox chatGradientDirectionCombo;

		// Token: 0x0400000D RID: 13
		private Color selectedChatColor1 = Color.Black;

		// Token: 0x0400000E RID: 14
		private int chatAlpha1 = 204;

		// Token: 0x0400000F RID: 15
		private Color selectedChatColor2 = Color.Black;

		// Token: 0x04000010 RID: 16
		private int chatAlpha2 = 204;

		// Token: 0x04000011 RID: 17
		private TextBox chatColorEntry;

		// Token: 0x04000012 RID: 18
		private RadioButton tradeColorMode;

		// Token: 0x04000013 RID: 19
		private RadioButton tradeGradientMode;

		// Token: 0x04000014 RID: 20
		private ComboBox tradeGradientDirectionCombo;

		// Token: 0x04000015 RID: 21
		private Color selectedTradeColor1 = Color.Black;

		// Token: 0x04000016 RID: 22
		private int tradeAlpha1 = 204;

		// Token: 0x04000017 RID: 23
		private Color selectedTradeColor2 = Color.Black;

		// Token: 0x04000018 RID: 24
		private int tradeAlpha2 = 204;

		// Token: 0x04000019 RID: 25
		private TextBox tradeColorEntry;

		// Token: 0x0400001A RID: 26
		private RadioButton inventoryColorMode;

		// Token: 0x0400001B RID: 27
		private RadioButton inventoryGradientMode;

		// Token: 0x0400001C RID: 28
		private ComboBox inventoryGradientDirectionCombo;

		// Token: 0x0400001D RID: 29
		private Color selectedInventoryColor1 = Color.Black;

		// Token: 0x0400001E RID: 30
		private int inventoryAlpha1 = 204;

		// Token: 0x0400001F RID: 31
		private Color selectedInventoryColor2 = Color.Black;

		// Token: 0x04000020 RID: 32
		private int inventoryAlpha2 = 204;

		// Token: 0x04000021 RID: 33
		private TextBox inventoryColorEntry;

		// Token: 0x04000022 RID: 34
		private RadioButton radialColorMode;

		// Token: 0x04000023 RID: 35
		private RadioButton radialGradientMode;

		// Token: 0x04000024 RID: 36
		private ComboBox radialGradientDirectionCombo;

		// Token: 0x04000025 RID: 37
		private Color selectedRadialColor1 = Color.Black;

		// Token: 0x04000026 RID: 38
		private int radialAlpha1 = 204;

		// Token: 0x04000027 RID: 39
		private Color selectedRadialColor2 = Color.Black;

		// Token: 0x04000028 RID: 40
		private int radialAlpha2 = 204;

		// Token: 0x04000029 RID: 41
		private TextBox radialColorEntry;

		// Token: 0x0400002A RID: 42
		private RadioButton fuelColorMode;

		// Token: 0x0400002B RID: 43
		private RadioButton fuelGradientMode;

		// Token: 0x0400002C RID: 44
		private ComboBox fuelGradientDirectionCombo;

		// Token: 0x0400002D RID: 45
		private Color selectedFuelColor1 = Color.Black;

		// Token: 0x0400002E RID: 46
		private int fuelAlpha1 = 204;

		// Token: 0x0400002F RID: 47
		private Color selectedFuelColor2 = Color.Black;

		// Token: 0x04000030 RID: 48
		private int fuelAlpha2 = 204;

		// Token: 0x04000031 RID: 49
		private TextBox fuelColorEntry;

		// Token: 0x04000032 RID: 50
		private TextBox hpColorEntry;

		// Token: 0x04000033 RID: 51
		private TextBox armourColorEntry;

		// Token: 0x04000034 RID: 52
		private TextBox hungerColorEntry;

		// Token: 0x04000035 RID: 53
		private TextBox bonusColorEntry;

		// Token: 0x04000036 RID: 54
		private Color selectedBonusColor = Color.Black;

		// Token: 0x04000037 RID: 55
		private int bonusAlpha = 255;

		// Token: 0x04000038 RID: 56
		private TextBox radarBorderColorEntry;

		// Token: 0x04000039 RID: 57
		private Color selectedRadarBorderColor = Color.FromArgb(0, 0, 0);

		// Token: 0x0400003A RID: 58
		private int radarBorderAlpha = 0;

		// Token: 0x0400003B RID: 59
		private NumericUpDown radarBorderWidthControl;

		// Token: 0x0400003C RID: 60
		private float radarBorderWidth = 0.33f;

		// Token: 0x0400003D RID: 61
		private NumericUpDown logoWidthControl;

		// Token: 0x0400003E RID: 62
		private NumericUpDown logoHeightControl;

		// Token: 0x0400003F RID: 63
		private float logoWidth = 20.52f;

		// Token: 0x04000040 RID: 64
		private float logoHeight = 6.2f;

		// Token: 0x04000041 RID: 65
		private ComboBox logoSelectCombo;

		// Token: 0x04000042 RID: 66
		private PictureBox logoPreview;

		// Token: 0x04000043 RID: 67
		private Color selectedHpColor = Color.FromArgb(237, 46, 46);

		// Token: 0x04000044 RID: 68
		private int hpAlpha = 255;

		// Token: 0x04000045 RID: 69
		private Color selectedArmourColor = Color.FromArgb(82, 110, 230);

		// Token: 0x04000046 RID: 70
		private int armourAlpha = 255;

		// Token: 0x04000047 RID: 71
		private Color selectedHungerColor = Color.FromArgb(255, 135, 46);

		// Token: 0x04000048 RID: 72
		private int hungerAlpha = 255;

		// Token: 0x04000049 RID: 73
		private RadioButton propertyColorMode;

		// Token: 0x0400004A RID: 74
		private RadioButton propertyGradientMode;

		// Token: 0x0400004B RID: 75
		private ComboBox gradientDirectionCombo;

		// Token: 0x0400004C RID: 76
		private Color selectedPropertyColor1 = Color.Black;

		// Token: 0x0400004D RID: 77
		private int propertyAlpha1 = 204;

		// Token: 0x0400004E RID: 78
		private Color selectedPropertyColor2 = Color.Black;

		// Token: 0x0400004F RID: 79
		private int propertyAlpha2 = 204;

		// Token: 0x04000050 RID: 80
		private TextBox propertyColorEntry;

		// Token: 0x04000051 RID: 81
		private RadioButton tableDefolt;

		// Token: 0x04000052 RID: 82
		private RadioButton tableOld;

		// Token: 0x04000053 RID: 83
		private RadioButton tableCustom;

		// Token: 0x04000054 RID: 84
		private TextBox numberEntry;

		// Token: 0x04000055 RID: 85
		private Button startButton;

		// Token: 0x04000056 RID: 86
		private CustomProgressBar progressBar;

		// Token: 0x04000057 RID: 87
		private RichTextBox logTextBox;

		// Token: 0x04000058 RID: 88
		private string copiedColorValue = "";

		// Token: 0x04000059 RID: 89
		private int copiedGradientDirection = 0;

		// Token: 0x0400005A RID: 90
		private bool isFullScreen = false;

		// Token: 0x0400005B RID: 91
		private FormWindowState lastWindowState;

		// Token: 0x0400005C RID: 92
		private FormBorderStyle lastBorderStyle;

		// Token: 0x0400005D RID: 93
		private Size lastSize;

		// Token: 0x0400005E RID: 94
		private Point lastLocation;

		// Token: 0x0400005F RID: 95
		private static readonly Dictionary<string, string> TABLE_STYLES = new Dictionary<string, string>
		{
			{
				"CUSTOM",
				"#app .capture-table {\n    background: #00000061;\n    box-shadow: 0 0 5vh 0 #00000044;\n    border-radius: 1vh;\n    transform: scale(.9);\n    padding: 1.5vh 1.8vh;\n}\n\n#app .capture-table__col-kills,\n#app .capture-table__col-kills.my,\n#app .capture-table__timer {\n    background: #272727;\n    color: #fff;\n    font-style: normal;\n    font-weight: 900;\n    font-size: 1.8vh;\n    font-family: 'GothamPro Bold';\n    border-radius: .5vh;\n}\n\n#app .capture-table__timer {\n    width: 7.5vh;\n    height: 3.7vh;\n}\n\n#app .capture-table__col-kills {\n    margin: 0;\n    width: 3.5vh;\n    height: 3.5vh;\n}\n\n#app .capture-table__col .name {\n    font-family: 'GothamPro Bold';\n    font-style: normal;\n    font-weight: 700;\n    text-transform: none;\n}\n\n#app .capture-table__col-kills.my {\n    margin-right: 1.3vh;\n    margin-left: 0 !important;\n    background: none;\n}\n\n#app .capture-table__col-kills {\n    margin-left: 1.3vh;\n    background: none;\n}"
			},
			{
				"OLD",
				"#app .capture-table { flex-direction: column; min-width: 35vh !important; background: rgba(0, 0, 0, .8) !important; padding: 1.5vh 2vh !important; padding-top: 3.6vh !important; border-radius: .46vh !important; box-shadow: none !important; align-items: flex-start !important; left: 2.5vh; bottom: 28vh } #app .capture-table__col .name, #app .capture-table__col-kills, #app .capture-table__col-kills.my, #app .capture-table__timer { width: auto !important; height: auto !important; font-family: 'Open Sans', sans-serif !important; font-weight: 700 !important; background: 0 0 !important; padding: 0 !important } #app .capture-table__col-kills, #app .capture-table__col-kills.my { margin: 0 !important } body .capture-table__col { width: 100% !important; min-width: 100% !important; max-width: 100% !important; height: 3vh; flex-basis: 100% !important; justify-content: space-between !important; flex-direction: row-reverse !important } body .capture-table__col-kills { color: #b8303a !important; font-size: 2.5vh !important; font-style: normal } body .capture-table__col .name { font-style: normal; font-size: 2vh; margin-right: 3vh } body .capture-table__timer { color: #26a62b !important; font-style: normal; font-size: 2.5vh !important; position: absolute; top: .5vh; left: -.5vh }"
			},
			{
				"DEFOLT",
				""
			}
		};
	}
}
