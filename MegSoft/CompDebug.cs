using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MegSoft;

public class CompDebug : Form
{
	private int[] DA89X1C = new int[5] { 2, 700, 240, 600, 600 };

	private int[] DA108X1C = new int[5] { 2, 400, 330, 1200, 1200 };

	private int[] ASM108D13UF = new int[5] { 2, 1150, 325, 1100, 1100 };

	private int[] ASM89D10UFZ = new int[5] { 2, 1300, 314, 1170, 1170 };

	private int[] ASC104SD = new int[5] { 2, 730, 300, 770, 770 };

	private int[] ASC092CD = new int[5] { 3, 2900, 300, 280, 280 };

	private int[] ASC102SF = new int[5] { 2, 740, 234, 980, 980 };

	private int[] ASC084SD = new int[5] { 2, 1, 1, 1, 1 };

	private int[] KNB092FFYMC = new int[5] { 3, 290, 240, 260, 260 };

	private int[] LG = new int[5] { 3, 1245, 420, 900, 900 };

	private IContainer components;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private TabPage tabPage2;

	private StatusStrip statusStrip1;

	private Label label2;

	private TextBox textBox2;

	private Label label1;

	private Label label19;

	private TextBox textBox1;

	private CheckBox checkBox2;

	private Label label6;

	private TextBox tB_MPpole;

	private Label label7;

	private TextBox tB_MPwindres;

	private Label label8;

	private TextBox tB_MPvolt;

	private Label label9;

	private Label label11;

	private TextBox tB_MPld;

	private Label label10;

	private TextBox tB_MPlq;

	private Label label12;

	private Label label15;

	private Label label14;

	private Label label16;

	private TextBox textBox9;

	private Label label13;

	private TabPage tabPage3;

	private TabPage tabPage4;

	private TabPage tabPage5;

	private TabPage tabPage6;

	private Label label5;

	private Label label3;

	private TextBox textBox10;

	private Label label4;

	private Label label18;

	private TextBox textBox11;

	private Label label17;

	private Label label20;

	private TextBox textBox12;

	private Label label21;

	private Label label22;

	private TextBox textBox13;

	private Label label23;

	private Label label24;

	private TextBox textBox14;

	private TextBox textBox15;

	private Label label27;

	private Label label28;

	private TextBox textBox3;

	private Label label25;

	private Label label26;

	private TextBox textBox18;

	private Label label34;

	private TextBox textBox16;

	private Label label29;

	private ComboBox cB_ControlMode;

	private Label label30;

	private Button button1;

	private Button button2;

	private Button button3;

	private Button button4;

	private Button button5;

	private Button button6;

	public CompDebug()
	{
		InitializeComponent();
	}

	private void CompDebug_FormClosed(object sender, FormClosedEventArgs e)
	{
	}

	private void checkBox2_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void label19_Click(object sender, EventArgs e)
	{
	}

	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox4_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void tabPage2_Click(object sender, EventArgs e)
	{
	}

	private void CompDebug_Load(object sender, EventArgs e)
	{
	}

	private void changeTbContext(int[] p)
	{
		((Control)tB_MPpole).Text = p[0].ToString();
		((Control)tB_MPwindres).Text = p[1].ToString();
		((Control)tB_MPvolt).Text = p[2].ToString();
		((Control)tB_MPld).Text = p[3].ToString();
		((Control)tB_MPlq).Text = p[4].ToString();
	}

