using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace CustomControls;

[DesignerCategory("Code")]
public class FunctionBox : Panel
{
	private string _title = "功能区";

	private Color _borderColor = Color.FromArgb(0, 120, 215);

	private Color _headerColor = Color.FromArgb(240, 248, 255);

	private int _borderWidth = 2;

	private int _headerHeight = 30;

	private bool _showHeader;

	private bool _isCollapsible;

	private bool _isCollapsed;

	private int _originalHeight;

	private Font _titleFont;

	private Dictionary<Control, Point> _originalLocations = new Dictionary<Control, Point>();

	private IContainer components;

	[Category("外观")]
	[Description("框的标题")]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
			((Control)this).Invalidate();
		}
	}

	[Category("外观")]
	[Description("边框颜色")]
	public Color BorderColor
	{
		get
		{
			return _borderColor;
		}
		set
		{
			_borderColor = value;
			((Control)this).Invalidate();
		}
	}

	[Category("外观")]
	[Description("标题栏背景色")]
	public Color HeaderColor
	{
		get
		{
			return _headerColor;
		}
		set
		{
			_headerColor = value;
			((Control)this).Invalidate();
		}
	}

	[Category("外观")]
	[Description("边框宽度")]
	public int BorderWidth
	{
		get
		{
			return _borderWidth;
		}
		set
		{
			_borderWidth = Math.Max(1, value);
			((Control)this).Invalidate();
		}
	}

	[Category("外观")]
	[Description("标题栏高度")]
	public int HeaderHeight
	{
		get
		{
			return _headerHeight;
		}
		set
		{
			_headerHeight = Math.Max(20, value);
			UpdatePadding();
			((Control)this).Invalidate();
		}
	}

	[Category("行为")]
	[Description("是否显示标题栏")]
	public bool ShowHeader
	{
		get
		{
			return _showHeader;
		}
		set
		{
			_showHeader = value;
			UpdatePadding();
			((Control)this).Invalidate();
		}
	}

	[Category("行为")]
	[Description("是否可折叠")]
	public bool IsCollapsible
	{
		get
		{
			return _isCollapsible;
		}
		set
		{
			_isCollapsible = value;
			if (value && _showHeader)
			{
				UpdateCollapseButton();
			}
			((Control)this).Invalidate();
		}
	}

	[Category("行为")]
	[Description("是否已折叠")]
	public bool IsCollapsed
	{
		get
		{
			return _isCollapsed;
		}
		set
		{
			if (_isCollapsible && _isCollapsed != value)
			{
				_isCollapsed = value;
				ToggleCollapse();
			}
		}
	}

	[Category("外观")]
	[Description("标题字体")]
	public Font TitleFont
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return (Font)(((object)_titleFont) ?? ((object)new Font(((Control)this).Font.FontFamily, 10f, (FontStyle)1)));
		}
		set
		{
			_titleFont = value;
			((Control)this).Invalidate();
		}
	}

	[Category("布局")]
	[Description("框内边距")]
	public Padding Padding
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((Control)this).Padding;
		}
		set
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			((Control)this).Padding = new Padding(Math.Max(((Padding)(ref value)).Left, BorderWidth), Math.Max(((Padding)(ref value)).Top, ShowHeader ? (HeaderHeight + BorderWidth) : BorderWidth), Math.Max(((Padding)(ref value)).Right, BorderWidth), Math.Max(((Padding)(ref value)).Bottom, BorderWidth));
		}
	}

	[Category("行为")]
	[Description("折叠状态改变时触发")]
	public event EventHandler CollapseStateChanged;

	public FunctionBox()
	{
		InitializeComponent();
		SetupDefaults();
	}

	private void SetupDefaults()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		((Control)this).BackColor = Color.White;
		((Control)this).ForeColor = Color.Black;
		Padding = new Padding(10);
		((Control)this).DoubleBuffered = true;
		_originalHeight = ((Control)this).Height;
		_titleFont = new Font(((Control)this).Font.FontFamily, 10f, (FontStyle)1);
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		((Control)this).OnPaint(e);
		Graphics graphics = e.Graphics;
		Rectangle clientRectangle = ((Control)this).ClientRectangle;
		Brush val = (Brush)new SolidBrush(((Control)this).BackColor);
		try
		{
			graphics.FillRectangle(val, clientRectangle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Pen val2 = new Pen(_borderColor, (float)_borderWidth);
		try
		{
			graphics.DrawRectangle(val2, clientRectangle.Left + _borderWidth / 2, clientRectangle.Top + _borderWidth / 2, clientRectangle.Width - _borderWidth, clientRectangle.Height - _borderWidth);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (_showHeader)
		{
			Rectangle rectangle = new Rectangle(clientRectangle.Left + _borderWidth, clientRectangle.Top + _borderWidth, clientRectangle.Width - _borderWidth * 2, _headerHeight);
			Brush val3 = (Brush)new SolidBrush(_headerColor);
			try
			{
				graphics.FillRectangle(val3, rectangle);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			Pen val4 = new Pen(_borderColor, 1f);
			try
			{
				graphics.DrawLine(val4, rectangle.Left, rectangle.Bottom - 1, rectangle.Right, rectangle.Bottom - 1);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			TextRenderer.DrawText((IDeviceContext)(object)graphics, _title, TitleFont, new Rectangle(rectangle.Left + 10, rectangle.Top, rectangle.Width - 20, rectangle.Height), ((Control)this).ForeColor, (TextFormatFlags)32772);
			if (_isCollapsible)
			{
				DrawCollapseIcon(graphics, rectangle);
			}
		}
	}

	protected override void OnControlAdded(ControlEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		((Control)this).OnControlAdded(e);
		if (!_originalLocations.ContainsKey(e.Control))
		{
			Dictionary<Control, Point> originalLocations = _originalLocations;
			Control control = e.Control;
			int left = e.Control.Left;
			Padding padding = Padding;
			int x = left - ((Padding)(ref padding)).Left;
			int top = e.Control.Top;
			padding = Padding;
			originalLocations[control] = new Point(x, top - ((Padding)(ref padding)).Top);
		}
		EnsureControlVisibility(e.Control);
	}

	protected override void OnControlRemoved(ControlEventArgs e)
	{
		((Control)this).OnControlRemoved(e);
		_originalLocations.Remove(e.Control);
	}

	protected override void OnMouseClick(MouseEventArgs e)
	{
		((Control)this).OnMouseClick(e);
		if (_isCollapsible && _showHeader && e.Y <= _headerHeight + _borderWidth && e.Y >= _borderWidth)
		{
			IsCollapsed = !IsCollapsed;
		}
	}

	protected override void OnResize(EventArgs e)
	{
		((Panel)this).OnResize(e);
		if (!_isCollapsed && ((Control)this).Height > _headerHeight)
		{
			_originalHeight = ((Control)this).Height;
		}
		((Control)this).Invalidate();
	}

	private void UpdatePadding()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Padding padding = ((Control)this).Padding;
		int num = Math.Max(((Padding)(ref padding)).Left, BorderWidth);
		int num2 = Math.Max(ShowHeader ? (HeaderHeight + BorderWidth) : BorderWidth, BorderWidth);
		padding = ((Control)this).Padding;
		int num3 = Math.Max(((Padding)(ref padding)).Right, BorderWidth);
		padding = ((Control)this).Padding;
		((Control)this).Padding = new Padding(num, num2, num3, Math.Max(((Padding)(ref padding)).Bottom, BorderWidth));
	}

	private void UpdateCollapseButton()
	{
	}

	private void DrawCollapseIcon(Graphics g, Rectangle headerRect)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		int num = 12;
		int num2 = headerRect.Right - num - 10;
		int num3 = headerRect.Top + (headerRect.Height - num) / 2;
		Point[] array = ((!_isCollapsed) ? new Point[3]
		{
			new Point(num2, num3),
			new Point(num2 + num, num3),
			new Point(num2 + num / 2, num3 + num)
		} : new Point[3]
		{
			new Point(num2, num3),
			new Point(num2 + num, num3 + num / 2),
			new Point(num2, num3 + num)
		});
		Pen val = new Pen(((Control)this).ForeColor, 2f);
		try
		{
			g.DrawLines(val, array);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ToggleCollapse()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (_isCollapsed)
		{
			foreach (Control item in (ArrangedElementCollection)((Control)this).Controls)
			{
				item.Visible = false;
			}
			((Control)this).Height = _headerHeight + _borderWidth * 2;
		}
		else
		{
			((Control)this).Height = _originalHeight;
			foreach (Control item2 in (ArrangedElementCollection)((Control)this).Controls)
			{
				Control val = item2;
				val.Visible = true;
				EnsureControlVisibility(val);
			}
		}
		((Control)this).Invalidate();
		OnCollapseStateChanged(EventArgs.Empty);
	}

	private void EnsureControlVisibility(Control control)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		int top = control.Top;
		Padding padding = Padding;
		if (top < ((Padding)(ref padding)).Top)
		{
			padding = Padding;
			control.Top = ((Padding)(ref padding)).Top;
		}
		int left = control.Left;
		padding = Padding;
		if (left < ((Padding)(ref padding)).Left)
		{
			padding = Padding;
			control.Left = ((Padding)(ref padding)).Left;
		}
		int right = control.Right;
		int width = ((Control)this).Width;
		padding = Padding;
		if (right > width - ((Padding)(ref padding)).Right)
		{
			int width2 = ((Control)this).Width;
			padding = Padding;
			control.Left = width2 - ((Padding)(ref padding)).Right - control.Width;
		}
		int bottom = control.Bottom;
		int height = ((Control)this).Height;
		padding = Padding;
		if (bottom > height - ((Padding)(ref padding)).Bottom)
		{
			int height2 = ((Control)this).Height;
			padding = Padding;
			control.Top = height2 - ((Padding)(ref padding)).Bottom - control.Height;
		}
	}

	public void ClearControls()
	{
		((Control)this).Controls.Clear();
		_originalLocations.Clear();
	}

	public void AddControl(Control control, Point? relativePosition = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (relativePosition.HasValue)
		{
			Padding padding = Padding;
			int x = ((Padding)(ref padding)).Left + relativePosition.Value.X;
			padding = Padding;
			control.Location = new Point(x, ((Padding)(ref padding)).Top + relativePosition.Value.Y);
		}
		((Control)this).Controls.Add(control);
	}

	public void ApplyStylePreset(BoxStyle preset)
	{
		switch (preset)
		{
		case BoxStyle.Info:
			BorderColor = Color.FromArgb(91, 155, 213);
			HeaderColor = Color.FromArgb(217, 235, 247);
			Title = "信息";
			break;
		case BoxStyle.Warning:
			BorderColor = Color.FromArgb(255, 153, 0);
			HeaderColor = Color.FromArgb(255, 242, 204);
			Title = "警告";
			break;
		case BoxStyle.Error:
			BorderColor = Color.FromArgb(192, 0, 0);
			HeaderColor = Color.FromArgb(244, 204, 204);
			Title = "错误";
			break;
		case BoxStyle.Success:
			BorderColor = Color.FromArgb(112, 173, 71);
			HeaderColor = Color.FromArgb(226, 239, 218);
			Title = "成功";
			break;
		}
	}

	public void AutoArrangeVertical(int spacing = 5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Padding padding = Padding;
		int num = ((Padding)(ref padding)).Top;
		foreach (Control item in (ArrangedElementCollection)((Control)this).Controls)
		{
			Control val = item;
			if (val.Visible)
			{
				padding = Padding;
				val.Location = new Point(((Padding)(ref padding)).Left + 5, num);
				num += val.Height + spacing;
			}
		}
	}

	public void AutoArrangeHorizontal(int spacing = 5)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Padding padding = Padding;
		int num = ((Padding)(ref padding)).Left;
		foreach (Control item in (ArrangedElementCollection)((Control)this).Controls)
		{
			Control val = item;
			if (val.Visible)
			{
				int x = num;
				padding = Padding;
				val.Location = new Point(x, ((Padding)(ref padding)).Top + 5);
				num += val.Width + spacing;
			}
		}
	}

	protected virtual void OnCollapseStateChanged(EventArgs e)
	{
		this.CollapseStateChanged?.Invoke(this, e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Control)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
	}
}
