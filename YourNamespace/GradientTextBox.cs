using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourNamespace;

public class GradientTextBox : TextBox
{
	private Color color1 = Color.White;

	private Color color2 = Color.LightBlue;

	private float angle;

	private IContainer components;

	[Category("Appearance")]
	public Color GradientColor1
	{
		get
		{
			return color1;
		}
		set
		{
			color1 = value;
			((Control)this).Invalidate();
		}
	}

	[Category("Appearance")]
	public Color GradientColor2
	{
		get
		{
			return color2;
		}
		set
		{
			color2 = value;
			((Control)this).Invalidate();
		}
	}

	[Category("Appearance")]
	public float GradientAngle
	{
		get
		{
			return angle;
		}
		set
		{
			angle = value;
			((Control)this).Invalidate();
		}
	}

	public GradientTextBox()
	{
		((Control)this).SetStyle((ControlStyles)139282, true);
		((TextBoxBase)this).BorderStyle = (BorderStyle)0;
		((Control)this).SetStyle((ControlStyles)512, false);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		((Control)this).OnPaint(e);
		LinearGradientBrush val = new LinearGradientBrush(((Control)this).ClientRectangle, color1, color2, angle);
		try
		{
			e.Graphics.FillRectangle((Brush)(object)val, ((Control)this).ClientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		TextRenderer.DrawText((IDeviceContext)(object)e.Graphics, ((Control)this).Text, ((Control)this).Font, ((Control)this).ClientRectangle, ((Control)this).ForeColor, (TextFormatFlags)4);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((TextBox)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
	}
}
