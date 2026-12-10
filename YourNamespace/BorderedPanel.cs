using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace YourNamespace;

[ToolboxItem(true)]
public class BorderedPanel : Panel
{
	private Color borderColor = Color.Black;

	private int borderWidth = 1;

	[Description("边框颜色")]
	[Category("外观")]
	public Color BorderColor
	{
		get
		{
			return borderColor;
		}
		set
		{
			borderColor = value;
			((Control)this).Invalidate();
		}
	}

	[Description("边框宽度")]
	[Category("外观")]
	public int BorderWidth
	{
		get
		{
			return borderWidth;
		}
		set
		{
			borderWidth = value;
			((Control)this).Invalidate();
		}
	}

	public BorderedPanel()
	{
		((Control)this).SetStyle((ControlStyles)139280, true);
		((Control)this).UpdateStyles();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		((Control)this).OnPaint(e);
		Pen val = new Pen(borderColor, (float)borderWidth);
		try
		{
			if (borderWidth == 1)
			{
				e.Graphics.DrawRectangle(val, 0, 0, ((Control)this).Width - 1, ((Control)this).Height - 1);
				return;
			}
			float num = (float)borderWidth / 2f;
			RectangleF rectangleF = new RectangleF(num, num, ((Control)this).Width - borderWidth, ((Control)this).Height - borderWidth);
			e.Graphics.DrawRectangle(val, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
