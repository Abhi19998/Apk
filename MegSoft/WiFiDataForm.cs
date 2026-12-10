using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using YourNamespace;

namespace MegSoft;

public class WiFiDataForm : Form
{
	private IContainer components;

	private BorderedPanel borderedPanel1;

	private RichTextBox rtb_WiFiData;

	public WiFiDataForm()
	{
		InitializeComponent();
	}

	public void AppendData(string data)
	{
		if (((Control)rtb_WiFiData).InvokeRequired)
		{
			((Control)rtb_WiFiData).Invoke((Delegate)new Action<string>(AppendData), new object[1] { data });
		}
		else
		{
			((TextBoxBase)rtb_WiFiData).AppendText(data);
			((TextBoxBase)rtb_WiFiData).ScrollToCaret();
		}
	}

	public void AppendLine(string data)
	{
		if (((Control)rtb_WiFiData).InvokeRequired)
		{
			((Control)rtb_WiFiData).Invoke((Delegate)new Action<string>(AppendLine), new object[1] { data });
		}
		else
		{
			((TextBoxBase)rtb_WiFiData).AppendText(DateTime.Now.ToLongTimeString() + " >> " + data + Environment.NewLine);
			((TextBoxBase)rtb_WiFiData).ScrollToCaret();
		}
	}

	public void SetData(string data)
	{
		if (((Control)rtb_WiFiData).InvokeRequired)
		{
			((Control)rtb_WiFiData).Invoke((Delegate)new Action<string>(SetData), new object[1] { data });
		}
		else
		{
			((Control)rtb_WiFiData).Text = data;
			((TextBoxBase)rtb_WiFiData).ScrollToCaret();
		}
	}

	public void ClearData()
	{
		if (((Control)rtb_WiFiData).InvokeRequired)
		{
			((Control)rtb_WiFiData).Invoke((Delegate)new Action(ClearData));
		}
		else
		{
			((TextBoxBase)rtb_WiFiData).Clear();
		}
	}

	public string GetData()
	{
		return ((Control)rtb_WiFiData).Text;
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		borderedPanel1 = new BorderedPanel();
		rtb_WiFiData = new RichTextBox();
		((Control)borderedPanel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)borderedPanel1).BackColor = Color.OldLace;
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 1;
		((Control)borderedPanel1).Controls.Add((Control)(object)rtb_WiFiData);
		((Control)borderedPanel1).Location = new Point(3, 3);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(578, 300);
		((Control)borderedPanel1).TabIndex = 0;
		((Control)rtb_WiFiData).BackColor = Color.OldLace;
		((Control)rtb_WiFiData).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)rtb_WiFiData).Location = new Point(2, 2);
		((Control)rtb_WiFiData).Name = "rtb_WiFiData";
		((TextBoxBase)rtb_WiFiData).ReadOnly = true;
		((Control)rtb_WiFiData).Size = new Size(574, 296);
		((Control)rtb_WiFiData).TabIndex = 0;
		((Control)rtb_WiFiData).Text = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.OldLace;
		((Form)this).ClientSize = new Size(584, 306);
		((Control)this).Controls.Add((Control)(object)borderedPanel1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "WiFiDataForm";
		((Control)this).Text = "WiFi Data";
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
