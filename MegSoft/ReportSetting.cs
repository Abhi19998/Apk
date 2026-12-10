using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using YourNamespace;

namespace MegSoft;

public class ReportSetting : Form
{
	private IContainer components;

	private RadioButton radioBt_DoOne;

	private RadioButton radioBt_DoOneHour;

	private BorderedPanel borderedPanel1;

	public ReportSetting()
	{
		InitializeComponent();
		radioBt_DoOne.CheckedChanged += RadioButton_CheckedChanged;
		radioBt_DoOneHour.CheckedChanged += RadioButton_CheckedChanged;
	}

	private void borderedPanel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void RadioButton_CheckedChanged(object sender, EventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (val != null && val.Checked && !radioBt_DoOne.Checked)
		{
			_ = radioBt_DoOneHour.Checked;
		}
	}

	public int Get_ReportTime()
	{
		int result = 0;
		if (radioBt_DoOne.Checked)
		{
			result = 0;
		}
		else if (radioBt_DoOneHour.Checked)
		{
			result = 1;
		}
		return result;
	}

	public void Set_RadioButton(int data)
	{
		switch (data)
		{
		case 0:
			radioBt_DoOne.Checked = true;
			break;
		case 1:
			radioBt_DoOneHour.Checked = true;
			break;
		default:
			radioBt_DoOneHour.Checked = true;
			break;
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		radioBt_DoOne = new RadioButton();
		radioBt_DoOneHour = new RadioButton();
		borderedPanel1 = new BorderedPanel();
		((Control)borderedPanel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)radioBt_DoOne).AutoSize = true;
		((Control)radioBt_DoOne).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)radioBt_DoOne).Location = new Point(9, 8);
		((Control)radioBt_DoOne).Name = "radioBt_DoOne";
		((Control)radioBt_DoOne).Size = new Size(137, 19);
		((Control)radioBt_DoOne).TabIndex = 0;
		radioBt_DoOne.TabStop = true;
		((Control)radioBt_DoOne).Text = "Only output one time";
		((ButtonBase)radioBt_DoOne).UseVisualStyleBackColor = true;
		((Control)radioBt_DoOneHour).AutoSize = true;
		((Control)radioBt_DoOneHour).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)radioBt_DoOneHour).Location = new Point(9, 34);
		((Control)radioBt_DoOneHour).Name = "radioBt_DoOneHour";
		((Control)radioBt_DoOneHour).Size = new Size(159, 19);
		((Control)radioBt_DoOneHour).TabIndex = 1;
		radioBt_DoOneHour.TabStop = true;
		((Control)radioBt_DoOneHour).Text = "Output at hourly intervals";
		((ButtonBase)radioBt_DoOneHour).UseVisualStyleBackColor = true;
		((Control)borderedPanel1).BackColor = Color.OldLace;
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 1;
		((Control)borderedPanel1).Controls.Add((Control)(object)radioBt_DoOneHour);
		((Control)borderedPanel1).Controls.Add((Control)(object)radioBt_DoOne);
		((Control)borderedPanel1).Location = new Point(3, 3);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(174, 63);
		((Control)borderedPanel1).TabIndex = 1;
		((Control)borderedPanel1).Paint += new PaintEventHandler(borderedPanel1_Paint);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.OldLace;
		((Form)this).ClientSize = new Size(181, 70);
		((Control)this).Controls.Add((Control)(object)borderedPanel1);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).MinimumSize = new Size(99, 70);
		((Control)this).Name = "ReportSetting";
		((Control)this).Text = "ReportSetting";
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)borderedPanel1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
