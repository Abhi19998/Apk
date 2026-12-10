using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MegSoft;

public class Form2 : Form
{
	private IContainer components;

	private Label label1;

	private Label label2;

	private Label label3;

	private Label label4;

	public Form2()
	{
		InitializeComponent();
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
		label1 = new Label();
		label2 = new Label();
		label3 = new Label();
		label4 = new Label();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(64, 61);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(77, 12);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "111111111111";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(1017, 61);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(77, 12);
		((Control)label2).TabIndex = 1;
		((Control)label2).Text = "111111111111";
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(1017, 542);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(77, 12);
		((Control)label3).TabIndex = 2;
		((Control)label3).Text = "111111111111";
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(64, 530);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(77, 12);
		((Control)label4).TabIndex = 3;
		((Control)label4).Text = "111111111111";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1106, 595);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).Name = "Form2";
		((Control)this).Text = "Form2";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
