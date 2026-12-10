using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Iocomp.Classes;
using Iocomp.Instrumentation.Plotting;
using Iocomp.Types;
using MegSoft.Properties;

namespace MegSoft;

public class Curve : Form
{
	public struct CurveValue
	{
		public string Name;

		public object Value;

		public string Unit;
	}

	private IContainer components;

	public Plot plot;

	private ImageList imageList1;

	private PlotToolBarStandard plotToolBarStandard1;

	private PlotToolBarButton plotToolBarButton1;

	private PlotToolBarButton plotToolBarButton2;

	private PlotToolBarButton plotToolBarButton3;

	private PlotToolBarButton plotToolBarButton4;

	private PlotToolBarButton plotToolBarButton5;

	private PlotToolBarButton plotToolBarButton6;

	private PlotToolBarButton plotToolBarButton7;

	private PlotToolBarButton plotToolBarButton8;

	private PlotToolBarButton plotToolBarButton9;

	private PlotToolBarButton plotToolBarButton10;

	private PlotToolBarButton plotToolBarButton11;

	private PlotToolBarButton plotToolBarButton12;

	private PlotToolBarButton plotToolBarButton13;

	private PlotToolBarButton plotToolBarButton14;

	private PlotToolBarButton plotToolBarButton15;

	private PlotToolBarButton plotToolBarButton16;

	private PlotToolBarButton plotToolBarButton17;

	private PlotToolBarButton plotToolBarButton18;

	private PlotToolBarButton plotToolBarButton19;

	private PlotToolBarButton plotToolBarButton20;

	private PlotToolBarButton plotToolBarButton21;

	private ImageList imageList2;

	private Timer timer1;

	public Curve()
	{
		InitializeComponent();
		DateTime now = DateTime.Now;
		TimeSpan timeSpan = DateTime.Now.AddMinutes(20.0) - now;
		((PlotAxis)plot.XAxes[0]).Min = now.AddSeconds((0.0 - timeSpan.TotalSeconds) / 10.0).ToOADate();
		((PlotAxis)plot.XAxes[0]).SetSpan(0, 0, 60, 0);
	}

	public Color GetRandomColor()
	{
		Random random = new Random((int)DateTime.Now.Ticks);
		Thread.Sleep(random.Next(50));
		Random random2 = new Random((int)DateTime.Now.Ticks);
		int num = random.Next(256);
		int num2 = random2.Next(256);
		int num3 = ((num + num2 <= 380) ? (380 - num - num2) : 0);
		num3 = ((num3 > 255) ? 255 : num3);
		return Color.FromArgb(num, num2, num3);
	}

