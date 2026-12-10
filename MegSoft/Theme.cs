using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MegSoft.Properties;

namespace MegSoft;

public class Theme : Form
{
	private string color;

	private IContainer components;

	private Button Bt_Blue;

	private Button Bt_Red;

	private Button Bt_Yellow;

	private Button Bt_Green;

	private Button Bt_Pink;

	private Button Bt_purple;

	public Theme()
	{
		InitializeComponent();
		((Control)Bt_Blue).TabStop = false;
		((Control)Bt_Red).TabStop = false;
		((Control)Bt_Green).TabStop = false;
		((Control)Bt_Pink).TabStop = false;
		((Control)Bt_Yellow).TabStop = false;
		((Control)Bt_purple).TabStop = false;
		((Control)Bt_Red).Click += Bt_Blue_Click;
		((Control)Bt_Green).Click += Bt_Blue_Click;
		((Control)Bt_Pink).Click += Bt_Blue_Click;
		((Control)Bt_Yellow).Click += Bt_Blue_Click;
		((Control)Bt_purple).Click += Bt_Blue_Click;
	}

	private void Bt_Blue_Click(object sender, EventArgs e)
	{
		if (sender == Bt_Blue)
		{
			color = ((Control)Bt_Blue).Text;
		}
		else if (sender == Bt_Red)
		{
			color = ((Control)Bt_Red).Text;
		}
		else if (sender == Bt_Green)
		{
			color = ((Control)Bt_Green).Text;
		}
		else if (sender == Bt_Yellow)
		{
			color = ((Control)Bt_Yellow).Text;
		}
		else if (sender == Bt_Pink)
		{
			color = ((Control)Bt_Pink).Text;
		}
		else if (sender == Bt_purple)
		{
			color = ((Control)Bt_purple).Text;
		}
		((Form)this).Close();
	}

	public void Set_Color(string c)
	{
		color = c;
	}

	public string Get_Color()
	{
		return color;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		Bt_purple = new Button();
		Bt_Pink = new Button();
		Bt_Green = new Button();
		Bt_Yellow = new Button();
		Bt_Red = new Button();
		Bt_Blue = new Button();
		((Control)this).SuspendLayout();
		((Control)Bt_purple).BackColor = Color.OldLace;
		((ButtonBase)Bt_purple).Image = (Image)(object)Resources.紫色;
		((ButtonBase)Bt_purple).ImageAlign = (ContentAlignment)256;
		((Control)Bt_purple).Location = new Point(0, 115);
		((Control)Bt_purple).Name = "Bt_purple";
		((Control)Bt_purple).Size = new Size(92, 23);
		((Control)Bt_purple).TabIndex = 5;
		((Control)Bt_purple).Text = "     Purple";
		((ButtonBase)Bt_purple).TextAlign = (ContentAlignment)16;
		((ButtonBase)Bt_purple).UseVisualStyleBackColor = false;
		((Control)Bt_Pink).BackColor = Color.OldLace;
		((ButtonBase)Bt_Pink).Image = (Image)(object)Resources.粉色;
		((ButtonBase)Bt_Pink).ImageAlign = (ContentAlignment)256;
		((Control)Bt_Pink).Location = new Point(0, 92);
		((Control)Bt_Pink).Name = "Bt_Pink";
		((Control)Bt_Pink).Size = new Size(92, 23);
		((Control)Bt_Pink).TabIndex = 4;
		((Control)Bt_Pink).Text = "     Pink";
		((ButtonBase)Bt_Pink).TextAlign = (ContentAlignment)16;
		((ButtonBase)Bt_Pink).UseVisualStyleBackColor = false;
		((Control)Bt_Green).BackColor = Color.OldLace;
		((ButtonBase)Bt_Green).Image = (Image)(object)Resources.绿色;
		((ButtonBase)Bt_Green).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Green).Location = new Point(0, 69);
		((Control)Bt_Green).Name = "Bt_Green";
		((Control)Bt_Green).Size = new Size(92, 23);
		((Control)Bt_Green).TabIndex = 3;
		((Control)Bt_Green).Text = "     Green";
		((ButtonBase)Bt_Green).TextAlign = (ContentAlignment)16;
		((ButtonBase)Bt_Green).UseVisualStyleBackColor = false;
		((Control)Bt_Yellow).BackColor = Color.OldLace;
		((ButtonBase)Bt_Yellow).Image = (Image)(object)Resources.yellow;
		((ButtonBase)Bt_Yellow).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Yellow).Location = new Point(0, 46);
		((Control)Bt_Yellow).Name = "Bt_Yellow";
		((Control)Bt_Yellow).Size = new Size(92, 23);
		((Control)Bt_Yellow).TabIndex = 2;
		((Control)Bt_Yellow).Text = "     Yellow";
		((ButtonBase)Bt_Yellow).TextAlign = (ContentAlignment)16;
		((ButtonBase)Bt_Yellow).UseVisualStyleBackColor = false;
		((Control)Bt_Red).BackColor = Color.OldLace;
		((ButtonBase)Bt_Red).Image = (Image)(object)Resources.红色;
		((ButtonBase)Bt_Red).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Red).Location = new Point(0, 23);
		((Control)Bt_Red).Name = "Bt_Red";
		((Control)Bt_Red).Size = new Size(92, 23);
		((Control)Bt_Red).TabIndex = 1;
		((Control)Bt_Red).Text = "Red";
		((ButtonBase)Bt_Red).UseVisualStyleBackColor = false;
		((Control)Bt_Blue).BackColor = Color.OldLace;
		((ButtonBase)Bt_Blue).Image = (Image)(object)Resources.蓝色;
		((ButtonBase)Bt_Blue).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Blue).Location = new Point(0, 0);
		((Control)Bt_Blue).Name = "Bt_Blue";
		((Control)Bt_Blue).Size = new Size(92, 23);
		((Control)Bt_Blue).TabIndex = 0;
		((Control)Bt_Blue).Text = "     Blue";
		((ButtonBase)Bt_Blue).TextAlign = (ContentAlignment)16;
		((ButtonBase)Bt_Blue).UseVisualStyleBackColor = false;
		((Control)Bt_Blue).Click += Bt_Blue_Click;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.OldLace;
		((Form)this).ClientSize = new Size(95, 139);
		((Control)this).Controls.Add((Control)(object)Bt_purple);
		((Control)this).Controls.Add((Control)(object)Bt_Pink);
		((Control)this).Controls.Add((Control)(object)Bt_Green);
		((Control)this).Controls.Add((Control)(object)Bt_Yellow);
		((Control)this).Controls.Add((Control)(object)Bt_Red);
		((Control)this).Controls.Add((Control)(object)Bt_Blue);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).MinimumSize = new Size(95, 120);
		((Control)this).Name = "Theme";
		((Control)this).Text = "Theme";
		((Form)this).TransparencyKey = Color.FromArgb(0, 0, 0, 1);
		((Control)this).ResumeLayout(false);
	}
}
