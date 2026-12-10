using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using MegSoft.Properties;
using YourNamespace;

namespace MegSoft;

public class Monitor : Form
{
	private const double Panel1HeightRatio = 2.0 / 3.0;

	private const double Panel5HeightRatio = 1.0 / 3.0;

	private const int PanelGap = 3;

	private int _panel1DesignHeight;

	private int _panel5DesignHeight;

	private int _panel16DesignHeight;

	private int _panel15DesignHeight;

	private Dictionary<Control, int> _originalTopMap = new Dictionary<Control, int>();

	private Color color;

	private IContainer components;

	private Label label48;

	public TextBox tB_CompType;

	private Label label40;

	private Label label24;

	private Label label29;

	private Label label41;

	private Label label57;

	private Label label42;

	private Label lB_PFC;

	private Label label28;

	private Label label31;

	private Label label26;

	private Label label25;

	private PictureBox pictureBox_Led;

	private Label label8;

	private Label label9;

	private Label label38;

	private Label label10;

	private GradientTextBox gradientTextBox3;

	private GradientTextBox gradientTextBox5;

	private GradientTextBox gradientTextBox6;

	private GradientTextBox gradientTextBox7;

	private NotifyIcon notifyIcon1;

	private GradientTextBox gradientTextBox4;

	private Label lb_DownFreq;

	private Label label30;

	private Label label21;

	private Label label20;

	private Label label49;

	private Label label16;

	private Label label11;

	private BorderedPanel borderedPanel1;

	private BorderedPanel borderedPanel2;

	private BorderedPanel borderedPanel3;

	private BorderedPanel borderedPanel5;

	private BorderedPanel borderedPanel6;

	private BorderedPanel borderedPanel7;

	public TextBox tB_ODUFanType;

	public TextBox tB_IDUFanType;

	public Label labelDown;

	public Button bT_DownFreq;

	public Label labelL;

	public Label labelP;

	public Label labelE;

	public Button bT_Protect;

	public Button bT_Limited;

	public Button bT_Fault;

	public Button bn_IndoorFault;

	public Button bn_StopForever;

	public Button bn_ECO;

	public Button bn_PFC;

	public Button bT_RecyForn;

	public Button bT_ReOile;

	public Button bT_Doforst;

	public Button bT_AuxHeat;

	public Button bT_TestRun;

	public Button bT_4Way;

	public Button bT_OutFan;

	public Button bT_Comp;

	public TextBox tB_Product;

	public TextBox textFreqGoal;

	public TextBox textFreqReal;

	public TextBox textFreqSet;

	private GradientTextBox gradientTextBox8;

	public TextBox MainBox;

	public TextBox tB_F4;

	public TextBox tB_F3;

	public TextBox tB_F2;

	public TextBox tB_F1;

	private BackgroundWorker backgroundWorker1;

	private Label label81;

	private Label label82;

	private Label label83;

	private Label label84;

	private Label label85;

	private Label label74;

	private Label label75;

	private Label label76;

	private Label label77;

	private Label label61;

	private Label label73;

	private Label label63;

	private Label label64;

	public TextBox tB_F13;

	public TextBox tB_F12;

	public TextBox tB_F11;

	public TextBox tB_F9;

	public TextBox tB_F10;

	public TextBox tB_F8;

	public TextBox tB_F7;

	public TextBox tB_F5;

	public TextBox tB_F6;

	public Panel panel5;

	public RadioButton radioButtonHeat;

	public RadioButton radioButtonCool;

	private BorderedPanel borderedPanel11;

	public TextBox tb_IduDcCur;

	public TextBox tB_TempRoom;

	private Label label72;

	private Label label19;

	public TextBox tb_DcVol;

	public TextBox tB_SysMode;

	private Label label71;

	private Label label18;

	public TextBox tb_IduIPM;

	private Label label17;

	private Label label70;

	private Label label14;

	private Label label35;

	private Label label13;

	public TextBox tB_IDUError;

	public TextBox tB_InfanSpeedLevel;

	private Label label15;

	public TextBox tB_TempSet;

	public TextBox tB_InfanSpeed;

	public TextBox tB_TempInCoil;

	private Label label12;

	public TextBox tB_ProductType;

	private HelpProvider helpProvider1;

	private BorderedPanel borderedPanel12;

	public TextBox tB_Platform;

	private Label label53;

	public TextBox tB_ExvOpen;

	public TextBox tB_NtcTemp;

	public TextBox tB_OutfanSpeed;

	private Label label54;

	private Label label55;

	public TextBox tB_tFanIPM;

	private Label label56;

	public TextBox tB_ACcurrent;

	private Label label58;

	public TextBox tB_ACVoltage;

	private Label label59;

	private Label label60;

	public TextBox tB_DiverErrorCode;

	public TextBox tB_CompTime;

	private Label label62;

	public TextBox tB_CompCurrent;

	private Label label65;

	public TextBox tB_DCbus;

	private Label label66;

	private Label label67;

	private Label label68;

	public TextBox tB_TempOutSuctionGas;

	public TextBox tB_TempVent;

	public TextBox tB_TempOutCoil;

	public TextBox tB_TempdiffArea;

	public TextBox tB_TempOutSide;

	private Label label69;

	private Label label78;

	private Label label79;

	private Label label80;

	private BorderedPanel borderedPanel14;

	public TextBox tb_IduSwData;

	private Label label1;

	private Label label2;

	public TextBox tb_IduSwVer;

	private Label Software_Ver;

	public TextBox tb_IduEeCheckSum;

	private Label EE_Checksum;

	public TextBox tb_IduEeVer;

	private Label EE_Ver;

	public TextBox tB_IduSwCheckSum;

	private Label label6;

	public TextBox tb_OduSwData;

	private Label label7;

	public TextBox tb_OduSwVer;

	public TextBox Tb_OduEeCheckSum;

	public TextBox tb_OduEeVer;

	public TextBox tB_OduSwCheckSum;

	public TextBox tb_IduSubCheckSum;

	private Label label52;

	public TextBox tb_OduSubCheckSum;

	private BorderedPanel borderedPanel16;

	private BorderedPanel borderedPanel15;

	private GradientTextBox gradientTextBox2;

	private Label label3;

	public TextBox tb_IDUFanDiverErrorCode;

	private Label label4;

	private Label label5;

	private TextBox textBox25;

	private TextBox textBox26;

	private TextBox textBox27;

	private TextBox textBox28;

	private TextBox textBox29;

	private TextBox textBox24;

	private GradientTextBox gradientTextBox1;

	public Label label_User1;

	public Label label_User5;

	public Label label_User2;

	public Label label_User6;

	public Label label_User3;

	private TextBox tb_User1;

	private TextBox tb_User5;

	private TextBox tb_User2;

	private TextBox tb_User6;

	private TextBox tb_User3;

	private TextBox textBox17;

	private TextBox textBox16;

	public Label label_User7;

	private TextBox tb_User7;

	public Label label_User8;

	private TextBox tb_User8;

	public Label label_User4;

	private TextBox tb_User4;

	private BorderedPanel borderedPanel8;

	private Label label22;

	public Button bT_IDUFanFlag;

	public Button bT_IDUFanFault;

	private Label label23;

	public Button bT_ODUFanFault;

	private Label label27;