	public void Initdata(CurveValue[] cv)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		string yAxisName = "Y-Axis_Temp";
		for (int i = 0; i < cv.Length; i++)
		{
			if (cv[i].Unit != null)
			{
				if (cv[i].Unit.Contains("℃") || cv[i].Unit.Contains("Hz"))
				{
					yAxisName = "Y-Axis_Temp";
				}
				else if (cv[i].Unit.Contains("V") || cv[i].Unit.Contains("Step"))
				{
					yAxisName = "Y-Axis_Step";
				}
				else if (cv[i].Unit.Contains("A"))
				{
					yAxisName = "Y-Axis_Cur";
				}
				else if (cv[i].Unit.Contains("rpm"))
				{
					yAxisName = "Y-Axis_Speed";
				}
				else if (cv[i].Unit.Contains("W"))
				{
					yAxisName = "Y-Axis_Power";
				}
			}
			plot.Channels.Add((PlotChannelBase)new PlotChannelTrace
			{
				Name = cv[i].Name,
				TitleText = cv[i].Name,
				YAxisName = yAxisName
			});
			((SubClassBase)plot.Channels[i]).Click += new MouseEventHandler(Legend_Click);
		}
	}

	private void Legend_Click(object sender, MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		PlotChannelTrace val = (PlotChannelTrace)sender;
		if (((ToolBarButton)plotToolBarButton12).Pushed)
		{
			if (((CollectionBase)(object)plot.DataCursors).Count > 0)
			{
				for (int i = 0; i < ((CollectionBase)(object)plot.DataCursors).Count; i++)
				{
					if (((PlotDataCursorChannelBase)plot.DataCursors.Channel[i]).ChannelName != ((PlotObject)plot.DataCursors.Channel[i]).Name)
					{
						((PlotDataCursorChannelBase)plot.DataCursors.Channel[i]).ChannelName = ((PlotObject)plot.DataCursors.Channel[i]).Name;
					}
					if (((PlotObject)plot.DataCursors.Channel[i]).Name == ((PlotObject)val).Name)
					{
						((PlotObject)plot.DataCursors.Channel[i]).Visible = !((PlotObject)plot.DataCursors.Channel[i]).Visible;
						Console.WriteLine("Hidden " + ((PlotObject)val).Name.ToString());
						return;
					}
				}
			}
			plot.DataCursors.Add((PlotDataCursorBase)new PlotDataCursorChannel
			{
				Visible = true,
				Name = ((PlotObject)val).Name,
				ChannelName = ((PlotObject)val).Name,
				Color = ((PlotChannelBase)val).Color
			});
		}
		else
		{
			((PlotObject)val).Visible = !((PlotObject)val).Visible;
		}
	}

	public void Updata(CurveValue[] cv)
	{
		string text = null;
		for (int i = 0; i < ((CollectionBase)(object)plot.DataCursors).Count; i++)
		{
			Console.WriteLine(">>0  " + ((CollectionBase)(object)plot.DataCursors).Count + " " + i + "  " + ((PlotDataCursorChannelBase)plot.DataCursors.Channel[i]).ChannelName.ToString());
		}
		for (int j = 0; j < cv.Length; j++)
		{
			text = ((PlotObject)plot.Channels[j]).Name;
			((PlotObject)plot.Channels[j]).TitleText = text + " " + cv[j].Value;
			plot.Channels[j].AddXY(DateTime.Now, Convert.ToDouble(cv[j].Value));
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
	}

	private void PlotToolBarStandard1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (e.Button.Name == "plotToolBarButton21")
		{
			string reportPath = Settings.Default.ReportPath;
			if (Directory.Exists(reportPath))
			{
				Process.Start("Explorer.exe", reportPath);
			}
			else
			{
				MessageBox.Show("The log folder has not been generated. Please connect to the monitor and try again");
			}
		}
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
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Expected O, but got Unknown
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dc: Expected O, but got Unknown
		components = new Container();
		PlotDataView val = new PlotDataView();
		PlotLabelBasic val2 = new PlotLabelBasic();
		PlotLegendBasic val3 = new PlotLegendBasic();
		PlotXAxis val4 = new PlotXAxis();
		PlotYAxis val5 = new PlotYAxis();
		PlotYAxis val6 = new PlotYAxis();
		PlotYAxis val7 = new PlotYAxis();
		PlotYAxis val8 = new PlotYAxis();
		PlotYAxis val9 = new PlotYAxis();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Curve));
		plot = new Plot();
		imageList1 = new ImageList(components);
		plotToolBarStandard1 = new PlotToolBarStandard();
		plotToolBarButton1 = new PlotToolBarButton();
		plotToolBarButton2 = new PlotToolBarButton();
		plotToolBarButton3 = new PlotToolBarButton();
		plotToolBarButton4 = new PlotToolBarButton();
		plotToolBarButton5 = new PlotToolBarButton();
		plotToolBarButton6 = new PlotToolBarButton();
		plotToolBarButton7 = new PlotToolBarButton();
		plotToolBarButton8 = new PlotToolBarButton();
		plotToolBarButton9 = new PlotToolBarButton();
		plotToolBarButton10 = new PlotToolBarButton();
		plotToolBarButton11 = new PlotToolBarButton();
		plotToolBarButton12 = new PlotToolBarButton();
		plotToolBarButton13 = new PlotToolBarButton();
		plotToolBarButton14 = new PlotToolBarButton();
		plotToolBarButton15 = new PlotToolBarButton();
		plotToolBarButton16 = new PlotToolBarButton();
		plotToolBarButton17 = new PlotToolBarButton();
		plotToolBarButton18 = new PlotToolBarButton();
		plotToolBarButton19 = new PlotToolBarButton();
		plotToolBarButton20 = new PlotToolBarButton();
		plotToolBarButton21 = new PlotToolBarButton();
		imageList2 = new ImageList(components);
		timer1 = new Timer(components);
		((Control)this).SuspendLayout();
		((ControlBase)plot).LoadingBegin();
		((PlotObject)val).Name = "Data-View 1";
		((PlotObject)val).TitleText = "Data-View 1";
		plot.DataViews.Add(val);
		((Control)plot).Dock = (DockStyle)5;
		((PlotLayoutBase)val2).DockOrder = 0;
		((PlotObject)val2).Name = "Label 1";
		((PlotLabelBase)val2).Text = "运行曲线";
		((PlotObject)val2).TitleText = "Label 1";
		((PlotBase)plot).Labels.Add((PlotLabelBase)(object)val2);
		((PlotLayoutBase)val3).DockOrder = 0;
		((PlotObject)val3).Name = "Legend 1";
		((PlotObject)val3).TitleText = "Legend 1";
		((PlotBase)plot).Legends.Add((PlotLegendBase)(object)val3);
		((Control)plot).Location = new Point(0, 28);
		((Control)plot).Name = "plot";
		((ControlBase)plot).Size = new Size(1000, 572);
		((Control)plot).TabIndex = 0;
		((PlotLayoutBase)val4).DockOrder = 0;
		((PlotAxis)val4).GridLines.Visible = false;
		((PlotObject)val4).Name = "X-Axis 1";
		((ScaleDisplay)((PlotAxis)val4).ScaleDisplay).TextFormatting.Style = (TextFormatDoubleStyle)5;
		((PlotAxis)val4).Title.MarginSpacing = 0.0;
		((PlotAxis)val4).Title.Text = "(Time)";
		((TextLayoutBase)((PlotAxis)val4).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val4).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((PlotAxis)val4).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val4).Title.Visible = true;
		plot.XAxes.Add(val4);
		((PlotLayoutBase)val5).DockOrder = 5;
		((PlotAxis)val5).GridLines.ShowOnTop = true;
		((PlotAxis)val5).GridLines.Visible = false;
		((PlotObject)val5).Name = "Y-Axis_Temp";
		((ScaleRange)((PlotAxis)val5).ScaleRange).Min = -40.0;
		((ScaleRange)((PlotAxis)val5).ScaleRange).Span = 170.0;
		((PlotAxis)val5).Title.MarginSpacing = -3.0;
		((PlotAxis)val5).Title.Text = "(℃/Hz)";
		((TextLayoutBase)((PlotAxis)val5).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val5).Title.TextLayout).AlignmentHorizontal.Style = (StringAlignment)0;
		((TextLayoutBase)((PlotAxis)val5).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val5).Title.TextLayout).AlignmentVertical.Style = (StringAlignment)0;
		((PlotAxis)val5).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val5).Title.Visible = true;
		((PlotLayoutBase)val6).DockOrder = 6;
		((PlotAxis)val6).GridLines.ShowOnTop = true;
		((PlotAxis)val6).GridLines.Visible = false;
		((PlotObject)val6).Name = "Y-Axis_Cur";
		((ScaleRange)((PlotAxis)val6).ScaleRange).Span = 50.0;
		((PlotAxis)val6).Title.MarginSpacing = -2.5;
		((PlotAxis)val6).Title.Text = "(A)";
		((TextLayoutBase)((PlotAxis)val6).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val6).Title.TextLayout).AlignmentHorizontal.Style = (StringAlignment)0;
		((TextLayoutBase)((PlotAxis)val6).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val6).Title.TextLayout).AlignmentVertical.Style = (StringAlignment)0;
		((PlotAxis)val6).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val6).Title.Visible = true;
		((PlotLayoutBase)val7).DockOrder = 0;
		((PlotLayoutBase)val7).DockSide = (AlignmentQuadSide)2;
		((PlotAxis)val7).GridLines.Visible = false;
		((PlotObject)val7).Name = "Y-Axis_Step";
		((PlotAxis)val7).ScaleDisplay.Direction = (SideDirection)0;
		((ScaleRange)((PlotAxis)val7).ScaleRange).Span = 520.0;
		((PlotAxis)val7).Title.MarginSpacing = -3.0;
		((PlotAxis)val7).Title.Text = "(V/Step)";
		((TextLayoutBase)((PlotAxis)val7).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val7).Title.TextLayout).AlignmentHorizontal.Style = (StringAlignment)0;
		((TextLayoutBase)((PlotAxis)val7).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val7).Title.TextLayout).AlignmentVertical.Style = (StringAlignment)0;
		((PlotAxis)val7).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val7).Title.Visible = true;
		((PlotLayoutBase)val8).DockOrder = 2;
		((PlotLayoutBase)val8).DockSide = (AlignmentQuadSide)2;
		((PlotAxis)val8).GridLines.Visible = false;
		((PlotObject)val8).Name = "Y-Axis_Speed";
		((PlotAxis)val8).ScaleDisplay.Direction = (SideDirection)0;
		((ScaleRange)((PlotAxis)val8).ScaleRange).Span = 3000.0;
		((PlotAxis)val8).Title.MarginSpacing = -2.0;
		((PlotAxis)val8).Title.Text = "(rpm)";
		((TextLayoutBase)((PlotAxis)val8).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val8).Title.TextLayout).AlignmentHorizontal.Style = (StringAlignment)0;
		((TextLayoutBase)((PlotAxis)val8).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val8).Title.TextLayout).AlignmentVertical.Style = (StringAlignment)0;
		((PlotAxis)val8).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val8).Title.Visible = true;
		((PlotLayoutBase)val9).DockOrder = 3;
		((PlotLayoutBase)val9).DockSide = (AlignmentQuadSide)2;
		((PlotAxis)val9).GridLines.Visible = false;
		((PlotObject)val9).Name = "Y-Axis_Power";
		((PlotAxis)val9).ScaleDisplay.Direction = (SideDirection)0;
		((ScaleRange)((PlotAxis)val9).ScaleRange).Span = 6000.0;
		((PlotAxis)val9).Title.MarginSpacing = -1.0;
		((PlotAxis)val9).Title.Text = "(W)";
		((TextLayoutBase)((PlotAxis)val9).Title.TextLayout).AlignmentHorizontal.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val9).Title.TextLayout).AlignmentHorizontal.Style = (StringAlignment)0;
		((TextLayoutBase)((PlotAxis)val9).Title.TextLayout).AlignmentVertical.Margin = 0.0;
		((TextLayoutBase)((PlotAxis)val9).Title.TextLayout).AlignmentVertical.Style = (StringAlignment)0;
		((PlotAxis)val9).Title.TextRotation = (PlotAutoRotation)1;
		((PlotAxis)val9).Title.Visible = true;
		plot.YAxes.Add(val5);
		plot.YAxes.Add(val6);
		plot.YAxes.Add(val7);
		plot.YAxes.Add(val8);
		plot.YAxes.Add(val9);
		((ControlBase)plot).LoadingEnd();
		imageList1.ColorDepth = (ColorDepth)8;
		imageList1.ImageSize = new Size(16, 16);
		imageList1.TransparentColor = Color.Transparent;
		plotToolBarStandard1.LoadingBegin();
		((ToolBar)plotToolBarStandard1).Appearance = (ToolBarAppearance)1;
		((ToolBar)plotToolBarStandard1).Buttons.AddRange((ToolBarButton[])(object)new ToolBarButton[21]
		{
			(ToolBarButton)plotToolBarButton1,
			(ToolBarButton)plotToolBarButton2,
			(ToolBarButton)plotToolBarButton3,
			(ToolBarButton)plotToolBarButton4,
			(ToolBarButton)plotToolBarButton5,
			(ToolBarButton)plotToolBarButton6,
			(ToolBarButton)plotToolBarButton7,
			(ToolBarButton)plotToolBarButton8,
			(ToolBarButton)plotToolBarButton9,
			(ToolBarButton)plotToolBarButton10,
			(ToolBarButton)plotToolBarButton11,
			(ToolBarButton)plotToolBarButton12,
			(ToolBarButton)plotToolBarButton13,
			(ToolBarButton)plotToolBarButton14,
			(ToolBarButton)plotToolBarButton15,
			(ToolBarButton)plotToolBarButton16,
			(ToolBarButton)plotToolBarButton17,
			(ToolBarButton)plotToolBarButton18,
			(ToolBarButton)plotToolBarButton19,
			(ToolBarButton)plotToolBarButton20,
			(ToolBarButton)plotToolBarButton21
		});
		((ToolBar)plotToolBarStandard1).DropDownArrows = true;
		((ToolBar)plotToolBarStandard1).ImageList = imageList2;
		((Control)plotToolBarStandard1).Location = new Point(0, 0);
		((Control)plotToolBarStandard1).Name = "plotToolBarStandard1";
		plotToolBarStandard1.Plot = plot;
		((ToolBar)plotToolBarStandard1).ShowToolTips = true;
		((Control)plotToolBarStandard1).Size = new Size(1000, 28);
		((Control)plotToolBarStandard1).TabIndex = 1;
		((ToolBar)plotToolBarStandard1).ButtonClick += new ToolBarButtonClickEventHandler(PlotToolBarStandard1_ButtonClick);
		plotToolBarStandard1.LoadingEnd();
		plotToolBarButton1.LoadingBegin();
		plotToolBarButton1.Command = (PlotToolBarCommandStyle)3;
		((ToolBarButton)plotToolBarButton1).ImageIndex = 0;
		((ToolBarButton)plotToolBarButton1).Name = "plotToolBarButton1";
		((ToolBarButton)plotToolBarButton1).ToolTipText = "Tracking Pause";
		plotToolBarButton1.LoadingEnd();
		plotToolBarButton2.LoadingBegin();
		plotToolBarButton2.Command = (PlotToolBarCommandStyle)3;
		((ToolBarButton)plotToolBarButton2).ImageIndex = 1;
		((ToolBarButton)plotToolBarButton2).Name = "plotToolBarButton2";
		((ToolBarButton)plotToolBarButton2).ToolTipText = "Tracking Pause";
		plotToolBarButton2.LoadingEnd();
		plotToolBarButton3.LoadingBegin();
		plotToolBarButton3.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton3).Enabled = false;
		((ToolBarButton)plotToolBarButton3).Name = "plotToolBarButton3";
		((ToolBarButton)plotToolBarButton3).Style = (ToolBarButtonStyle)3;
		plotToolBarButton3.LoadingEnd();
		plotToolBarButton4.LoadingBegin();
		plotToolBarButton4.Command = (PlotToolBarCommandStyle)4;
		((ToolBarButton)plotToolBarButton4).ImageIndex = 2;
		((ToolBarButton)plotToolBarButton4).Name = "plotToolBarButton4";
		((ToolBarButton)plotToolBarButton4).Pushed = true;
		((ToolBarButton)plotToolBarButton4).ToolTipText = "Axes Scroll";
		plotToolBarButton4.LoadingEnd();
		plotToolBarButton5.LoadingBegin();
		plotToolBarButton5.Command = (PlotToolBarCommandStyle)5;
		((ToolBarButton)plotToolBarButton5).ImageIndex = 3;
		((ToolBarButton)plotToolBarButton5).Name = "plotToolBarButton5";
		((ToolBarButton)plotToolBarButton5).ToolTipText = "Axes Zoom";
		plotToolBarButton5.LoadingEnd();
		plotToolBarButton6.LoadingBegin();
		plotToolBarButton6.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton6).Enabled = false;
		((ToolBarButton)plotToolBarButton6).Name = "plotToolBarButton6";
		((ToolBarButton)plotToolBarButton6).Style = (ToolBarButtonStyle)3;
		plotToolBarButton6.LoadingEnd();
		plotToolBarButton7.LoadingBegin();
		plotToolBarButton7.Command = (PlotToolBarCommandStyle)6;
		((ToolBarButton)plotToolBarButton7).ImageIndex = 4;
		((ToolBarButton)plotToolBarButton7).Name = "plotToolBarButton7";
		((ToolBarButton)plotToolBarButton7).ToolTipText = "Zoom-Out";
		plotToolBarButton7.LoadingEnd();
		plotToolBarButton8.LoadingBegin();
		plotToolBarButton8.Command = (PlotToolBarCommandStyle)7;
		((ToolBarButton)plotToolBarButton8).ImageIndex = 5;
		((ToolBarButton)plotToolBarButton8).Name = "plotToolBarButton8";
		((ToolBarButton)plotToolBarButton8).ToolTipText = "Zoom-In";
		plotToolBarButton8.LoadingEnd();
		plotToolBarButton9.LoadingBegin();
		plotToolBarButton9.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton9).Enabled = false;
		((ToolBarButton)plotToolBarButton9).Name = "plotToolBarButton9";
		((ToolBarButton)plotToolBarButton9).Style = (ToolBarButtonStyle)3;
		plotToolBarButton9.LoadingEnd();
		plotToolBarButton10.LoadingBegin();
		plotToolBarButton10.Command = (PlotToolBarCommandStyle)13;
		((ToolBarButton)plotToolBarButton10).ImageIndex = 6;
		((ToolBarButton)plotToolBarButton10).Name = "plotToolBarButton10";
		((ToolBarButton)plotToolBarButton10).Pushed = true;
		((ToolBarButton)plotToolBarButton10).ToolTipText = "Select";
		plotToolBarButton10.LoadingEnd();
		plotToolBarButton11.LoadingBegin();
		plotToolBarButton11.Command = (PlotToolBarCommandStyle)8;
		((ToolBarButton)plotToolBarButton11).ImageIndex = 7;
		((ToolBarButton)plotToolBarButton11).Name = "plotToolBarButton11";
		((ToolBarButton)plotToolBarButton11).ToolTipText = "Zoom-Box";
		plotToolBarButton11.LoadingEnd();
		plotToolBarButton12.LoadingBegin();
		plotToolBarButton12.Command = (PlotToolBarCommandStyle)9;
		((ToolBarButton)plotToolBarButton12).ImageIndex = 8;
		((ToolBarButton)plotToolBarButton12).Name = "plotToolBarButton12";
		((ToolBarButton)plotToolBarButton12).ToolTipText = "Data-Cursor";
		plotToolBarButton12.LoadingEnd();
		plotToolBarButton13.LoadingBegin();
		plotToolBarButton13.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton13).Enabled = false;
		((ToolBarButton)plotToolBarButton13).Name = "plotToolBarButton13";
		((ToolBarButton)plotToolBarButton13).Style = (ToolBarButtonStyle)3;
		plotToolBarButton13.LoadingEnd();
		plotToolBarButton14.LoadingBegin();
		plotToolBarButton14.Command = (PlotToolBarCommandStyle)10;
		((ToolBarButton)plotToolBarButton14).Enabled = false;
		((ToolBarButton)plotToolBarButton14).ImageIndex = 9;
		((ToolBarButton)plotToolBarButton14).Name = "plotToolBarButton14";
		((ToolBarButton)plotToolBarButton14).ToolTipText = "Edit";
		plotToolBarButton14.LoadingEnd();
		plotToolBarButton15.LoadingBegin();
		plotToolBarButton15.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton15).Enabled = false;
		((ToolBarButton)plotToolBarButton15).Name = "plotToolBarButton15";
		((ToolBarButton)plotToolBarButton15).Style = (ToolBarButtonStyle)3;
		plotToolBarButton15.LoadingEnd();
		plotToolBarButton16.LoadingBegin();
		plotToolBarButton16.Command = (PlotToolBarCommandStyle)11;
		((ToolBarButton)plotToolBarButton16).ImageIndex = 10;
		((ToolBarButton)plotToolBarButton16).Name = "plotToolBarButton16";
		((ToolBarButton)plotToolBarButton16).ToolTipText = "Copy to Clipboard";
		plotToolBarButton16.LoadingEnd();
		plotToolBarButton17.LoadingBegin();
		plotToolBarButton17.Command = (PlotToolBarCommandStyle)12;
		((ToolBarButton)plotToolBarButton17).ImageIndex = 11;
		((ToolBarButton)plotToolBarButton17).Name = "plotToolBarButton17";
		((ToolBarButton)plotToolBarButton17).ToolTipText = "Save";
		plotToolBarButton17.LoadingEnd();
		plotToolBarButton18.LoadingBegin();
		plotToolBarButton18.Command = (PlotToolBarCommandStyle)0;
		((ToolBarButton)plotToolBarButton18).Enabled = false;
		((ToolBarButton)plotToolBarButton18).Name = "plotToolBarButton18";
		((ToolBarButton)plotToolBarButton18).Style = (ToolBarButtonStyle)3;
		plotToolBarButton18.LoadingEnd();
		plotToolBarButton19.LoadingBegin();
		plotToolBarButton19.Command = (PlotToolBarCommandStyle)14;
		((ToolBarButton)plotToolBarButton19).ImageIndex = 12;
		((ToolBarButton)plotToolBarButton19).Name = "plotToolBarButton19";
		((ToolBarButton)plotToolBarButton19).ToolTipText = "Print";
		plotToolBarButton19.LoadingEnd();
		plotToolBarButton20.LoadingBegin();
		plotToolBarButton20.Command = (PlotToolBarCommandStyle)15;
		((ToolBarButton)plotToolBarButton20).ImageIndex = 13;
		((ToolBarButton)plotToolBarButton20).Name = "plotToolBarButton20";
		((ToolBarButton)plotToolBarButton20).ToolTipText = "Preview";
		plotToolBarButton20.LoadingEnd();
		plotToolBarButton21.LoadingBegin();
		plotToolBarButton21.Command = (PlotToolBarCommandStyle)1;
		((ToolBarButton)plotToolBarButton21).ImageIndex = 14;
		((ToolBarButton)plotToolBarButton21).Name = "plotToolBarButton21";
		((ToolBarButton)plotToolBarButton21).ToolTipText = "Data View";
		plotToolBarButton21.LoadingEnd();
		imageList2.ImageStream = (ImageListStreamer)componentResourceManager.GetObject("imageList2.ImageStream");
		imageList2.TransparentColor = Color.Transparent;
		imageList2.Images.SetKeyName(0, "");
		imageList2.Images.SetKeyName(1, "");
		imageList2.Images.SetKeyName(2, "");
		imageList2.Images.SetKeyName(3, "");
		imageList2.Images.SetKeyName(4, "");
		imageList2.Images.SetKeyName(5, "");
		imageList2.Images.SetKeyName(6, "");
		imageList2.Images.SetKeyName(7, "");
		imageList2.Images.SetKeyName(8, "");
		imageList2.Images.SetKeyName(9, "");
		imageList2.Images.SetKeyName(10, "");
		imageList2.Images.SetKeyName(11, "");
		imageList2.Images.SetKeyName(12, "");
		imageList2.Images.SetKeyName(13, "");
		imageList2.Images.SetKeyName(14, "SHELL32_4.ico");
		timer1.Interval = 1000;
		timer1.Tick += Timer1_Tick;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1000, 600);
		((Control)this).Controls.Add((Control)(object)plot);
		((Control)this).Controls.Add((Control)(object)plotToolBarStandard1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "Curve";
		((Control)this).Text = "Curve";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
