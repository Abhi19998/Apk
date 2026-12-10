using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YourNamespace;

[ToolboxItem(true)]
public class LineControl : Control
{
	public enum LineOrientation
	{
		Horizontal,
		Vertical
	}

	private LineOrientation orientation;

	private Color lineColor = Color.Black;

	private int lineThickness = 1;

	private bool centered = true;

	[Description("线条方向")]
	[Category("外观")]
	[DefaultValue(LineOrientation.Horizontal)]
	public LineOrientation Orientation
	{
		get
		{
			return orientation;
		}
		set
		{
			orientation = value;
			UpdateSize();
			((Control)this).Invalidate();
		}
	}

	[Description("线条颜色")]
	[Category("外观")]
	[DefaultValue(typeof(Color), "Black")]
	public Color LineColor
	{
		get
		{
			return lineColor;
		}
		set
		{
			lineColor = value;
			((Control)this).Invalidate();
		}
	}

	[Description("线条粗细")]
	[Category("外观")]
	[DefaultValue(1)]
	public int LineThickness
	{
		get
		{
			return lineThickness;
		}
		set
		{
			if (value > 0)
			{
				lineThickness = value;
				UpdateSize();
				((Control)this).Invalidate();
			}
		}
	}

	[Description("线条是否居中")]
	[Category("外观")]
	[DefaultValue(true)]
	public bool Centered
	{
		get
		{
			return centered;
		}
		set
		{
			centered = value;
			((Control)this).Invalidate();
		}
	}

	[Browsable(false)]
	public override Color BackColor
	{
		get
		{
			return ((Control)this).BackColor;
		}
		set
		{
			((Control)this).BackColor = value;
		}
	}

	public LineControl()
	{
		((Control)this).Size = new Size(100, 2);
		((Control)this).SetStyle((ControlStyles)141328, true);
		((Control)this).UpdateStyles();
		((Control)this).BackColor = Color.Transparent;
	}

	private void UpdateSize()
	{
		if (orientation == LineOrientation.Horizontal)
		{
			((Control)this).MinimumSize = new Size(10, lineThickness);
		}
		else
		{
			((Control)this).MinimumSize = new Size(lineThickness, 10);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		((Control)this).OnPaint(e);
		Pen val = new Pen(lineColor, (float)lineThickness);
		try
		{
			if (orientation == LineOrientation.Horizontal)
			{
				int num = (centered ? (((Control)this).Height / 2) : (lineThickness / 2));
				e.Graphics.DrawLine(val, 0, num, ((Control)this).Width, num);
			}
			else
			{
				int num2 = (centered ? (((Control)this).Width / 2) : (lineThickness / 2));
				e.Graphics.DrawLine(val, num2, 0, num2, ((Control)this).Height);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnResize(EventArgs e)
	{
		((Control)this).OnResize(e);
		if (((Component)this).DesignMode)
		{
			if (orientation == LineOrientation.Horizontal)
			{
				if (((Control)this).Height != lineThickness)
				{
					((Control)this).Height = lineThickness;
				}
			}
			else if (((Control)this).Width != lineThickness)
			{
				((Control)this).Width = lineThickness;
			}
		}
		((Control)this).Invalidate();
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		((Control)this).OnPaintBackground(e);
		if (!((Component)this).DesignMode)
		{
			return;
		}
		Pen val = new Pen(Color.Gray, 1f);
		try
		{
			val.DashStyle = (DashStyle)1;
			Rectangle rectangle = new Rectangle(0, 0, ((Control)this).Width - 1, ((Control)this).Height - 1);
			e.Graphics.DrawRectangle(val, rectangle);
			string text = orientation.ToString();
			Font val2 = new Font("Arial", 8f);
			try
			{
				Brush val3 = (Brush)new SolidBrush(Color.Gray);
				try
				{
					e.Graphics.DrawString(text, val2, val3, 5f, 5f);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
