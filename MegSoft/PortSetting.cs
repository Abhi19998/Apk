using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MegSoft;

public class PortSetting : Form
{
	private IContainer components;

	private Label label1;

	private Label label2;

	private Label label3;

	private Label label4;

	private Label label5;

	public ComboBox comboBox_PortName;

	public TextBox textBox_Baud;

	public ComboBox comboBox_Parity;

	public TextBox textBox_DataBit;

	public ComboBox comboBox_StopBit;

	public PortSetting()
	{
		InitializeComponent();
	}

	private void comboBox_PortName_SelectionChangeCommitted(object sender, EventArgs e)
	{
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
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		label1 = new Label();
		label2 = new Label();
		label3 = new Label();
		label4 = new Label();
		label5 = new Label();
		comboBox_PortName = new ComboBox();
		textBox_Baud = new TextBox();
		comboBox_Parity = new ComboBox();
		textBox_DataBit = new TextBox();
		comboBox_StopBit = new ComboBox();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(9, 9);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(59, 12);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "Port Name";
		label1.TextAlign = (ContentAlignment)2;
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(39, 35);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(29, 12);
		((Control)label2).TabIndex = 1;
		((Control)label2).Text = "Baud";
		label2.TextAlign = (ContentAlignment)2;
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(9, 87);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(59, 12);
		((Control)label3).TabIndex = 3;
		((Control)label3).Text = "Data bits";
		label3.TextAlign = (ContentAlignment)2;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(27, 61);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(41, 12);
		((Control)label4).TabIndex = 2;
		((Control)label4).Text = "Parity";
		label4.TextAlign = (ContentAlignment)2;
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(9, 113);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(59, 12);
		((Control)label5).TabIndex = 4;
		((Control)label5).Text = "Stop bits";
		label5.TextAlign = (ContentAlignment)2;
		((ListControl)comboBox_PortName).FormattingEnabled = true;
		((Control)comboBox_PortName).Location = new Point(75, 4);
		((Control)comboBox_PortName).Name = "comboBox_PortName";
		((Control)comboBox_PortName).Size = new Size(121, 20);
		((Control)comboBox_PortName).TabIndex = 5;
		comboBox_PortName.SelectionChangeCommitted += comboBox_PortName_SelectionChangeCommitted;
		((Control)textBox_Baud).Location = new Point(75, 30);
		((Control)textBox_Baud).Name = "textBox_Baud";
		((Control)textBox_Baud).Size = new Size(121, 21);
		((Control)textBox_Baud).TabIndex = 6;
		((ListControl)comboBox_Parity).FormattingEnabled = true;
		comboBox_Parity.Items.AddRange(new object[3] { "None", "Odd", "Even" });
		((Control)comboBox_Parity).Location = new Point(75, 57);
		((Control)comboBox_Parity).Name = "comboBox_Parity";
		((Control)comboBox_Parity).Size = new Size(121, 20);
		((Control)comboBox_Parity).TabIndex = 7;
		((Control)textBox_DataBit).Location = new Point(75, 83);
		((Control)textBox_DataBit).Name = "textBox_DataBit";
		((Control)textBox_DataBit).Size = new Size(121, 21);
		((Control)textBox_DataBit).TabIndex = 8;
		((ListControl)comboBox_StopBit).FormattingEnabled = true;
		comboBox_StopBit.Items.AddRange(new object[2] { "One", "Two" });
		((Control)comboBox_StopBit).Location = new Point(75, 110);
		((Control)comboBox_StopBit).Name = "comboBox_StopBit";
		((Control)comboBox_StopBit).Size = new Size(121, 20);
		((Control)comboBox_StopBit).TabIndex = 9;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(204, 136);
		((Control)this).Controls.Add((Control)(object)comboBox_StopBit);
		((Control)this).Controls.Add((Control)(object)textBox_DataBit);
		((Control)this).Controls.Add((Control)(object)comboBox_Parity);
		((Control)this).Controls.Add((Control)(object)textBox_Baud);
		((Control)this).Controls.Add((Control)(object)comboBox_PortName);
		((Control)this).Controls.Add((Control)(object)label5);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).Name = "PortSetting";
		((Control)this).Text = "PortSetting";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
