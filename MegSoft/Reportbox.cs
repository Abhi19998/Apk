using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MegSoft;

public class Reportbox : Form
{
	private IContainer components;

	private Label label1;

	private TextBox textBox1;

	private Button button1;

	public Reportbox()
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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		label1 = new Label();
		textBox1 = new TextBox();
		button1 = new Button();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("Arial", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)label1).Location = new Point(25, 27);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(41, 16);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "Time:";
		((Control)textBox1).Location = new Point(72, 25);
		((Control)textBox1).Name = "textBox1";
		((Control)textBox1).Size = new Size(100, 21);
		((Control)textBox1).TabIndex = 1;
		((Control)button1).Location = new Point(72, 66);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(75, 23);
		((Control)button1).TabIndex = 2;
		((Control)button1).Text = "OK";
		((ButtonBase)button1).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(228, 97);
		((Control)this).Controls.Add((Control)(object)button1);
		((Control)this).Controls.Add((Control)(object)textBox1);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Control)this).Name = "Reportbox";
		((Control)this).Text = "Custom";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