	private void cB_ControlMode_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (((ListControl)cB_ControlMode).SelectedIndex == 0)
		{
			((Control)tB_MPpole).Enabled = true;
			((Control)tB_MPwindres).Enabled = true;
			((Control)tB_MPvolt).Enabled = true;
			((Control)tB_MPld).Enabled = true;
			((Control)tB_MPlq).Enabled = true;
		}
		else
		{
			((Control)tB_MPpole).Enabled = false;
			((Control)tB_MPwindres).Enabled = false;
			((Control)tB_MPvolt).Enabled = false;
			((Control)tB_MPld).Enabled = false;
			((Control)tB_MPlq).Enabled = false;
		}
		switch (((ListControl)cB_ControlMode).SelectedIndex)
		{
		case 1:
			changeTbContext(DA89X1C);
			break;
		case 2:
			changeTbContext(DA108X1C);
			break;
		case 3:
			changeTbContext(ASM108D13UF);
			break;
		case 4:
			changeTbContext(ASM89D10UFZ);
			break;
		case 5:
			changeTbContext(ASC102SF);
			break;
		case 6:
			changeTbContext(ASC104SD);
			break;
		case 7:
			changeTbContext(ASC092CD);
			break;
		case 8:
			changeTbContext(ASC084SD);
			break;
		case 9:
			changeTbContext(KNB092FFYMC);
			break;
		case 10:
			changeTbContext(LG);
			break;
		default:
			changeTbContext(DA89X1C);
			break;
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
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
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb3: Expected O, but got Unknown
		//IL_22ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d8: Expected O, but got Unknown
		tabControl1 = new TabControl();
		tabPage1 = new TabPage();
		label30 = new Label();
		cB_ControlMode = new ComboBox();
		label16 = new Label();
		label15 = new Label();
		label14 = new Label();
		tB_MPlq = new TextBox();
		label12 = new Label();
		label11 = new Label();
		tB_MPld = new TextBox();
		label10 = new Label();
		tB_MPvolt = new TextBox();
		label9 = new Label();
		label8 = new Label();
		label7 = new Label();
		tB_MPwindres = new TextBox();
		label6 = new Label();
		tB_MPpole = new TextBox();
		tabPage2 = new TabPage();
		textBox12 = new TextBox();
		label21 = new Label();
		label22 = new Label();
		textBox13 = new TextBox();
		label23 = new Label();
		label24 = new Label();
		textBox11 = new TextBox();
		label17 = new Label();
		label20 = new Label();
		textBox10 = new TextBox();
		label4 = new Label();
		label18 = new Label();
		textBox9 = new TextBox();
		label13 = new Label();
		checkBox2 = new CheckBox();
		textBox1 = new TextBox();
		label19 = new Label();
		label1 = new Label();
		textBox2 = new TextBox();
		label2 = new Label();
		tabPage3 = new TabPage();
		textBox14 = new TextBox();
		label5 = new Label();
		label3 = new Label();
		tabPage4 = new TabPage();
		textBox18 = new TextBox();
		label34 = new Label();
		textBox15 = new TextBox();
		label27 = new Label();
		label28 = new Label();
		textBox3 = new TextBox();
		label25 = new Label();
		label26 = new Label();
		tabPage5 = new TabPage();
		textBox16 = new TextBox();
		label29 = new Label();
		tabPage6 = new TabPage();
		statusStrip1 = new StatusStrip();
		button1 = new Button();
		button2 = new Button();
		button3 = new Button();
		button4 = new Button();
		button5 = new Button();
		button6 = new Button();
		((Control)tabControl1).SuspendLayout();
		((Control)tabPage1).SuspendLayout();
		((Control)tabPage2).SuspendLayout();
		((Control)tabPage3).SuspendLayout();
		((Control)tabPage4).SuspendLayout();
		((Control)tabPage5).SuspendLayout();
		((Control)tabPage6).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)tabControl1).Controls.Add((Control)(object)tabPage1);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage2);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage3);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage4);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage5);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage6);
		((Control)tabControl1).Dock = (DockStyle)1;
		((Control)tabControl1).Location = new Point(0, 0);
		((Control)tabControl1).Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		((Control)tabControl1).Size = new Size(681, 267);
		((Control)tabControl1).TabIndex = 1;
		((Control)tabPage1).Controls.Add((Control)(object)button2);
		((Control)tabPage1).Controls.Add((Control)(object)label30);
		((Control)tabPage1).Controls.Add((Control)(object)cB_ControlMode);
		((Control)tabPage1).Controls.Add((Control)(object)label16);
		((Control)tabPage1).Controls.Add((Control)(object)label15);
		((Control)tabPage1).Controls.Add((Control)(object)label14);
		((Control)tabPage1).Controls.Add((Control)(object)tB_MPlq);
		((Control)tabPage1).Controls.Add((Control)(object)label12);
		((Control)tabPage1).Controls.Add((Control)(object)label11);
		((Control)tabPage1).Controls.Add((Control)(object)tB_MPld);
		((Control)tabPage1).Controls.Add((Control)(object)label10);
		((Control)tabPage1).Controls.Add((Control)(object)tB_MPvolt);
		((Control)tabPage1).Controls.Add((Control)(object)label9);
		((Control)tabPage1).Controls.Add((Control)(object)label8);
		((Control)tabPage1).Controls.Add((Control)(object)label7);
		((Control)tabPage1).Controls.Add((Control)(object)tB_MPwindres);
		((Control)tabPage1).Controls.Add((Control)(object)label6);
		((Control)tabPage1).Controls.Add((Control)(object)tB_MPpole);
		tabPage1.Location = new Point(4, 21);
		((Control)tabPage1).Name = "tabPage1";
		((Control)tabPage1).Padding = new Padding(3);
		((Control)tabPage1).Size = new Size(673, 242);
		tabPage1.TabIndex = 0;
		((Control)tabPage1).Text = " 基本参数 ";
		tabPage1.UseVisualStyleBackColor = true;
		((Control)label30).AutoSize = true;
		((Control)label30).Location = new Point(8, 21);
		((Control)label30).Name = "label30";
		((Control)label30).Size = new Size(71, 12);
		((Control)label30).TabIndex = 150;
		((Control)label30).Text = "压缩机型号:";
		((ListControl)cB_ControlMode).FormattingEnabled = true;
		cB_ControlMode.Items.AddRange(new object[12]
		{
			"调试压缩机", "美芝DA89X1C", "美芝DA108X1C", "美芝ASM108D13UF", "美芝ASM89D10UFZ", "日立ASC102CD", "日立ASC104SD", "日立ASC092CD", "日立ASC084SD", "三菱KNB092FFYMC",
			"LG压缩机", ""
		});
		((Control)cB_ControlMode).Location = new Point(130, 18);
		((Control)cB_ControlMode).Name = "cB_ControlMode";
		((Control)cB_ControlMode).Size = new Size(146, 20);
		((Control)cB_ControlMode).TabIndex = 149;
		((Control)cB_ControlMode).Text = "调试压缩机";
		cB_ControlMode.SelectedIndexChanged += cB_ControlMode_SelectedIndexChanged;
		((Control)label16).AutoSize = true;
		((Control)label16).Location = new Point(282, 155);
		((Control)label16).Name = "label16";
		((Control)label16).Size = new Size(53, 12);
		((Control)label16).TabIndex = 148;
		((Control)label16).Text = "(0.001H)";
		((Control)label15).AutoSize = true;
		((Control)label15).Location = new Point(282, 128);
		((Control)label15).Name = "label15";
		((Control)label15).Size = new Size(53, 12);
		((Control)label15).TabIndex = 147;
		((Control)label15).Text = "(0.001H)";
		((Control)label14).AutoSize = true;
		((Control)label14).Location = new Point(282, 101);
		((Control)label14).Name = "label14";
		((Control)label14).Size = new Size(89, 12);
		((Control)label14).TabIndex = 146;
		((Control)label14).Text = "(0.1Vrms/Krpm)";
		((Control)tB_MPlq).Location = new Point(199, 152);
		((Control)tB_MPlq).Name = "tB_MPlq";
		((Control)tB_MPlq).Size = new Size(77, 21);
		((Control)tB_MPlq).TabIndex = 143;
		((Control)tB_MPlq).Text = "900";
		((Control)label12).AutoSize = true;
		((Control)label12).Location = new Point(8, 155);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(155, 12);
		((Control)label12).TabIndex = 142;
		((Control)label12).Text = "q轴电感量(Inductance-Lq):";
		((Control)label11).AutoSize = true;
		((Control)label11).Location = new Point(282, 74);
		((Control)label11).Name = "label11";
		((Control)label11).Size = new Size(65, 12);
		((Control)label11).TabIndex = 141;
		((Control)label11).Text = "(0.0001Ω)";
		((Control)tB_MPld).Location = new Point(199, 125);
		((Control)tB_MPld).Name = "tB_MPld";
		((Control)tB_MPld).Size = new Size(77, 21);
		((Control)tB_MPld).TabIndex = 140;
		((Control)tB_MPld).Text = "900";
		((Control)label10).AutoSize = true;
		((Control)label10).Location = new Point(8, 128);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(155, 12);
		((Control)label10).TabIndex = 139;
		((Control)label10).Text = "d轴电感量(Inductance-Ld):";
		((Control)tB_MPvolt).Location = new Point(199, 98);
		((Control)tB_MPvolt).Name = "tB_MPvolt";
		((Control)tB_MPvolt).Size = new Size(77, 21);
		((Control)tB_MPvolt).TabIndex = 138;
		((Control)tB_MPvolt).Text = "314";
		((Control)label9).AutoSize = true;
		((Control)label9).Location = new Point(8, 101);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(179, 12);
		((Control)label9).TabIndex = 137;
		((Control)label9).Text = "千转反电势(Voltage Constant):";
		((Control)label8).AutoSize = true;
		((Control)label8).Location = new Point(282, 47);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(41, 12);
		((Control)label8).TabIndex = 136;
		((Control)label8).Text = "(对极)";
		((Control)label7).AutoSize = true;
		((Control)label7).Location = new Point(8, 74);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(185, 12);
		((Control)label7).TabIndex = 135;
		((Control)label7).Text = "定子电阻 (Winding Resistance):";
		((Control)tB_MPwindres).Location = new Point(199, 71);
		((Control)tB_MPwindres).Name = "tB_MPwindres";
		((Control)tB_MPwindres).Size = new Size(77, 21);
		((Control)tB_MPwindres).TabIndex = 134;
		((Control)tB_MPwindres).Text = "700";
		((Control)label6).AutoSize = true;
		((Control)label6).Location = new Point(8, 47);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(155, 12);
		((Control)label6).TabIndex = 133;
		((Control)label6).Text = "电机极对数(Pole Numbers):";
		((Control)tB_MPpole).Location = new Point(199, 44);
		((Control)tB_MPpole).Name = "tB_MPpole";
		((Control)tB_MPpole).Size = new Size(77, 21);
		((Control)tB_MPpole).TabIndex = 132;
		((Control)tB_MPpole).Text = "2";
		((Control)tabPage2).Controls.Add((Control)(object)button1);
		((Control)tabPage2).Controls.Add((Control)(object)textBox12);
		((Control)tabPage2).Controls.Add((Control)(object)label21);
		((Control)tabPage2).Controls.Add((Control)(object)label22);
		((Control)tabPage2).Controls.Add((Control)(object)textBox13);
		((Control)tabPage2).Controls.Add((Control)(object)label23);
		((Control)tabPage2).Controls.Add((Control)(object)label24);
		((Control)tabPage2).Controls.Add((Control)(object)textBox11);
		((Control)tabPage2).Controls.Add((Control)(object)label17);
		((Control)tabPage2).Controls.Add((Control)(object)label20);
		((Control)tabPage2).Controls.Add((Control)(object)textBox10);
		((Control)tabPage2).Controls.Add((Control)(object)label4);
		((Control)tabPage2).Controls.Add((Control)(object)label18);
		((Control)tabPage2).Controls.Add((Control)(object)textBox9);
		((Control)tabPage2).Controls.Add((Control)(object)label13);
		((Control)tabPage2).Controls.Add((Control)(object)checkBox2);
		((Control)tabPage2).Controls.Add((Control)(object)textBox1);
		((Control)tabPage2).Controls.Add((Control)(object)label19);
		((Control)tabPage2).Controls.Add((Control)(object)label1);
		((Control)tabPage2).Controls.Add((Control)(object)textBox2);
		((Control)tabPage2).Controls.Add((Control)(object)label2);
		tabPage2.Location = new Point(4, 21);
		((Control)tabPage2).Name = "tabPage2";
		((Control)tabPage2).Padding = new Padding(3);
		((Control)tabPage2).Size = new Size(673, 242);
		tabPage2.TabIndex = 1;
		((Control)tabPage2).Text = " 转矩补偿 ";
		tabPage2.UseVisualStyleBackColor = true;
		((Control)tabPage2).Click += tabPage2_Click;
		((Control)textBox12).Location = new Point(126, 169);
		((Control)textBox12).Name = "textBox12";
		((Control)textBox12).Size = new Size(84, 21);
		((Control)textBox12).TabIndex = 159;
		((Control)textBox12).Text = "20";
		((Control)label21).AutoSize = true;
		((Control)label21).Location = new Point(20, 172);
		((Control)label21).Name = "label21";
		((Control)label21).Size = new Size(59, 12);
		((Control)label21).TabIndex = 160;
		((Control)label21).Text = "补偿增益2";
		((Control)label22).AutoSize = true;
		((Control)label22).Location = new Point(216, 172);
		((Control)label22).Name = "label22";
		((Control)label22).Size = new Size(11, 12);
		((Control)label22).TabIndex = 161;
		((Control)label22).Text = ".";
		((Control)textBox13).Location = new Point(126, 142);
		((Control)textBox13).Name = "textBox13";
		((Control)textBox13).Size = new Size(84, 21);
		((Control)textBox13).TabIndex = 156;
		((Control)textBox13).Text = "15";
		((Control)label23).AutoSize = true;
		((Control)label23).Location = new Point(20, 145);
		((Control)label23).Name = "label23";
		((Control)label23).Size = new Size(59, 12);
		((Control)label23).TabIndex = 157;
		((Control)label23).Text = "补偿增益1";
		((Control)label24).AutoSize = true;
		((Control)label24).Location = new Point(216, 145);
		((Control)label24).Name = "label24";
		((Control)label24).Size = new Size(11, 12);
		((Control)label24).TabIndex = 158;
		((Control)label24).Text = ".";
		((Control)textBox11).Location = new Point(126, 115);
		((Control)textBox11).Name = "textBox11";
		((Control)textBox11).Size = new Size(84, 21);
		((Control)textBox11).TabIndex = 153;
		((Control)textBox11).Text = "20";
		((Control)label17).AutoSize = true;
		((Control)label17).Location = new Point(20, 118);
		((Control)label17).Name = "label17";
		((Control)label17).Size = new Size(83, 12);
		((Control)label17).TabIndex = 154;
		((Control)label17).Text = "补偿转折频率2";
		((Control)label20).AutoSize = true;
		((Control)label20).Location = new Point(216, 118);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(17, 12);
		((Control)label20).TabIndex = 155;
		((Control)label20).Text = "Hz";
		((Control)textBox10).Location = new Point(126, 88);
		((Control)textBox10).Name = "textBox10";
		((Control)textBox10).Size = new Size(84, 21);
		((Control)textBox10).TabIndex = 148;
		((Control)textBox10).Text = "15";
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(20, 91);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(83, 12);
		((Control)label4).TabIndex = 149;
		((Control)label4).Text = "补偿转折频率1";
		((Control)label18).AutoSize = true;
		((Control)label18).Location = new Point(216, 91);
		((Control)label18).Name = "label18";
		((Control)label18).Size = new Size(17, 12);
		((Control)label18).TabIndex = 152;
		((Control)label18).Text = "Hz";
		((Control)textBox9).Location = new Point(100, 34);
		((Control)textBox9).Name = "textBox9";
		((Control)textBox9).Size = new Size(77, 21);
		((Control)textBox9).TabIndex = 147;
		((Control)textBox9).Text = "2";
		((Control)label13).AutoSize = true;
		((Control)label13).Location = new Point(20, 37);
		((Control)label13).Name = "label13";
		((Control)label13).Size = new Size(59, 12);
		((Control)label13).TabIndex = 146;
		((Control)label13).Text = "补偿系数:";
		((Control)checkBox2).AutoSize = true;
		checkBox2.Checked = true;
		checkBox2.CheckState = (CheckState)1;
		((Control)checkBox2).Location = new Point(22, 12);
		((Control)checkBox2).Name = "checkBox2";
		((Control)checkBox2).Size = new Size(108, 16);
		((Control)checkBox2).TabIndex = 1;
		((Control)checkBox2).Text = "转矩补偿(开关)";
		((ButtonBase)checkBox2).UseVisualStyleBackColor = true;
		((Control)textBox1).Location = new Point(100, 61);
		((Control)textBox1).Name = "textBox1";
		((Control)textBox1).Size = new Size(40, 21);
		((Control)textBox1).TabIndex = 132;
		((Control)textBox1).Text = "40";
		((Control)label19).AutoSize = true;
		((Control)label19).Location = new Point(20, 64);
		((Control)label19).Name = "label19";
		((Control)label19).Size = new Size(53, 12);
		((Control)label19).TabIndex = 133;
		((Control)label19).Text = "补偿范围";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(146, 64);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(17, 12);
		((Control)label1).TabIndex = 134;
		((Control)label1).Text = "—";
		((Control)textBox2).Location = new Point(169, 61);
		((Control)textBox2).Name = "textBox2";
		((Control)textBox2).Size = new Size(41, 21);
		((Control)textBox2).TabIndex = 135;
		((Control)textBox2).Text = "48";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(216, 64);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(17, 12);
		((Control)label2).TabIndex = 136;
		((Control)label2).Text = "Hz";
		((Control)tabPage3).Controls.Add((Control)(object)button3);
		((Control)tabPage3).Controls.Add((Control)(object)textBox14);
		((Control)tabPage3).Controls.Add((Control)(object)label5);
		((Control)tabPage3).Controls.Add((Control)(object)label3);
		tabPage3.Location = new Point(4, 21);
		((Control)tabPage3).Name = "tabPage3";
		((Control)tabPage3).Size = new Size(673, 242);
		tabPage3.TabIndex = 2;
		((Control)tabPage3).Text = " 弱磁控制 ";
		tabPage3.UseVisualStyleBackColor = true;
		((Control)textBox14).Location = new Point(102, 31);
		((Control)textBox14).Name = "textBox14";
		((Control)textBox14).Size = new Size(84, 21);
		((Control)textBox14).TabIndex = 154;
		((Control)textBox14).Text = "15";
		((Control)label5).AutoSize = true;
		((Control)label5).Location = new Point(192, 34);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(29, 12);
		((Control)label5).TabIndex = 153;
		((Control)label5).Text = "A*10";
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(37, 34);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(59, 12);
		((Control)label3).TabIndex = 152;
		((Control)label3).Text = "弱磁电流:";
		((Control)tabPage4).Controls.Add((Control)(object)button4);
		((Control)tabPage4).Controls.Add((Control)(object)textBox18);
		((Control)tabPage4).Controls.Add((Control)(object)label34);
		((Control)tabPage4).Controls.Add((Control)(object)textBox15);
		((Control)tabPage4).Controls.Add((Control)(object)label27);
		((Control)tabPage4).Controls.Add((Control)(object)label28);
		((Control)tabPage4).Controls.Add((Control)(object)textBox3);
		((Control)tabPage4).Controls.Add((Control)(object)label25);
		((Control)tabPage4).Controls.Add((Control)(object)label26);
		tabPage4.Location = new Point(4, 21);
		((Control)tabPage4).Name = "tabPage4";
		((Control)tabPage4).Size = new Size(673, 242);
		tabPage4.TabIndex = 3;
		((Control)tabPage4).Text = " FOC方法 ";
		tabPage4.UseVisualStyleBackColor = true;
		((Control)textBox18).Location = new Point(117, 70);
		((Control)textBox18).Name = "textBox18";
		((Control)textBox18).Size = new Size(84, 21);
		((Control)textBox18).TabIndex = 169;
		((Control)textBox18).Text = "30000";
		((Control)label34).AutoSize = true;
		((Control)label34).Location = new Point(31, 73);
		((Control)label34).Name = "label34";
		((Control)label34).Size = new Size(71, 12);
		((Control)label34).TabIndex = 167;
		((Control)label34).Text = "加减速基准:";
		((Control)textBox15).Location = new Point(117, 43);
		((Control)textBox15).Name = "textBox15";
		((Control)textBox15).Size = new Size(84, 21);
		((Control)textBox15).TabIndex = 160;
		((Control)textBox15).Text = "1000";
		((Control)label27).AutoSize = true;
		((Control)label27).Location = new Point(207, 46);
		((Control)label27).Name = "label27";
		((Control)label27).Size = new Size(17, 12);
		((Control)label27).TabIndex = 159;
		((Control)label27).Text = "mS";
		((Control)label28).AutoSize = true;
		((Control)label28).Location = new Point(31, 46);
		((Control)label28).Name = "label28";
		((Control)label28).Size = new Size(59, 12);
		((Control)label28).TabIndex = 158;
		((Control)label28).Text = "减速时间:";
		((Control)textBox3).Location = new Point(117, 16);
		((Control)textBox3).Name = "textBox3";
		((Control)textBox3).Size = new Size(84, 21);
		((Control)textBox3).TabIndex = 157;
		((Control)textBox3).Text = "1000";
		((Control)label25).AutoSize = true;
		((Control)label25).Location = new Point(207, 19);
		((Control)label25).Name = "label25";
		((Control)label25).Size = new Size(17, 12);
		((Control)label25).TabIndex = 156;
		((Control)label25).Text = "mS";
		((Control)label26).AutoSize = true;
		((Control)label26).Location = new Point(31, 19);
		((Control)label26).Name = "label26";
		((Control)label26).Size = new Size(59, 12);
		((Control)label26).TabIndex = 155;
		((Control)label26).Text = "加速时间:";
		((Control)tabPage5).Controls.Add((Control)(object)button5);
		((Control)tabPage5).Controls.Add((Control)(object)textBox16);
		((Control)tabPage5).Controls.Add((Control)(object)label29);
		tabPage5.Location = new Point(4, 21);
		((Control)tabPage5).Name = "tabPage5";
		((Control)tabPage5).Size = new Size(673, 242);
		tabPage5.TabIndex = 4;
		((Control)tabPage5).Text = " 异常检测 ";
		tabPage5.UseVisualStyleBackColor = true;
		((Control)textBox16).Location = new Point(110, 17);
		((Control)textBox16).Name = "textBox16";
		((Control)textBox16).Size = new Size(84, 21);
		((Control)textBox16).TabIndex = 171;
		((Control)textBox16).Text = "30000";
		((Control)label29).AutoSize = true;
		((Control)label29).Location = new Point(21, 20);
		((Control)label29).Name = "label29";
		((Control)label29).Size = new Size(83, 12);
		((Control)label29).TabIndex = 170;
		((Control)label29).Text = "反接检测阈值:";
		((Control)tabPage6).Controls.Add((Control)(object)button6);
		tabPage6.Location = new Point(4, 21);
		((Control)tabPage6).Name = "tabPage6";
		((Control)tabPage6).Size = new Size(673, 242);
		tabPage6.TabIndex = 5;
		((Control)tabPage6).Text = "附加参数";
		tabPage6.UseVisualStyleBackColor = true;
		((Control)statusStrip1).Location = new Point(0, 270);
		((Control)statusStrip1).Name = "statusStrip1";
		((ToolStrip)statusStrip1).RenderMode = (ToolStripRenderMode)2;
		((Control)statusStrip1).Size = new Size(681, 22);
		((Control)statusStrip1).TabIndex = 2;
		((Control)statusStrip1).Text = "statusStrip1";
		((ToolStrip)statusStrip1).ItemClicked += new ToolStripItemClickedEventHandler(statusStrip1_ItemClicked);
		((Control)button1).Location = new Point(576, 213);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(89, 23);
		((Control)button1).TabIndex = 162;
		((Control)button1).Text = " 确   定";
		((ButtonBase)button1).UseVisualStyleBackColor = true;
		((Control)button1).Click += button1_Click;
		((Control)button2).Location = new Point(576, 213);
		((Control)button2).Name = "button2";
		((Control)button2).Size = new Size(89, 23);
		((Control)button2).TabIndex = 163;
		((Control)button2).Text = " 确   定";
		((ButtonBase)button2).UseVisualStyleBackColor = true;
		((Control)button2).Click += button2_Click;
		((Control)button3).Location = new Point(581, 216);
		((Control)button3).Name = "button3";
		((Control)button3).Size = new Size(89, 23);
		((Control)button3).TabIndex = 163;
		((Control)button3).Text = " 确   定";
		((ButtonBase)button3).UseVisualStyleBackColor = true;
		((Control)button4).Location = new Point(576, 216);
		((Control)button4).Name = "button4";
		((Control)button4).Size = new Size(89, 23);
		((Control)button4).TabIndex = 170;
		((Control)button4).Text = " 确   定";
		((ButtonBase)button4).UseVisualStyleBackColor = true;
		((Control)button5).Location = new Point(576, 216);
		((Control)button5).Name = "button5";
		((Control)button5).Size = new Size(89, 23);
		((Control)button5).TabIndex = 172;
		((Control)button5).Text = " 确   定";
		((ButtonBase)button5).UseVisualStyleBackColor = true;
		((Control)button6).Location = new Point(576, 216);
		((Control)button6).Name = "button6";
		((Control)button6).Size = new Size(89, 23);
		((Control)button6).TabIndex = 163;
		((Control)button6).Text = " 确   定";
		((ButtonBase)button6).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(681, 292);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Control)this).Controls.Add((Control)(object)tabControl1);
		((Control)this).Name = "CompDebug";
		((Control)this).Text = "CompDebug";
		((Form)this).FormClosed += new FormClosedEventHandler(CompDebug_FormClosed);
		((Form)this).Load += CompDebug_Load;
		((Control)tabControl1).ResumeLayout(false);
		((Control)tabPage1).ResumeLayout(false);
		((Control)tabPage1).PerformLayout();
		((Control)tabPage2).ResumeLayout(false);
		((Control)tabPage2).PerformLayout();
		((Control)tabPage3).ResumeLayout(false);
		((Control)tabPage3).PerformLayout();
		((Control)tabPage4).ResumeLayout(false);
		((Control)tabPage4).PerformLayout();
		((Control)tabPage5).ResumeLayout(false);
		((Control)tabPage5).PerformLayout();
		((Control)tabPage6).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
