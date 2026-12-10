using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net;
using System.Windows.Forms;
using System.Xml;
using MegSoft.Properties;

namespace MegSoft;

public class Login : Form
{
	public string user;

	public bool closeflag = true;

	private string code;

	private XmlDocument xmlDoc = new XmlDocument();

	private IContainer components;

	private Label label1;

	private Label label2;

	private TextBox textbox_user;

	private TextBox textbox_pas;

	private Button button_login;

	public Login()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		InitializeComponent();
		string text = Settings.Default.url;
		string currentDirectory = Environment.CurrentDirectory;
		string text2 = currentDirectory + "\\net.xml";
		string text3 = currentDirectory + "\\local.xml";
		if (HttpDownloadFile(text, text2) != null)
		{
			if (File.Exists(text3))
			{
				File.Delete(text3);
				File.Copy(text2, text3);
			}
			else
			{
				File.Copy(text2, text3);
			}
		}
		else if (File.Exists(text3))
		{
			text = text3;
		}
		xmlDoc.Load(text);
		((Control)textbox_user).Text = Settings.Default.user;
		((Control)textbox_pas).Text = Settings.Default.pas;
		ManagementObjectSearcher val = new ManagementObjectSearcher((ObjectQuery)new SelectQuery("select * from Win32_ComputerSystemProduct"));
		try
		{
			ManagementObjectEnumerator enumerator = val.Get().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ManagementBaseObject current = enumerator.Current;
					ManagementBaseObject val2 = current;
					try
					{
						code = current["UUID"].ToString();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)enumerator)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Form)this).KeyPreview = true;
		((Control)this).Focus();
	}

	public static string HttpDownloadFile(string url, string path)
	{
		try
		{
			Stream responseStream = ((WebRequest.Create(url) as HttpWebRequest).GetResponse() as HttpWebResponse).GetResponseStream();
			Stream stream = new FileStream(path, FileMode.Create);
			byte[] array = new byte[1024];
			for (int num = responseStream.Read(array, 0, array.Length); num > 0; num = responseStream.Read(array, 0, array.Length))
			{
				stream.Write(array, 0, num);
			}
			stream.Close();
			responseStream.Close();
			return path;
		}
		catch
		{
			return null;
		}
	}

	private void Button_login_Click(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)textbox_user).Text == "" || ((Control)textbox_pas).Text == "")
		{
			MessageBox.Show("请填写工号和密码进行登录");
			return;
		}
		XmlNode val = ((XmlNode)xmlDoc).SelectSingleNode("/users/user[@uuid='" + code + "']");
		if (val != null)
		{
			string innerText = val.SelectSingleNode("name").InnerText;
			string innerText2 = val.SelectSingleNode("pas").InnerText;
			if (((Control)textbox_user).Text.ToUpper() == innerText.ToUpper() && ((Control)textbox_pas).Text.ToUpper() == innerText2.ToUpper())
			{
				user = ((Control)textbox_user).Text;
				Settings.Default.user = ((Control)textbox_user).Text;
				Settings.Default.pas = ((Control)textbox_pas).Text;
				((SettingsBase)Settings.Default).Save();
				((Form)this).Close();
				closeflag = false;
			}
			else
			{
				MessageBox.Show("密码错误");
			}
		}
		else
		{
			MessageBox.Show("请检查账号是否有误,是否更换过电脑(更换电脑需要联系管理员并重新注册),或检查下网络情况");
		}
	}

	private void Button_register_Click(object sender, EventArgs e)
	{
		Process.Start(new ProcessStartInfo
		{
			UseShellExecute = true,
			FileName = Environment.CurrentDirectory + "/MesBoxs_Reg.exe"
		});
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
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		label1 = new Label();
		label2 = new Label();
		textbox_user = new TextBox();
		textbox_pas = new TextBox();
		button_login = new Button();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 14.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(12, 53);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(66, 19);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "工号：";
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("宋体", 14.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(12, 113);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(66, 19);
		((Control)label2).TabIndex = 1;
		((Control)label2).Text = "密码：";
		((Control)textbox_user).Font = new Font("宋体", 14.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)textbox_user).Location = new Point(74, 48);
		((Control)textbox_user).Name = "textbox_user";
		((Control)textbox_user).Size = new Size(349, 29);
		((Control)textbox_user).TabIndex = 2;
		((Control)textbox_pas).Font = new Font("宋体", 14.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)textbox_pas).Location = new Point(74, 108);
		((Control)textbox_pas).Name = "textbox_pas";
		textbox_pas.PasswordChar = '*';
		((Control)textbox_pas).Size = new Size(349, 29);
		((Control)textbox_pas).TabIndex = 3;
		textbox_pas.UseSystemPasswordChar = true;
		((Control)button_login).Font = new Font("宋体", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)button_login).Location = new Point(348, 157);
		((Control)button_login).Name = "button_login";
		((Control)button_login).Size = new Size(75, 34);
		((Control)button_login).TabIndex = 4;
		((Control)button_login).Text = "登录";
		((ButtonBase)button_login).UseVisualStyleBackColor = true;
		((Control)button_login).Click += Button_login_Click;
		((Form)this).AcceptButton = (IButtonControl)(object)button_login;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(475, 218);
		((Control)this).Controls.Add((Control)(object)button_login);
		((Control)this).Controls.Add((Control)(object)textbox_pas);
		((Control)this).Controls.Add((Control)(object)textbox_user);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).KeyPreview = true;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "Login";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "Mesbox账号认证";
		((Form)this).TopMost = true;
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