	public Monitor()
	{
		InitializeComponent();
		ApplyDynamicLayout();
		string reportPath = Settings.Default.ReportPath;
		reportPath += "\\User_Label_Text_Seeting.txt";
		if (!File.Exists(reportPath))
		{
			using (FileStream fileStream = File.Create(reportPath))
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine("User1:User1");
				streamWriter.WriteLine("User2:User2");
				streamWriter.WriteLine("User3:User3");
				streamWriter.WriteLine("User4:User4");
				streamWriter.WriteLine("User5:User5");
				streamWriter.WriteLine("User6:User6");
				streamWriter.WriteLine("User7:User7");
				streamWriter.WriteLine("User8:User8");
				streamWriter.WriteLine("User9:User9");
				streamWriter.WriteLine("User10:User10");
				streamWriter.WriteLine("User11:User11");
				streamWriter.WriteLine("User12:User12");
				streamWriter.WriteLine("User13:User13");
				streamWriter.WriteLine("User14:User14");
				streamWriter.WriteLine("User15:User15");
				streamWriter.WriteLine("User16:User16");
				streamWriter.Close();
				fileStream.Close();
				return;
			}
		}
		string[] array = File.ReadAllText(reportPath).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		((Control)label_User1).Text = "User1";
		if (array.Length != 0)
		{
			string text = array.FirstOrDefault((string l) => l.StartsWith("User1:"));
			if (text != null)
			{
				string[] array2 = text.Split(new char[1] { ':' });
				if (array2.Length > 1 && array2[1] != "")
				{
					((Control)label_User1).Text = array2[1];
				}
			}
		}
		((Control)label_User2).Text = "User2";
		if (array.Length != 0)
		{
			string text2 = array.FirstOrDefault((string l) => l.StartsWith("User2:"));
			if (text2 != null)
			{
				string[] array3 = text2.Split(new char[1] { ':' });
				if (array3.Length > 1 && array3[1] != "")
				{
					((Control)label_User2).Text = array3[1];
				}
			}
		}
		((Control)label_User3).Text = "User3";
		if (array.Length != 0)
		{
			string text3 = array.FirstOrDefault((string l) => l.StartsWith("User3:"));
			if (text3 != null)
			{
				string[] array4 = text3.Split(new char[1] { ':' });
				if (array4.Length > 1 && array4[1] != "")
				{
					((Control)label_User3).Text = array4[1];
				}
			}
		}
		((Control)label_User4).Text = "User4";
		if (array.Length != 0)
		{
			string text4 = array.FirstOrDefault((string l) => l.StartsWith("User4:"));
			if (text4 != null)
			{
				string[] array5 = text4.Split(new char[1] { ':' });
				if (array5.Length > 1 && array5[1] != "")
				{
					((Control)label_User4).Text = array5[1];
				}
			}
		}
		((Control)label_User5).Text = "User5";
		if (array.Length != 0)
		{
			string text5 = array.FirstOrDefault((string l) => l.StartsWith("User5:"));
			if (text5 != null)
			{
				string[] array6 = text5.Split(new char[1] { ':' });
				if (array6.Length > 1 && array6[1] != "")
				{
					((Control)label_User5).Text = array6[1];
				}
			}
		}
		((Control)label_User6).Text = "User6";
		if (array.Length != 0)
		{
			string text6 = array.FirstOrDefault((string l) => l.StartsWith("User6:"));
			if (text6 != null)
			{
				string[] array7 = text6.Split(new char[1] { ':' });
				if (array7.Length > 1 && array7[1] != "")
				{
					((Control)label_User6).Text = array7[1];
				}
			}
		}
		((Control)label_User7).Text = "User7";
		if (array.Length != 0)
		{
			string text7 = array.FirstOrDefault((string l) => l.StartsWith("User7:"));
			if (text7 != null)
			{
				string[] array8 = text7.Split(new char[1] { ':' });
				if (array8.Length > 1 && array8[1] != "")
				{
					((Control)label_User7).Text = array8[1];
				}
			}
		}
		((Control)label_User8).Text = "User8";
		if (array.Length == 0)
		{
			return;
		}
		string text8 = array.FirstOrDefault((string l) => l.StartsWith("User8:"));
		if (text8 != null)
		{
			string[] array9 = text8.Split(new char[1] { ':' });
			if (array9.Length > 1 && array9[1] != "")
			{
				((Control)label_User8).Text = array9[1];
			}
		}
	}

	private void Monitor_Load(object sender, EventArgs e)
	{
		((ScrollableControl)borderedPanel14).AutoScroll = true;
		((ScrollableControl)borderedPanel14).AutoScrollMinSize = new Size(0, 175);
		((ScrollProperties)((ScrollableControl)borderedPanel14).HorizontalScroll).Enabled = false;
		((ScrollProperties)((ScrollableControl)borderedPanel14).HorizontalScroll).Visible = false;
	}

	private void Monitor_Resize(object sender, EventArgs e)
	{
		ApplyDynamicLayout();
	}

	private void ApplyDynamicLayout()
	{
		if (_panel1DesignHeight == 0)
		{
			_panel1DesignHeight = ((Control)borderedPanel1).Height;
			_panel5DesignHeight = ((Control)borderedPanel5).Height;
			_panel16DesignHeight = ((Control)borderedPanel16).Height;
			_panel15DesignHeight = ((Control)borderedPanel15).Height;
		}
		((Control)borderedPanel8).Visible = false;
		int num = ((Control)borderedPanel8).Bottom - ((Control)borderedPanel1).Top - 3;
		int num2 = (int)((double)num * (2.0 / 3.0));
		int height = num - num2;
		((Control)borderedPanel1).Height = num2;
		((Control)borderedPanel5).Top = ((Control)borderedPanel1).Bottom + 3;
		((Control)borderedPanel5).Height = height;
		((Control)borderedPanel16).Height = ((Control)borderedPanel1).Height - ((Control)borderedPanel16).Top - 3;
		((Control)borderedPanel15).Height = ((Control)borderedPanel5).Height - ((Control)borderedPanel15).Top - 3;
		ScaleChildrenY((Control)(object)borderedPanel16, _panel16DesignHeight, ((Control)borderedPanel16).Height);
		ScaleChildrenY((Control)(object)borderedPanel15, _panel15DesignHeight, ((Control)borderedPanel15).Height);
	}

	private void ScaleChildrenY(Control panel, int originalHeight, int newHeight)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		if (originalHeight <= 0 || originalHeight == newHeight)
		{
			return;
		}
		foreach (Control item in (ArrangedElementCollection)panel.Controls)
		{
			Control val = item;
			if (!_originalTopMap.ContainsKey(val))
			{
				_originalTopMap[val] = val.Top;
			}
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (Control item2 in (ArrangedElementCollection)panel.Controls)
		{
			Control val2 = item2;
			int num3 = _originalTopMap[val2];
			int num4 = num3 + val2.Height;
			if (num3 < num)
			{
				num = num3;
			}
			if (num4 > num2)
			{
				num2 = num4;
			}
		}
		int num5 = num2 - num;
		if (num5 <= 0)
		{
			return;
		}
		int num6 = newHeight - 5 - num;
		if (num6 <= 0)
		{
			return;
		}
		double num7 = (double)num6 / (double)num5;
		foreach (Control item3 in (ArrangedElementCollection)panel.Controls)
		{
			Control val3 = item3;
			int num8 = _originalTopMap[val3];
			val3.Top = num + (int)((double)(num8 - num) * num7);
		}
	}

	public void Set_Colour(string colour)
	{
		colour = colour.Replace(" ", "");
		switch (colour)
		{
		case "Yellow":
			color = Color.FromArgb(244, 234, 42);
			break;
		case "Green":
			color = Color.LightSeaGreen;
			break;
		case "Blue":
			color = Color.FromArgb(12, 179, 241);
			break;
		case "Red":
			color = Color.Red;
			break;
		case "Pink":
			color = Color.Pink;
			break;
		case "Purple":
			color = Color.BlueViolet;
			break;
		}
		gradientTextBox8.GradientColor1 = color;
		gradientTextBox5.GradientColor1 = color;
		gradientTextBox4.GradientColor1 = color;
		gradientTextBox3.GradientColor1 = color;
		gradientTextBox1.GradientColor1 = color;
		gradientTextBox7.GradientColor1 = color;
		gradientTextBox6.GradientColor1 = color;
		borderedPanel1.BorderColor = color;
		borderedPanel2.BorderColor = color;
		borderedPanel3.BorderColor = color;
		borderedPanel5.BorderColor = color;
		borderedPanel6.BorderColor = color;
		borderedPanel7.BorderColor = color;
		borderedPanel8.BorderColor = color;
	}

	private void WriteStrSettingInfo()
	{
		FileStream fileStream = new FileStream(Settings.Default.ReportPath + "\\User_Label_Text_Seeting.txt", FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine("User1:" + ((Control)label_User1).Text);
		streamWriter.WriteLine("User2:" + ((Control)label_User2).Text);
		streamWriter.WriteLine("User3:" + ((Control)label_User3).Text);
		streamWriter.WriteLine("User4:" + ((Control)label_User4).Text);
		streamWriter.WriteLine("User5:" + ((Control)label_User5).Text);
		streamWriter.WriteLine("User6:" + ((Control)label_User6).Text);
		streamWriter.WriteLine("User7:" + ((Control)label_User7).Text);
		streamWriter.WriteLine("User8:" + ((Control)label_User8).Text);
		streamWriter.Close();
		fileStream.Close();
	}

	private void label_User1_Click(object sender, EventArgs e)
	{
		((Control)tb_User1).Text = ((Control)label_User1).Text;
		((Control)tb_User1).Visible = true;
		((Control)label_User1).Visible = false;
		((Control)tb_User1).Focus();
	}

	private void tb_User1_Leave(object sender, EventArgs e)
	{
		((Control)label_User1).Text = ((Control)tb_User1).Text;
		((Control)tb_User1).Visible = false;
		((Control)label_User1).Visible = true;
		label_User1.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User5_Click(object sender, EventArgs e)
	{
		((Control)tb_User5).Text = ((Control)label_User5).Text;
		((Control)tb_User5).Visible = true;
		((Control)label_User5).Visible = false;
		((Control)tb_User5).Focus();
	}

	private void tb_User5_Leave(object sender, EventArgs e)
	{
		((Control)label_User5).Text = ((Control)tb_User5).Text;
		((Control)tb_User5).Visible = false;
		((Control)label_User5).Visible = true;
		label_User5.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User2_Click(object sender, EventArgs e)
	{
		((Control)tb_User2).Text = ((Control)label_User2).Text;
		((Control)tb_User2).Visible = true;
		((Control)label_User2).Visible = false;
		((Control)tb_User2).Focus();
	}

	private void tb_User2_Leave(object sender, EventArgs e)
	{
		((Control)label_User2).Text = ((Control)tb_User2).Text;
		((Control)tb_User2).Visible = false;
		((Control)label_User2).Visible = true;
		label_User2.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User6_Click(object sender, EventArgs e)
	{
		((Control)tb_User6).Text = ((Control)label_User6).Text;
		((Control)tb_User6).Visible = true;
		((Control)label_User6).Visible = false;
		((Control)tb_User6).Focus();
	}

	private void tb_User6_Leave(object sender, EventArgs e)
	{
		((Control)label_User6).Text = ((Control)tb_User6).Text;
		((Control)tb_User6).Visible = false;
		((Control)label_User6).Visible = true;
		label_User6.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User3_Click(object sender, EventArgs e)
	{
		((Control)tb_User3).Text = ((Control)label_User3).Text;
		((Control)tb_User3).Visible = true;
		((Control)label_User3).Visible = false;
		((Control)tb_User3).Focus();
	}

	private void tb_User3_Leave(object sender, EventArgs e)
	{
		((Control)label_User3).Text = ((Control)tb_User3).Text;
		((Control)tb_User3).Visible = false;
		((Control)label_User3).Visible = true;
		label_User3.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User7_Click(object sender, EventArgs e)
	{
		((Control)tb_User7).Text = ((Control)label_User7).Text;
		((Control)tb_User7).Visible = true;
		((Control)label_User7).Visible = false;
		((Control)tb_User7).Focus();
	}

	private void tb_User7_Leave(object sender, EventArgs e)
	{
		((Control)label_User7).Text = ((Control)tb_User7).Text;
		((Control)tb_User7).Visible = false;
		((Control)label_User7).Visible = true;
		label_User7.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User4_Click(object sender, EventArgs e)
	{
		((Control)tb_User4).Text = ((Control)label_User4).Text;
		((Control)tb_User4).Visible = true;
		((Control)label_User4).Visible = false;
		((Control)tb_User4).Focus();
	}

	private void tb_User4_Leave(object sender, EventArgs e)
	{
		((Control)label_User4).Text = ((Control)tb_User4).Text;
		((Control)tb_User4).Visible = false;
		((Control)label_User4).Visible = true;
		label_User4.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void label_User8_Click(object sender, EventArgs e)
	{
		((Control)tb_User8).Text = ((Control)label_User8).Text;
		((Control)tb_User8).Visible = true;
		((Control)label_User8).Visible = false;
		((Control)tb_User8).Focus();
	}

	private void tb_User8_Leave(object sender, EventArgs e)
	{
		((Control)label_User8).Text = ((Control)tb_User8).Text;
		((Control)tb_User8).Visible = false;
		((Control)label_User8).Visible = true;
		label_User8.TextAlign = (ContentAlignment)64;
		WriteStrSettingInfo();
	}

	private void gradientTextBox2_TextChanged(object sender, EventArgs e)
	{
	}

	private void EE_Checksum_Click(object sender, EventArgs e)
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
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected O, but got Unknown
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected O, but got Unknown
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Expected O, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected O, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected O, but got Unknown
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected O, but got Unknown
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Expected O, but got Unknown
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Expected O, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected O, but got Unknown
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected O, but got Unknown
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Expected O, but got Unknown
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected O, but got Unknown
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Expected O, but got Unknown
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected O, but got Unknown
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected O, but got Unknown
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected O, but got Unknown
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected O, but got Unknown
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Expected O, but got Unknown
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Expected O, but got Unknown
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Expected O, but got Unknown
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Expected O, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected O, but got Unknown
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Expected O, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected O, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Expected O, but got Unknown
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected O, but got Unknown
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Expected O, but got Unknown
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Expected O, but got Unknown
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Expected O, but got Unknown
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Expected O, but got Unknown
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Expected O, but got Unknown
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Expected O, but got Unknown
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected O, but got Unknown
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Expected O, but got Unknown
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Expected O, but got Unknown
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Expected O, but got Unknown
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Expected O, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Expected O, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Expected O, but got Unknown
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected O, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Expected O, but got Unknown
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Expected O, but got Unknown
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Expected O, but got Unknown
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Expected O, but got Unknown
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Expected O, but got Unknown
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Expected O, but got Unknown
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Expected O, but got Unknown
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Expected O, but got Unknown
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Expected O, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Expected O, but got Unknown
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Expected O, but got Unknown
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Expected O, but got Unknown
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Expected O, but got Unknown
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Expected O, but got Unknown
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Expected O, but got Unknown
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Expected O, but got Unknown
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Expected O, but got Unknown
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Expected O, but got Unknown
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Expected O, but got Unknown
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Expected O, but got Unknown
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Expected O, but got Unknown
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Expected O, but got Unknown
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Expected O, but got Unknown
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Expected O, but got Unknown
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Expected O, but got Unknown
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Expected O, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Expected O, but got Unknown
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Expected O, but got Unknown
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Expected O, but got Unknown
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Expected O, but got Unknown
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Expected O, but got Unknown
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Expected O, but got Unknown
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Expected O, but got Unknown
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Expected O, but got Unknown
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Expected O, but got Unknown
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Expected O, but got Unknown
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Expected O, but got Unknown
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Expected O, but got Unknown
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Expected O, but got Unknown
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Expected O, but got Unknown
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Expected O, but got Unknown
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Expected O, but got Unknown
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Expected O, but got Unknown
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Expected O, but got Unknown
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Expected O, but got Unknown
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Expected O, but got Unknown
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Expected O, but got Unknown
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Expected O, but got Unknown
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Expected O, but got Unknown
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Expected O, but got Unknown
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Expected O, but got Unknown
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08da: Expected O, but got Unknown
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Expected O, but got Unknown
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Expected O, but got Unknown
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Expected O, but got Unknown
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Expected O, but got Unknown
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Expected O, but got Unknown
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Expected O, but got Unknown
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Expected O, but got Unknown
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Expected O, but got Unknown
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Expected O, but got Unknown
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Expected O, but got Unknown
		//IL_106d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Expected O, but got Unknown
		//IL_10e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ed: Expected O, but got Unknown
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Expected O, but got Unknown
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_1208: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Expected O, but got Unknown
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1300: Expected O, but got Unknown
		//IL_137c: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fb: Expected O, but got Unknown
		//IL_147a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Expected O, but got Unknown
		//IL_15d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Expected O, but got Unknown
		//IL_16c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d1: Expected O, but got Unknown
		//IL_17b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bf: Expected O, but got Unknown
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bd: Expected O, but got Unknown
		//IL_193a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1944: Expected O, but got Unknown
		//IL_19cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a46: Expected O, but got Unknown
		//IL_1ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bcb: Expected O, but got Unknown
		//IL_1be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7c: Expected O, but got Unknown
		//IL_1c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d87: Expected O, but got Unknown
		//IL_1e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e82: Expected O, but got Unknown
		//IL_1f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5f: Expected O, but got Unknown
		//IL_1f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2051: Unknown result type (might be due to invalid IL or missing references)
		//IL_205b: Expected O, but got Unknown
		//IL_207f: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_215d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2167: Expected O, but got Unknown
		//IL_218b: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Expected O, but got Unknown
		//IL_221f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2286: Unknown result type (might be due to invalid IL or missing references)
		//IL_2290: Expected O, but got Unknown
		//IL_22b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_237e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2388: Expected O, but got Unknown
		//IL_23ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_2420: Unknown result type (might be due to invalid IL or missing references)
		//IL_2487: Unknown result type (might be due to invalid IL or missing references)
		//IL_2491: Expected O, but got Unknown
		//IL_24b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2583: Unknown result type (might be due to invalid IL or missing references)
		//IL_258d: Expected O, but got Unknown
		//IL_25b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2634: Unknown result type (might be due to invalid IL or missing references)
		//IL_269b: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a5: Expected O, but got Unknown
		//IL_26c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2794: Unknown result type (might be due to invalid IL or missing references)
		//IL_279e: Expected O, but got Unknown
		//IL_27c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2890: Unknown result type (might be due to invalid IL or missing references)
		//IL_289a: Expected O, but got Unknown
		//IL_28be: Unknown result type (might be due to invalid IL or missing references)
		//IL_298c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2996: Expected O, but got Unknown
		//IL_29ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a9e: Expected O, but got Unknown
		//IL_2abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba6: Expected O, but got Unknown
		//IL_2bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f88: Expected O, but got Unknown
		//IL_3314: Unknown result type (might be due to invalid IL or missing references)
		//IL_331e: Expected O, but got Unknown
		//IL_33f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3593: Unknown result type (might be due to invalid IL or missing references)
		//IL_365b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3918: Unknown result type (might be due to invalid IL or missing references)
		//IL_3922: Expected O, but got Unknown
		//IL_3999: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a3: Expected O, but got Unknown
		//IL_3a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a16: Expected O, but got Unknown
		//IL_3a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b33: Expected O, but got Unknown
		//IL_3cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd0: Expected O, but got Unknown
		//IL_3d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_3de4: Expected O, but got Unknown
		//IL_401e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4028: Expected O, but got Unknown
		//IL_4083: Unknown result type (might be due to invalid IL or missing references)
		//IL_408d: Expected O, but got Unknown
		//IL_40ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_4182: Unknown result type (might be due to invalid IL or missing references)
		//IL_41fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4259: Unknown result type (might be due to invalid IL or missing references)
		//IL_4263: Expected O, but got Unknown
		//IL_4281: Unknown result type (might be due to invalid IL or missing references)
		//IL_42dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_42e6: Expected O, but got Unknown
		//IL_4304: Unknown result type (might be due to invalid IL or missing references)
		//IL_4377: Unknown result type (might be due to invalid IL or missing references)
		//IL_43d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_43e0: Expected O, but got Unknown
		//IL_4462: Unknown result type (might be due to invalid IL or missing references)
		//IL_446c: Expected O, but got Unknown
		//IL_47e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f3: Expected O, but got Unknown
		//IL_485c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4866: Expected O, but got Unknown
		//IL_48d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e3: Expected O, but got Unknown
		//IL_49b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_49c3: Expected O, but got Unknown
		//IL_4a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a40: Expected O, but got Unknown
		//IL_4b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b7c: Expected O, but got Unknown
		//IL_4d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d19: Expected O, but got Unknown
		//IL_4ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_4eb7: Expected O, but got Unknown
		//IL_4f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f37: Expected O, but got Unknown
		//IL_5067: Unknown result type (might be due to invalid IL or missing references)
		//IL_5071: Expected O, but got Unknown
		//IL_50e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_50f2: Expected O, but got Unknown
		//IL_51d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_51e2: Expected O, but got Unknown
		//IL_53db: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e5: Expected O, but got Unknown
		//IL_597f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5989: Expected O, but got Unknown
		//IL_5a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_5afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ccd: Expected O, but got Unknown
		//IL_5cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_6112: Unknown result type (might be due to invalid IL or missing references)
		//IL_6196: Unknown result type (might be due to invalid IL or missing references)
		//IL_6288: Unknown result type (might be due to invalid IL or missing references)
		//IL_630c: Unknown result type (might be due to invalid IL or missing references)
		//IL_645b: Unknown result type (might be due to invalid IL or missing references)
		//IL_64e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_6631: Unknown result type (might be due to invalid IL or missing references)
		//IL_66b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6725: Unknown result type (might be due to invalid IL or missing references)
		//IL_672f: Expected O, but got Unknown
		//IL_6760: Unknown result type (might be due to invalid IL or missing references)
		//IL_68b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_69a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b02: Expected O, but got Unknown
		//IL_6b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c2c: Expected O, but got Unknown
		//IL_6c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_6db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7013: Unknown result type (might be due to invalid IL or missing references)
		//IL_70f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_70fd: Expected O, but got Unknown
		//IL_71e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_71eb: Expected O, but got Unknown
		//IL_72c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_72ce: Expected O, but got Unknown
		//IL_72ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_7356: Unknown result type (might be due to invalid IL or missing references)
		//IL_7360: Expected O, but got Unknown
		//IL_7381: Unknown result type (might be due to invalid IL or missing references)
		//IL_73e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_73f2: Expected O, but got Unknown
		//IL_7410: Unknown result type (might be due to invalid IL or missing references)
		//IL_7477: Unknown result type (might be due to invalid IL or missing references)
		//IL_7481: Expected O, but got Unknown
		//IL_749f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7506: Unknown result type (might be due to invalid IL or missing references)
		//IL_7510: Expected O, but got Unknown
		//IL_7531: Unknown result type (might be due to invalid IL or missing references)
		//IL_7598: Unknown result type (might be due to invalid IL or missing references)
		//IL_75a2: Expected O, but got Unknown
		//IL_75c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7655: Unknown result type (might be due to invalid IL or missing references)
		//IL_765f: Expected O, but got Unknown
		//IL_773b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7745: Expected O, but got Unknown
		//IL_77d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_77de: Expected O, but got Unknown
		//IL_786d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7877: Expected O, but got Unknown
		//IL_7906: Unknown result type (might be due to invalid IL or missing references)
		//IL_7910: Expected O, but got Unknown
		//IL_799f: Unknown result type (might be due to invalid IL or missing references)
		//IL_79a9: Expected O, but got Unknown
		//IL_7a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a52: Expected O, but got Unknown
		//IL_7b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b1d: Expected O, but got Unknown
		//IL_7bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_7be8: Expected O, but got Unknown
		//IL_7ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cb3: Expected O, but got Unknown
		//IL_7d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d7e: Expected O, but got Unknown
		//IL_7e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e37: Expected O, but got Unknown
		//IL_7e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ec9: Expected O, but got Unknown
		//IL_7ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f5a: Expected O, but got Unknown
		//IL_7ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_8003: Expected O, but got Unknown
		//IL_80b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_80be: Expected O, but got Unknown
		//IL_815d: Unknown result type (might be due to invalid IL or missing references)
		//IL_8167: Expected O, but got Unknown
		//IL_8218: Unknown result type (might be due to invalid IL or missing references)
		//IL_8222: Expected O, but got Unknown
		//IL_82aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_82b4: Expected O, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Monitor));
		notifyIcon1 = new NotifyIcon(components);
		pictureBox_Led = new PictureBox();
		backgroundWorker1 = new BackgroundWorker();
		helpProvider1 = new HelpProvider();
		borderedPanel7 = new BorderedPanel();
		borderedPanel12 = new BorderedPanel();
		label81 = new Label();
		tB_Platform = new TextBox();
		label82 = new Label();
		label53 = new Label();
		label83 = new Label();
		tB_ExvOpen = new TextBox();
		label84 = new Label();
		tB_NtcTemp = new TextBox();
		label85 = new Label();
		tB_OutfanSpeed = new TextBox();
		label74 = new Label();
		label54 = new Label();
		label75 = new Label();
		label55 = new Label();
		label76 = new Label();
		tB_tFanIPM = new TextBox();
		label77 = new Label();
		label61 = new Label();
		label56 = new Label();
		label73 = new Label();
		tB_ACcurrent = new TextBox();
		panel5 = new Panel();
		radioButtonHeat = new RadioButton();
		radioButtonCool = new RadioButton();
		label58 = new Label();
		label63 = new Label();
		tB_ACVoltage = new TextBox();
		label64 = new Label();
		label59 = new Label();
		tB_F13 = new TextBox();
		label60 = new Label();
		tB_F12 = new TextBox();
		tB_DiverErrorCode = new TextBox();
		tB_F11 = new TextBox();
		tB_CompTime = new TextBox();
		tB_F9 = new TextBox();
		label62 = new Label();
		tB_F10 = new TextBox();
		tB_CompCurrent = new TextBox();
		tB_F8 = new TextBox();
		label65 = new Label();
		tB_F7 = new TextBox();
		tB_DCbus = new TextBox();
		tB_F5 = new TextBox();
		label66 = new Label();
		tB_F6 = new TextBox();
		label67 = new Label();
		tB_F4 = new TextBox();
		label68 = new Label();
		tB_F3 = new TextBox();
		tB_TempOutSuctionGas = new TextBox();
		tB_F1 = new TextBox();
		tB_TempVent = new TextBox();
		tB_F2 = new TextBox();
		tB_TempOutCoil = new TextBox();
		tB_TempdiffArea = new TextBox();
		tB_TempOutSide = new TextBox();
		label69 = new Label();
		label78 = new Label();
		label79 = new Label();
		label80 = new Label();
		gradientTextBox7 = new GradientTextBox();
		borderedPanel6 = new BorderedPanel();
		borderedPanel11 = new BorderedPanel();
		label3 = new Label();
		tb_IDUFanDiverErrorCode = new TextBox();
		tb_IduDcCur = new TextBox();
		tB_TempRoom = new TextBox();
		label72 = new Label();
		label19 = new Label();
		tb_DcVol = new TextBox();
		tB_SysMode = new TextBox();
		label71 = new Label();
		label18 = new Label();
		tb_IduIPM = new TextBox();
		label17 = new Label();
		label70 = new Label();
		label14 = new Label();
		label35 = new Label();
		label13 = new Label();
		tB_IDUError = new TextBox();
		tB_InfanSpeedLevel = new TextBox();
		label15 = new Label();
		tB_TempSet = new TextBox();
		tB_InfanSpeed = new TextBox();
		tB_TempInCoil = new TextBox();
		label12 = new Label();
		tB_ProductType = new TextBox();
		gradientTextBox6 = new GradientTextBox();
		borderedPanel5 = new BorderedPanel();
		borderedPanel15 = new BorderedPanel();
		tB_IDUFanType = new TextBox();
		label38 = new Label();
		label8 = new Label();
		label10 = new Label();
		tB_ODUFanType = new TextBox();
		tB_CompType = new TextBox();
		label9 = new Label();
		tB_Product = new TextBox();
		gradientTextBox3 = new GradientTextBox();
		borderedPanel3 = new BorderedPanel();
		borderedPanel14 = new BorderedPanel();
		label4 = new Label();
		label5 = new Label();
		tb_OduSubCheckSum = new TextBox();
		label2 = new Label();
		label52 = new Label();
		tb_IduSwData = new TextBox();
		tb_IduSubCheckSum = new TextBox();
		label1 = new Label();
		tB_OduSwCheckSum = new TextBox();
		tb_IduSwVer = new TextBox();
		tb_OduEeVer = new TextBox();
		Software_Ver = new Label();
		Tb_OduEeCheckSum = new TextBox();
		tb_IduEeCheckSum = new TextBox();
		tb_OduSwVer = new TextBox();
		EE_Checksum = new Label();
		label7 = new Label();
		tb_IduEeVer = new TextBox();
		tb_OduSwData = new TextBox();
		EE_Ver = new Label();
		label6 = new Label();
		tB_IduSwCheckSum = new TextBox();
		gradientTextBox5 = new GradientTextBox();
		borderedPanel2 = new BorderedPanel();
		MainBox = new TextBox();
		gradientTextBox8 = new GradientTextBox();
		borderedPanel1 = new BorderedPanel();
		borderedPanel16 = new BorderedPanel();
		bT_ODUFanFault = new Button();
		label27 = new Label();
		bT_IDUFanFault = new Button();
		label23 = new Label();
		label22 = new Label();
		bT_IDUFanFlag = new Button();
		labelDown = new Label();
		label40 = new Label();
		label49 = new Label();
		label24 = new Label();
		label20 = new Label();
		label29 = new Label();
		bT_DownFreq = new Button();
		label48 = new Label();
		label21 = new Label();
		bn_IndoorFault = new Button();
		label11 = new Label();
		label41 = new Label();
		bT_Limited = new Button();
		bn_StopForever = new Button();
		lb_DownFreq = new Label();
		label57 = new Label();
		bT_Protect = new Button();
		bn_ECO = new Button();
		textFreqSet = new TextBox();
		label42 = new Label();
		bT_Fault = new Button();
		bn_PFC = new Button();
		labelL = new Label();
		lB_PFC = new Label();
		label30 = new Label();
		bT_RecyForn = new Button();
		textFreqReal = new TextBox();
		bT_ReOile = new Button();
		textFreqGoal = new TextBox();
		bT_Doforst = new Button();
		labelP = new Label();
		bT_AuxHeat = new Button();
		labelE = new Label();
		label28 = new Label();
		label16 = new Label();
		bT_TestRun = new Button();
		label25 = new Label();
		label31 = new Label();
		bT_Comp = new Button();
		bT_4Way = new Button();
		bT_OutFan = new Button();
		label26 = new Label();
		gradientTextBox4 = new GradientTextBox();
		gradientTextBox2 = new GradientTextBox();
		textBox25 = new TextBox();
		textBox26 = new TextBox();
		textBox27 = new TextBox();
		textBox28 = new TextBox();
		textBox29 = new TextBox();
		textBox24 = new TextBox();
		gradientTextBox1 = new GradientTextBox();
		label_User1 = new Label();
		label_User5 = new Label();
		label_User2 = new Label();
		label_User6 = new Label();
		label_User3 = new Label();
		tb_User1 = new TextBox();
		tb_User5 = new TextBox();
		tb_User2 = new TextBox();
		tb_User6 = new TextBox();
		tb_User3 = new TextBox();
		textBox17 = new TextBox();
		textBox16 = new TextBox();
		label_User7 = new Label();
		tb_User7 = new TextBox();
		label_User8 = new Label();
		tb_User8 = new TextBox();
		label_User4 = new Label();
		tb_User4 = new TextBox();
		borderedPanel8 = new BorderedPanel();
		((ISupportInitialize)pictureBox_Led).BeginInit();
		((Control)borderedPanel7).SuspendLayout();
		((Control)borderedPanel12).SuspendLayout();
		((Control)panel5).SuspendLayout();
		((Control)borderedPanel6).SuspendLayout();
		((Control)borderedPanel11).SuspendLayout();
		((Control)borderedPanel5).SuspendLayout();
		((Control)borderedPanel15).SuspendLayout();
		((Control)borderedPanel3).SuspendLayout();
		((Control)borderedPanel14).SuspendLayout();
		((Control)borderedPanel2).SuspendLayout();
		((Control)borderedPanel1).SuspendLayout();
		((Control)borderedPanel16).SuspendLayout();
		((Control)borderedPanel8).SuspendLayout();
		((Control)this).SuspendLayout();
		notifyIcon1.Text = "notifyIcon1";
		notifyIcon1.Visible = true;
		pictureBox_Led.Image = (Image)componentResourceManager.GetObject("pictureBox_Led.Image");
		pictureBox_Led.InitialImage = (Image)componentResourceManager.GetObject("pictureBox_Led.InitialImage");
		((Control)pictureBox_Led).Location = new Point(-15, 652);
		((Control)pictureBox_Led).Name = "pictureBox_Led";
		((Control)pictureBox_Led).Size = new Size(16, 16);
		pictureBox_Led.TabIndex = 199;
		pictureBox_Led.TabStop = false;
		borderedPanel7.BorderColor = Color.Black;
		borderedPanel7.BorderWidth = 2;
		((Control)borderedPanel7).Controls.Add((Control)(object)borderedPanel12);
		((Control)borderedPanel7).Controls.Add((Control)(object)gradientTextBox7);
		((Control)borderedPanel7).Location = new Point(1, 435);
		((Control)borderedPanel7).Name = "borderedPanel7";
		((Control)borderedPanel7).Size = new Size(577, 205);
		((Control)borderedPanel7).TabIndex = 206;
		((Control)borderedPanel12).BackColor = Color.OldLace;
		borderedPanel12.BorderColor = Color.Black;
		borderedPanel12.BorderWidth = 1;
		((Control)borderedPanel12).Controls.Add((Control)(object)label81);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_Platform);
		((Control)borderedPanel12).Controls.Add((Control)(object)label82);
		((Control)borderedPanel12).Controls.Add((Control)(object)label53);
		((Control)borderedPanel12).Controls.Add((Control)(object)label83);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_ExvOpen);
		((Control)borderedPanel12).Controls.Add((Control)(object)label84);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_NtcTemp);
		((Control)borderedPanel12).Controls.Add((Control)(object)label85);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_OutfanSpeed);
		((Control)borderedPanel12).Controls.Add((Control)(object)label74);
		((Control)borderedPanel12).Controls.Add((Control)(object)label54);
		((Control)borderedPanel12).Controls.Add((Control)(object)label75);
		((Control)borderedPanel12).Controls.Add((Control)(object)label55);
		((Control)borderedPanel12).Controls.Add((Control)(object)label76);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_tFanIPM);
		((Control)borderedPanel12).Controls.Add((Control)(object)label77);
		((Control)borderedPanel12).Controls.Add((Control)(object)label61);
		((Control)borderedPanel12).Controls.Add((Control)(object)label56);
		((Control)borderedPanel12).Controls.Add((Control)(object)label73);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_ACcurrent);
		((Control)borderedPanel12).Controls.Add((Control)(object)panel5);
		((Control)borderedPanel12).Controls.Add((Control)(object)label58);
		((Control)borderedPanel12).Controls.Add((Control)(object)label63);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_ACVoltage);
		((Control)borderedPanel12).Controls.Add((Control)(object)label64);
		((Control)borderedPanel12).Controls.Add((Control)(object)label59);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F13);
		((Control)borderedPanel12).Controls.Add((Control)(object)label60);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F12);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_DiverErrorCode);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F11);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_CompTime);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F9);
		((Control)borderedPanel12).Controls.Add((Control)(object)label62);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F10);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_CompCurrent);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F8);
		((Control)borderedPanel12).Controls.Add((Control)(object)label65);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F7);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_DCbus);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F5);
		((Control)borderedPanel12).Controls.Add((Control)(object)label66);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F6);
		((Control)borderedPanel12).Controls.Add((Control)(object)label67);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F4);
		((Control)borderedPanel12).Controls.Add((Control)(object)label68);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F3);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_TempOutSuctionGas);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F1);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_TempVent);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_F2);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_TempOutCoil);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_TempdiffArea);
		((Control)borderedPanel12).Controls.Add((Control)(object)tB_TempOutSide);
		((Control)borderedPanel12).Controls.Add((Control)(object)label69);
		((Control)borderedPanel12).Controls.Add((Control)(object)label78);
		((Control)borderedPanel12).Controls.Add((Control)(object)label79);
		((Control)borderedPanel12).Controls.Add((Control)(object)label80);
		((Control)borderedPanel12).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)borderedPanel12).Location = new Point(3, 25);
		((Control)borderedPanel12).Name = "borderedPanel12";
		((Control)borderedPanel12).Size = new Size(570, 175);
		((Control)borderedPanel12).TabIndex = 196;
		((Control)label81).AutoSize = true;
		((Control)label81).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label81).Location = new Point(507, 131);
		((Control)label81).Name = "label81";
		((Control)label81).Size = new Size(23, 12);
		((Control)label81).TabIndex = 221;
		((Control)label81).Text = "F13";
		((Control)tB_Platform).Font = new Font("Arial", 6.5f, (FontStyle)1);
		((Control)tB_Platform).Location = new Point(199, 39);
		((Control)tB_Platform).Margin = new Padding(3, 5, 3, 5);
		((TextBoxBase)tB_Platform).Multiline = true;
		((Control)tB_Platform).Name = "tB_Platform";
		((TextBoxBase)tB_Platform).ReadOnly = true;
		((Control)tB_Platform).Size = new Size(61, 21);
		((Control)tB_Platform).TabIndex = 211;
		tB_Platform.TextAlign = (HorizontalAlignment)2;
		((Control)label82).AutoSize = true;
		((Control)label82).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label82).Location = new Point(470, 131);
		((Control)label82).Name = "label82";
		((Control)label82).Size = new Size(23, 12);
		((Control)label82).TabIndex = 220;
		((Control)label82).Text = "F12";
		((Control)label53).AutoSize = true;
		((Control)label53).Location = new Point(144, 108);
		((Control)label53).Name = "label53";
		((Control)label53).Size = new Size(35, 15);
		((Control)label53).TabIndex = 210;
		((Control)label53).Text = "Tipm";
		((Control)label83).AutoSize = true;
		((Control)label83).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label83).Location = new Point(434, 131);
		((Control)label83).Name = "label83";
		((Control)label83).Size = new Size(22, 12);
		((Control)label83).TabIndex = 219;
		((Control)label83).Text = "F11";
		((Control)tB_ExvOpen).Location = new Point(56, 105);
		((Control)tB_ExvOpen).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_ExvOpen).Name = "tB_ExvOpen";
		((TextBoxBase)tB_ExvOpen).ReadOnly = true;
		((Control)tB_ExvOpen).Size = new Size(61, 21);
		((Control)tB_ExvOpen).TabIndex = 208;
		tB_ExvOpen.TextAlign = (HorizontalAlignment)2;
		((Control)label84).AutoSize = true;
		((Control)label84).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label84).Location = new Point(397, 131);
		((Control)label84).Name = "label84";
		((Control)label84).Size = new Size(23, 12);
		((Control)label84).TabIndex = 218;
		((Control)label84).Text = "F10";
		((Control)tB_NtcTemp).Location = new Point(199, 105);
		((Control)tB_NtcTemp).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_NtcTemp).Name = "tB_NtcTemp";
		((TextBoxBase)tB_NtcTemp).ReadOnly = true;
		((Control)tB_NtcTemp).Size = new Size(61, 21);
		((Control)tB_NtcTemp).TabIndex = 207;
		tB_NtcTemp.TextAlign = (HorizontalAlignment)2;
		((Control)label85).AutoSize = true;
		((Control)label85).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label85).Location = new Point(364, 131);
		((Control)label85).Name = "label85";
		((Control)label85).Size = new Size(17, 12);
		((Control)label85).TabIndex = 217;
		((Control)label85).Text = "F9";
		((Control)tB_OutfanSpeed).Location = new Point(341, 39);
		((Control)tB_OutfanSpeed).Name = "tB_OutfanSpeed";
		((TextBoxBase)tB_OutfanSpeed).ReadOnly = true;
		((Control)tB_OutfanSpeed).Size = new Size(61, 21);
		((Control)tB_OutfanSpeed).TabIndex = 206;
		tB_OutfanSpeed.TextAlign = (HorizontalAlignment)2;
		((Control)label74).AutoSize = true;
		((Control)label74).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label74).Location = new Point(328, 131);
		((Control)label74).Name = "label74";
		((Control)label74).Size = new Size(17, 12);
		((Control)label74).TabIndex = 216;
		((Control)label74).Text = "F8";
		((Control)label54).AutoSize = true;
		((Control)label54).Location = new Point(273, 42);
		((Control)label54).Name = "label54";
		((Control)label54).Size = new Size(53, 15);
		((Control)label54).TabIndex = 205;
		((Control)label54).Text = "Fan rpm";
		((Control)label75).AutoSize = true;
		((Control)label75).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label75).Location = new Point(293, 131);
		((Control)label75).Name = "label75";
		((Control)label75).Size = new Size(17, 12);
		((Control)label75).TabIndex = 215;
		((Control)label75).Text = "F7";
		((Control)label55).AutoSize = true;
		((Control)label55).Location = new Point(274, 75);
		((Control)label55).Name = "label55";
		((Control)label55).Size = new Size(50, 15);
		((Control)label55).TabIndex = 204;
		((Control)label55).Text = "AC CUR";
		((Control)label76).AutoSize = true;
		((Control)label76).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label76).Location = new Point(256, 131);
		((Control)label76).Name = "label76";
		((Control)label76).Size = new Size(17, 12);
		((Control)label76).TabIndex = 214;
		((Control)label76).Text = "F6";
		((Control)tB_tFanIPM).Location = new Point(341, 105);
		((Control)tB_tFanIPM).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_tFanIPM).Name = "tB_tFanIPM";
		((TextBoxBase)tB_tFanIPM).ReadOnly = true;
		((Control)tB_tFanIPM).Size = new Size(61, 21);
		((Control)tB_tFanIPM).TabIndex = 196;
		tB_tFanIPM.TextAlign = (HorizontalAlignment)2;
		((Control)label77).AutoSize = true;
		((Control)label77).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label77).Location = new Point(221, 131);
		((Control)label77).Name = "label77";
		((Control)label77).Size = new Size(17, 12);
		((Control)label77).TabIndex = 213;
		((Control)label77).Text = "F5";
		((Control)label61).AutoSize = true;
		((Control)label61).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label61).Location = new Point(184, 131);
		((Control)label61).Name = "label61";
		((Control)label61).Size = new Size(17, 12);
		((Control)label61).TabIndex = 212;
		((Control)label61).Text = "F4";
		((Control)label56).AutoSize = true;
		((Control)label56).Location = new Point(273, 108);
		((Control)label56).Margin = new Padding(3, 5, 3, 5);
		((Control)label56).Name = "label56";
		((Control)label56).Size = new Size(52, 15);
		((Control)label56).TabIndex = 195;
		((Control)label56).Text = "FAN IPM";
		((Control)label73).AutoSize = true;
		((Control)label73).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label73).Location = new Point(149, 131);
		((Control)label73).Name = "label73";
		((Control)label73).Size = new Size(17, 12);
		((Control)label73).TabIndex = 211;
		((Control)label73).Text = "F3";
		((Control)tB_ACcurrent).Location = new Point(341, 72);
		((Control)tB_ACcurrent).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_ACcurrent).Name = "tB_ACcurrent";
		((TextBoxBase)tB_ACcurrent).ReadOnly = true;
		((Control)tB_ACcurrent).Size = new Size(61, 21);
		((Control)tB_ACcurrent).TabIndex = 203;
		tB_ACcurrent.TextAlign = (HorizontalAlignment)2;
		((Control)panel5).Controls.Add((Control)(object)radioButtonHeat);
		((Control)panel5).Controls.Add((Control)(object)radioButtonCool);
		((Control)panel5).Location = new Point(8, 128);
		((Control)panel5).Margin = new Padding(2);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(53, 43);
		((Control)panel5).TabIndex = 208;
		((Control)radioButtonHeat).AutoSize = true;
		((Control)radioButtonHeat).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)radioButtonHeat).Location = new Point(2, 23);
		((Control)radioButtonHeat).Margin = new Padding(2);
		((Control)radioButtonHeat).Name = "radioButtonHeat";
		((Control)radioButtonHeat).Size = new Size(45, 16);
		((Control)radioButtonHeat).TabIndex = 1;
		radioButtonHeat.TabStop = true;
		((Control)radioButtonHeat).Text = "Heat";
		((ButtonBase)radioButtonHeat).UseVisualStyleBackColor = true;
		((Control)radioButtonCool).AutoSize = true;
		radioButtonCool.Checked = true;
		((Control)radioButtonCool).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)radioButtonCool).Location = new Point(2, 3);
		((Control)radioButtonCool).Margin = new Padding(2);
		((Control)radioButtonCool).Name = "radioButtonCool";
		((Control)radioButtonCool).Size = new Size(45, 16);
		((Control)radioButtonCool).TabIndex = 0;
		radioButtonCool.TabStop = true;
		((Control)radioButtonCool).Text = "Cool";
		((ButtonBase)radioButtonCool).UseVisualStyleBackColor = true;
		((Control)label58).AutoSize = true;
		((Control)label58).Location = new Point(417, 75);
		((Control)label58).Name = "label58";
		((Control)label58).Size = new Size(50, 15);
		((Control)label58).TabIndex = 202;
		((Control)label58).Text = "AC VOL";
		((Control)label63).AutoSize = true;
		((Control)label63).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label63).Location = new Point(113, 131);
		((Control)label63).Name = "label63";
		((Control)label63).Size = new Size(17, 12);
		((Control)label63).TabIndex = 210;
		((Control)label63).Text = "F2";
		((Control)tB_ACVoltage).Location = new Point(484, 72);
		((Control)tB_ACVoltage).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_ACVoltage).Name = "tB_ACVoltage";
		((TextBoxBase)tB_ACVoltage).ReadOnly = true;
		((Control)tB_ACVoltage).Size = new Size(61, 21);
		((Control)tB_ACVoltage).TabIndex = 201;
		tB_ACVoltage.TextAlign = (HorizontalAlignment)2;
		((Control)label64).AutoSize = true;
		((Control)label64).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label64).Location = new Point(78, 131);
		((Control)label64).Name = "label64";
		((Control)label64).Size = new Size(17, 12);
		((Control)label64).TabIndex = 209;
		((Control)label64).Text = "F1";
		((Control)label59).AutoSize = true;
		((Control)label59).Location = new Point(414, 42);
		((Control)label59).Name = "label59";
		((Control)label59).Size = new Size(56, 15);
		((Control)label59).TabIndex = 200;
		((Control)label59).Text = "Drv Fault";
		((Control)tB_F13).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F13).Location = new Point(505, 146);
		((Control)tB_F13).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F13).Name = "tB_F13";
		((TextBoxBase)tB_F13).ReadOnly = true;
		((Control)tB_F13).Size = new Size(26, 21);
		((Control)tB_F13).TabIndex = 207;
		tB_F13.TextAlign = (HorizontalAlignment)2;
		((Control)label60).AutoSize = true;
		((Control)label60).Location = new Point(407, 108);
		((Control)label60).Name = "label60";
		((Control)label60).Size = new Size(71, 15);
		((Control)label60).TabIndex = 199;
		((Control)label60).Text = "Comp Time";
		((Control)tB_F12).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F12).Location = new Point(469, 146);
		((Control)tB_F12).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F12).Name = "tB_F12";
		((TextBoxBase)tB_F12).ReadOnly = true;
		((Control)tB_F12).Size = new Size(26, 21);
		((Control)tB_F12).TabIndex = 206;
		tB_F12.TextAlign = (HorizontalAlignment)2;
		((Control)tB_DiverErrorCode).Location = new Point(484, 39);
		((Control)tB_DiverErrorCode).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_DiverErrorCode).Name = "tB_DiverErrorCode";
		((TextBoxBase)tB_DiverErrorCode).ReadOnly = true;
		((Control)tB_DiverErrorCode).Size = new Size(61, 21);
		((Control)tB_DiverErrorCode).TabIndex = 198;
		tB_DiverErrorCode.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F11).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F11).Location = new Point(433, 146);
		((Control)tB_F11).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F11).Name = "tB_F11";
		((TextBoxBase)tB_F11).ReadOnly = true;
		((Control)tB_F11).Size = new Size(26, 21);
		((Control)tB_F11).TabIndex = 205;
		tB_F11.TextAlign = (HorizontalAlignment)2;
		((Control)tB_CompTime).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tB_CompTime).Location = new Point(484, 105);
		((Control)tB_CompTime).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_CompTime).Name = "tB_CompTime";
		((TextBoxBase)tB_CompTime).ReadOnly = true;
		((Control)tB_CompTime).Size = new Size(61, 19);
		((Control)tB_CompTime).TabIndex = 197;
		tB_CompTime.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F9).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F9).Location = new Point(361, 146);
		((Control)tB_F9).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F9).Name = "tB_F9";
		((TextBoxBase)tB_F9).ReadOnly = true;
		((Control)tB_F9).Size = new Size(26, 21);
		((Control)tB_F9).TabIndex = 203;
		tB_F9.TextAlign = (HorizontalAlignment)2;
		((Control)label62).AutoSize = true;
		((Control)label62).Location = new Point(2, 75);
		((Control)label62).Name = "label62";
		((Control)label62).Size = new Size(50, 15);
		((Control)label62).TabIndex = 194;
		((Control)label62).Text = "DC CUR";
		((Control)tB_F10).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F10).Location = new Point(397, 146);
		((Control)tB_F10).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F10).Name = "tB_F10";
		((TextBoxBase)tB_F10).ReadOnly = true;
		((Control)tB_F10).Size = new Size(26, 21);
		((Control)tB_F10).TabIndex = 204;
		tB_F10.TextAlign = (HorizontalAlignment)2;
		((Control)tB_CompCurrent).Location = new Point(56, 72);
		((Control)tB_CompCurrent).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_CompCurrent).Name = "tB_CompCurrent";
		((TextBoxBase)tB_CompCurrent).ReadOnly = true;
		((Control)tB_CompCurrent).Size = new Size(61, 21);
		((Control)tB_CompCurrent).TabIndex = 193;
		tB_CompCurrent.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F8).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F8).Location = new Point(325, 146);
		((Control)tB_F8).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F8).Name = "tB_F8";
		((TextBoxBase)tB_F8).ReadOnly = true;
		((Control)tB_F8).Size = new Size(26, 21);
		((Control)tB_F8).TabIndex = 202;
		tB_F8.TextAlign = (HorizontalAlignment)2;
		((Control)label65).AutoSize = true;
		((Control)label65).Location = new Point(136, 75);
		((Control)label65).Name = "label65";
		((Control)label65).Size = new Size(50, 15);
		((Control)label65).TabIndex = 192;
		((Control)label65).Text = "DC VOL";
		((Control)tB_F7).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F7).Location = new Point(289, 146);
		((Control)tB_F7).Margin = new Padding(3, 5, 3, 5);
		((TextBoxBase)tB_F7).Multiline = true;
		((Control)tB_F7).Name = "tB_F7";
		((TextBoxBase)tB_F7).ReadOnly = true;
		((Control)tB_F7).Size = new Size(26, 21);
		((Control)tB_F7).TabIndex = 201;
		tB_F7.TextAlign = (HorizontalAlignment)2;
		((Control)tB_DCbus).Location = new Point(199, 72);
		((Control)tB_DCbus).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_DCbus).Name = "tB_DCbus";
		((TextBoxBase)tB_DCbus).ReadOnly = true;
		((Control)tB_DCbus).Size = new Size(61, 21);
		((Control)tB_DCbus).TabIndex = 191;
		tB_DCbus.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F5).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F5).Location = new Point(217, 147);
		((Control)tB_F5).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F5).Name = "tB_F5";
		((TextBoxBase)tB_F5).ReadOnly = true;
		((Control)tB_F5).Size = new Size(26, 21);
		((Control)tB_F5).TabIndex = 199;
		tB_F5.TextAlign = (HorizontalAlignment)2;
		((Control)label66).AutoSize = true;
		((Control)label66).Location = new Point(22, 9);
		((Control)label66).Name = "label66";
		((Control)label66).Size = new Size(27, 15);
		((Control)label66).TabIndex = 190;
		((Control)label66).Text = "Tsu";
		((Control)tB_F6).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F6).Location = new Point(253, 146);
		((Control)tB_F6).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F6).Name = "tB_F6";
		((TextBoxBase)tB_F6).ReadOnly = true;
		((Control)tB_F6).Size = new Size(26, 21);
		((Control)tB_F6).TabIndex = 200;
		tB_F6.TextAlign = (HorizontalAlignment)2;
		((Control)label67).AutoSize = true;
		((Control)label67).Location = new Point(432, 9);
		((Control)label67).Name = "label67";
		((Control)label67).Size = new Size(21, 15);
		((Control)label67).TabIndex = 189;
		((Control)label67).Text = "Td";
		((Control)tB_F4).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F4).Location = new Point(181, 147);
		((Control)tB_F4).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F4).Name = "tB_F4";
		((TextBoxBase)tB_F4).ReadOnly = true;
		((Control)tB_F4).Size = new Size(26, 21);
		((Control)tB_F4).TabIndex = 198;
		tB_F4.TextAlign = (HorizontalAlignment)2;
		((Control)label68).AutoSize = true;
		((Control)label68).Location = new Point(131, 42);
		((Control)label68).Name = "label68";
		((Control)label68).Size = new Size(60, 15);
		((Control)label68).TabIndex = 188;
		((Control)label68).Text = "PCB Type";
		((Control)tB_F3).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F3).Location = new Point(145, 147);
		((Control)tB_F3).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F3).Name = "tB_F3";
		((TextBoxBase)tB_F3).ReadOnly = true;
		((Control)tB_F3).Size = new Size(26, 21);
		((Control)tB_F3).TabIndex = 197;
		tB_F3.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempOutSuctionGas).Location = new Point(56, 6);
		((Control)tB_TempOutSuctionGas).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_TempOutSuctionGas).Name = "tB_TempOutSuctionGas";
		((TextBoxBase)tB_TempOutSuctionGas).ReadOnly = true;
		((Control)tB_TempOutSuctionGas).Size = new Size(61, 21);
		((Control)tB_TempOutSuctionGas).TabIndex = 186;
		tB_TempOutSuctionGas.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F1).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F1).Location = new Point(73, 147);
		((Control)tB_F1).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F1).Name = "tB_F1";
		((TextBoxBase)tB_F1).ReadOnly = true;
		((Control)tB_F1).Size = new Size(26, 21);
		((Control)tB_F1).TabIndex = 179;
		tB_F1.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempVent).Location = new Point(484, 6);
		((Control)tB_TempVent).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_TempVent).Name = "tB_TempVent";
		((TextBoxBase)tB_TempVent).ReadOnly = true;
		((Control)tB_TempVent).Size = new Size(61, 21);
		((Control)tB_TempVent).TabIndex = 187;
		tB_TempVent.TextAlign = (HorizontalAlignment)2;
		((Control)tB_F2).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)tB_F2).Location = new Point(109, 147);
		((Control)tB_F2).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_F2).Name = "tB_F2";
		((TextBoxBase)tB_F2).ReadOnly = true;
		((Control)tB_F2).Size = new Size(26, 21);
		((Control)tB_F2).TabIndex = 196;
		tB_F2.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempOutCoil).Location = new Point(341, 6);
		((Control)tB_TempOutCoil).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_TempOutCoil).Name = "tB_TempOutCoil";
		((TextBoxBase)tB_TempOutCoil).ReadOnly = true;
		((Control)tB_TempOutCoil).Size = new Size(61, 21);
		((Control)tB_TempOutCoil).TabIndex = 182;
		tB_TempOutCoil.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempdiffArea).Location = new Point(56, 39);
		((Control)tB_TempdiffArea).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_TempdiffArea).Name = "tB_TempdiffArea";
		((TextBoxBase)tB_TempdiffArea).ReadOnly = true;
		((Control)tB_TempdiffArea).Size = new Size(61, 21);
		((Control)tB_TempdiffArea).TabIndex = 184;
		tB_TempdiffArea.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempOutSide).Location = new Point(199, 6);
		((Control)tB_TempOutSide).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_TempOutSide).Name = "tB_TempOutSide";
		((TextBoxBase)tB_TempOutSide).ReadOnly = true;
		((Control)tB_TempOutSide).Size = new Size(61, 21);
		((Control)tB_TempOutSide).TabIndex = 185;
		tB_TempOutSide.TextAlign = (HorizontalAlignment)2;
		((Control)label69).AutoSize = true;
		((Control)label69).Location = new Point(289, 9);
		((Control)label69).Margin = new Padding(3, 5, 3, 5);
		((Control)label69).Name = "label69";
		((Control)label69).Size = new Size(20, 15);
		((Control)label69).TabIndex = 183;
		((Control)label69).Text = "Tc";
		((Control)label78).AutoSize = true;
		((Control)label78).Location = new Point(15, 42);
		((Control)label78).Margin = new Padding(3, 5, 3, 5);
		((Control)label78).Name = "label78";
		((Control)label78).Size = new Size(34, 15);
		((Control)label78).TabIndex = 181;
		((Control)label78).Text = "Area";
		((Control)label79).AutoSize = true;
		((Control)label79).Location = new Point(151, 9);
		((Control)label79).Margin = new Padding(3, 5, 3, 5);
		((Control)label79).Name = "label79";
		((Control)label79).Size = new Size(20, 15);
		((Control)label79).TabIndex = 180;
		((Control)label79).Text = "Ta";
		((Control)label80).AutoSize = true;
		((Control)label80).Location = new Point(20, 108);
		((Control)label80).Name = "label80";
		((Control)label80).Size = new Size(29, 15);
		((Control)label80).TabIndex = 209;
		((Control)label80).Text = "EEV";
		((TextBoxBase)gradientTextBox7).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox7).Enabled = false;
		((Control)gradientTextBox7).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox7).ForeColor = Color.White;
		gradientTextBox7.GradientAngle = 0f;
		gradientTextBox7.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox7.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox7).Location = new Point(4, 4);
		((TextBoxBase)gradientTextBox7).Multiline = true;
		((Control)gradientTextBox7).Name = "gradientTextBox7";
		((Control)gradientTextBox7).Size = new Size(570, 20);
		((Control)gradientTextBox7).TabIndex = 194;
		((Control)gradientTextBox7).Text = "ODU";
		borderedPanel6.BorderColor = Color.Black;
		borderedPanel6.BorderWidth = 2;
		((Control)borderedPanel6).Controls.Add((Control)(object)borderedPanel11);
		((Control)borderedPanel6).Controls.Add((Control)(object)gradientTextBox6);
		((Control)borderedPanel6).Location = new Point(1, 305);
		((Control)borderedPanel6).Name = "borderedPanel6";
		((Control)borderedPanel6).Size = new Size(577, 128);
		((Control)borderedPanel6).TabIndex = 205;
		((Control)borderedPanel11).BackColor = Color.OldLace;
		borderedPanel11.BorderColor = Color.Black;
		borderedPanel11.BorderWidth = 1;
		((Control)borderedPanel11).Controls.Add((Control)(object)label3);
		((Control)borderedPanel11).Controls.Add((Control)(object)tb_IDUFanDiverErrorCode);
		((Control)borderedPanel11).Controls.Add((Control)(object)tb_IduDcCur);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_TempRoom);
		((Control)borderedPanel11).Controls.Add((Control)(object)label72);
		((Control)borderedPanel11).Controls.Add((Control)(object)label19);
		((Control)borderedPanel11).Controls.Add((Control)(object)tb_DcVol);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_SysMode);
		((Control)borderedPanel11).Controls.Add((Control)(object)label71);
		((Control)borderedPanel11).Controls.Add((Control)(object)label18);
		((Control)borderedPanel11).Controls.Add((Control)(object)tb_IduIPM);
		((Control)borderedPanel11).Controls.Add((Control)(object)label17);
		((Control)borderedPanel11).Controls.Add((Control)(object)label70);
		((Control)borderedPanel11).Controls.Add((Control)(object)label14);
		((Control)borderedPanel11).Controls.Add((Control)(object)label35);
		((Control)borderedPanel11).Controls.Add((Control)(object)label13);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_IDUError);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_InfanSpeedLevel);
		((Control)borderedPanel11).Controls.Add((Control)(object)label15);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_TempSet);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_InfanSpeed);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_TempInCoil);
		((Control)borderedPanel11).Controls.Add((Control)(object)label12);
		((Control)borderedPanel11).Controls.Add((Control)(object)tB_ProductType);
		((Control)borderedPanel11).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel11).Location = new Point(4, 25);
		((Control)borderedPanel11).Name = "borderedPanel11";
		((Control)borderedPanel11).Size = new Size(568, 99);
		((Control)borderedPanel11).TabIndex = 194;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(413, 75);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(61, 15);
		((Control)label3).TabIndex = 202;
		((Control)label3).Text = "IFan Drv F";
		((Control)tb_IDUFanDiverErrorCode).Location = new Point(483, 72);
		((Control)tb_IDUFanDiverErrorCode).Margin = new Padding(3, 5, 3, 5);
		((Control)tb_IDUFanDiverErrorCode).Name = "tb_IDUFanDiverErrorCode";
		((TextBoxBase)tb_IDUFanDiverErrorCode).ReadOnly = true;
		((Control)tb_IDUFanDiverErrorCode).Size = new Size(61, 21);
		((Control)tb_IDUFanDiverErrorCode).TabIndex = 201;
		tb_IDUFanDiverErrorCode.TextAlign = (HorizontalAlignment)2;
		((Control)tb_IduDcCur).Location = new Point(341, 75);
		((Control)tb_IduDcCur).Name = "tb_IduDcCur";
		((TextBoxBase)tb_IduDcCur).ReadOnly = true;
		((Control)tb_IduDcCur).Size = new Size(61, 21);
		((Control)tb_IduDcCur).TabIndex = 121;
		tb_IduDcCur.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempRoom).Location = new Point(199, 6);
		((Control)tB_TempRoom).Name = "tB_TempRoom";
		((TextBoxBase)tB_TempRoom).ReadOnly = true;
		((Control)tB_TempRoom).Size = new Size(61, 21);
		((Control)tB_TempRoom).TabIndex = 104;
		tB_TempRoom.TextAlign = (HorizontalAlignment)2;
		((Control)label72).AutoSize = true;
		((Control)label72).Location = new Point(274, 78);
		((Control)label72).Name = "label72";
		((Control)label72).Size = new Size(50, 15);
		((Control)label72).TabIndex = 120;
		((Control)label72).Text = "DC CUR";
		((Control)label19).AutoSize = true;
		((Control)label19).Location = new Point(13, 9);
		((Control)label19).Margin = new Padding(3, 5, 3, 5);
		((Control)label19).Name = "label19";
		((Control)label19).Size = new Size(38, 15);
		((Control)label19).TabIndex = 108;
		((Control)label19).Text = "Mode";
		((Control)tb_DcVol).Location = new Point(199, 75);
		((Control)tb_DcVol).Name = "tb_DcVol";
		((TextBoxBase)tb_DcVol).ReadOnly = true;
		((Control)tb_DcVol).Size = new Size(61, 21);
		((Control)tb_DcVol).TabIndex = 119;
		tb_DcVol.TextAlign = (HorizontalAlignment)2;
		((Control)tB_SysMode).Location = new Point(57, 6);
		((Control)tB_SysMode).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_SysMode).Name = "tB_SysMode";
		((TextBoxBase)tB_SysMode).ReadOnly = true;
		((Control)tB_SysMode).Size = new Size(61, 21);
		((Control)tB_SysMode).TabIndex = 109;
		tB_SysMode.TextAlign = (HorizontalAlignment)2;
		((Control)label71).AutoSize = true;
		((Control)label71).Location = new Point(136, 78);
		((Control)label71).Name = "label71";
		((Control)label71).Size = new Size(50, 15);
		((Control)label71).TabIndex = 118;
		((Control)label71).Text = "DC VOL";
		((Control)label18).AutoSize = true;
		((Control)label18).Location = new Point(152, 9);
		((Control)label18).Name = "label18";
		((Control)label18).Size = new Size(18, 15);
		((Control)label18).TabIndex = 100;
		((Control)label18).Text = "Tr";
		((Control)tb_IduIPM).Location = new Point(57, 75);
		((Control)tb_IduIPM).Name = "tb_IduIPM";
		((TextBoxBase)tb_IduIPM).ReadOnly = true;
		((Control)tb_IduIPM).Size = new Size(61, 21);
		((Control)tb_IduIPM).TabIndex = 117;
		tb_IduIPM.TextAlign = (HorizontalAlignment)2;
		((Control)label17).AutoSize = true;
		((Control)label17).Location = new Point(289, 9);
		((Control)label17).Name = "label17";
		((Control)label17).Size = new Size(20, 15);
		((Control)label17).TabIndex = 101;
		((Control)label17).Text = "Ts";
		((Control)label70).AutoSize = true;
		((Control)label70).Location = new Point(16, 78);
		((Control)label70).Name = "label70";
		((Control)label70).Size = new Size(35, 15);
		((Control)label70).TabIndex = 116;
		((Control)label70).Text = "Tipm";
		((Control)label14).AutoSize = true;
		((Control)label14).Location = new Point(31, 43);
		((Control)label14).Name = "label14";
		((Control)label14).Size = new Size(20, 15);
		((Control)label14).TabIndex = 102;
		((Control)label14).Text = "Te";
		((Control)label35).AutoSize = true;
		((Control)label35).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label35).Location = new Point(415, 43);
		((Control)label35).Name = "label35";
		((Control)label35).Size = new Size(54, 15);
		((Control)label35).TabIndex = 115;
		((Control)label35).Text = "IDU fault";
		((Control)label13).AutoSize = true;
		((Control)label13).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label13).Location = new Point(273, 43);
		((Control)label13).Name = "label13";
		((Control)label13).Size = new Size(53, 15);
		((Control)label13).TabIndex = 103;
		((Control)label13).Text = "Fan rpm";
		((Control)tB_IDUError).Font = new Font("Arial", 7f, (FontStyle)1);
		((Control)tB_IDUError).Location = new Point(484, 40);
		((Control)tB_IDUError).Margin = new Padding(3, 5, 3, 5);
		((TextBoxBase)tB_IDUError).Multiline = true;
		((Control)tB_IDUError).Name = "tB_IDUError";
		((TextBoxBase)tB_IDUError).ReadOnly = true;
		((Control)tB_IDUError).Size = new Size(61, 21);
		((Control)tB_IDUError).TabIndex = 114;
		tB_IDUError.TextAlign = (HorizontalAlignment)2;
		((Control)tB_InfanSpeedLevel).Location = new Point(199, 40);
		((Control)tB_InfanSpeedLevel).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_InfanSpeedLevel).Name = "tB_InfanSpeedLevel";
		((TextBoxBase)tB_InfanSpeedLevel).ReadOnly = true;
		((Control)tB_InfanSpeedLevel).Size = new Size(61, 21);
		((Control)tB_InfanSpeedLevel).TabIndex = 110;
		tB_InfanSpeedLevel.TextAlign = (HorizontalAlignment)2;
		((Control)label15).AutoSize = true;
		((Control)label15).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label15).Location = new Point(405, 9);
		((Control)label15).Name = "label15";
		((Control)label15).Size = new Size(74, 15);
		((Control)label15).TabIndex = 113;
		((Control)label15).Text = "Rated Mode";
		((Control)tB_TempSet).Location = new Point(341, 6);
		((Control)tB_TempSet).Name = "tB_TempSet";
		((TextBoxBase)tB_TempSet).ReadOnly = true;
		((Control)tB_TempSet).Size = new Size(61, 21);
		((Control)tB_TempSet).TabIndex = 105;
		tB_TempSet.TextAlign = (HorizontalAlignment)2;
		((Control)tB_InfanSpeed).Location = new Point(341, 40);
		((Control)tB_InfanSpeed).Name = "tB_InfanSpeed";
		((TextBoxBase)tB_InfanSpeed).ReadOnly = true;
		((Control)tB_InfanSpeed).Size = new Size(61, 21);
		((Control)tB_InfanSpeed).TabIndex = 107;
		tB_InfanSpeed.TextAlign = (HorizontalAlignment)2;
		((Control)tB_TempInCoil).Location = new Point(57, 40);
		((Control)tB_TempInCoil).Name = "tB_TempInCoil";
		((TextBoxBase)tB_TempInCoil).ReadOnly = true;
		((Control)tB_TempInCoil).Size = new Size(61, 21);
		((Control)tB_TempInCoil).TabIndex = 106;
		tB_TempInCoil.TextAlign = (HorizontalAlignment)2;
		((Control)label12).AutoSize = true;
		((Control)label12).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label12).Location = new Point(131, 43);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(60, 15);
		((Control)label12).TabIndex = 111;
		((Control)label12).Text = "Fan Level";
		((Control)tB_ProductType).ForeColor = Color.Red;
		((Control)tB_ProductType).Location = new Point(484, 6);
		((Control)tB_ProductType).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_ProductType).Name = "tB_ProductType";
		((TextBoxBase)tB_ProductType).ReadOnly = true;
		((Control)tB_ProductType).Size = new Size(61, 21);
		((Control)tB_ProductType).TabIndex = 112;
		tB_ProductType.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)gradientTextBox6).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox6).Enabled = false;
		((Control)gradientTextBox6).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox6).ForeColor = Color.White;
		gradientTextBox6.GradientAngle = 0f;
		gradientTextBox6.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox6.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox6).Location = new Point(3, 3);
		((TextBoxBase)gradientTextBox6).Multiline = true;
		((Control)gradientTextBox6).Name = "gradientTextBox6";
		((TextBoxBase)gradientTextBox6).ReadOnly = true;
		((Control)gradientTextBox6).Size = new Size(570, 20);
		((Control)gradientTextBox6).TabIndex = 193;
		((Control)gradientTextBox6).Text = "IDU";
		borderedPanel5.BorderColor = Color.Black;
		borderedPanel5.BorderWidth = 2;
		((Control)borderedPanel5).Controls.Add((Control)(object)borderedPanel15);
		((Control)borderedPanel5).Controls.Add((Control)(object)gradientTextBox3);
		((Control)borderedPanel5).Location = new Point(580, 368);
		((Control)borderedPanel5).Name = "borderedPanel5";
		((Control)borderedPanel5).Size = new Size(232, 135);
		((Control)borderedPanel5).TabIndex = 204;
		((Control)borderedPanel15).BackColor = Color.OldLace;
		borderedPanel15.BorderColor = Color.Black;
		borderedPanel15.BorderWidth = 1;
		((Control)borderedPanel15).Controls.Add((Control)(object)tB_IDUFanType);
		((Control)borderedPanel15).Controls.Add((Control)(object)label38);
		((Control)borderedPanel15).Controls.Add((Control)(object)label8);
		((Control)borderedPanel15).Controls.Add((Control)(object)label10);
		((Control)borderedPanel15).Controls.Add((Control)(object)tB_ODUFanType);
		((Control)borderedPanel15).Controls.Add((Control)(object)tB_CompType);
		((Control)borderedPanel15).Controls.Add((Control)(object)label9);
		((Control)borderedPanel15).Controls.Add((Control)(object)tB_Product);
		((Control)borderedPanel15).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)borderedPanel15).Location = new Point(3, 25);
		((Control)borderedPanel15).Name = "borderedPanel15";
		((Control)borderedPanel15).Size = new Size(226, 105);
		((Control)borderedPanel15).TabIndex = 209;
		((Control)tB_IDUFanType).Font = new Font("Arial", 8.5f, (FontStyle)1);
		((Control)tB_IDUFanType).Location = new Point(98, 81);
		((Control)tB_IDUFanType).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_IDUFanType).Name = "tB_IDUFanType";
		((TextBoxBase)tB_IDUFanType).ReadOnly = true;
		((Control)tB_IDUFanType).Size = new Size(117, 21);
		((Control)tB_IDUFanType).TabIndex = 145;
		((Control)label38).AutoSize = true;
		((Control)label38).Location = new Point(9, 8);
		((Control)label38).Name = "label38";
		((Control)label38).Size = new Size(82, 15);
		((Control)label38).TabIndex = 140;
		((Control)label38).Text = "System Type:";
		((Control)label8).AutoSize = true;
		((Control)label8).Location = new Point(14, 84);
		((Control)label8).Margin = new Padding(3, 5, 3, 5);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(79, 15);
		((Control)label8).TabIndex = 144;
		((Control)label8).Text = "Idu Fan Type:";
		((Control)label10).AutoSize = true;
		((Control)label10).Location = new Point(21, 34);
		((Control)label10).Margin = new Padding(3, 5, 3, 5);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(72, 15);
		((Control)label10).TabIndex = 138;
		((Control)label10).Text = "Comp Type:";
		((Control)tB_ODUFanType).Font = new Font("Arial", 8.5f, (FontStyle)1);
		((Control)tB_ODUFanType).Location = new Point(98, 56);
		((Control)tB_ODUFanType).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_ODUFanType).Name = "tB_ODUFanType";
		((TextBoxBase)tB_ODUFanType).ReadOnly = true;
		((Control)tB_ODUFanType).Size = new Size(117, 21);
		((Control)tB_ODUFanType).TabIndex = 143;
		((Control)tB_CompType).Font = new Font("Arial", 8.5f, (FontStyle)1);
		((Control)tB_CompType).Location = new Point(98, 31);
		((Control)tB_CompType).Margin = new Padding(3, 5, 3, 5);
		((Control)tB_CompType).Name = "tB_CompType";
		((TextBoxBase)tB_CompType).ReadOnly = true;
		((Control)tB_CompType).Size = new Size(117, 21);
		((Control)tB_CompType).TabIndex = 139;
		((Control)label9).AutoSize = true;
		((Control)label9).Location = new Point(8, 59);
		((Control)label9).Margin = new Padding(3, 5, 3, 5);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(85, 15);
		((Control)label9).TabIndex = 142;
		((Control)label9).Text = "Odu Fan Type:";
		((Control)tB_Product).Font = new Font("Arial", 8.5f, (FontStyle)1);
		((Control)tB_Product).Location = new Point(98, 5);
		((Control)tB_Product).Name = "tB_Product";
		((TextBoxBase)tB_Product).ReadOnly = true;
		((Control)tB_Product).Size = new Size(117, 21);
		((Control)tB_Product).TabIndex = 141;
		((TextBoxBase)gradientTextBox3).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox3).Enabled = false;
		((Control)gradientTextBox3).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox3).ForeColor = Color.White;
		gradientTextBox3.GradientAngle = 0f;
		gradientTextBox3.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox3.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox3).Location = new Point(3, 3);
		((TextBoxBase)gradientTextBox3).Multiline = true;
		((Control)gradientTextBox3).Name = "gradientTextBox3";
		((Control)gradientTextBox3).Size = new Size(223, 20);
		((Control)gradientTextBox3).TabIndex = 195;
		((Control)gradientTextBox3).Text = "System Info";
		borderedPanel3.BorderColor = Color.Black;
		borderedPanel3.BorderWidth = 2;
		((Control)borderedPanel3).Controls.Add((Control)(object)borderedPanel14);
		((Control)borderedPanel3).Controls.Add((Control)(object)gradientTextBox5);
		((Control)borderedPanel3).Location = new Point(1, 193);
		((Control)borderedPanel3).Name = "borderedPanel3";
		((Control)borderedPanel3).Size = new Size(577, 110);
		((Control)borderedPanel3).TabIndex = 202;
		((ScrollableControl)borderedPanel14).AutoScroll = true;
		((ScrollableControl)borderedPanel14).AutoScrollMinSize = new Size(0, 175);
		((Control)borderedPanel14).BackColor = Color.OldLace;
		borderedPanel14.BorderColor = Color.Black;
		borderedPanel14.BorderWidth = 1;
		((Control)borderedPanel14).Controls.Add((Control)(object)label4);
		((Control)borderedPanel14).Controls.Add((Control)(object)label5);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_OduSubCheckSum);
		((Control)borderedPanel14).Controls.Add((Control)(object)label2);
		((Control)borderedPanel14).Controls.Add((Control)(object)label52);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_IduSwData);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_IduSubCheckSum);
		((Control)borderedPanel14).Controls.Add((Control)(object)label1);
		((Control)borderedPanel14).Controls.Add((Control)(object)tB_OduSwCheckSum);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_IduSwVer);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_OduEeVer);
		((Control)borderedPanel14).Controls.Add((Control)(object)Software_Ver);
		((Control)borderedPanel14).Controls.Add((Control)(object)Tb_OduEeCheckSum);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_IduEeCheckSum);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_OduSwVer);
		((Control)borderedPanel14).Controls.Add((Control)(object)EE_Checksum);
		((Control)borderedPanel14).Controls.Add((Control)(object)label7);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_IduEeVer);
		((Control)borderedPanel14).Controls.Add((Control)(object)tb_OduSwData);
		((Control)borderedPanel14).Controls.Add((Control)(object)EE_Ver);
		((Control)borderedPanel14).Controls.Add((Control)(object)label6);
		((Control)borderedPanel14).Controls.Add((Control)(object)tB_IduSwCheckSum);
		((Control)borderedPanel14).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)borderedPanel14).Location = new Point(4, 25);
		((Control)borderedPanel14).Name = "borderedPanel14";
		((Control)borderedPanel14).Size = new Size(570, 80);
		((Control)borderedPanel14).TabIndex = 209;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label4).Location = new Point(4, 120);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(26, 15);
		((Control)label4).TabIndex = 116;
		((Control)label4).Text = "IDU";
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label5).Location = new Point(1, 147);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(32, 15);
		((Control)label5).TabIndex = 117;
		((Control)label5).Text = "ODU";
		((Control)tb_OduSubCheckSum).Location = new Point(437, 52);
		((Control)tb_OduSubCheckSum).Name = "tb_OduSubCheckSum";
		((TextBoxBase)tb_OduSubCheckSum).ReadOnly = true;
		((Control)tb_OduSubCheckSum).Size = new Size(90, 21);
		((Control)tb_OduSubCheckSum).TabIndex = 115;
		tb_OduSubCheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label2).Location = new Point(72, 7);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(27, 12);
		((Control)label2).TabIndex = 98;
		((Control)label2).Text = "Date";
		((Control)label52).AutoSize = true;
		((Control)label52).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label52).Location = new Point(444, 7);
		((Control)label52).Name = "label52";
		((Control)label52).Size = new Size(76, 12);
		((Control)label52).TabIndex = 114;
		((Control)label52).Text = "SubChecksum";
		((Control)tb_IduSwData).Location = new Point(43, 25);
		((Control)tb_IduSwData).Name = "tb_IduSwData";
		((TextBoxBase)tb_IduSwData).ReadOnly = true;
		((Control)tb_IduSwData).Size = new Size(85, 21);
		((Control)tb_IduSwData).TabIndex = 0;
		tb_IduSwData.TextAlign = (HorizontalAlignment)2;
		((Control)tb_IduSubCheckSum).Location = new Point(437, 25);
		((Control)tb_IduSubCheckSum).Name = "tb_IduSubCheckSum";
		((TextBoxBase)tb_IduSubCheckSum).ReadOnly = true;
		((Control)tb_IduSubCheckSum).Size = new Size(90, 21);
		((Control)tb_IduSubCheckSum).TabIndex = 113;
		tb_IduSubCheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label1).Location = new Point(4, 28);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(26, 15);
		((Control)label1).TabIndex = 97;
		((Control)label1).Text = "IDU";
		((Control)tB_OduSwCheckSum).Location = new Point(304, 52);
		((Control)tB_OduSwCheckSum).Name = "tB_OduSwCheckSum";
		((TextBoxBase)tB_OduSwCheckSum).ReadOnly = true;
		((Control)tB_OduSwCheckSum).Size = new Size(90, 21);
		((Control)tB_OduSwCheckSum).TabIndex = 112;
		tB_OduSwCheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)tb_IduSwVer).Location = new Point(41, 115);
		((Control)tb_IduSwVer).Name = "tb_IduSwVer";
		((TextBoxBase)tb_IduSwVer).ReadOnly = true;
		((Control)tb_IduSwVer).Size = new Size(90, 21);
		((Control)tb_IduSwVer).TabIndex = 99;
		tb_IduSwVer.TextAlign = (HorizontalAlignment)2;
		((Control)tb_OduEeVer).Location = new Point(171, 145);
		((Control)tb_OduEeVer).Name = "tb_OduEeVer";
		((TextBoxBase)tb_OduEeVer).ReadOnly = true;
		((Control)tb_OduEeVer).Size = new Size(90, 21);
		((Control)tb_OduEeVer).TabIndex = 111;
		tb_OduEeVer.TextAlign = (HorizontalAlignment)2;
		((Control)Software_Ver).AutoSize = true;
		((Control)Software_Ver).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Software_Ver).Location = new Point(52, 100);
		((Control)Software_Ver).Name = "Software_Ver";
		((Control)Software_Ver).Size = new Size(68, 12);
		((Control)Software_Ver).TabIndex = 100;
		((Control)Software_Ver).Text = "Software Ver";
		((Control)Tb_OduEeCheckSum).Location = new Point(171, 52);
		((Control)Tb_OduEeCheckSum).Name = "Tb_OduEeCheckSum";
		((TextBoxBase)Tb_OduEeCheckSum).ReadOnly = true;
		((Control)Tb_OduEeCheckSum).Size = new Size(90, 21);
		((Control)Tb_OduEeCheckSum).TabIndex = 110;
		Tb_OduEeCheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)tb_IduEeCheckSum).Location = new Point(171, 25);
		((Control)tb_IduEeCheckSum).Name = "tb_IduEeCheckSum";
		((TextBoxBase)tb_IduEeCheckSum).ReadOnly = true;
		((Control)tb_IduEeCheckSum).Size = new Size(90, 21);
		((Control)tb_IduEeCheckSum).TabIndex = 101;
		tb_IduEeCheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)tb_OduSwVer).Location = new Point(41, 145);
		((Control)tb_OduSwVer).Name = "tb_OduSwVer";
		((TextBoxBase)tb_OduSwVer).ReadOnly = true;
		((Control)tb_OduSwVer).Size = new Size(90, 21);
		((Control)tb_OduSwVer).TabIndex = 109;
		tb_OduSwVer.TextAlign = (HorizontalAlignment)2;
		((Control)EE_Checksum).AutoSize = true;
		((Control)EE_Checksum).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)EE_Checksum).Location = new Point(179, 7);
		((Control)EE_Checksum).Name = "EE_Checksum";
		((Control)EE_Checksum).Size = new Size(74, 12);
		((Control)EE_Checksum).TabIndex = 102;
		((Control)EE_Checksum).Text = "EE Checksum";
		((Control)label7).AutoSize = true;
		((Control)label7).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label7).Location = new Point(1, 55);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(32, 15);
		((Control)label7).TabIndex = 108;
		((Control)label7).Text = "ODU";
		((Control)tb_IduEeVer).Location = new Point(171, 115);
		((Control)tb_IduEeVer).Name = "tb_IduEeVer";
		((TextBoxBase)tb_IduEeVer).ReadOnly = true;
		((Control)tb_IduEeVer).Size = new Size(90, 21);
		((Control)tb_IduEeVer).TabIndex = 103;
		tb_IduEeVer.TextAlign = (HorizontalAlignment)2;
		((Control)tb_OduSwData).Location = new Point(43, 52);
		((Control)tb_OduSwData).Name = "tb_OduSwData";
		((TextBoxBase)tb_OduSwData).ReadOnly = true;
		((Control)tb_OduSwData).Size = new Size(85, 21);
		((Control)tb_OduSwData).TabIndex = 107;
		tb_OduSwData.TextAlign = (HorizontalAlignment)2;
		((Control)EE_Ver).AutoSize = true;
		((Control)EE_Ver).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)EE_Ver).Location = new Point(197, 100);
		((Control)EE_Ver).Name = "EE_Ver";
		((Control)EE_Ver).Size = new Size(38, 12);
		((Control)EE_Ver).TabIndex = 104;
		((Control)EE_Ver).Text = "EE Ver";
		((Control)label6).AutoSize = true;
		((Control)label6).Font = new Font("Arial", 7.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label6).Location = new Point(307, 7);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(84, 12);
		((Control)label6).TabIndex = 106;
		((Control)label6).Text = "Main Checksum";
		((Control)tB_IduSwCheckSum).Location = new Point(304, 25);
		((Control)tB_IduSwCheckSum).Name = "tB_IduSwCheckSum";
		((TextBoxBase)tB_IduSwCheckSum).ReadOnly = true;
		((Control)tB_IduSwCheckSum).Size = new Size(90, 21);
		((Control)tB_IduSwCheckSum).TabIndex = 105;
		tB_IduSwCheckSum.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)gradientTextBox5).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox5).Enabled = false;
		((Control)gradientTextBox5).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox5).ForeColor = Color.White;
		gradientTextBox5.GradientAngle = 0f;
		gradientTextBox5.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox5.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox5).Location = new Point(3, 4);
		((TextBoxBase)gradientTextBox5).Multiline = true;
		((Control)gradientTextBox5).Name = "gradientTextBox5";
		((Control)gradientTextBox5).Size = new Size(570, 20);
		((Control)gradientTextBox5).TabIndex = 193;
		((Control)gradientTextBox5).Text = "Software Ver";
		borderedPanel2.BorderColor = Color.Black;
		borderedPanel2.BorderWidth = 2;
		((Control)borderedPanel2).Controls.Add((Control)(object)MainBox);
		((Control)borderedPanel2).Controls.Add((Control)(object)gradientTextBox8);
		((Control)borderedPanel2).Location = new Point(1, 1);
		((Control)borderedPanel2).Name = "borderedPanel2";
		((Control)borderedPanel2).Size = new Size(577, 190);
		((Control)borderedPanel2).TabIndex = 201;
		((Control)MainBox).BackColor = Color.OldLace;
		((Control)MainBox).Location = new Point(2, 26);
		((TextBoxBase)MainBox).MaxLength = 600000000;
		((TextBoxBase)MainBox).Multiline = true;
		((Control)MainBox).Name = "MainBox";
		((TextBoxBase)MainBox).ReadOnly = true;
		MainBox.ScrollBars = (ScrollBars)2;
		((Control)MainBox).Size = new Size(570, 160);
		((Control)MainBox).TabIndex = 194;
		((TextBoxBase)gradientTextBox8).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox8).Enabled = false;
		((Control)gradientTextBox8).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox8).ForeColor = Color.White;
		gradientTextBox8.GradientAngle = 0f;
		gradientTextBox8.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox8.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox8).Location = new Point(4, 4);
		((TextBoxBase)gradientTextBox8).Multiline = true;
		((Control)gradientTextBox8).Name = "gradientTextBox8";
		((Control)gradientTextBox8).Size = new Size(570, 20);
		((Control)gradientTextBox8).TabIndex = 193;
		((Control)gradientTextBox8).Text = "Log";
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 2;
		((Control)borderedPanel1).Controls.Add((Control)(object)borderedPanel16);
		((Control)borderedPanel1).Controls.Add((Control)(object)gradientTextBox4);
		((Control)borderedPanel1).Location = new Point(580, 1);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(232, 364);
		((Control)borderedPanel1).TabIndex = 200;
		((Control)borderedPanel16).BackColor = Color.OldLace;
		borderedPanel16.BorderColor = Color.Black;
		borderedPanel16.BorderWidth = 1;
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_ODUFanFault);
		((Control)borderedPanel16).Controls.Add((Control)(object)label27);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_IDUFanFault);
		((Control)borderedPanel16).Controls.Add((Control)(object)label23);
		((Control)borderedPanel16).Controls.Add((Control)(object)label22);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_IDUFanFlag);
		((Control)borderedPanel16).Controls.Add((Control)(object)labelDown);
		((Control)borderedPanel16).Controls.Add((Control)(object)label40);
		((Control)borderedPanel16).Controls.Add((Control)(object)label49);
		((Control)borderedPanel16).Controls.Add((Control)(object)label24);
		((Control)borderedPanel16).Controls.Add((Control)(object)label20);
		((Control)borderedPanel16).Controls.Add((Control)(object)label29);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_DownFreq);
		((Control)borderedPanel16).Controls.Add((Control)(object)label48);
		((Control)borderedPanel16).Controls.Add((Control)(object)label21);
		((Control)borderedPanel16).Controls.Add((Control)(object)bn_IndoorFault);
		((Control)borderedPanel16).Controls.Add((Control)(object)label11);
		((Control)borderedPanel16).Controls.Add((Control)(object)label41);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_Limited);
		((Control)borderedPanel16).Controls.Add((Control)(object)bn_StopForever);
		((Control)borderedPanel16).Controls.Add((Control)(object)lb_DownFreq);
		((Control)borderedPanel16).Controls.Add((Control)(object)label57);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_Protect);
		((Control)borderedPanel16).Controls.Add((Control)(object)bn_ECO);
		((Control)borderedPanel16).Controls.Add((Control)(object)textFreqSet);
		((Control)borderedPanel16).Controls.Add((Control)(object)label42);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_Fault);
		((Control)borderedPanel16).Controls.Add((Control)(object)bn_PFC);
		((Control)borderedPanel16).Controls.Add((Control)(object)labelL);
		((Control)borderedPanel16).Controls.Add((Control)(object)lB_PFC);
		((Control)borderedPanel16).Controls.Add((Control)(object)label30);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_RecyForn);
		((Control)borderedPanel16).Controls.Add((Control)(object)textFreqReal);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_ReOile);
		((Control)borderedPanel16).Controls.Add((Control)(object)textFreqGoal);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_Doforst);
		((Control)borderedPanel16).Controls.Add((Control)(object)labelP);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_AuxHeat);
		((Control)borderedPanel16).Controls.Add((Control)(object)labelE);
		((Control)borderedPanel16).Controls.Add((Control)(object)label28);
		((Control)borderedPanel16).Controls.Add((Control)(object)label16);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_TestRun);
		((Control)borderedPanel16).Controls.Add((Control)(object)label25);
		((Control)borderedPanel16).Controls.Add((Control)(object)label31);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_Comp);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_4Way);
		((Control)borderedPanel16).Controls.Add((Control)(object)bT_OutFan);
		((Control)borderedPanel16).Controls.Add((Control)(object)label26);
		((Control)borderedPanel16).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)borderedPanel16).Location = new Point(3, 25);
		((Control)borderedPanel16).Name = "borderedPanel16";
		((Control)borderedPanel16).Size = new Size(226, 335);
		((Control)borderedPanel16).TabIndex = 209;
		((Control)bT_ODUFanFault).BackColor = Color.MistyRose;
		((Control)bT_ODUFanFault).Enabled = false;
		((Control)bT_ODUFanFault).Location = new Point(85, 300);
		((Control)bT_ODUFanFault).Margin = new Padding(2);
		((Control)bT_ODUFanFault).Name = "bT_ODUFanFault";
		((Control)bT_ODUFanFault).Size = new Size(14, 14);
		((Control)bT_ODUFanFault).TabIndex = 181;
		((ButtonBase)bT_ODUFanFault).UseVisualStyleBackColor = false;
		((Control)label27).AutoSize = true;
		((Control)label27).Location = new Point(9, 299);
		((Control)label27).Name = "label27";
		((Control)label27).Size = new Size(66, 15);
		((Control)label27).TabIndex = 180;
		((Control)label27).Text = "OFan Fault";
		((Control)bT_IDUFanFault).BackColor = Color.MistyRose;
		((Control)bT_IDUFanFault).Enabled = false;
		((Control)bT_IDUFanFault).Location = new Point(195, 300);
		((Control)bT_IDUFanFault).Margin = new Padding(2);
		((Control)bT_IDUFanFault).Name = "bT_IDUFanFault";
		((Control)bT_IDUFanFault).Size = new Size(14, 14);
		((Control)bT_IDUFanFault).TabIndex = 179;
		((ButtonBase)bT_IDUFanFault).UseVisualStyleBackColor = false;
		((Control)label23).AutoSize = true;
		((Control)label23).Location = new Point(125, 299);
		((Control)label23).Name = "label23";
		((Control)label23).Size = new Size(60, 15);
		((Control)label23).TabIndex = 178;
		((Control)label23).Text = "IFan Fault";
		((Control)label22).AutoSize = true;
		((Control)label22).Location = new Point(136, 219);
		((Control)label22).Name = "label22";
		((Control)label22).Size = new Size(49, 15);
		((Control)label22).TabIndex = 177;
		((Control)label22).Text = "IDU Fan";
		((Control)bT_IDUFanFlag).BackColor = Color.MistyRose;
		((Control)bT_IDUFanFlag).Enabled = false;
		((Control)bT_IDUFanFlag).Location = new Point(195, 220);
		((Control)bT_IDUFanFlag).Margin = new Padding(2);
		((Control)bT_IDUFanFlag).Name = "bT_IDUFanFlag";
		((Control)bT_IDUFanFlag).Size = new Size(14, 14);
		((Control)bT_IDUFanFlag).TabIndex = 176;
		((ButtonBase)bT_IDUFanFlag).UseVisualStyleBackColor = false;
		((Control)labelDown).AutoSize = true;
		((Control)labelDown).Font = new Font("宋体", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)labelDown).ForeColor = Color.Red;
		((Control)labelDown).Location = new Point(104, 156);
		((Control)labelDown).Margin = new Padding(0, 0, 3, 0);
		((Control)labelDown).Name = "labelDown";
		((Control)labelDown).Size = new Size(53, 11);
		((Control)labelDown).TabIndex = 157;
		((Control)labelDown).Text = "DownFreq";
		((Control)label40).AutoSize = true;
		((Control)label40).Location = new Point(20, 279);
		((Control)label40).Name = "label40";
		((Control)label40).Size = new Size(55, 15);
		((Control)label40).TabIndex = 175;
		((Control)label40).Text = "Collect F";
		((Control)label49).AutoSize = true;
		((Control)label49).ForeColor = SystemColors.Desktop;
		((Control)label49).Location = new Point(20, 8);
		((Control)label49).Margin = new Padding(5, 0, 5, 0);
		((Control)label49).Name = "label49";
		((Control)label49).Size = new Size(46, 15);
		((Control)label49).TabIndex = 145;
		((Control)label49).Text = "Target ";
		((Control)label24).AutoSize = true;
		((Control)label24).Location = new Point(44, 239);
		((Control)label24).Name = "label24";
		((Control)label24).Size = new Size(31, 15);
		((Control)label24).TabIndex = 174;
		((Control)label24).Text = "Test";
		((Control)label20).AutoSize = true;
		((Control)label20).Location = new Point(31, 85);
		((Control)label20).Margin = new Padding(1);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(34, 15);
		((Control)label20).TabIndex = 148;
		((Control)label20).Text = "Fault";
		((Control)label29).AutoSize = true;
		((Control)label29).Location = new Point(141, 199);
		((Control)label29).Name = "label29";
		((Control)label29).Size = new Size(44, 15);
		((Control)label29).TabIndex = 173;
		((Control)label29).Text = "Ret Oil";
		((Control)bT_DownFreq).BackColor = Color.MistyRose;
		((Control)bT_DownFreq).Enabled = false;
		((Control)bT_DownFreq).Location = new Point(15, 153);
		((Control)bT_DownFreq).Margin = new Padding(1);
		((Control)bT_DownFreq).Name = "bT_DownFreq";
		((Control)bT_DownFreq).Size = new Size(16, 16);
		((Control)bT_DownFreq).TabIndex = 156;
		((ButtonBase)bT_DownFreq).UseVisualStyleBackColor = false;
		((Control)label48).AutoSize = true;
		((Control)label48).Location = new Point(136, 179);
		((Control)label48).Name = "label48";
		((Control)label48).Size = new Size(49, 15);
		((Control)label48).TabIndex = 172;
		((Control)label48).Text = "Defrost";
		((Control)label21).AutoSize = true;
		((Control)label21).Location = new Point(31, 132);
		((Control)label21).Name = "label21";
		((Control)label21).Size = new Size(60, 15);
		((Control)label21).TabIndex = 149;
		((Control)label21).Text = "LimitFreq";
		((Control)bn_IndoorFault).BackColor = Color.MistyRose;
		((Control)bn_IndoorFault).Enabled = false;
		((Control)bn_IndoorFault).Location = new Point(195, 280);
		((Control)bn_IndoorFault).Margin = new Padding(2);
		((Control)bn_IndoorFault).Name = "bn_IndoorFault";
		((Control)bn_IndoorFault).Size = new Size(14, 14);
		((Control)bn_IndoorFault).TabIndex = 171;
		((ButtonBase)bn_IndoorFault).UseVisualStyleBackColor = false;
		((Control)label11).AutoSize = true;
		((Control)label11).ForeColor = SystemColors.Desktop;
		((Control)label11).Location = new Point(37, 35);
		((Control)label11).Margin = new Padding(3, 5, 3, 5);
		((Control)label11).Name = "label11";
		((Control)label11).Size = new Size(26, 15);
		((Control)label11).TabIndex = 140;
		((Control)label11).Text = "Set";
		((Control)label41).AutoSize = true;
		((Control)label41).Location = new Point(129, 279);
		((Control)label41).Name = "label41";
		((Control)label41).Size = new Size(56, 15);
		((Control)label41).TabIndex = 170;
		((Control)label41).Text = "IDU Fault";
		((Control)bT_Limited).BackColor = Color.MistyRose;
		((Control)bT_Limited).Enabled = false;
		((Control)bT_Limited).Location = new Point(15, 131);
		((Control)bT_Limited).Margin = new Padding(1);
		((Control)bT_Limited).Name = "bT_Limited";
		((Control)bT_Limited).Size = new Size(16, 16);
		((Control)bT_Limited).TabIndex = 147;
		((ButtonBase)bT_Limited).UseVisualStyleBackColor = false;
		((Control)bn_StopForever).BackColor = Color.MistyRose;
		((Control)bn_StopForever).Enabled = false;
		((Control)bn_StopForever).Location = new Point(85, 320);
		((Control)bn_StopForever).Margin = new Padding(2);
		((Control)bn_StopForever).Name = "bn_StopForever";
		((Control)bn_StopForever).Size = new Size(14, 14);
		((Control)bn_StopForever).TabIndex = 169;
		((ButtonBase)bn_StopForever).UseVisualStyleBackColor = false;
		((Control)lb_DownFreq).AutoSize = true;
		((Control)lb_DownFreq).Location = new Point(31, 154);
		((Control)lb_DownFreq).Name = "lb_DownFreq";
		((Control)lb_DownFreq).Size = new Size(68, 15);
		((Control)lb_DownFreq).TabIndex = 155;
		((Control)lb_DownFreq).Text = "DowmFreq";
		((Control)label57).AutoSize = true;
		((Control)label57).Location = new Point(23, 319);
		((Control)label57).Name = "label57";
		((Control)label57).Size = new Size(52, 15);
		((Control)label57).TabIndex = 168;
		((Control)label57).Text = "Ever Off";
		((Control)bT_Protect).BackColor = Color.MistyRose;
		((Control)bT_Protect).Enabled = false;
		((Control)bT_Protect).Location = new Point(15, 108);
		((Control)bT_Protect).Margin = new Padding(1);
		((Control)bT_Protect).Name = "bT_Protect";
		((Control)bT_Protect).Size = new Size(16, 16);
		((Control)bT_Protect).TabIndex = 150;
		((ButtonBase)bT_Protect).UseVisualStyleBackColor = false;
		((Control)bn_ECO).BackColor = Color.MistyRose;
		((Control)bn_ECO).Enabled = false;
		((Control)bn_ECO).Location = new Point(195, 260);
		((Control)bn_ECO).Margin = new Padding(2);
		((Control)bn_ECO).Name = "bn_ECO";
		((Control)bn_ECO).Size = new Size(14, 14);
		((Control)bn_ECO).TabIndex = 167;
		((ButtonBase)bn_ECO).UseVisualStyleBackColor = false;
		((Control)textFreqSet).BackColor = Color.LightCyan;
		((Control)textFreqSet).Location = new Point(71, 31);
		((Control)textFreqSet).Name = "textFreqSet";
		((TextBoxBase)textFreqSet).ReadOnly = true;
		((Control)textFreqSet).Size = new Size(111, 21);
		((Control)textFreqSet).TabIndex = 142;
		((Control)label42).AutoSize = true;
		((Control)label42).Location = new Point(142, 259);
		((Control)label42).Name = "label42";
		((Control)label42).Size = new Size(43, 15);
		((Control)label42).TabIndex = 166;
		((Control)label42).Text = " E C O ";
		((Control)bT_Fault).BackColor = Color.MistyRose;
		((Control)bT_Fault).Enabled = false;
		((Control)bT_Fault).Location = new Point(15, 84);
		((Control)bT_Fault).Margin = new Padding(1);
		((Control)bT_Fault).Name = "bT_Fault";
		((Control)bT_Fault).Size = new Size(16, 16);
		((Control)bT_Fault).TabIndex = 146;
		((ButtonBase)bT_Fault).UseVisualStyleBackColor = false;
		((Control)bn_PFC).BackColor = Color.MistyRose;
		((Control)bn_PFC).Enabled = false;
		((Control)bn_PFC).Location = new Point(195, 240);
		((Control)bn_PFC).Margin = new Padding(2);
		((Control)bn_PFC).Name = "bn_PFC";
		((Control)bn_PFC).Size = new Size(14, 14);
		((Control)bn_PFC).TabIndex = 165;
		((ButtonBase)bn_PFC).UseVisualStyleBackColor = false;
		((Control)labelL).AutoSize = true;
		((Control)labelL).Font = new Font("宋体", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)labelL).ForeColor = Color.Red;
		((Control)labelL).Location = new Point(104, 134);
		((Control)labelL).Margin = new Padding(0, 0, 3, 0);
		((Control)labelL).Name = "labelL";
		((Control)labelL).Size = new Size(59, 11);
		((Control)labelL).TabIndex = 154;
		((Control)labelL).Text = "LimitFreq";
		((Control)lB_PFC).AutoSize = true;
		((Control)lB_PFC).Location = new Point(150, 239);
		((Control)lB_PFC).Name = "lB_PFC";
		((Control)lB_PFC).Size = new Size(35, 15);
		((Control)lB_PFC).TabIndex = 164;
		((Control)lB_PFC).Text = "  PFC";
		((Control)label30).AutoSize = true;
		((Control)label30).Location = new Point(31, 109);
		((Control)label30).Name = "label30";
		((Control)label30).Size = new Size(49, 15);
		((Control)label30).TabIndex = 151;
		((Control)label30).Text = "Protect";
		((Control)bT_RecyForn).BackColor = Color.MistyRose;
		((Control)bT_RecyForn).Enabled = false;
		((Control)bT_RecyForn).Location = new Point(85, 280);
		((Control)bT_RecyForn).Margin = new Padding(2);
		((Control)bT_RecyForn).Name = "bT_RecyForn";
		((Control)bT_RecyForn).Size = new Size(14, 14);
		((Control)bT_RecyForn).TabIndex = 162;
		((ButtonBase)bT_RecyForn).UseVisualStyleBackColor = false;
		((Control)textFreqReal).BackColor = Color.LightCyan;
		((Control)textFreqReal).Location = new Point(71, 58);
		((Control)textFreqReal).Name = "textFreqReal";
		((TextBoxBase)textFreqReal).ReadOnly = true;
		((Control)textFreqReal).Size = new Size(111, 21);
		((Control)textFreqReal).TabIndex = 141;
		((Control)bT_ReOile).BackColor = Color.MistyRose;
		((Control)bT_ReOile).Enabled = false;
		((Control)bT_ReOile).Location = new Point(195, 200);
		((Control)bT_ReOile).Margin = new Padding(2);
		((Control)bT_ReOile).Name = "bT_ReOile";
		((Control)bT_ReOile).Size = new Size(14, 14);
		((Control)bT_ReOile).TabIndex = 157;
		((ButtonBase)bT_ReOile).UseVisualStyleBackColor = false;
		((Control)textFreqGoal).BackColor = Color.LightCyan;
		((Control)textFreqGoal).Location = new Point(71, 4);
		((Control)textFreqGoal).Name = "textFreqGoal";
		((TextBoxBase)textFreqGoal).ReadOnly = true;
		((Control)textFreqGoal).Size = new Size(111, 21);
		((Control)textFreqGoal).TabIndex = 144;
		((Control)bT_Doforst).BackColor = Color.MistyRose;
		((Control)bT_Doforst).Enabled = false;
		((Control)bT_Doforst).Location = new Point(195, 180);
		((Control)bT_Doforst).Margin = new Padding(2);
		((Control)bT_Doforst).Name = "bT_Doforst";
		((Control)bT_Doforst).Size = new Size(14, 14);
		((Control)bT_Doforst).TabIndex = 156;
		((ButtonBase)bT_Doforst).UseVisualStyleBackColor = false;
		((Control)labelP).AutoSize = true;
		((Control)labelP).Font = new Font("宋体", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)labelP).ForeColor = Color.Red;
		((Control)labelP).Location = new Point(104, 111);
		((Control)labelP).Margin = new Padding(0);
		((Control)labelP).Name = "labelP";
		((Control)labelP).Size = new Size(47, 11);
		((Control)labelP).TabIndex = 153;
		((Control)labelP).Text = "Protect";
		((Control)bT_AuxHeat).BackColor = Color.MistyRose;
		((Control)bT_AuxHeat).Enabled = false;
		((Control)bT_AuxHeat).Location = new Point(85, 260);
		((Control)bT_AuxHeat).Margin = new Padding(2);
		((Control)bT_AuxHeat).Name = "bT_AuxHeat";
		((Control)bT_AuxHeat).Size = new Size(14, 14);
		((Control)bT_AuxHeat).TabIndex = 152;
		((ButtonBase)bT_AuxHeat).UseVisualStyleBackColor = false;
		((Control)labelE).AutoSize = true;
		((Control)labelE).Font = new Font("宋体", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)labelE).ForeColor = Color.Red;
		((Control)labelE).Location = new Point(104, 87);
		((Control)labelE).Margin = new Padding(0);
		((Control)labelE).Name = "labelE";
		((Control)labelE).Size = new Size(35, 11);
		((Control)labelE).TabIndex = 152;
		((Control)labelE).Text = "Fault";
		((Control)label28).AutoSize = true;
		((Control)label28).Location = new Point(23, 259);
		((Control)label28).Name = "label28";
		((Control)label28).Size = new Size(52, 15);
		((Control)label28).TabIndex = 153;
		((Control)label28).Text = "Preheat";
		((Control)label16).AutoSize = true;
		((Control)label16).ForeColor = SystemColors.Desktop;
		((Control)label16).Location = new Point(3, 59);
		((Control)label16).Name = "label16";
		((Control)label16).Size = new Size(60, 15);
		((Control)label16).TabIndex = 143;
		((Control)label16).Text = "Real Freq";
		((Control)bT_TestRun).BackColor = Color.MistyRose;
		((Control)bT_TestRun).Enabled = false;
		((Control)bT_TestRun).Location = new Point(85, 240);
		((Control)bT_TestRun).Margin = new Padding(2);
		((Control)bT_TestRun).Name = "bT_TestRun";
		((Control)bT_TestRun).Size = new Size(14, 14);
		((Control)bT_TestRun).TabIndex = 160;
		((ButtonBase)bT_TestRun).UseVisualStyleBackColor = false;
		((Control)label25).AutoSize = true;
		((Control)label25).Location = new Point(35, 179);
		((Control)label25).Name = "label25";
		((Control)label25).Size = new Size(40, 15);
		((Control)label25).TabIndex = 149;
		((Control)label25).Text = "Comp";
		((Control)label31).AutoSize = true;
		((Control)label31).Location = new Point(25, 219);
		((Control)label31).Name = "label31";
		((Control)label31).Size = new Size(50, 15);
		((Control)label31).TabIndex = 155;
		((Control)label31).Text = "Out Fan";
		((Control)bT_Comp).BackColor = Color.MistyRose;
		((Control)bT_Comp).Enabled = false;
		((Control)bT_Comp).Location = new Point(85, 180);
		((Control)bT_Comp).Margin = new Padding(2);
		((Control)bT_Comp).Name = "bT_Comp";
		((Control)bT_Comp).Size = new Size(14, 14);
		((Control)bT_Comp).TabIndex = 148;
		((ButtonBase)bT_Comp).UseVisualStyleBackColor = false;
		((Control)bT_4Way).BackColor = Color.MistyRose;
		((Control)bT_4Way).Enabled = false;
		((Control)bT_4Way).Location = new Point(85, 200);
		((Control)bT_4Way).Margin = new Padding(2);
		((Control)bT_4Way).Name = "bT_4Way";
		((Control)bT_4Way).Size = new Size(14, 14);
		((Control)bT_4Way).TabIndex = 154;
		((ButtonBase)bT_4Way).UseVisualStyleBackColor = false;
		((Control)bT_OutFan).BackColor = Color.MistyRose;
		((Control)bT_OutFan).Enabled = false;
		((Control)bT_OutFan).Location = new Point(85, 220);
		((Control)bT_OutFan).Margin = new Padding(2);
		((Control)bT_OutFan).Name = "bT_OutFan";
		((Control)bT_OutFan).Size = new Size(14, 14);
		((Control)bT_OutFan).TabIndex = 150;
		((ButtonBase)bT_OutFan).UseVisualStyleBackColor = false;
		((Control)label26).AutoSize = true;
		((Control)label26).Location = new Point(36, 199);
		((Control)label26).Name = "label26";
		((Control)label26).Size = new Size(39, 15);
		((Control)label26).TabIndex = 151;
		((Control)label26).Text = "4Way";
		((TextBoxBase)gradientTextBox4).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox4).Enabled = false;
		((Control)gradientTextBox4).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox4).ForeColor = Color.White;
		gradientTextBox4.GradientAngle = 0f;
		gradientTextBox4.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox4.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox4).Location = new Point(3, 3);
		((TextBoxBase)gradientTextBox4).Multiline = true;
		((Control)gradientTextBox4).Name = "gradientTextBox4";
		((Control)gradientTextBox4).Size = new Size(200, 20);
		((Control)gradientTextBox4).TabIndex = 193;
		((Control)gradientTextBox4).Text = "Status";
		((TextBoxBase)gradientTextBox2).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox2).Cursor = Cursors.Default;
		((Control)gradientTextBox2).Enabled = false;
		((Control)gradientTextBox2).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox2).ForeColor = Color.White;
		gradientTextBox2.GradientAngle = 0f;
		gradientTextBox2.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox2.GradientColor2 = SystemColors.ButtonFace;
		((TextBoxBase)gradientTextBox2).HideSelection = false;
		((Control)gradientTextBox2).Location = new Point(1, 621);
		((TextBoxBase)gradientTextBox2).Multiline = true;
		((Control)gradientTextBox2).Name = "gradientTextBox2";
		((TextBoxBase)gradientTextBox2).ReadOnly = true;
		((Control)gradientTextBox2).Size = new Size(0, 0);
		((Control)gradientTextBox2).TabIndex = 252;
		((Control)gradientTextBox2).TabStop = false;
		((Control)gradientTextBox2).Text = "User";
		((Control)textBox25).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox25).Location = new Point(169, 79);
		((Control)textBox25).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox25).Name = "textBox25";
		((TextBoxBase)textBox25).ReadOnly = true;
		((Control)textBox25).Size = new Size(54, 21);
		((Control)textBox25).TabIndex = 186;
		textBox25.TextAlign = (HorizontalAlignment)2;
		((Control)textBox26).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox26).Location = new Point(168, 52);
		((Control)textBox26).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox26).Name = "textBox26";
		((TextBoxBase)textBox26).ReadOnly = true;
		((Control)textBox26).Size = new Size(55, 21);
		((Control)textBox26).TabIndex = 187;
		textBox26.TextAlign = (HorizontalAlignment)2;
		((Control)textBox27).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox27).Location = new Point(58, 55);
		((Control)textBox27).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox27).Name = "textBox27";
		((TextBoxBase)textBox27).ReadOnly = true;
		((Control)textBox27).Size = new Size(54, 21);
		((Control)textBox27).TabIndex = 181;
		textBox27.TextAlign = (HorizontalAlignment)2;
		((Control)textBox28).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox28).Location = new Point(58, 79);
		((Control)textBox28).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox28).Name = "textBox28";
		((TextBoxBase)textBox28).ReadOnly = true;
		((Control)textBox28).Size = new Size(54, 21);
		((Control)textBox28).TabIndex = 183;
		textBox28.TextAlign = (HorizontalAlignment)2;
		((Control)textBox29).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox29).Location = new Point(169, 28);
		((Control)textBox29).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox29).Name = "textBox29";
		((TextBoxBase)textBox29).ReadOnly = true;
		((Control)textBox29).Size = new Size(54, 21);
		((Control)textBox29).TabIndex = 184;
		textBox29.TextAlign = (HorizontalAlignment)2;
		((Control)textBox24).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox24).Location = new Point(58, 28);
		((Control)textBox24).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox24).Name = "textBox24";
		((TextBoxBase)textBox24).ReadOnly = true;
		((Control)textBox24).Size = new Size(54, 21);
		((Control)textBox24).TabIndex = 185;
		textBox24.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)gradientTextBox1).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox1).Cursor = Cursors.Default;
		((Control)gradientTextBox1).Enabled = false;
		((Control)gradientTextBox1).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox1).ForeColor = Color.White;
		gradientTextBox1.GradientAngle = 0f;
		gradientTextBox1.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox1.GradientColor2 = SystemColors.ButtonFace;
		((TextBoxBase)gradientTextBox1).HideSelection = false;
		((Control)gradientTextBox1).Location = new Point(3, 2);
		((TextBoxBase)gradientTextBox1).Multiline = true;
		((Control)gradientTextBox1).Name = "gradientTextBox1";
		((TextBoxBase)gradientTextBox1).ReadOnly = true;
		((Control)gradientTextBox1).Size = new Size(225, 20);
		((Control)gradientTextBox1).TabIndex = 195;
		((Control)gradientTextBox1).TabStop = false;
		((Control)gradientTextBox1).Text = "User";
		((Control)label_User1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User1).Location = new Point(10, 31);
		((Control)label_User1).Name = "label_User1";
		((Control)label_User1).Size = new Size(41, 15);
		((Control)label_User1).TabIndex = 180;
		((Control)label_User1).Text = "User1";
		label_User1.TextAlign = (ContentAlignment)64;
		((Control)label_User1).Click += label_User1_Click;
		((Control)label_User5).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User5).Location = new Point(10, 81);
		((Control)label_User5).Name = "label_User5";
		((Control)label_User5).Size = new Size(41, 15);
		((Control)label_User5).TabIndex = 211;
		((Control)label_User5).Text = "User5";
		label_User5.TextAlign = (ContentAlignment)64;
		((Control)label_User5).Click += label_User5_Click;
		((Control)label_User2).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User2).Location = new Point(120, 31);
		((Control)label_User2).Name = "label_User2";
		((Control)label_User2).Size = new Size(41, 15);
		((Control)label_User2).TabIndex = 214;
		((Control)label_User2).Text = "User2";
		label_User2.TextAlign = (ContentAlignment)64;
		((Control)label_User2).Click += label_User2_Click;
		((Control)label_User6).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User6).Location = new Point(120, 82);
		((Control)label_User6).Name = "label_User6";
		((Control)label_User6).Size = new Size(41, 15);
		((Control)label_User6).TabIndex = 215;
		((Control)label_User6).Text = "User6";
		label_User6.TextAlign = (ContentAlignment)64;
		((Control)label_User6).Click += label_User6_Click;
		((Control)label_User3).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User3).Location = new Point(10, 58);
		((Control)label_User3).Name = "label_User3";
		((Control)label_User3).Size = new Size(41, 15);
		((Control)label_User3).TabIndex = 218;
		((Control)label_User3).Text = "User3";
		label_User3.TextAlign = (ContentAlignment)64;
		((Control)label_User3).Click += label_User3_Click;
		((Control)tb_User1).BackColor = Color.OldLace;
		((Control)tb_User1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User1).Location = new Point(9, 28);
		((Control)tb_User1).Name = "tb_User1";
		((Control)tb_User1).Size = new Size(43, 21);
		((Control)tb_User1).TabIndex = 226;
		((Control)tb_User1).Text = "User1";
		tb_User1.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User1).Visible = false;
		((TextBoxBase)tb_User1).Click += tb_User1_Leave;
		((Control)tb_User1).Leave += tb_User1_Leave;
		((Control)tb_User5).BackColor = Color.OldLace;
		((Control)tb_User5).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User5).Location = new Point(9, 79);
		((Control)tb_User5).Name = "tb_User5";
		((Control)tb_User5).Size = new Size(43, 21);
		((Control)tb_User5).TabIndex = 227;
		((Control)tb_User5).Text = "User5";
		tb_User5.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User5).Visible = false;
		((TextBoxBase)tb_User5).Click += tb_User5_Leave;
		((Control)tb_User5).Leave += tb_User5_Leave;
		((Control)tb_User2).BackColor = Color.OldLace;
		((Control)tb_User2).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User2).Location = new Point(119, 28);
		((Control)tb_User2).Name = "tb_User2";
		((Control)tb_User2).Size = new Size(43, 21);
		((Control)tb_User2).TabIndex = 230;
		((Control)tb_User2).Text = "User2";
		tb_User2.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User2).Visible = false;
		((TextBoxBase)tb_User2).Click += tb_User2_Leave;
		((Control)tb_User2).Leave += tb_User2_Leave;
		((Control)tb_User6).BackColor = Color.OldLace;
		((Control)tb_User6).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User6).Location = new Point(119, 79);
		((Control)tb_User6).Name = "tb_User6";
		((Control)tb_User6).Size = new Size(43, 21);
		((Control)tb_User6).TabIndex = 231;
		((Control)tb_User6).Text = "User6";
		tb_User6.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User6).Visible = false;
		((TextBoxBase)tb_User6).Click += tb_User6_Leave;
		((Control)tb_User6).Leave += tb_User6_Leave;
		((Control)tb_User3).BackColor = Color.OldLace;
		((Control)tb_User3).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User3).Location = new Point(9, 55);
		((Control)tb_User3).Name = "tb_User3";
		((Control)tb_User3).Size = new Size(43, 21);
		((Control)tb_User3).TabIndex = 234;
		((Control)tb_User3).Text = "User3";
		tb_User3.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User3).Visible = false;
		((TextBoxBase)tb_User3).Click += tb_User3_Leave;
		((Control)tb_User3).Leave += tb_User3_Leave;
		((Control)textBox17).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox17).Location = new Point(169, 105);
		((Control)textBox17).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox17).Name = "textBox17";
		((TextBoxBase)textBox17).ReadOnly = true;
		((Control)textBox17).Size = new Size(54, 21);
		((Control)textBox17).TabIndex = 240;
		textBox17.TextAlign = (HorizontalAlignment)2;
		((Control)textBox16).Font = new Font("Arial", 9f, (FontStyle)1);
		((Control)textBox16).Location = new Point(58, 105);
		((Control)textBox16).Margin = new Padding(3, 5, 3, 5);
		((Control)textBox16).Name = "textBox16";
		((TextBoxBase)textBox16).ReadOnly = true;
		((Control)textBox16).Size = new Size(54, 21);
		((Control)textBox16).TabIndex = 239;
		textBox16.TextAlign = (HorizontalAlignment)2;
		((Control)label_User7).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User7).Location = new Point(10, 109);
		((Control)label_User7).Name = "label_User7";
		((Control)label_User7).Size = new Size(41, 15);
		((Control)label_User7).TabIndex = 246;
		((Control)label_User7).Text = "User7";
		label_User7.TextAlign = (ContentAlignment)64;
		((Control)label_User7).Click += label_User7_Click;
		((Control)tb_User7).BackColor = Color.OldLace;
		((Control)tb_User7).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User7).Location = new Point(9, 106);
		((Control)tb_User7).Name = "tb_User7";
		((Control)tb_User7).Size = new Size(43, 21);
		((Control)tb_User7).TabIndex = 247;
		((Control)tb_User7).Text = "User7";
		tb_User7.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User7).Visible = false;
		((TextBoxBase)tb_User7).Click += tb_User7_Leave;
		((Control)tb_User7).Leave += tb_User7_Leave;
		((Control)label_User8).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User8).Location = new Point(120, 110);
		((Control)label_User8).Name = "label_User8";
		((Control)label_User8).Size = new Size(41, 15);
		((Control)label_User8).TabIndex = 248;
		((Control)label_User8).Text = "User8";
		label_User8.TextAlign = (ContentAlignment)64;
		((Control)label_User8).Click += label_User8_Click;
		((Control)tb_User8).BackColor = Color.OldLace;
		((Control)tb_User8).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User8).Location = new Point(119, 106);
		((Control)tb_User8).Name = "tb_User8";
		((Control)tb_User8).Size = new Size(43, 21);
		((Control)tb_User8).TabIndex = 249;
		((Control)tb_User8).Text = "User8";
		tb_User8.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User8).Visible = false;
		((TextBoxBase)tb_User8).Click += tb_User8_Leave;
		((Control)tb_User8).Leave += tb_User8_Leave;
		((Control)label_User4).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label_User4).Location = new Point(120, 58);
		((Control)label_User4).Name = "label_User4";
		((Control)label_User4).Size = new Size(41, 15);
		((Control)label_User4).TabIndex = 250;
		((Control)label_User4).Text = "User4";
		label_User4.TextAlign = (ContentAlignment)64;
		((Control)tb_User4).BackColor = Color.OldLace;
		((Control)tb_User4).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tb_User4).Location = new Point(119, 53);
		((Control)tb_User4).Name = "tb_User4";
		((Control)tb_User4).Size = new Size(43, 21);
		((Control)tb_User4).TabIndex = 251;
		((Control)tb_User4).Text = "User4";
		tb_User4.TextAlign = (HorizontalAlignment)1;
		((Control)tb_User4).Visible = false;
		((TextBoxBase)tb_User4).Click += tb_User4_Leave;
		((Control)tb_User4).Leave += tb_User4_Leave;
		((Control)borderedPanel8).BackColor = Color.OldLace;
		borderedPanel8.BorderColor = Color.Black;
		borderedPanel8.BorderWidth = 2;
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User4);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User4);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User8);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User8);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User7);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User7);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox16);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox17);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User3);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User6);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User2);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User5);
		((Control)borderedPanel8).Controls.Add((Control)(object)tb_User1);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User3);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User6);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User2);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User5);
		((Control)borderedPanel8).Controls.Add((Control)(object)label_User1);
		((Control)borderedPanel8).Controls.Add((Control)(object)gradientTextBox1);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox24);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox29);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox28);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox27);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox26);
		((Control)borderedPanel8).Controls.Add((Control)(object)textBox25);
		((Control)borderedPanel8).Location = new Point(580, 505);
		((Control)borderedPanel8).Name = "borderedPanel8";
		((Control)borderedPanel8).Size = new Size(233, 134);
		((Control)borderedPanel8).TabIndex = 207;
		((Control)borderedPanel8).Visible = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(815, 645);
		((Control)this).Controls.Add((Control)(object)gradientTextBox2);
		((Control)this).Controls.Add((Control)(object)borderedPanel8);
		((Control)this).Controls.Add((Control)(object)borderedPanel7);
		((Control)this).Controls.Add((Control)(object)borderedPanel6);
		((Control)this).Controls.Add((Control)(object)borderedPanel5);
		((Control)this).Controls.Add((Control)(object)borderedPanel3);
		((Control)this).Controls.Add((Control)(object)borderedPanel2);
		((Control)this).Controls.Add((Control)(object)borderedPanel1);
		((Control)this).Controls.Add((Control)(object)pictureBox_Led);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).Name = "Monitor";
		((Control)this).Text = "Monitor";
		((Form)this).Load += Monitor_Load;
		((Control)this).Resize += Monitor_Resize;
		((ISupportInitialize)pictureBox_Led).EndInit();
		((Control)borderedPanel7).ResumeLayout(false);
		((Control)borderedPanel7).PerformLayout();
		((Control)borderedPanel12).ResumeLayout(false);
		((Control)borderedPanel12).PerformLayout();
		((Control)panel5).ResumeLayout(false);
		((Control)panel5).PerformLayout();
		((Control)borderedPanel6).ResumeLayout(false);
		((Control)borderedPanel6).PerformLayout();
		((Control)borderedPanel11).ResumeLayout(false);
		((Control)borderedPanel11).PerformLayout();
		((Control)borderedPanel5).ResumeLayout(false);
		((Control)borderedPanel5).PerformLayout();
		((Control)borderedPanel15).ResumeLayout(false);
		((Control)borderedPanel15).PerformLayout();
		((Control)borderedPanel3).ResumeLayout(false);
		((Control)borderedPanel3).PerformLayout();
		((Control)borderedPanel14).ResumeLayout(false);
		((Control)borderedPanel14).PerformLayout();
		((Control)borderedPanel2).ResumeLayout(false);
		((Control)borderedPanel2).PerformLayout();
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)borderedPanel1).PerformLayout();
		((Control)borderedPanel16).ResumeLayout(false);
		((Control)borderedPanel16).PerformLayout();
		((Control)borderedPanel8).ResumeLayout(false);
		((Control)borderedPanel8).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
