using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using MegSoft.Properties;
using YourNamespace;

namespace MegSoft;

public class CtrlForm : Form
{
	private SerialPort SComm;

	private DateTime tempTime1 = DateTime.Now;

	private DateTime tempTime2 = DateTime.Now;

	private DateTime tempTime3 = DateTime.Now;

	private TimeSpan interval1 = new TimeSpan(0, 0, 0);

	private TimeSpan interval2 = new TimeSpan(0, 0, 0);

	private TimeSpan interval3 = new TimeSpan(0, 0, 0);

	private byte[] _lastIDUData = new byte[19];

	private byte[] _lastODUData = new byte[19];

	private Color color;

	private IContainer components;

	private Button button_SetCtrl;

	private CheckBox checkBox_OutFan;

	private CheckBox checkBox_EnInject;

	private CheckBox checkBox_FWV;

	private CheckBox checkBox_PFC;

	private Label label_FanType;

	private Label label_SpeedLv;

	private Label label_DCFan;

	private ComboBox comboBox_FanType;

	private ComboBox comboBox_FanSpeed;

	private Label label_EEV;

	private Label label2;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private TabPage tabPage2;

	private WebBrowser webBrowser1;

	private TextBox textBox_Time1;

	private Button bnTime1_Reset;

	private Button bnTime1_Start;

	private Timer timer1;

	private Button bnTime3_Reset;

	private Button bnTime3_Start;

	private TextBox textBox_Time3;

	private Button bnTime2_Reset;

	private Button bnTime2_Start;

	private TextBox textBox_Time2;

	private CheckBox checkBox_AuxHeat;

	private NumericUpDown num_DcFanSpeed;

	private NumericUpDown num_EEV;

	private TabPage tabPage3;

	private Label label3;

	private Label label4;

	private NumericUpDown EEVData;

	private Label label7;

	private NumericUpDown ODUFanData;

	private Label label6;

	private NumericUpDown CompFreqData;

	private Label label5;

	private NumericUpDown VSwingData;

	private NumericUpDown IDUFanData;

	private Panel panel5;

	private RadioButton EEVControl;

	private RadioButton EEVAuto;

	private Panel panel4;

	private RadioButton ODUFanControl;

	private RadioButton ODUFanAuto;

	private Panel panel3;

	private RadioButton CompFreqControl;

	private RadioButton CompFreqAuto;

	private Panel panel2;

	private RadioButton VSwingControl;

	private RadioButton VSwingAuto;

	private Panel panel1;

	private RadioButton IDUFanControl;

	private RadioButton IDUFanAuto;

	private CheckBox checkBox1;

	private NumericUpDown TdTargetData;

	private Label label8;

	private GroupBox groupBox3;

	private RadioButton rB_Eev;

	private RadioButton rB_TargetTd;

	private Label label9;

	private RadioButton ModeAuto;

	private RadioButton ModeControl;

	private Panel panel6;

	private Panel panel7;

	private RadioButton PowerControl;

	private RadioButton PowerAuto;

	private Label label10;

	private ComboBox PowerData;

	private Panel panel8;

	private RadioButton TdTargetControl;

	private RadioButton TdTargetAuto;

	private GradientTextBox gradientTextBox6;

	private BorderedPanel borderedPanel1;

	private Label label_Freq;

	private Label label1;

	private CheckBox checkBox_Comp;

	private NumericUpDown num_Comp;

	private GradientTextBox gradientTextBox1;

	private BorderedPanel borderedPanel2;

	private GradientTextBox gradientTextBox2;

	private BorderedPanel borderedPanel3;

	private GradientTextBox gradientTextBox3;

	private BorderedPanel borderedPanel4;

	private Button button_ReSetCtrl;

	private TabPage tabThreeDriveTest;

	private Button bt_3DriveReSetCtrl;

	private GradientTextBox gradientTextBox6_TD;

	private BorderedPanel borderedPanel4_TD;

	private NumericUpDown num_EEV_3Drive;

	private Label label_EEV_TD;

	private Button bt_3DriveSetCtrl;

	private BorderedPanel borderedPanel1_TD;

	private NumericUpDown num_Comp_3Drive;

	private CheckBox CB_Comp_3Drive;

	private Label label_Freq_TD;

	private Label label1_TD;

	private GradientTextBox gradientTextBox1_TD;

	private GradientTextBox gradientTextBox3_TD;

	private BorderedPanel borderedPanel2_TD;

	private ComboBox CB_ODUFanDir_3Drive;

	private Label label_FanType_TD;

	private NumericUpDown num_ODUFanSpeed_3Drive;

	private Label label_DCFan_TD;

	private CheckBox CB_ODUFan_3Drive;

	private BorderedPanel borderedPanel3_TD;

	private CheckBox CB_CA_3Drive;

	private CheckBox CB_PFC_3Drive;

	private CheckBox CB_AuxHeat_3Drive;

	private CheckBox CB_EnInject_3Drive;

	private CheckBox CB_FWV_3Drive;

	private GradientTextBox gradientTextBox2_TD;

	private GradientTextBox gradientTextBox4;

	private BorderedPanel borderedPanel5;

	private BorderedPanel borderedPanel6;

	private Panel panel9;

	private RadioButton HSwingControl;

	private RadioButton HSwingAuto;

	private Label label11;

	private NumericUpDown HSwingData;

	private GradientTextBox gradientTextBox7;

	private BorderedPanel borderedPanel7;

	private NumericUpDown TsData;

	private Label label12;

	private Panel panel10;

	private RadioButton TsControl;

	private RadioButton TsAuto;

	private TabPage tabPage4;

	private BorderedPanel borderedPanel8;

	private GradientTextBox gradientTextBox8;

	private BorderedPanel borderedPanel10;

	private GradientTextBox gradientTextBox9;

	private BorderedPanel borderedPanel11;

	private GradientTextBox gradientTextBox10;

	private GradientTextBox gradientTextBox5;

	private BorderedPanel borderedPanel9;

	private Panel panel12;

	private RadioButton PFCControl;

	private RadioButton PFCAuto;

	private Label label13;

	private GradientTextBox gradientTextBox11;

	private BorderedPanel borderedPanel12;

	private GradientTextBox gradientTextBox12;

	private TabPage tabPage5;

	private BorderedPanel borderedPanel13;

	private Label label17;

	private Panel panel15;

	private RadioButton radioButton16;

	private RadioButton radioButton17;

	private NumericUpDown numericUpDown5;

	private Label label16;

	private Panel panel14;

	private RadioButton radioButton12;

	private RadioButton radioButton15;

	private NumericUpDown numericUpDown4;

	private Label label15;

	private Panel panel13;

	private RadioButton radioButton4;

	private RadioButton radioButton11;

	private NumericUpDown numericUpDown3;

	private Label label14;

	private Panel panel11;

	private RadioButton radioButton1;

	private RadioButton radioButton3;

	private NumericUpDown numericUpDown2;

	private GradientTextBox gradientTextBox13;

	private CheckBox checkBox_KeepODU;

	private Button bt_SetConfirmIDU;

	private CheckBox checkBox_KeepIDU;

	private Button bt_SetConfirmODU;

	private Button button3;

	private Panel panel16;

	private RadioButton HMaxControl;

	private RadioButton HMaxAuto;

	private Label label18;

	private NumericUpDown HMaxData;

	private ComboBox CB_IDUFanDir_3Drive;

	private Label label19;

	private NumericUpDown num_IDUFanSpeed_3Drive;

	private Label label20;

	private CheckBox CB_IDUFan_3Drive;

	private ComboBox ModeData;

	private ComboBox PFCData;

	public CtrlForm(SerialPort SerialComm)
	{
		InitializeComponent();
		SComm = SerialComm;
	}

	private void send_Data()
	{
		int[] array = new int[12]
		{
			170, 1, 7, 0, 0, 0, 0, 0, 0, 0,
			0, 0
		};
		if (checkBox_Comp.Checked)
		{
			array[3] |= 1;
		}
		if (checkBox_OutFan.Checked)
		{
			array[3] |= 2;
		}
		if (checkBox_PFC.Checked)
		{
			array[3] |= 4;
		}
		if (checkBox_FWV.Checked)
		{
			array[3] |= 8;
		}
		if (checkBox_EnInject.Checked)
		{
			array[3] |= 16;
		}
		if (checkBox_AuxHeat.Checked)
		{
			array[3] |= 128;
		}
		if (((Control)comboBox_FanType).Text == "DC FAN")
		{
			array[3] |= 0;
		}
		else if (((Control)comboBox_FanType).Text == "AC ONE")
		{
			array[3] |= 32;
		}
		else if (((Control)comboBox_FanType).Text == "AC TWO")
		{
			array[3] |= 64;
		}
		else if (((Control)comboBox_FanType).Text == "Ext Driver DC")
		{
			array[3] |= 96;
		}
		array[4] = (int)num_Comp.Value;
		array[5] = 0;
		if (((Control)comboBox_FanSpeed).Text == "Low")
		{
			array[5] = 1;
		}
		else if (((Control)comboBox_FanSpeed).Text == "Middle")
		{
			array[5] = 2;
		}
		else if (((Control)comboBox_FanSpeed).Text == "High")
		{
			array[5] = 3;
		}
		if (checkBox1.Checked)
		{
			array[5] |= 8;
		}
		array[6] = (int)num_DcFanSpeed.Value & 0xFF;
		array[7] = ((int)num_DcFanSpeed.Value >> 8) & 0xFF;
		array[8] = (int)num_EEV.Value & 0xFF;
		array[9] = ((int)num_EEV.Value >> 8) & 0xFF;
		array[10] = 0;
		for (int i = 1; i < 10; i++)
		{
			array[10] += array[i];
		}
		array[10] = ~array[10] + 1;
		array[11] = 85;
		byte[] array2 = new byte[1];
		for (int i = 0; i < 12; i++)
		{
			array2[0] = (byte)array[i];
			SComm.Write(array2, 0, 1);
		}
	}

	private void send_3DriveData()
	{
		int[] array = new int[12]
		{
			170, 17, 7, 0, 0, 0, 0, 0, 0, 0,
			0, 0
		};
		if (CB_Comp_3Drive.Checked)
		{
			array[3] |= 1;
		}
		if (CB_ODUFan_3Drive.Checked)
		{
			array[3] |= 2;
		}
		if (CB_PFC_3Drive.Checked)
		{
			array[3] |= 4;
		}
		if (CB_FWV_3Drive.Checked)
		{
			array[3] |= 8;
		}
		if (CB_EnInject_3Drive.Checked)
		{
			array[3] |= 16;
		}
		if (CB_IDUFan_3Drive.Checked)
		{
			array[3] |= 32;
		}
		if (CB_CA_3Drive.Checked)
		{
			array[3] |= 64;
		}
		if (CB_AuxHeat_3Drive.Checked)
		{
			array[3] |= 128;
		}
		array[4] = (int)num_Comp_3Drive.Value;
		array[5] &= 252;
		if (((Control)CB_ODUFanDir_3Drive).Text == "Forward")
		{
			array[5] &= 254;
		}
		else if (((Control)CB_ODUFanDir_3Drive).Text == "Reverse")
		{
			array[5] |= 1;
		}
		if (((Control)CB_IDUFanDir_3Drive).Text == "Forward")
		{
			array[5] &= 253;
		}
		else if (((Control)CB_IDUFanDir_3Drive).Text == "Reverse")
		{
			array[5] |= 2;
		}
		array[6] = (byte)(num_ODUFanSpeed_3Drive.Value / 10m);
		array[7] = (byte)(num_IDUFanSpeed_3Drive.Value / 10m);
		array[8] = (int)num_EEV_3Drive.Value & 0xFF;
		array[9] = ((int)num_EEV_3Drive.Value >> 8) & 0xFF;
		array[10] = 0;
		for (int i = 1; i < 10; i++)
		{
			array[10] += array[i];
		}
		array[10] = ~array[10] + 1;
		array[11] = 85;
		byte[] array2 = new byte[1];
		for (int i = 0; i < 12; i++)
		{
			array2[0] = (byte)array[i];
			SComm.Write(array2, 0, 1);
		}
	}

	private void button_SetCtrl_Click(object sender, EventArgs e)
	{
		send_Data();
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		DateTime now = DateTime.Now;
		if (((Control)bnTime1_Start).Text == "Stop")
		{
			interval1 += now - tempTime1;
			tempTime1 = now;
		}
		else
		{
			tempTime1 = now;
		}
		if (((Control)bnTime2_Start).Text == "Stop")
		{
			interval2 += now - tempTime2;
			tempTime2 = now;
		}
		else
		{
			tempTime2 = now;
		}
		if (((Control)bnTime3_Start).Text == "Stop")
		{
			interval3 += now - tempTime3;
			tempTime3 = now;
		}
		else
		{
			tempTime3 = now;
		}
		((Control)textBox_Time1).Text = interval1.Hours + "：" + interval1.Minutes + "：" + interval1.Seconds;
		((Control)textBox_Time2).Text = interval2.Hours + "：" + interval2.Minutes + "：" + interval2.Seconds;
		((Control)textBox_Time3).Text = interval3.Hours + "：" + interval3.Minutes + "：" + interval3.Seconds;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (((Control)bnTime1_Start).Text == "Start")
		{
			((Control)bnTime1_Start).Text = "Stop";
			((Control)textBox_Time1).ForeColor = Color.Green;
		}
		else
		{
			((Control)bnTime1_Start).Text = "Start";
			((Control)textBox_Time1).ForeColor = Color.Red;
		}
	}

	private void button_ReSetCtrl_Click(object sender, EventArgs e)
	{
		checkBox_Comp.Checked = true;
		num_Comp.Value = 30m;
		checkBox_OutFan.Checked = true;
		((Control)comboBox_FanType).Text = "Ext Driver DC";
		((Control)comboBox_FanSpeed).Text = "Low";
		num_DcFanSpeed.Value = 900m;
		checkBox_PFC.Checked = true;
		checkBox_EnInject.Checked = true;
	}

	private void bt_3DriveSetCtrl_Click(object sender, EventArgs e)
	{
		send_3DriveData();
	}

	private void bt_3DriveReSetCtrl_Click(object sender, EventArgs e)
	{
		CB_Comp_3Drive.Checked = true;
		num_Comp_3Drive.Value = 30m;
		CB_ODUFan_3Drive.Checked = true;
		((Control)CB_ODUFanDir_3Drive).Text = "Forward";
		num_ODUFanSpeed_3Drive.Value = 900m;
		CB_IDUFan_3Drive.Checked = true;
		((Control)CB_IDUFanDir_3Drive).Text = "Forward";
		num_IDUFanSpeed_3Drive.Value = 900m;
		CB_PFC_3Drive.Checked = true;
		CB_EnInject_3Drive.Checked = true;
	}

	private void bnTime2_Start_Click(object sender, EventArgs e)
	{
		if (((Control)bnTime2_Start).Text == "Start")
		{
			((Control)bnTime2_Start).Text = "Stop";
			((Control)textBox_Time2).ForeColor = Color.Green;
		}
		else
		{
			((Control)bnTime2_Start).Text = "Start";
			((Control)textBox_Time2).ForeColor = Color.Red;
		}
	}

	private void bnTime3_Start_Click(object sender, EventArgs e)
	{
		if (((Control)bnTime3_Start).Text == "Start")
		{
			((Control)bnTime3_Start).Text = "Stop";
			((Control)textBox_Time3).ForeColor = Color.Green;
		}
		else
		{
			((Control)bnTime3_Start).Text = "Start";
			((Control)textBox_Time3).ForeColor = Color.Red;
		}
	}

	private void button_Reset_Click(object sender, EventArgs e)
	{
		tempTime1 = DateTime.Now;
		interval1 = DateTime.Now - tempTime1;
	}

	private void bnTime2_Reset_Click(object sender, EventArgs e)
	{
		tempTime2 = DateTime.Now;
		interval2 = DateTime.Now - tempTime2;
	}

	private void bnTime3_Reset_Click(object sender, EventArgs e)
	{
		tempTime3 = DateTime.Now;
		interval3 = DateTime.Now - tempTime3;
	}

	private void textBox1_KeyUp(object sender, KeyEventArgs e)
	{
	}

	private void bt_SetConfirm_Click(object sender, EventArgs e)
	{
		int[] array = new int[19]
		{
			170, 2, 14, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0
		};
		if (tabControl1.SelectedIndex == 1)
		{
			if (checkBox_KeepODU.Checked)
			{
				array[3] = (byte)(_lastODUData[3] & 0x67);
				array[4] = _lastODUData[4];
				array[5] = _lastODUData[5];
				array[6] = _lastODUData[6];
				array[7] = _lastODUData[7];
				array[10] = (byte)(_lastODUData[10] & 0x20);
				array[13] = (byte)(_lastODUData[13] & 0x12);
			}
			if (IDUFanControl.Checked)
			{
				array[3] |= 8;
			}
			if (VSwingControl.Checked)
			{
				array[3] |= 16;
			}
			array[8] = (byte)(IDUFanData.Value / 10m);
			array[9] = (byte)VSwingData.Value;
			if (HSwingControl.Checked)
			{
				array[10] |= 1;
			}
			if (HMaxControl.Checked)
			{
				array[10] |= 2;
			}
			if (PowerControl.Checked)
			{
				array[10] |= 4;
			}
			if (TsControl.Checked)
			{
				array[10] |= 8;
			}
			if (ModeControl.Checked)
			{
				array[10] |= 16;
			}
			array[11] = (byte)HSwingData.Value;
			array[12] = (byte)HMaxData.Value;
			if (((Control)PowerData).Text == "ON")
			{
				array[13] &= 254;
			}
			else if (((Control)PowerData).Text == "OFF")
			{
				array[13] |= 1;
			}
			array[13] &= 243;
			if (((Control)ModeData).Text == "Cool")
			{
				array[13] |= 0;
			}
			else if (((Control)ModeData).Text == "Dehu")
			{
				array[13] |= 4;
			}
			else if (((Control)ModeData).Text == "Fan")
			{
				array[13] |= 8;
			}
			else if (((Control)ModeData).Text == "Heat")
			{
				array[13] |= 12;
			}
			array[14] = (byte)TsData.Value;
			for (int i = 0; i < 19; i++)
			{
				_lastIDUData[i] = (byte)array[i];
			}
		}
		else if (tabControl1.SelectedIndex == 2)
		{
			if (checkBox_KeepIDU.Checked)
			{
				array[3] = (byte)(_lastIDUData[3] & 0x18);
				array[8] = _lastIDUData[8];
				array[9] = _lastIDUData[9];
				array[10] = (byte)(_lastIDUData[10] & 0x1F);
				array[11] = _lastIDUData[11];
				array[12] = _lastIDUData[12];
				array[13] = (byte)(_lastIDUData[13] & 0xD);
				array[14] = _lastIDUData[14];
			}
			if (CompFreqControl.Checked)
			{
				array[3] |= 1;
			}
			if (ODUFanControl.Checked)
			{
				array[3] |= 2;
			}
			if (EEVControl.Checked)
			{
				array[3] |= 4;
			}
			else if (rB_TargetTd.Checked)
			{
				array[3] |= 64;
			}
			if (TdTargetControl.Checked)
			{
				array[3] |= 32;
			}
			array[4] = (byte)CompFreqData.Value;
			array[5] = (byte)(ODUFanData.Value / 10m);
			if (rB_Eev.Checked)
			{
				array[6] = (byte)(EEVData.Value / 256m);
				array[7] = (byte)(EEVData.Value % 256m);
				array[13] &= 239;
			}
			else if (rB_TargetTd.Checked)
			{
				array[6] = (byte)(TdTargetData.Value * 10m / 10m);
				array[7] = (byte)(TdTargetData.Value * 10m % 10m);
				array[13] |= 16;
			}
			if (PFCControl.Checked)
			{
				array[10] |= 32;
			}
			if (((Control)PFCData).Text == "ON")
			{
				array[13] &= 253;
			}
			else if (((Control)PFCData).Text == "OFF")
			{
				array[13] |= 2;
			}
			for (int i = 0; i < 19; i++)
			{
				_lastODUData[i] = (byte)array[i];
			}
		}
		array[15] = 0;
		array[16] = 0;
		array[17] = 0;
		for (int i = 1; i < 17; i++)
		{
			array[17] += array[i];
		}
		array[17] = ~array[17] + 1;
		array[18] = 85;
		byte[] array2 = new byte[1];
		for (int i = 0; i < 19; i++)
		{
			array2[0] = (byte)array[i];
			SComm.Write(array2, 0, 1);
		}
	}

	private void CtrlForm_Load(object sender, EventArgs e)
	{
		((Control)tabPage1).Width = 280;
		((Control)tabThreeDriveTest).Width = 280;
		((Control)tabPage3).Width = 280;
		tabControl1.TabPages.Remove(tabPage5);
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
		gradientTextBox2.GradientColor1 = color;
		gradientTextBox4.GradientColor1 = color;
		gradientTextBox3.GradientColor1 = color;
		gradientTextBox1.GradientColor1 = color;
		gradientTextBox7.GradientColor1 = color;
		gradientTextBox6.GradientColor1 = color;
		gradientTextBox9.GradientColor1 = color;
		gradientTextBox10.GradientColor1 = color;
		gradientTextBox12.GradientColor1 = color;
		gradientTextBox11.GradientColor1 = color;
		gradientTextBox12.GradientColor1 = color;
		gradientTextBox13.GradientColor1 = color;
		gradientTextBox6_TD.GradientColor1 = color;
		gradientTextBox1_TD.GradientColor1 = color;
		gradientTextBox2_TD.GradientColor1 = color;
		gradientTextBox3_TD.GradientColor1 = color;
		borderedPanel1.BorderColor = color;
		borderedPanel2.BorderColor = color;
		borderedPanel3.BorderColor = color;
		borderedPanel4.BorderColor = color;
		borderedPanel1_TD.BorderColor = color;
		borderedPanel2_TD.BorderColor = color;
		borderedPanel3_TD.BorderColor = color;
		borderedPanel4_TD.BorderColor = color;
		borderedPanel5.BorderColor = color;
		borderedPanel6.BorderColor = color;
		borderedPanel7.BorderColor = color;
		borderedPanel8.BorderColor = color;
		borderedPanel9.BorderColor = color;
		borderedPanel10.BorderColor = color;
		borderedPanel11.BorderColor = color;
		borderedPanel12.BorderColor = color;
		borderedPanel13.BorderColor = color;
	}

	private void tabPage1_Click(object sender, EventArgs e)
	{
	}

	private void borderedPanel5_Paint(object sender, PaintEventArgs e)
	{
	}

	private void gradientTextBox7_TextChanged(object sender, EventArgs e)
	{
	}

	private void borderedPanel8_Paint(object sender, PaintEventArgs e)
	{
	}

	private void label7_Click(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
	}

	private void label5_Click(object sender, EventArgs e)
	{
	}

	private void borderedPanel10_Paint(object sender, PaintEventArgs e)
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
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected O, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected O, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected O, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected O, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected O, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected O, but got Unknown
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected O, but got Unknown
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected O, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Expected O, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected O, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected O, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected O, but got Unknown
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected O, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected O, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected O, but got Unknown
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Expected O, but got Unknown
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Expected O, but got Unknown
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Expected O, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Expected O, but got Unknown
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected O, but got Unknown
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected O, but got Unknown
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected O, but got Unknown
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Expected O, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected O, but got Unknown
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Expected O, but got Unknown
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected O, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected O, but got Unknown
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Expected O, but got Unknown
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Expected O, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Expected O, but got Unknown
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Expected O, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Expected O, but got Unknown
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Expected O, but got Unknown
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Expected O, but got Unknown
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected O, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Expected O, but got Unknown
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Expected O, but got Unknown
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Expected O, but got Unknown
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Expected O, but got Unknown
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Expected O, but got Unknown
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Expected O, but got Unknown
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected O, but got Unknown
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Expected O, but got Unknown
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected O, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected O, but got Unknown
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Expected O, but got Unknown
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Expected O, but got Unknown
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Expected O, but got Unknown
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Expected O, but got Unknown
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Expected O, but got Unknown
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected O, but got Unknown
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Expected O, but got Unknown
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Expected O, but got Unknown
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Expected O, but got Unknown
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Expected O, but got Unknown
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Expected O, but got Unknown
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Expected O, but got Unknown
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Expected O, but got Unknown
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Expected O, but got Unknown
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Expected O, but got Unknown
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Expected O, but got Unknown
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Expected O, but got Unknown
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Expected O, but got Unknown
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Expected O, but got Unknown
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Expected O, but got Unknown
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Expected O, but got Unknown
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Expected O, but got Unknown
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Expected O, but got Unknown
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Expected O, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Expected O, but got Unknown
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Expected O, but got Unknown
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Expected O, but got Unknown
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f75: Expected O, but got Unknown
		//IL_0faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1018: Expected O, but got Unknown
		//IL_10a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Expected O, but got Unknown
		//IL_1255: Unknown result type (might be due to invalid IL or missing references)
		//IL_125f: Expected O, but got Unknown
		//IL_1289: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f2: Expected O, but got Unknown
		//IL_137c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1386: Expected O, but got Unknown
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1505: Expected O, but got Unknown
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1818: Unknown result type (might be due to invalid IL or missing references)
		//IL_1822: Expected O, but got Unknown
		//IL_18fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1906: Expected O, but got Unknown
		//IL_1a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a15: Expected O, but got Unknown
		//IL_1b25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2f: Expected O, but got Unknown
		//IL_1ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf0: Expected O, but got Unknown
		//IL_1f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f57: Expected O, but got Unknown
		//IL_202c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2036: Expected O, but got Unknown
		//IL_21ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d8: Expected O, but got Unknown
		//IL_2660: Unknown result type (might be due to invalid IL or missing references)
		//IL_266a: Expected O, but got Unknown
		//IL_2925: Unknown result type (might be due to invalid IL or missing references)
		//IL_292f: Expected O, but got Unknown
		//IL_2add: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ae7: Expected O, but got Unknown
		//IL_3263: Unknown result type (might be due to invalid IL or missing references)
		//IL_326d: Expected O, but got Unknown
		//IL_3432: Unknown result type (might be due to invalid IL or missing references)
		//IL_343c: Expected O, but got Unknown
		//IL_3b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b9c: Expected O, but got Unknown
		//IL_3cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccd: Expected O, but got Unknown
		//IL_3fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fb8: Expected O, but got Unknown
		//IL_40de: Unknown result type (might be due to invalid IL or missing references)
		//IL_40e8: Expected O, but got Unknown
		//IL_43ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_43b8: Expected O, but got Unknown
		//IL_453a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4544: Expected O, but got Unknown
		//IL_45d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4661: Unknown result type (might be due to invalid IL or missing references)
		//IL_46d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c36: Expected O, but got Unknown
		//IL_4d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d6a: Expected O, but got Unknown
		//IL_4dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dcb: Expected O, but got Unknown
		//IL_5064: Unknown result type (might be due to invalid IL or missing references)
		//IL_506e: Expected O, but got Unknown
		//IL_5195: Unknown result type (might be due to invalid IL or missing references)
		//IL_519f: Expected O, but got Unknown
		//IL_51f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5200: Expected O, but got Unknown
		//IL_5493: Unknown result type (might be due to invalid IL or missing references)
		//IL_549d: Expected O, but got Unknown
		//IL_5689: Unknown result type (might be due to invalid IL or missing references)
		//IL_5693: Expected O, but got Unknown
		//IL_6052: Unknown result type (might be due to invalid IL or missing references)
		//IL_605c: Expected O, but got Unknown
		//IL_621c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6226: Expected O, but got Unknown
		//IL_62a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ab: Expected O, but got Unknown
		//IL_6367: Unknown result type (might be due to invalid IL or missing references)
		//IL_6371: Expected O, but got Unknown
		//IL_6603: Unknown result type (might be due to invalid IL or missing references)
		//IL_660d: Expected O, but got Unknown
		//IL_6689: Unknown result type (might be due to invalid IL or missing references)
		//IL_6693: Expected O, but got Unknown
		//IL_681e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6828: Expected O, but got Unknown
		//IL_6938: Unknown result type (might be due to invalid IL or missing references)
		//IL_6942: Expected O, but got Unknown
		//IL_6af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b03: Expected O, but got Unknown
		//IL_6d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d6a: Expected O, but got Unknown
		//IL_6e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e49: Expected O, but got Unknown
		//IL_700d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7017: Expected O, but got Unknown
		//IL_7563: Unknown result type (might be due to invalid IL or missing references)
		//IL_756d: Expected O, but got Unknown
		//IL_7828: Unknown result type (might be due to invalid IL or missing references)
		//IL_7832: Expected O, but got Unknown
		components = new Container();
		tabControl1 = new TabControl();
		tabPage1 = new TabPage();
		button_ReSetCtrl = new Button();
		button_SetCtrl = new Button();
		tabPage3 = new TabPage();
		checkBox_KeepODU = new CheckBox();
		bt_SetConfirmIDU = new Button();
		tabPage4 = new TabPage();
		checkBox_KeepIDU = new CheckBox();
		bt_SetConfirmODU = new Button();
		tabPage5 = new TabPage();
		button3 = new Button();
		tabPage2 = new TabPage();
		webBrowser1 = new WebBrowser();
		tabThreeDriveTest = new TabPage();
		bt_3DriveReSetCtrl = new Button();
		bt_3DriveSetCtrl = new Button();
		timer1 = new Timer(components);
		gradientTextBox6 = new GradientTextBox();
		borderedPanel4 = new BorderedPanel();
		num_EEV = new NumericUpDown();
		label_EEV = new Label();
		borderedPanel1 = new BorderedPanel();
		num_Comp = new NumericUpDown();
		checkBox_Comp = new CheckBox();
		label_Freq = new Label();
		label1 = new Label();
		gradientTextBox1 = new GradientTextBox();
		gradientTextBox3 = new GradientTextBox();
		borderedPanel2 = new BorderedPanel();
		comboBox_FanType = new ComboBox();
		label_FanType = new Label();
		label_SpeedLv = new Label();
		num_DcFanSpeed = new NumericUpDown();
		label_DCFan = new Label();
		comboBox_FanSpeed = new ComboBox();
		checkBox_OutFan = new CheckBox();
		label2 = new Label();
		borderedPanel3 = new BorderedPanel();
		checkBox1 = new CheckBox();
		checkBox_PFC = new CheckBox();
		checkBox_AuxHeat = new CheckBox();
		checkBox_EnInject = new CheckBox();
		checkBox_FWV = new CheckBox();
		gradientTextBox2 = new GradientTextBox();
		borderedPanel7 = new BorderedPanel();
		ModeData = new ComboBox();
		label9 = new Label();
		TsData = new NumericUpDown();
		label12 = new Label();
		panel6 = new Panel();
		ModeControl = new RadioButton();
		ModeAuto = new RadioButton();
		panel10 = new Panel();
		TsControl = new RadioButton();
		TsAuto = new RadioButton();
		PowerData = new ComboBox();
		label10 = new Label();
		panel7 = new Panel();
		PowerControl = new RadioButton();
		PowerAuto = new RadioButton();
		gradientTextBox7 = new GradientTextBox();
		borderedPanel6 = new BorderedPanel();
		panel16 = new Panel();
		HMaxControl = new RadioButton();
		HMaxAuto = new RadioButton();
		label18 = new Label();
		HMaxData = new NumericUpDown();
		panel9 = new Panel();
		HSwingControl = new RadioButton();
		HSwingAuto = new RadioButton();
		label11 = new Label();
		panel2 = new Panel();
		VSwingControl = new RadioButton();
		VSwingAuto = new RadioButton();
		HSwingData = new NumericUpDown();
		label4 = new Label();
		VSwingData = new NumericUpDown();
		gradientTextBox5 = new GradientTextBox();
		borderedPanel5 = new BorderedPanel();
		label3 = new Label();
		panel1 = new Panel();
		IDUFanControl = new RadioButton();
		IDUFanAuto = new RadioButton();
		IDUFanData = new NumericUpDown();
		gradientTextBox4 = new GradientTextBox();
		borderedPanel9 = new BorderedPanel();
		PFCData = new ComboBox();
		panel12 = new Panel();
		PFCControl = new RadioButton();
		PFCAuto = new RadioButton();
		label13 = new Label();
		gradientTextBox11 = new GradientTextBox();
		borderedPanel11 = new BorderedPanel();
		groupBox3 = new GroupBox();
		rB_Eev = new RadioButton();
		rB_TargetTd = new RadioButton();
		panel8 = new Panel();
		TdTargetControl = new RadioButton();
		TdTargetAuto = new RadioButton();
		panel5 = new Panel();
		EEVControl = new RadioButton();
		EEVAuto = new RadioButton();
		TdTargetData = new NumericUpDown();
		label8 = new Label();
		label7 = new Label();
		EEVData = new NumericUpDown();
		gradientTextBox10 = new GradientTextBox();
		borderedPanel10 = new BorderedPanel();
		ODUFanData = new NumericUpDown();
		panel4 = new Panel();
		ODUFanControl = new RadioButton();
		ODUFanAuto = new RadioButton();
		label6 = new Label();
		gradientTextBox9 = new GradientTextBox();
		borderedPanel8 = new BorderedPanel();
		panel3 = new Panel();
		CompFreqControl = new RadioButton();
		CompFreqAuto = new RadioButton();
		label5 = new Label();
		CompFreqData = new NumericUpDown();
		gradientTextBox8 = new GradientTextBox();
		borderedPanel13 = new BorderedPanel();
		label17 = new Label();
		panel15 = new Panel();
		radioButton16 = new RadioButton();
		radioButton17 = new RadioButton();
		numericUpDown5 = new NumericUpDown();
		label16 = new Label();
		panel14 = new Panel();
		radioButton12 = new RadioButton();
		radioButton15 = new RadioButton();
		numericUpDown4 = new NumericUpDown();
		label15 = new Label();
		panel13 = new Panel();
		radioButton4 = new RadioButton();
		radioButton11 = new RadioButton();
		numericUpDown3 = new NumericUpDown();
		label14 = new Label();
		panel11 = new Panel();
		radioButton1 = new RadioButton();
		radioButton3 = new RadioButton();
		numericUpDown2 = new NumericUpDown();
		gradientTextBox13 = new GradientTextBox();
		borderedPanel12 = new BorderedPanel();
		gradientTextBox12 = new GradientTextBox();
		textBox_Time1 = new TextBox();
		bnTime3_Reset = new Button();
		bnTime1_Start = new Button();
		bnTime3_Start = new Button();
		bnTime1_Reset = new Button();
		textBox_Time3 = new TextBox();
		textBox_Time2 = new TextBox();
		bnTime2_Reset = new Button();
		bnTime2_Start = new Button();
		gradientTextBox6_TD = new GradientTextBox();
		borderedPanel4_TD = new BorderedPanel();
		num_EEV_3Drive = new NumericUpDown();
		label_EEV_TD = new Label();
		borderedPanel1_TD = new BorderedPanel();
		num_Comp_3Drive = new NumericUpDown();
		CB_Comp_3Drive = new CheckBox();
		label_Freq_TD = new Label();
		label1_TD = new Label();
		gradientTextBox1_TD = new GradientTextBox();
		gradientTextBox3_TD = new GradientTextBox();
		borderedPanel2_TD = new BorderedPanel();
		CB_IDUFanDir_3Drive = new ComboBox();
		label19 = new Label();
		num_IDUFanSpeed_3Drive = new NumericUpDown();
		label20 = new Label();
		CB_IDUFan_3Drive = new CheckBox();
		CB_ODUFanDir_3Drive = new ComboBox();
		label_FanType_TD = new Label();
		num_ODUFanSpeed_3Drive = new NumericUpDown();
		label_DCFan_TD = new Label();
		CB_ODUFan_3Drive = new CheckBox();
		borderedPanel3_TD = new BorderedPanel();
		CB_CA_3Drive = new CheckBox();
		CB_PFC_3Drive = new CheckBox();
		CB_AuxHeat_3Drive = new CheckBox();
		CB_EnInject_3Drive = new CheckBox();
		CB_FWV_3Drive = new CheckBox();
		gradientTextBox2_TD = new GradientTextBox();
		((Control)tabControl1).SuspendLayout();
		((Control)tabPage1).SuspendLayout();
		((Control)tabPage3).SuspendLayout();
		((Control)tabPage4).SuspendLayout();
		((Control)tabPage5).SuspendLayout();
		((Control)tabPage2).SuspendLayout();
		((Control)tabThreeDriveTest).SuspendLayout();
		((Control)borderedPanel4).SuspendLayout();
		((ISupportInitialize)num_EEV).BeginInit();
		((Control)borderedPanel1).SuspendLayout();
		((ISupportInitialize)num_Comp).BeginInit();
		((Control)borderedPanel2).SuspendLayout();
		((ISupportInitialize)num_DcFanSpeed).BeginInit();
		((Control)borderedPanel3).SuspendLayout();
		((Control)borderedPanel7).SuspendLayout();
		((ISupportInitialize)TsData).BeginInit();
		((Control)panel6).SuspendLayout();
		((Control)panel10).SuspendLayout();
		((Control)panel7).SuspendLayout();
		((Control)borderedPanel6).SuspendLayout();
		((Control)panel16).SuspendLayout();
		((ISupportInitialize)HMaxData).BeginInit();
		((Control)panel9).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((ISupportInitialize)HSwingData).BeginInit();
		((ISupportInitialize)VSwingData).BeginInit();
		((Control)borderedPanel5).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((ISupportInitialize)IDUFanData).BeginInit();
		((Control)borderedPanel9).SuspendLayout();
		((Control)panel12).SuspendLayout();
		((Control)borderedPanel11).SuspendLayout();
		((Control)groupBox3).SuspendLayout();
		((Control)panel8).SuspendLayout();
		((Control)panel5).SuspendLayout();
		((ISupportInitialize)TdTargetData).BeginInit();
		((ISupportInitialize)EEVData).BeginInit();
		((Control)borderedPanel10).SuspendLayout();
		((ISupportInitialize)ODUFanData).BeginInit();
		((Control)panel4).SuspendLayout();
		((Control)borderedPanel8).SuspendLayout();
		((Control)panel3).SuspendLayout();
		((ISupportInitialize)CompFreqData).BeginInit();
		((Control)borderedPanel13).SuspendLayout();
		((Control)panel15).SuspendLayout();
		((ISupportInitialize)numericUpDown5).BeginInit();
		((Control)panel14).SuspendLayout();
		((ISupportInitialize)numericUpDown4).BeginInit();
		((Control)panel13).SuspendLayout();
		((ISupportInitialize)numericUpDown3).BeginInit();
		((Control)panel11).SuspendLayout();
		((ISupportInitialize)numericUpDown2).BeginInit();
		((Control)borderedPanel12).SuspendLayout();
		((Control)borderedPanel4_TD).SuspendLayout();
		((ISupportInitialize)num_EEV_3Drive).BeginInit();
		((Control)borderedPanel1_TD).SuspendLayout();
		((ISupportInitialize)num_Comp_3Drive).BeginInit();
		((Control)borderedPanel2_TD).SuspendLayout();
		((ISupportInitialize)num_IDUFanSpeed_3Drive).BeginInit();
		((ISupportInitialize)num_ODUFanSpeed_3Drive).BeginInit();
		((Control)borderedPanel3_TD).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)tabControl1).Controls.Add((Control)(object)tabPage1);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage3);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage4);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage5);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage2);
		((Control)tabControl1).Controls.Add((Control)(object)tabThreeDriveTest);
		((Control)tabControl1).Location = new Point(-1, 3);
		((Control)tabControl1).Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		((Control)tabControl1).Size = new Size(300, 426);
		((Control)tabControl1).TabIndex = 19;
		((Control)tabPage1).BackColor = Color.OldLace;
		((Control)tabPage1).Controls.Add((Control)(object)button_ReSetCtrl);
		((Control)tabPage1).Controls.Add((Control)(object)gradientTextBox6);
		((Control)tabPage1).Controls.Add((Control)(object)borderedPanel4);
		((Control)tabPage1).Controls.Add((Control)(object)button_SetCtrl);
		((Control)tabPage1).Controls.Add((Control)(object)borderedPanel1);
		((Control)tabPage1).Controls.Add((Control)(object)gradientTextBox1);
		((Control)tabPage1).Controls.Add((Control)(object)gradientTextBox3);
		((Control)tabPage1).Controls.Add((Control)(object)borderedPanel2);
		((Control)tabPage1).Controls.Add((Control)(object)borderedPanel3);
		((Control)tabPage1).Controls.Add((Control)(object)gradientTextBox2);
		tabPage1.Location = new Point(4, 22);
		((Control)tabPage1).Name = "tabPage1";
		((Control)tabPage1).Padding = new Padding(3);
		((Control)tabPage1).Size = new Size(292, 400);
		tabPage1.TabIndex = 0;
		((Control)tabPage1).Text = "Test";
		((Control)tabPage1).Click += tabPage1_Click;
		((Control)button_ReSetCtrl).BackColor = Color.OldLace;
		((Control)button_ReSetCtrl).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)button_ReSetCtrl).Image = (Image)(object)Resources.复位__2_;
		((ButtonBase)button_ReSetCtrl).ImageAlign = (ContentAlignment)16;
		((Control)button_ReSetCtrl).Location = new Point(164, 365);
		((Control)button_ReSetCtrl).Name = "button_ReSetCtrl";
		((Control)button_ReSetCtrl).Size = new Size(75, 32);
		((Control)button_ReSetCtrl).TabIndex = 200;
		((Control)button_ReSetCtrl).Text = "ReSet";
		((ButtonBase)button_ReSetCtrl).TextAlign = (ContentAlignment)64;
		((ButtonBase)button_ReSetCtrl).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)button_ReSetCtrl).UseVisualStyleBackColor = false;
		((Control)button_ReSetCtrl).Click += button_ReSetCtrl_Click;
		((Control)button_SetCtrl).BackColor = Color.OldLace;
		((Control)button_SetCtrl).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)button_SetCtrl).Image = (Image)(object)Resources.确认;
		((ButtonBase)button_SetCtrl).ImageAlign = (ContentAlignment)16;
		((Control)button_SetCtrl).Location = new Point(49, 365);
		((Control)button_SetCtrl).Name = "button_SetCtrl";
		((Control)button_SetCtrl).Size = new Size(78, 32);
		((Control)button_SetCtrl).TabIndex = 0;
		((Control)button_SetCtrl).Text = " Set";
		((ButtonBase)button_SetCtrl).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)button_SetCtrl).UseVisualStyleBackColor = false;
		((Control)button_SetCtrl).Click += button_SetCtrl_Click;
		((Control)tabPage3).BackColor = Color.OldLace;
		((Control)tabPage3).Controls.Add((Control)(object)checkBox_KeepODU);
		((Control)tabPage3).Controls.Add((Control)(object)bt_SetConfirmIDU);
		((Control)tabPage3).Controls.Add((Control)(object)borderedPanel7);
		((Control)tabPage3).Controls.Add((Control)(object)gradientTextBox7);
		((Control)tabPage3).Controls.Add((Control)(object)borderedPanel6);
		((Control)tabPage3).Controls.Add((Control)(object)gradientTextBox5);
		((Control)tabPage3).Controls.Add((Control)(object)borderedPanel5);
		((Control)tabPage3).Controls.Add((Control)(object)gradientTextBox4);
		((Control)tabPage3).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)tabPage3).ForeColor = SystemColors.ControlText;
		tabPage3.Location = new Point(4, 22);
		((Control)tabPage3).Name = "tabPage3";
		((Control)tabPage3).Padding = new Padding(3);
		((Control)tabPage3).Size = new Size(292, 400);
		tabPage3.TabIndex = 2;
		((Control)tabPage3).Text = "IDU";
		((Control)checkBox_KeepODU).AutoSize = true;
		((Control)checkBox_KeepODU).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)checkBox_KeepODU).Location = new Point(64, 337);
		((Control)checkBox_KeepODU).Name = "checkBox_KeepODU";
		((Control)checkBox_KeepODU).Size = new Size(132, 19);
		((Control)checkBox_KeepODU).TabIndex = 197;
		((Control)checkBox_KeepODU).Text = "Keep ODU settings";
		((ButtonBase)checkBox_KeepODU).UseVisualStyleBackColor = true;
		((Control)bt_SetConfirmIDU).BackColor = Color.OldLace;
		((Control)bt_SetConfirmIDU).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)bt_SetConfirmIDU).Image = (Image)(object)Resources.确认;
		((ButtonBase)bt_SetConfirmIDU).ImageAlign = (ContentAlignment)16;
		((Control)bt_SetConfirmIDU).Location = new Point(90, 361);
		((Control)bt_SetConfirmIDU).Name = "bt_SetConfirmIDU";
		((Control)bt_SetConfirmIDU).Size = new Size(78, 32);
		((Control)bt_SetConfirmIDU).TabIndex = 200;
		((Control)bt_SetConfirmIDU).Text = " Send";
		((ButtonBase)bt_SetConfirmIDU).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)bt_SetConfirmIDU).UseVisualStyleBackColor = false;
		((Control)bt_SetConfirmIDU).Click += bt_SetConfirm_Click;
		((Control)tabPage4).BackColor = Color.OldLace;
		((Control)tabPage4).Controls.Add((Control)(object)checkBox_KeepIDU);
		((Control)tabPage4).Controls.Add((Control)(object)bt_SetConfirmODU);
		((Control)tabPage4).Controls.Add((Control)(object)borderedPanel9);
		((Control)tabPage4).Controls.Add((Control)(object)gradientTextBox11);
		((Control)tabPage4).Controls.Add((Control)(object)borderedPanel11);
		((Control)tabPage4).Controls.Add((Control)(object)gradientTextBox10);
		((Control)tabPage4).Controls.Add((Control)(object)borderedPanel10);
		((Control)tabPage4).Controls.Add((Control)(object)gradientTextBox9);
		((Control)tabPage4).Controls.Add((Control)(object)borderedPanel8);
		((Control)tabPage4).Controls.Add((Control)(object)gradientTextBox8);
		((Control)tabPage4).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		tabPage4.Location = new Point(4, 22);
		((Control)tabPage4).Name = "tabPage4";
		((Control)tabPage4).Padding = new Padding(3);
		((Control)tabPage4).Size = new Size(292, 400);
		tabPage4.TabIndex = 3;
		((Control)tabPage4).Text = "ODU";
		((Control)checkBox_KeepIDU).AutoSize = true;
		((Control)checkBox_KeepIDU).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)checkBox_KeepIDU).Location = new Point(76, 338);
		((Control)checkBox_KeepIDU).Name = "checkBox_KeepIDU";
		((Control)checkBox_KeepIDU).Size = new Size(126, 19);
		((Control)checkBox_KeepIDU).TabIndex = 204;
		((Control)checkBox_KeepIDU).Text = "Keep IDU settings";
		((ButtonBase)checkBox_KeepIDU).UseVisualStyleBackColor = true;
		((Control)bt_SetConfirmODU).BackColor = Color.OldLace;
		((Control)bt_SetConfirmODU).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)bt_SetConfirmODU).Image = (Image)(object)Resources.确认;
		((ButtonBase)bt_SetConfirmODU).ImageAlign = (ContentAlignment)16;
		((Control)bt_SetConfirmODU).Location = new Point(103, 362);
		((Control)bt_SetConfirmODU).Name = "bt_SetConfirmODU";
		((Control)bt_SetConfirmODU).Size = new Size(78, 32);
		((Control)bt_SetConfirmODU).TabIndex = 205;
		((Control)bt_SetConfirmODU).Text = " Send";
		((ButtonBase)bt_SetConfirmODU).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)bt_SetConfirmODU).UseVisualStyleBackColor = false;
		((Control)bt_SetConfirmODU).Click += bt_SetConfirm_Click;
		((Control)tabPage5).BackColor = Color.OldLace;
		((Control)tabPage5).Controls.Add((Control)(object)button3);
		((Control)tabPage5).Controls.Add((Control)(object)borderedPanel13);
		((Control)tabPage5).Controls.Add((Control)(object)gradientTextBox13);
		tabPage5.Location = new Point(4, 22);
		((Control)tabPage5).Name = "tabPage5";
		((Control)tabPage5).Size = new Size(292, 400);
		tabPage5.TabIndex = 4;
		((Control)tabPage5).Text = "User";
		((Control)button3).BackColor = Color.OldLace;
		((Control)button3).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)button3).Image = (Image)(object)Resources.确认;
		((ButtonBase)button3).ImageAlign = (ContentAlignment)16;
		((Control)button3).Location = new Point(98, 365);
		((Control)button3).Name = "button3";
		((Control)button3).Size = new Size(78, 32);
		((Control)button3).TabIndex = 206;
		((Control)button3).Text = " Send";
		((ButtonBase)button3).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)button3).UseVisualStyleBackColor = false;
		((Control)tabPage2).Controls.Add((Control)(object)borderedPanel12);
		((Control)tabPage2).Controls.Add((Control)(object)webBrowser1);
		tabPage2.Location = new Point(4, 22);
		((Control)tabPage2).Name = "tabPage2";
		((Control)tabPage2).Padding = new Padding(3);
		((Control)tabPage2).Size = new Size(292, 400);
		tabPage2.TabIndex = 1;
		((Control)tabPage2).Text = "Timer";
		tabPage2.UseVisualStyleBackColor = true;
		((Control)webBrowser1).Dock = (DockStyle)5;
		((Control)webBrowser1).Location = new Point(3, 3);
		((Control)webBrowser1).MinimumSize = new Size(20, 20);
		((Control)webBrowser1).Name = "webBrowser1";
		((Control)webBrowser1).Size = new Size(286, 394);
		((Control)webBrowser1).TabIndex = 0;
		((Control)tabThreeDriveTest).BackColor = Color.OldLace;
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)bt_3DriveReSetCtrl);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)bt_3DriveSetCtrl);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)gradientTextBox6_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)borderedPanel4_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)borderedPanel1_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)gradientTextBox1_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)gradientTextBox3_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)borderedPanel2_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)borderedPanel3_TD);
		((Control)tabThreeDriveTest).Controls.Add((Control)(object)gradientTextBox2_TD);
		tabThreeDriveTest.Location = new Point(4, 22);
		((Control)tabThreeDriveTest).Name = "tabThreeDriveTest";
		((Control)tabThreeDriveTest).Padding = new Padding(3);
		((Control)tabThreeDriveTest).Size = new Size(292, 400);
		tabThreeDriveTest.TabIndex = 1;
		((Control)tabThreeDriveTest).Text = "3Drive";
		((Control)bt_3DriveReSetCtrl).BackColor = Color.OldLace;
		((Control)bt_3DriveReSetCtrl).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)bt_3DriveReSetCtrl).Image = (Image)(object)Resources.复位__2_;
		((ButtonBase)bt_3DriveReSetCtrl).ImageAlign = (ContentAlignment)16;
		((Control)bt_3DriveReSetCtrl).Location = new Point(164, 365);
		((Control)bt_3DriveReSetCtrl).Name = "bt_3DriveReSetCtrl";
		((Control)bt_3DriveReSetCtrl).Size = new Size(75, 32);
		((Control)bt_3DriveReSetCtrl).TabIndex = 200;
		((Control)bt_3DriveReSetCtrl).Text = "ReSet";
		((ButtonBase)bt_3DriveReSetCtrl).TextAlign = (ContentAlignment)64;
		((ButtonBase)bt_3DriveReSetCtrl).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)bt_3DriveReSetCtrl).UseVisualStyleBackColor = false;
		((Control)bt_3DriveReSetCtrl).Click += bt_3DriveReSetCtrl_Click;
		((Control)bt_3DriveSetCtrl).BackColor = Color.OldLace;
		((Control)bt_3DriveSetCtrl).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)bt_3DriveSetCtrl).Image = (Image)(object)Resources.确认;
		((ButtonBase)bt_3DriveSetCtrl).ImageAlign = (ContentAlignment)16;
		((Control)bt_3DriveSetCtrl).Location = new Point(49, 365);
		((Control)bt_3DriveSetCtrl).Name = "bt_3DriveSetCtrl";
		((Control)bt_3DriveSetCtrl).Size = new Size(78, 32);
		((Control)bt_3DriveSetCtrl).TabIndex = 0;
		((Control)bt_3DriveSetCtrl).Text = " Set";
		((ButtonBase)bt_3DriveSetCtrl).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)bt_3DriveSetCtrl).UseVisualStyleBackColor = false;
		((Control)bt_3DriveSetCtrl).Click += bt_3DriveSetCtrl_Click;
		timer1.Enabled = true;
		timer1.Interval = 500;
		timer1.Tick += timer1_Tick;
		((TextBoxBase)gradientTextBox6).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox6).Enabled = false;
		((Control)gradientTextBox6).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox6).ForeColor = Color.White;
		gradientTextBox6.GradientAngle = 0f;
		gradientTextBox6.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox6.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox6).Location = new Point(2, 3);
		((TextBoxBase)gradientTextBox6).Multiline = true;
		((Control)gradientTextBox6).Name = "gradientTextBox6";
		((Control)gradientTextBox6).Size = new Size(290, 28);
		((Control)gradientTextBox6).TabIndex = 194;
		((Control)gradientTextBox6).Text = "Comp";
		((Control)borderedPanel4).BackColor = Color.OldLace;
		borderedPanel4.BorderColor = Color.Black;
		borderedPanel4.BorderWidth = 1;
		((Control)borderedPanel4).Controls.Add((Control)(object)num_EEV);
		((Control)borderedPanel4).Controls.Add((Control)(object)label_EEV);
		((Control)borderedPanel4).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel4).Location = new Point(2, 321);
		((Control)borderedPanel4).Name = "borderedPanel4";
		((Control)borderedPanel4).Size = new Size(290, 38);
		((Control)borderedPanel4).TabIndex = 197;
		((Control)num_EEV).Location = new Point(71, 10);
		num_EEV.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		((Control)num_EEV).Name = "num_EEV";
		((Control)num_EEV).Size = new Size(150, 21);
		((Control)num_EEV).TabIndex = 22;
		((UpDownBase)num_EEV).TextAlign = (HorizontalAlignment)2;
		((Control)label_EEV).AutoSize = true;
		((Control)label_EEV).Location = new Point(28, 13);
		((Control)label_EEV).Name = "label_EEV";
		((Control)label_EEV).Size = new Size(29, 15);
		((Control)label_EEV).TabIndex = 15;
		((Control)label_EEV).Text = "EEV";
		((Control)borderedPanel1).BackColor = Color.OldLace;
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 1;
		((Control)borderedPanel1).Controls.Add((Control)(object)num_Comp);
		((Control)borderedPanel1).Controls.Add((Control)(object)checkBox_Comp);
		((Control)borderedPanel1).Controls.Add((Control)(object)label_Freq);
		((Control)borderedPanel1).Controls.Add((Control)(object)label1);
		((Control)borderedPanel1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel1).Location = new Point(2, 31);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(290, 43);
		((Control)borderedPanel1).TabIndex = 196;
		((Control)num_Comp).BackColor = SystemColors.Window;
		((Control)num_Comp).Location = new Point(146, 13);
		num_Comp.Maximum = new decimal(new int[4] { 120, 0, 0, 0 });
		num_Comp.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		((Control)num_Comp).Name = "num_Comp";
		((Control)num_Comp).Size = new Size(72, 21);
		((Control)num_Comp).TabIndex = 20;
		((UpDownBase)num_Comp).TextAlign = (HorizontalAlignment)2;
		num_Comp.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		((Control)checkBox_Comp).AutoSize = true;
		((Control)checkBox_Comp).Location = new Point(17, 14);
		((Control)checkBox_Comp).Name = "checkBox_Comp";
		((Control)checkBox_Comp).Size = new Size(59, 19);
		((Control)checkBox_Comp).TabIndex = 1;
		((Control)checkBox_Comp).Text = "Comp";
		((ButtonBase)checkBox_Comp).UseVisualStyleBackColor = true;
		((Control)label_Freq).AutoSize = true;
		((Control)label_Freq).Location = new Point(108, 16);
		((Control)label_Freq).Name = "label_Freq";
		((Control)label_Freq).Size = new Size(32, 15);
		((Control)label_Freq).TabIndex = 6;
		((Control)label_Freq).Text = "Freq";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(225, 16);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(22, 15);
		((Control)label1).TabIndex = 17;
		((Control)label1).Text = "HZ";
		((TextBoxBase)gradientTextBox1).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox1).Enabled = false;
		((Control)gradientTextBox1).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox1).ForeColor = Color.White;
		gradientTextBox1.GradientAngle = 0f;
		gradientTextBox1.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox1.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox1).Location = new Point(2, 77);
		((TextBoxBase)gradientTextBox1).Multiline = true;
		((Control)gradientTextBox1).Name = "gradientTextBox1";
		((Control)gradientTextBox1).Size = new Size(290, 28);
		((Control)gradientTextBox1).TabIndex = 197;
		((Control)gradientTextBox1).Text = "Fan Motor";
		((TextBoxBase)gradientTextBox3).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox3).Enabled = false;
		((Control)gradientTextBox3).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox3).ForeColor = Color.White;
		gradientTextBox3.GradientAngle = 0f;
		gradientTextBox3.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox3.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox3).Location = new Point(2, 293);
		((TextBoxBase)gradientTextBox3).Multiline = true;
		((Control)gradientTextBox3).Name = "gradientTextBox3";
		((Control)gradientTextBox3).Size = new Size(287, 28);
		((Control)gradientTextBox3).TabIndex = 199;
		((Control)gradientTextBox3).Text = "Other";
		((Control)borderedPanel2).BackColor = Color.OldLace;
		borderedPanel2.BorderColor = Color.Black;
		borderedPanel2.BorderWidth = 1;
		((Control)borderedPanel2).Controls.Add((Control)(object)comboBox_FanType);
		((Control)borderedPanel2).Controls.Add((Control)(object)label_FanType);
		((Control)borderedPanel2).Controls.Add((Control)(object)label_SpeedLv);
		((Control)borderedPanel2).Controls.Add((Control)(object)num_DcFanSpeed);
		((Control)borderedPanel2).Controls.Add((Control)(object)label_DCFan);
		((Control)borderedPanel2).Controls.Add((Control)(object)comboBox_FanSpeed);
		((Control)borderedPanel2).Controls.Add((Control)(object)checkBox_OutFan);
		((Control)borderedPanel2).Controls.Add((Control)(object)label2);
		((Control)borderedPanel2).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel2).Location = new Point(2, 105);
		((Control)borderedPanel2).Name = "borderedPanel2";
		((Control)borderedPanel2).Size = new Size(290, 88);
		((Control)borderedPanel2).TabIndex = 197;
		((ListControl)comboBox_FanType).FormattingEnabled = true;
		comboBox_FanType.Items.AddRange(new object[4] { "DC FAN", "AC ONE", "AC TWO", "Ext Driver DC" });
		((Control)comboBox_FanType).Location = new Point(149, 9);
		((Control)comboBox_FanType).Name = "comboBox_FanType";
		((Control)comboBox_FanType).Size = new Size(100, 23);
		((Control)comboBox_FanType).TabIndex = 12;
		((Control)comboBox_FanType).Text = "DC FAN";
		((Control)label_FanType).AutoSize = true;
		((Control)label_FanType).Location = new Point(107, 13);
		((Control)label_FanType).Name = "label_FanType";
		((Control)label_FanType).Size = new Size(33, 15);
		((Control)label_FanType).TabIndex = 9;
		((Control)label_FanType).Text = "Type";
		((Control)label_SpeedLv).AutoSize = true;
		((Control)label_SpeedLv).Location = new Point(84, 37);
		((Control)label_SpeedLv).Name = "label_SpeedLv";
		((Control)label_SpeedLv).Size = new Size(56, 15);
		((Control)label_SpeedLv).TabIndex = 10;
		((Control)label_SpeedLv).Text = "AC Level";
		((Control)num_DcFanSpeed).Location = new Point(149, 63);
		num_DcFanSpeed.Maximum = new decimal(new int[4] { 2500, 0, 0, 0 });
		((Control)num_DcFanSpeed).Name = "num_DcFanSpeed";
		((Control)num_DcFanSpeed).Size = new Size(72, 21);
		((Control)num_DcFanSpeed).TabIndex = 21;
		((UpDownBase)num_DcFanSpeed).TextAlign = (HorizontalAlignment)2;
		((Control)label_DCFan).AutoSize = true;
		((Control)label_DCFan).Location = new Point(91, 65);
		((Control)label_DCFan).Name = "label_DCFan";
		((Control)label_DCFan).Size = new Size(49, 15);
		((Control)label_DCFan).TabIndex = 11;
		((Control)label_DCFan).Text = "DC rpm";
		((ListControl)comboBox_FanSpeed).FormattingEnabled = true;
		comboBox_FanSpeed.Items.AddRange(new object[3] { "Low", "Middle", "High" });
		((Control)comboBox_FanSpeed).Location = new Point(149, 36);
		((Control)comboBox_FanSpeed).Name = "comboBox_FanSpeed";
		((Control)comboBox_FanSpeed).Size = new Size(100, 23);
		((Control)comboBox_FanSpeed).TabIndex = 13;
		((Control)comboBox_FanSpeed).Text = "Low";
		((Control)checkBox_OutFan).AutoSize = true;
		((Control)checkBox_OutFan).Location = new Point(17, 11);
		((Control)checkBox_OutFan).Name = "checkBox_OutFan";
		((Control)checkBox_OutFan).Size = new Size(69, 19);
		((Control)checkBox_OutFan).TabIndex = 2;
		((Control)checkBox_OutFan).Text = "Out Fan";
		((ButtonBase)checkBox_OutFan).UseVisualStyleBackColor = true;
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(226, 65);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(30, 15);
		((Control)label2).TabIndex = 18;
		((Control)label2).Text = "rpm";
		((Control)borderedPanel3).BackColor = Color.OldLace;
		borderedPanel3.BorderColor = Color.Black;
		borderedPanel3.BorderWidth = 1;
		((Control)borderedPanel3).Controls.Add((Control)(object)checkBox1);
		((Control)borderedPanel3).Controls.Add((Control)(object)checkBox_PFC);
		((Control)borderedPanel3).Controls.Add((Control)(object)checkBox_AuxHeat);
		((Control)borderedPanel3).Controls.Add((Control)(object)checkBox_EnInject);
		((Control)borderedPanel3).Controls.Add((Control)(object)checkBox_FWV);
		((Control)borderedPanel3).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel3).Location = new Point(2, 224);
		((Control)borderedPanel3).Name = "borderedPanel3";
		((Control)borderedPanel3).Size = new Size(290, 66);
		((Control)borderedPanel3).TabIndex = 197;
		((Control)checkBox1).AutoSize = true;
		((Control)checkBox1).Location = new Point(85, 14);
		((Control)checkBox1).Name = "checkBox1";
		((Control)checkBox1).Size = new Size(42, 19);
		((Control)checkBox1).TabIndex = 24;
		((Control)checkBox1).Text = "CA";
		((ButtonBase)checkBox1).UseVisualStyleBackColor = true;
		((Control)checkBox_PFC).AutoSize = true;
		((Control)checkBox_PFC).Location = new Point(226, 14);
		((Control)checkBox_PFC).Name = "checkBox_PFC";
		((Control)checkBox_PFC).Size = new Size(48, 19);
		((Control)checkBox_PFC).TabIndex = 5;
		((Control)checkBox_PFC).Text = "PFC";
		((ButtonBase)checkBox_PFC).UseVisualStyleBackColor = true;
		((Control)checkBox_AuxHeat).AutoSize = true;
		((Control)checkBox_AuxHeat).Location = new Point(137, 14);
		((Control)checkBox_AuxHeat).Name = "checkBox_AuxHeat";
		((Control)checkBox_AuxHeat).Size = new Size(79, 19);
		((Control)checkBox_AuxHeat).TabIndex = 19;
		((Control)checkBox_AuxHeat).Text = "Elec Heat";
		((ButtonBase)checkBox_AuxHeat).UseVisualStyleBackColor = true;
		((Control)checkBox_EnInject).AutoSize = true;
		checkBox_EnInject.Checked = true;
		checkBox_EnInject.CheckState = (CheckState)1;
		((Control)checkBox_EnInject).Location = new Point(17, 39);
		((Control)checkBox_EnInject).Name = "checkBox_EnInject";
		((Control)checkBox_EnInject).Size = new Size(163, 19);
		((Control)checkBox_EnInject).TabIndex = 3;
		((Control)checkBox_EnInject).Text = "Low Freq Compensation";
		((ButtonBase)checkBox_EnInject).UseVisualStyleBackColor = true;
		((Control)checkBox_FWV).AutoSize = true;
		((Control)checkBox_FWV).Location = new Point(17, 14);
		((Control)checkBox_FWV).Name = "checkBox_FWV";
		((Control)checkBox_FWV).Size = new Size(58, 19);
		((Control)checkBox_FWV).TabIndex = 4;
		((Control)checkBox_FWV).Text = "4Way";
		((ButtonBase)checkBox_FWV).UseVisualStyleBackColor = true;
		((TextBoxBase)gradientTextBox2).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox2).Enabled = false;
		((Control)gradientTextBox2).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox2).ForeColor = Color.White;
		gradientTextBox2.GradientAngle = 0f;
		gradientTextBox2.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox2.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox2).Location = new Point(2, 196);
		((TextBoxBase)gradientTextBox2).Multiline = true;
		((Control)gradientTextBox2).Name = "gradientTextBox2";
		((Control)gradientTextBox2).Size = new Size(290, 28);
		((Control)gradientTextBox2).TabIndex = 198;
		((Control)gradientTextBox2).Text = "OnOffStatus";
		((Control)borderedPanel7).BackColor = Color.OldLace;
		borderedPanel7.BorderColor = Color.Black;
		borderedPanel7.BorderWidth = 1;
		((Control)borderedPanel7).Controls.Add((Control)(object)ModeData);
		((Control)borderedPanel7).Controls.Add((Control)(object)label9);
		((Control)borderedPanel7).Controls.Add((Control)(object)TsData);
		((Control)borderedPanel7).Controls.Add((Control)(object)label12);
		((Control)borderedPanel7).Controls.Add((Control)(object)panel6);
		((Control)borderedPanel7).Controls.Add((Control)(object)panel10);
		((Control)borderedPanel7).Controls.Add((Control)(object)PowerData);
		((Control)borderedPanel7).Controls.Add((Control)(object)label10);
		((Control)borderedPanel7).Controls.Add((Control)(object)panel7);
		((Control)borderedPanel7).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel7).Location = new Point(0, 228);
		((Control)borderedPanel7).Name = "borderedPanel7";
		((Control)borderedPanel7).Size = new Size(289, 100);
		((Control)borderedPanel7).TabIndex = 198;
		((ListControl)ModeData).FormattingEnabled = true;
		ModeData.Items.AddRange(new object[4] { "Cool", "Dehu", "Fan", "Heat" });
		((Control)ModeData).Location = new Point(178, 69);
		((Control)ModeData).Name = "ModeData";
		((Control)ModeData).Size = new Size(70, 23);
		((Control)ModeData).TabIndex = 16;
		((Control)ModeData).Text = "Cool";
		((Control)label9).AutoSize = true;
		((Control)label9).Location = new Point(11, 77);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(38, 15);
		((Control)label9).TabIndex = 6;
		((Control)label9).Text = "Mode";
		((Control)TsData).Location = new Point(178, 39);
		TsData.Maximum = new decimal(new int[4] { 30, 0, 0, 0 });
		TsData.Minimum = new decimal(new int[4] { 16, 0, 0, 0 });
		((Control)TsData).Name = "TsData";
		((Control)TsData).Size = new Size(70, 21);
		((Control)TsData).TabIndex = 13;
		((UpDownBase)TsData).TextAlign = (HorizontalAlignment)2;
		TsData.Value = new decimal(new int[4] { 16, 0, 0, 0 });
		((Control)label12).AutoSize = true;
		((Control)label12).Location = new Point(20, 41);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(20, 15);
		((Control)label12).TabIndex = 14;
		((Control)label12).Text = "Ts";
		((Control)panel6).Controls.Add((Control)(object)ModeControl);
		((Control)panel6).Controls.Add((Control)(object)ModeAuto);
		((Control)panel6).Location = new Point(60, 68);
		((Control)panel6).Name = "panel6";
		((Control)panel6).Size = new Size(108, 27);
		((Control)panel6).TabIndex = 3;
		((Control)ModeControl).AutoSize = true;
		((Control)ModeControl).Location = new Point(58, 6);
		((Control)ModeControl).Name = "ModeControl";
		((Control)ModeControl).Size = new Size(44, 19);
		((Control)ModeControl).TabIndex = 1;
		((Control)ModeControl).Text = "Set";
		((ButtonBase)ModeControl).UseVisualStyleBackColor = true;
		((Control)ModeAuto).AutoSize = true;
		ModeAuto.Checked = true;
		((Control)ModeAuto).Location = new Point(5, 6);
		((Control)ModeAuto).Name = "ModeAuto";
		((Control)ModeAuto).Size = new Size(51, 19);
		((Control)ModeAuto).TabIndex = 0;
		ModeAuto.TabStop = true;
		((Control)ModeAuto).Text = "Auto";
		((ButtonBase)ModeAuto).UseVisualStyleBackColor = true;
		((Control)panel10).Controls.Add((Control)(object)TsControl);
		((Control)panel10).Controls.Add((Control)(object)TsAuto);
		((Control)panel10).Location = new Point(60, 35);
		((Control)panel10).Name = "panel10";
		((Control)panel10).Size = new Size(108, 27);
		((Control)panel10).TabIndex = 15;
		((Control)TsControl).AutoSize = true;
		((Control)TsControl).Location = new Point(58, 6);
		((Control)TsControl).Name = "TsControl";
		((Control)TsControl).Size = new Size(44, 19);
		((Control)TsControl).TabIndex = 1;
		((Control)TsControl).Text = "Set";
		((ButtonBase)TsControl).UseVisualStyleBackColor = true;
		((Control)TsAuto).AutoSize = true;
		TsAuto.Checked = true;
		((Control)TsAuto).Location = new Point(5, 6);
		((Control)TsAuto).Name = "TsAuto";
		((Control)TsAuto).Size = new Size(51, 19);
		((Control)TsAuto).TabIndex = 0;
		TsAuto.TabStop = true;
		((Control)TsAuto).Text = "Auto";
		((ButtonBase)TsAuto).UseVisualStyleBackColor = true;
		((ListControl)PowerData).FormattingEnabled = true;
		PowerData.Items.AddRange(new object[2] { "ON\t", "OFF" });
		((Control)PowerData).Location = new Point(178, 4);
		((Control)PowerData).Name = "PowerData";
		((Control)PowerData).Size = new Size(70, 23);
		((Control)PowerData).TabIndex = 13;
		((Control)PowerData).Text = "ON";
		((Control)label10).AutoSize = true;
		((Control)label10).Location = new Point(8, 8);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(44, 15);
		((Control)label10).TabIndex = 11;
		((Control)label10).Text = "Power";
		((Control)panel7).Controls.Add((Control)(object)PowerControl);
		((Control)panel7).Controls.Add((Control)(object)PowerAuto);
		((Control)panel7).Location = new Point(60, 2);
		((Control)panel7).Name = "panel7";
		((Control)panel7).Size = new Size(108, 27);
		((Control)panel7).TabIndex = 12;
		((Control)PowerControl).AutoSize = true;
		((Control)PowerControl).Location = new Point(58, 6);
		((Control)PowerControl).Name = "PowerControl";
		((Control)PowerControl).Size = new Size(44, 19);
		((Control)PowerControl).TabIndex = 1;
		((Control)PowerControl).Text = "Set";
		((ButtonBase)PowerControl).UseVisualStyleBackColor = true;
		((Control)PowerAuto).AutoSize = true;
		PowerAuto.Checked = true;
		((Control)PowerAuto).Location = new Point(5, 6);
		((Control)PowerAuto).Name = "PowerAuto";
		((Control)PowerAuto).Size = new Size(51, 19);
		((Control)PowerAuto).TabIndex = 0;
		PowerAuto.TabStop = true;
		((Control)PowerAuto).Text = "Auto";
		((ButtonBase)PowerAuto).UseVisualStyleBackColor = true;
		((TextBoxBase)gradientTextBox7).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox7).Enabled = false;
		((Control)gradientTextBox7).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox7).ForeColor = Color.White;
		gradientTextBox7.GradientAngle = 0f;
		gradientTextBox7.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox7.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox7).Location = new Point(0, 198);
		((TextBoxBase)gradientTextBox7).Multiline = true;
		((Control)gradientTextBox7).Name = "gradientTextBox7";
		((Control)gradientTextBox7).Size = new Size(289, 28);
		((Control)gradientTextBox7).TabIndex = 199;
		((Control)gradientTextBox7).Text = "Other";
		((Control)gradientTextBox7).TextChanged += gradientTextBox7_TextChanged;
		((Control)borderedPanel6).BackColor = Color.OldLace;
		borderedPanel6.BorderColor = Color.Black;
		borderedPanel6.BorderWidth = 1;
		((Control)borderedPanel6).Controls.Add((Control)(object)panel16);
		((Control)borderedPanel6).Controls.Add((Control)(object)label18);
		((Control)borderedPanel6).Controls.Add((Control)(object)HMaxData);
		((Control)borderedPanel6).Controls.Add((Control)(object)panel9);
		((Control)borderedPanel6).Controls.Add((Control)(object)label11);
		((Control)borderedPanel6).Controls.Add((Control)(object)panel2);
		((Control)borderedPanel6).Controls.Add((Control)(object)HSwingData);
		((Control)borderedPanel6).Controls.Add((Control)(object)label4);
		((Control)borderedPanel6).Controls.Add((Control)(object)VSwingData);
		((Control)borderedPanel6).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel6).Location = new Point(0, 101);
		((Control)borderedPanel6).Name = "borderedPanel6";
		((Control)borderedPanel6).Size = new Size(289, 97);
		((Control)borderedPanel6).TabIndex = 198;
		((Control)panel16).Controls.Add((Control)(object)HMaxControl);
		((Control)panel16).Controls.Add((Control)(object)HMaxAuto);
		((Control)panel16).Location = new Point(60, 65);
		((Control)panel16).Name = "panel16";
		((Control)panel16).Size = new Size(108, 27);
		((Control)panel16).TabIndex = 13;
		((Control)HMaxControl).AutoSize = true;
		((Control)HMaxControl).Location = new Point(58, 6);
		((Control)HMaxControl).Name = "HMaxControl";
		((Control)HMaxControl).Size = new Size(44, 19);
		((Control)HMaxControl).TabIndex = 1;
		((Control)HMaxControl).Text = "Set";
		((ButtonBase)HMaxControl).UseVisualStyleBackColor = true;
		((Control)HMaxAuto).AutoSize = true;
		HMaxAuto.Checked = true;
		((Control)HMaxAuto).Location = new Point(5, 6);
		((Control)HMaxAuto).Name = "HMaxAuto";
		((Control)HMaxAuto).Size = new Size(51, 19);
		((Control)HMaxAuto).TabIndex = 0;
		HMaxAuto.TabStop = true;
		((Control)HMaxAuto).Text = "Auto";
		((ButtonBase)HMaxAuto).UseVisualStyleBackColor = true;
		((Control)label18).AutoSize = true;
		((Control)label18).Location = new Point(7, 73);
		((Control)label18).Name = "label18";
		((Control)label18).Size = new Size(46, 15);
		((Control)label18).TabIndex = 14;
		((Control)label18).Text = "H_Max";
		((Control)HMaxData).Location = new Point(178, 69);
		HMaxData.Maximum = new decimal(new int[4] { 250, 0, 0, 0 });
		((Control)HMaxData).Name = "HMaxData";
		((Control)HMaxData).Size = new Size(70, 21);
		((Control)HMaxData).TabIndex = 15;
		((UpDownBase)HMaxData).TextAlign = (HorizontalAlignment)2;
		HMaxData.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		((Control)panel9).Controls.Add((Control)(object)HSwingControl);
		((Control)panel9).Controls.Add((Control)(object)HSwingAuto);
		((Control)panel9).Location = new Point(60, 34);
		((Control)panel9).Name = "panel9";
		((Control)panel9).Size = new Size(108, 27);
		((Control)panel9).TabIndex = 10;
		((Control)HSwingControl).AutoSize = true;
		((Control)HSwingControl).Location = new Point(58, 6);
		((Control)HSwingControl).Name = "HSwingControl";
		((Control)HSwingControl).Size = new Size(44, 19);
		((Control)HSwingControl).TabIndex = 1;
		((Control)HSwingControl).Text = "Set";
		((ButtonBase)HSwingControl).UseVisualStyleBackColor = true;
		((Control)HSwingAuto).AutoSize = true;
		HSwingAuto.Checked = true;
		((Control)HSwingAuto).Location = new Point(5, 6);
		((Control)HSwingAuto).Name = "HSwingAuto";
		((Control)HSwingAuto).Size = new Size(51, 19);
		((Control)HSwingAuto).TabIndex = 0;
		HSwingAuto.TabStop = true;
		((Control)HSwingAuto).Text = "Auto";
		((ButtonBase)HSwingAuto).UseVisualStyleBackColor = true;
		((Control)label11).AutoSize = true;
		((Control)label11).Location = new Point(2, 42);
		((Control)label11).Name = "label11";
		((Control)label11).Size = new Size(57, 15);
		((Control)label11).TabIndex = 11;
		((Control)label11).Text = "H_Swing";
		((Control)panel2).Controls.Add((Control)(object)VSwingControl);
		((Control)panel2).Controls.Add((Control)(object)VSwingAuto);
		((Control)panel2).Location = new Point(60, 3);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(108, 27);
		((Control)panel2).TabIndex = 2;
		((Control)VSwingControl).AutoSize = true;
		((Control)VSwingControl).Location = new Point(58, 6);
		((Control)VSwingControl).Name = "VSwingControl";
		((Control)VSwingControl).Size = new Size(44, 19);
		((Control)VSwingControl).TabIndex = 1;
		((Control)VSwingControl).Text = "Set";
		((ButtonBase)VSwingControl).UseVisualStyleBackColor = true;
		((Control)VSwingAuto).AutoSize = true;
		VSwingAuto.Checked = true;
		((Control)VSwingAuto).Location = new Point(5, 6);
		((Control)VSwingAuto).Name = "VSwingAuto";
		((Control)VSwingAuto).Size = new Size(51, 19);
		((Control)VSwingAuto).TabIndex = 0;
		VSwingAuto.TabStop = true;
		((Control)VSwingAuto).Text = "Auto";
		((ButtonBase)VSwingAuto).UseVisualStyleBackColor = true;
		((Control)HSwingData).Location = new Point(178, 38);
		HSwingData.Maximum = new decimal(new int[4] { 250, 0, 0, 0 });
		((Control)HSwingData).Name = "HSwingData";
		((Control)HSwingData).Size = new Size(70, 21);
		((Control)HSwingData).TabIndex = 12;
		((UpDownBase)HSwingData).TextAlign = (HorizontalAlignment)2;
		HSwingData.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(2, 11);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(57, 15);
		((Control)label4).TabIndex = 5;
		((Control)label4).Text = "V_Swing";
		((Control)VSwingData).Location = new Point(178, 7);
		VSwingData.Maximum = new decimal(new int[4] { 250, 0, 0, 0 });
		((Control)VSwingData).Name = "VSwingData";
		((Control)VSwingData).Size = new Size(70, 21);
		((Control)VSwingData).TabIndex = 9;
		((UpDownBase)VSwingData).TextAlign = (HorizontalAlignment)2;
		VSwingData.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		((TextBoxBase)gradientTextBox5).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox5).Enabled = false;
		((Control)gradientTextBox5).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox5).ForeColor = Color.White;
		gradientTextBox5.GradientAngle = 0f;
		gradientTextBox5.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox5.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox5).Location = new Point(0, 74);
		((TextBoxBase)gradientTextBox5).Multiline = true;
		((Control)gradientTextBox5).Name = "gradientTextBox5";
		((Control)gradientTextBox5).Size = new Size(289, 28);
		((Control)gradientTextBox5).TabIndex = 198;
		((Control)gradientTextBox5).Text = "Swing";
		((Control)borderedPanel5).BackColor = Color.OldLace;
		borderedPanel5.BorderColor = Color.Black;
		borderedPanel5.BorderWidth = 1;
		((Control)borderedPanel5).Controls.Add((Control)(object)label3);
		((Control)borderedPanel5).Controls.Add((Control)(object)panel1);
		((Control)borderedPanel5).Controls.Add((Control)(object)IDUFanData);
		((Control)borderedPanel5).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel5).Location = new Point(0, 29);
		((Control)borderedPanel5).Name = "borderedPanel5";
		((Control)borderedPanel5).Size = new Size(289, 42);
		((Control)borderedPanel5).TabIndex = 197;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(9, 15);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(49, 15);
		((Control)label3).TabIndex = 0;
		((Control)label3).Text = "IDU Fan";
		((Control)panel1).Controls.Add((Control)(object)IDUFanControl);
		((Control)panel1).Controls.Add((Control)(object)IDUFanAuto);
		((Control)panel1).Location = new Point(60, 5);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(108, 29);
		((Control)panel1).TabIndex = 0;
		((Control)IDUFanControl).AutoSize = true;
		((Control)IDUFanControl).Location = new Point(58, 9);
		((Control)IDUFanControl).Name = "IDUFanControl";
		((Control)IDUFanControl).Size = new Size(44, 19);
		((Control)IDUFanControl).TabIndex = 1;
		((Control)IDUFanControl).Text = "Set";
		((ButtonBase)IDUFanControl).UseVisualStyleBackColor = true;
		((Control)IDUFanAuto).AutoSize = true;
		IDUFanAuto.Checked = true;
		((Control)IDUFanAuto).Location = new Point(5, 9);
		((Control)IDUFanAuto).Name = "IDUFanAuto";
		((Control)IDUFanAuto).Size = new Size(51, 19);
		((Control)IDUFanAuto).TabIndex = 0;
		IDUFanAuto.TabStop = true;
		((Control)IDUFanAuto).Text = "Auto";
		((ButtonBase)IDUFanAuto).UseVisualStyleBackColor = true;
		IDUFanData.Increment = new decimal(new int[4] { 10, 0, 0, 0 });
		((Control)IDUFanData).Location = new Point(178, 12);
		IDUFanData.Maximum = new decimal(new int[4] { 2500, 0, 0, 0 });
		((Control)IDUFanData).Name = "IDUFanData";
		((Control)IDUFanData).Size = new Size(70, 21);
		((Control)IDUFanData).TabIndex = 8;
		((UpDownBase)IDUFanData).TextAlign = (HorizontalAlignment)2;
		IDUFanData.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		((TextBoxBase)gradientTextBox4).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox4).Enabled = false;
		((Control)gradientTextBox4).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox4).ForeColor = Color.White;
		gradientTextBox4.GradientAngle = 0f;
		gradientTextBox4.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox4.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox4).Location = new Point(0, 1);
		((TextBoxBase)gradientTextBox4).Multiline = true;
		((Control)gradientTextBox4).Name = "gradientTextBox4";
		((Control)gradientTextBox4).Size = new Size(289, 28);
		((Control)gradientTextBox4).TabIndex = 195;
		((Control)gradientTextBox4).Text = "Fan Motor";
		((Control)borderedPanel9).BackColor = Color.OldLace;
		borderedPanel9.BorderColor = Color.Black;
		borderedPanel9.BorderWidth = 1;
		((Control)borderedPanel9).Controls.Add((Control)(object)PFCData);
		((Control)borderedPanel9).Controls.Add((Control)(object)panel12);
		((Control)borderedPanel9).Controls.Add((Control)(object)label13);
		((Control)borderedPanel9).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel9).Location = new Point(2, 282);
		((Control)borderedPanel9).Name = "borderedPanel9";
		((Control)borderedPanel9).Size = new Size(287, 40);
		((Control)borderedPanel9).TabIndex = 201;
		((ListControl)PFCData).FormattingEnabled = true;
		PFCData.Items.AddRange(new object[2] { "ON\t", "OFF" });
		((Control)PFCData).Location = new Point(193, 12);
		((Control)PFCData).Name = "PFCData";
		((Control)PFCData).Size = new Size(70, 23);
		((Control)PFCData).TabIndex = 31;
		((Control)PFCData).Text = "ON";
		((Control)panel12).Controls.Add((Control)(object)PFCControl);
		((Control)panel12).Controls.Add((Control)(object)PFCAuto);
		((Control)panel12).Location = new Point(77, 7);
		((Control)panel12).Name = "panel12";
		((Control)panel12).Size = new Size(108, 30);
		((Control)panel12).TabIndex = 18;
		((Control)PFCControl).AutoSize = true;
		((Control)PFCControl).Location = new Point(59, 9);
		((Control)PFCControl).Name = "PFCControl";
		((Control)PFCControl).Size = new Size(44, 19);
		((Control)PFCControl).TabIndex = 1;
		((Control)PFCControl).Text = "Set";
		((ButtonBase)PFCControl).UseVisualStyleBackColor = true;
		((Control)PFCAuto).AutoSize = true;
		PFCAuto.Checked = true;
		((Control)PFCAuto).Location = new Point(5, 9);
		((Control)PFCAuto).Name = "PFCAuto";
		((Control)PFCAuto).Size = new Size(51, 19);
		((Control)PFCAuto).TabIndex = 0;
		PFCAuto.TabStop = true;
		((Control)PFCAuto).Text = "Auto";
		((ButtonBase)PFCAuto).UseVisualStyleBackColor = true;
		((Control)label13).AutoSize = true;
		((Control)label13).Location = new Point(37, 15);
		((Control)label13).Name = "label13";
		((Control)label13).Size = new Size(29, 15);
		((Control)label13).TabIndex = 19;
		((Control)label13).Text = "PFC";
		((TextBoxBase)gradientTextBox11).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox11).Enabled = false;
		((Control)gradientTextBox11).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox11).ForeColor = Color.White;
		gradientTextBox11.GradientAngle = 0f;
		gradientTextBox11.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox11.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox11).Location = new Point(2, 254);
		((TextBoxBase)gradientTextBox11).Multiline = true;
		((Control)gradientTextBox11).Name = "gradientTextBox11";
		((Control)gradientTextBox11).Size = new Size(287, 28);
		((Control)gradientTextBox11).TabIndex = 203;
		((Control)gradientTextBox11).Text = "PFC";
		((Control)borderedPanel11).BackColor = Color.OldLace;
		borderedPanel11.BorderColor = Color.Black;
		borderedPanel11.BorderWidth = 1;
		((Control)borderedPanel11).Controls.Add((Control)(object)groupBox3);
		((Control)borderedPanel11).Controls.Add((Control)(object)panel8);
		((Control)borderedPanel11).Controls.Add((Control)(object)panel5);
		((Control)borderedPanel11).Controls.Add((Control)(object)TdTargetData);
		((Control)borderedPanel11).Controls.Add((Control)(object)label8);
		((Control)borderedPanel11).Controls.Add((Control)(object)label7);
		((Control)borderedPanel11).Controls.Add((Control)(object)EEVData);
		((Control)borderedPanel11).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel11).Location = new Point(0, 176);
		((Control)borderedPanel11).Name = "borderedPanel11";
		((Control)borderedPanel11).Size = new Size(289, 76);
		((Control)borderedPanel11).TabIndex = 200;
		((Control)groupBox3).Controls.Add((Control)(object)rB_Eev);
		((Control)groupBox3).Controls.Add((Control)(object)rB_TargetTd);
		((Control)groupBox3).Location = new Point(56, 6);
		((Control)groupBox3).Margin = new Padding(2);
		((Control)groupBox3).Name = "groupBox3";
		((Control)groupBox3).Padding = new Padding(2);
		((Control)groupBox3).Size = new Size(18, 66);
		((Control)groupBox3).TabIndex = 25;
		groupBox3.TabStop = false;
		((Control)rB_Eev).AutoSize = true;
		rB_Eev.Checked = true;
		((Control)rB_Eev).Location = new Point(4, 10);
		((Control)rB_Eev).Margin = new Padding(2);
		((Control)rB_Eev).Name = "rB_Eev";
		((Control)rB_Eev).Size = new Size(14, 13);
		((Control)rB_Eev).TabIndex = 0;
		rB_Eev.TabStop = true;
		((ButtonBase)rB_Eev).UseVisualStyleBackColor = true;
		((Control)rB_TargetTd).AutoSize = true;
		((Control)rB_TargetTd).Location = new Point(4, 44);
		((Control)rB_TargetTd).Margin = new Padding(2);
		((Control)rB_TargetTd).Name = "rB_TargetTd";
		((Control)rB_TargetTd).Size = new Size(14, 13);
		((Control)rB_TargetTd).TabIndex = 1;
		((ButtonBase)rB_TargetTd).UseVisualStyleBackColor = true;
		((Control)panel8).Controls.Add((Control)(object)TdTargetControl);
		((Control)panel8).Controls.Add((Control)(object)TdTargetAuto);
		((Control)panel8).Location = new Point(79, 39);
		((Control)panel8).Name = "panel8";
		((Control)panel8).Size = new Size(108, 30);
		((Control)panel8).TabIndex = 29;
		((Control)TdTargetControl).AutoSize = true;
		((Control)TdTargetControl).Location = new Point(60, 9);
		((Control)TdTargetControl).Name = "TdTargetControl";
		((Control)TdTargetControl).Size = new Size(44, 19);
		((Control)TdTargetControl).TabIndex = 1;
		((Control)TdTargetControl).Text = "Set";
		((ButtonBase)TdTargetControl).UseVisualStyleBackColor = true;
		((Control)TdTargetAuto).AutoSize = true;
		TdTargetAuto.Checked = true;
		((Control)TdTargetAuto).Location = new Point(5, 9);
		((Control)TdTargetAuto).Name = "TdTargetAuto";
		((Control)TdTargetAuto).Size = new Size(51, 19);
		((Control)TdTargetAuto).TabIndex = 0;
		TdTargetAuto.TabStop = true;
		((Control)TdTargetAuto).Text = "Auto";
		((ButtonBase)TdTargetAuto).UseVisualStyleBackColor = true;
		((Control)panel5).Controls.Add((Control)(object)EEVControl);
		((Control)panel5).Controls.Add((Control)(object)EEVAuto);
		((Control)panel5).Location = new Point(79, 6);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(108, 30);
		((Control)panel5).TabIndex = 2;
		((Control)EEVControl).AutoSize = true;
		((Control)EEVControl).Location = new Point(60, 9);
		((Control)EEVControl).Name = "EEVControl";
		((Control)EEVControl).Size = new Size(44, 19);
		((Control)EEVControl).TabIndex = 1;
		((Control)EEVControl).Text = "Set";
		((ButtonBase)EEVControl).UseVisualStyleBackColor = true;
		((Control)EEVAuto).AutoSize = true;
		EEVAuto.Checked = true;
		((Control)EEVAuto).Location = new Point(5, 9);
		((Control)EEVAuto).Name = "EEVAuto";
		((Control)EEVAuto).Size = new Size(51, 19);
		((Control)EEVAuto).TabIndex = 0;
		EEVAuto.TabStop = true;
		((Control)EEVAuto).Text = "Auto";
		((ButtonBase)EEVAuto).UseVisualStyleBackColor = true;
		TdTargetData.DecimalPlaces = 1;
		TdTargetData.Increment = new decimal(new int[4] { 5, 0, 0, 65536 });
		((Control)TdTargetData).Location = new Point(195, 44);
		TdTargetData.Maximum = new decimal(new int[4] { 120, 0, 0, 0 });
		((Control)TdTargetData).Name = "TdTargetData";
		((Control)TdTargetData).Size = new Size(70, 21);
		((Control)TdTargetData).TabIndex = 28;
		((UpDownBase)TdTargetData).TextAlign = (HorizontalAlignment)2;
		TdTargetData.Value = new decimal(new int[4] { 80, 0, 0, 0 });
		((Control)label8).AutoSize = true;
		((Control)label8).Location = new Point(1, 51);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(57, 15);
		((Control)label8).TabIndex = 25;
		((Control)label8).Text = "TargetTd";
		((Control)label7).AutoSize = true;
		((Control)label7).Location = new Point(14, 17);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(29, 15);
		((Control)label7).TabIndex = 18;
		((Control)label7).Text = "EEV";
		((Control)label7).Click += label7_Click;
		((Control)EEVData).Location = new Point(194, 11);
		EEVData.Maximum = new decimal(new int[4] { 500, 0, 0, 0 });
		((Control)EEVData).Name = "EEVData";
		((Control)EEVData).Size = new Size(70, 21);
		((Control)EEVData).TabIndex = 21;
		((UpDownBase)EEVData).TextAlign = (HorizontalAlignment)2;
		EEVData.Value = new decimal(new int[4] { 220, 0, 0, 0 });
		((TextBoxBase)gradientTextBox10).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox10).Enabled = false;
		((Control)gradientTextBox10).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox10).ForeColor = Color.White;
		gradientTextBox10.GradientAngle = 0f;
		gradientTextBox10.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox10.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox10).Location = new Point(2, 148);
		((TextBoxBase)gradientTextBox10).Multiline = true;
		((Control)gradientTextBox10).Name = "gradientTextBox10";
		((Control)gradientTextBox10).Size = new Size(287, 28);
		((Control)gradientTextBox10).TabIndex = 201;
		((Control)gradientTextBox10).Text = "EEV";
		((Control)borderedPanel10).BackColor = Color.OldLace;
		borderedPanel10.BorderColor = Color.Black;
		borderedPanel10.BorderWidth = 1;
		((Control)borderedPanel10).Controls.Add((Control)(object)ODUFanData);
		((Control)borderedPanel10).Controls.Add((Control)(object)panel4);
		((Control)borderedPanel10).Controls.Add((Control)(object)label6);
		((Control)borderedPanel10).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel10).Location = new Point(0, 100);
		((Control)borderedPanel10).Name = "borderedPanel10";
		((Control)borderedPanel10).Size = new Size(289, 44);
		((Control)borderedPanel10).TabIndex = 200;
		((Control)borderedPanel10).Paint += new PaintEventHandler(borderedPanel10_Paint);
		ODUFanData.Increment = new decimal(new int[4] { 10, 0, 0, 0 });
		((Control)ODUFanData).Location = new Point(194, 11);
		ODUFanData.Maximum = new decimal(new int[4] { 2500, 0, 0, 0 });
		((Control)ODUFanData).Name = "ODUFanData";
		((Control)ODUFanData).Size = new Size(70, 21);
		((Control)ODUFanData).TabIndex = 17;
		((UpDownBase)ODUFanData).TextAlign = (HorizontalAlignment)2;
		ODUFanData.Value = new decimal(new int[4] { 800, 0, 0, 0 });
		((Control)panel4).Controls.Add((Control)(object)ODUFanControl);
		((Control)panel4).Controls.Add((Control)(object)ODUFanAuto);
		((Control)panel4).Location = new Point(79, 6);
		((Control)panel4).Name = "panel4";
		((Control)panel4).Size = new Size(108, 30);
		((Control)panel4).TabIndex = 2;
		((Control)ODUFanControl).AutoSize = true;
		((Control)ODUFanControl).Location = new Point(59, 9);
		((Control)ODUFanControl).Name = "ODUFanControl";
		((Control)ODUFanControl).Size = new Size(44, 19);
		((Control)ODUFanControl).TabIndex = 1;
		((Control)ODUFanControl).Text = "Set";
		((ButtonBase)ODUFanControl).UseVisualStyleBackColor = true;
		((Control)ODUFanAuto).AutoSize = true;
		ODUFanAuto.Checked = true;
		((Control)ODUFanAuto).Location = new Point(5, 9);
		((Control)ODUFanAuto).Name = "ODUFanAuto";
		((Control)ODUFanAuto).Size = new Size(51, 19);
		((Control)ODUFanAuto).TabIndex = 0;
		ODUFanAuto.TabStop = true;
		((Control)ODUFanAuto).Text = "Auto";
		((ButtonBase)ODUFanAuto).UseVisualStyleBackColor = true;
		((Control)label6).AutoSize = true;
		((Control)label6).Location = new Point(18, 17);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(55, 15);
		((Control)label6).TabIndex = 14;
		((Control)label6).Text = "ODU Fan";
		((TextBoxBase)gradientTextBox9).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox9).Enabled = false;
		((Control)gradientTextBox9).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox9).ForeColor = Color.White;
		gradientTextBox9.GradientAngle = 0f;
		gradientTextBox9.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox9.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox9).Location = new Point(0, 72);
		((TextBoxBase)gradientTextBox9).Multiline = true;
		((Control)gradientTextBox9).Name = "gradientTextBox9";
		((Control)gradientTextBox9).Size = new Size(289, 28);
		((Control)gradientTextBox9).TabIndex = 199;
		((Control)gradientTextBox9).Text = "Fan Motor";
		((Control)borderedPanel8).BackColor = Color.OldLace;
		borderedPanel8.BorderColor = Color.Black;
		borderedPanel8.BorderWidth = 1;
		((Control)borderedPanel8).Controls.Add((Control)(object)panel3);
		((Control)borderedPanel8).Controls.Add((Control)(object)label5);
		((Control)borderedPanel8).Controls.Add((Control)(object)CompFreqData);
		((Control)borderedPanel8).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel8).Location = new Point(0, 26);
		((Control)borderedPanel8).Name = "borderedPanel8";
		((Control)borderedPanel8).Size = new Size(289, 43);
		((Control)borderedPanel8).TabIndex = 198;
		((Control)borderedPanel8).Paint += new PaintEventHandler(borderedPanel8_Paint);
		((Control)panel3).Controls.Add((Control)(object)CompFreqControl);
		((Control)panel3).Controls.Add((Control)(object)CompFreqAuto);
		((Control)panel3).Location = new Point(79, 10);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(108, 30);
		((Control)panel3).TabIndex = 2;
		((Control)CompFreqControl).AutoSize = true;
		((Control)CompFreqControl).Location = new Point(58, 9);
		((Control)CompFreqControl).Name = "CompFreqControl";
		((Control)CompFreqControl).Size = new Size(44, 19);
		((Control)CompFreqControl).TabIndex = 1;
		((Control)CompFreqControl).Text = "Set";
		((ButtonBase)CompFreqControl).UseVisualStyleBackColor = true;
		((Control)CompFreqAuto).AutoSize = true;
		CompFreqAuto.Checked = true;
		((Control)CompFreqAuto).Location = new Point(5, 9);
		((Control)CompFreqAuto).Name = "CompFreqAuto";
		((Control)CompFreqAuto).Size = new Size(51, 19);
		((Control)CompFreqAuto).TabIndex = 0;
		CompFreqAuto.TabStop = true;
		((Control)CompFreqAuto).Text = "Auto";
		((ButtonBase)CompFreqAuto).UseVisualStyleBackColor = true;
		((Control)label5).AutoSize = true;
		((Control)label5).Location = new Point(33, 15);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(40, 15);
		((Control)label5).TabIndex = 10;
		((Control)label5).Text = "Comp";
		((Control)label5).Click += label5_Click;
		((Control)CompFreqData).Location = new Point(194, 13);
		CompFreqData.Maximum = new decimal(new int[4] { 200, 0, 0, 0 });
		((Control)CompFreqData).Name = "CompFreqData";
		((Control)CompFreqData).Size = new Size(70, 21);
		((Control)CompFreqData).TabIndex = 13;
		((UpDownBase)CompFreqData).TextAlign = (HorizontalAlignment)2;
		CompFreqData.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		((TextBoxBase)gradientTextBox8).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox8).Enabled = false;
		((Control)gradientTextBox8).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox8).ForeColor = Color.White;
		gradientTextBox8.GradientAngle = 0f;
		gradientTextBox8.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox8.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox8).Location = new Point(1, 2);
		((TextBoxBase)gradientTextBox8).Multiline = true;
		((Control)gradientTextBox8).Name = "gradientTextBox8";
		((Control)gradientTextBox8).Size = new Size(288, 28);
		((Control)gradientTextBox8).TabIndex = 195;
		((Control)gradientTextBox8).Text = "Comp";
		((Control)borderedPanel13).BackColor = Color.OldLace;
		borderedPanel13.BorderColor = Color.Black;
		borderedPanel13.BorderWidth = 1;
		((Control)borderedPanel13).Controls.Add((Control)(object)label17);
		((Control)borderedPanel13).Controls.Add((Control)(object)panel15);
		((Control)borderedPanel13).Controls.Add((Control)(object)numericUpDown5);
		((Control)borderedPanel13).Controls.Add((Control)(object)label16);
		((Control)borderedPanel13).Controls.Add((Control)(object)panel14);
		((Control)borderedPanel13).Controls.Add((Control)(object)numericUpDown4);
		((Control)borderedPanel13).Controls.Add((Control)(object)label15);
		((Control)borderedPanel13).Controls.Add((Control)(object)panel13);
		((Control)borderedPanel13).Controls.Add((Control)(object)numericUpDown3);
		((Control)borderedPanel13).Controls.Add((Control)(object)label14);
		((Control)borderedPanel13).Controls.Add((Control)(object)panel11);
		((Control)borderedPanel13).Controls.Add((Control)(object)numericUpDown2);
		((Control)borderedPanel13).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel13).Location = new Point(2, 31);
		((Control)borderedPanel13).Name = "borderedPanel13";
		((Control)borderedPanel13).Size = new Size(289, 332);
		((Control)borderedPanel13).TabIndex = 199;
		((Control)label17).AutoSize = true;
		((Control)label17).Location = new Point(15, 121);
		((Control)label17).Name = "label17";
		((Control)label17).Size = new Size(41, 15);
		((Control)label17).TabIndex = 18;
		((Control)label17).Text = "User4";
		((Control)panel15).Controls.Add((Control)(object)radioButton16);
		((Control)panel15).Controls.Add((Control)(object)radioButton17);
		((Control)panel15).Location = new Point(66, 111);
		((Control)panel15).Name = "panel15";
		((Control)panel15).Size = new Size(108, 29);
		((Control)panel15).TabIndex = 19;
		((Control)radioButton16).AutoSize = true;
		((Control)radioButton16).Location = new Point(58, 9);
		((Control)radioButton16).Name = "radioButton16";
		((Control)radioButton16).Size = new Size(44, 19);
		((Control)radioButton16).TabIndex = 1;
		((Control)radioButton16).Text = "Set";
		((ButtonBase)radioButton16).UseVisualStyleBackColor = true;
		((Control)radioButton17).AutoSize = true;
		radioButton17.Checked = true;
		((Control)radioButton17).Location = new Point(5, 9);
		((Control)radioButton17).Name = "radioButton17";
		((Control)radioButton17).Size = new Size(51, 19);
		((Control)radioButton17).TabIndex = 0;
		radioButton17.TabStop = true;
		((Control)radioButton17).Text = "Auto";
		((ButtonBase)radioButton17).UseVisualStyleBackColor = true;
		((Control)numericUpDown5).Location = new Point(184, 118);
		numericUpDown5.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		((Control)numericUpDown5).Name = "numericUpDown5";
		((Control)numericUpDown5).Size = new Size(70, 21);
		((Control)numericUpDown5).TabIndex = 20;
		((UpDownBase)numericUpDown5).TextAlign = (HorizontalAlignment)2;
		numericUpDown5.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		((Control)label16).AutoSize = true;
		((Control)label16).Location = new Point(15, 86);
		((Control)label16).Name = "label16";
		((Control)label16).Size = new Size(41, 15);
		((Control)label16).TabIndex = 15;
		((Control)label16).Text = "User3";
		((Control)panel14).Controls.Add((Control)(object)radioButton12);
		((Control)panel14).Controls.Add((Control)(object)radioButton15);
		((Control)panel14).Location = new Point(66, 76);
		((Control)panel14).Name = "panel14";
		((Control)panel14).Size = new Size(108, 29);
		((Control)panel14).TabIndex = 16;
		((Control)radioButton12).AutoSize = true;
		((Control)radioButton12).Location = new Point(58, 9);
		((Control)radioButton12).Name = "radioButton12";
		((Control)radioButton12).Size = new Size(44, 19);
		((Control)radioButton12).TabIndex = 1;
		((Control)radioButton12).Text = "Set";
		((ButtonBase)radioButton12).UseVisualStyleBackColor = true;
		((Control)radioButton15).AutoSize = true;
		radioButton15.Checked = true;
		((Control)radioButton15).Location = new Point(5, 9);
		((Control)radioButton15).Name = "radioButton15";
		((Control)radioButton15).Size = new Size(51, 19);
		((Control)radioButton15).TabIndex = 0;
		radioButton15.TabStop = true;
		((Control)radioButton15).Text = "Auto";
		((ButtonBase)radioButton15).UseVisualStyleBackColor = true;
		((Control)numericUpDown4).Location = new Point(184, 83);
		numericUpDown4.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		((Control)numericUpDown4).Name = "numericUpDown4";
		((Control)numericUpDown4).Size = new Size(70, 21);
		((Control)numericUpDown4).TabIndex = 17;
		((UpDownBase)numericUpDown4).TextAlign = (HorizontalAlignment)2;
		numericUpDown4.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		((Control)label15).AutoSize = true;
		((Control)label15).Location = new Point(15, 51);
		((Control)label15).Name = "label15";
		((Control)label15).Size = new Size(41, 15);
		((Control)label15).TabIndex = 12;
		((Control)label15).Text = "User2";
		((Control)panel13).Controls.Add((Control)(object)radioButton4);
		((Control)panel13).Controls.Add((Control)(object)radioButton11);
		((Control)panel13).Location = new Point(66, 41);
		((Control)panel13).Name = "panel13";
		((Control)panel13).Size = new Size(108, 29);
		((Control)panel13).TabIndex = 13;
		((Control)radioButton4).AutoSize = true;
		((Control)radioButton4).Location = new Point(58, 9);
		((Control)radioButton4).Name = "radioButton4";
		((Control)radioButton4).Size = new Size(44, 19);
		((Control)radioButton4).TabIndex = 1;
		((Control)radioButton4).Text = "Set";
		((ButtonBase)radioButton4).UseVisualStyleBackColor = true;
		((Control)radioButton11).AutoSize = true;
		radioButton11.Checked = true;
		((Control)radioButton11).Location = new Point(5, 9);
		((Control)radioButton11).Name = "radioButton11";
		((Control)radioButton11).Size = new Size(51, 19);
		((Control)radioButton11).TabIndex = 0;
		radioButton11.TabStop = true;
		((Control)radioButton11).Text = "Auto";
		((ButtonBase)radioButton11).UseVisualStyleBackColor = true;
		((Control)numericUpDown3).Location = new Point(184, 48);
		numericUpDown3.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		((Control)numericUpDown3).Name = "numericUpDown3";
		((Control)numericUpDown3).Size = new Size(70, 21);
		((Control)numericUpDown3).TabIndex = 14;
		((UpDownBase)numericUpDown3).TextAlign = (HorizontalAlignment)2;
		numericUpDown3.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		((Control)label14).AutoSize = true;
		((Control)label14).Location = new Point(15, 16);
		((Control)label14).Name = "label14";
		((Control)label14).Size = new Size(41, 15);
		((Control)label14).TabIndex = 9;
		((Control)label14).Text = "User1";
		((Control)panel11).Controls.Add((Control)(object)radioButton1);
		((Control)panel11).Controls.Add((Control)(object)radioButton3);
		((Control)panel11).Location = new Point(66, 6);
		((Control)panel11).Name = "panel11";
		((Control)panel11).Size = new Size(108, 29);
		((Control)panel11).TabIndex = 10;
		((Control)radioButton1).AutoSize = true;
		((Control)radioButton1).Location = new Point(58, 9);
		((Control)radioButton1).Name = "radioButton1";
		((Control)radioButton1).Size = new Size(44, 19);
		((Control)radioButton1).TabIndex = 1;
		((Control)radioButton1).Text = "Set";
		((ButtonBase)radioButton1).UseVisualStyleBackColor = true;
		((Control)radioButton3).AutoSize = true;
		radioButton3.Checked = true;
		((Control)radioButton3).Location = new Point(5, 9);
		((Control)radioButton3).Name = "radioButton3";
		((Control)radioButton3).Size = new Size(51, 19);
		((Control)radioButton3).TabIndex = 0;
		radioButton3.TabStop = true;
		((Control)radioButton3).Text = "Auto";
		((ButtonBase)radioButton3).UseVisualStyleBackColor = true;
		((Control)numericUpDown2).Location = new Point(184, 13);
		numericUpDown2.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		((Control)numericUpDown2).Name = "numericUpDown2";
		((Control)numericUpDown2).Size = new Size(70, 21);
		((Control)numericUpDown2).TabIndex = 11;
		((UpDownBase)numericUpDown2).TextAlign = (HorizontalAlignment)2;
		numericUpDown2.Value = new decimal(new int[4] { 1000, 0, 0, 0 });
		((TextBoxBase)gradientTextBox13).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox13).Enabled = false;
		((Control)gradientTextBox13).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox13).ForeColor = Color.White;
		gradientTextBox13.GradientAngle = 0f;
		gradientTextBox13.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox13.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox13).Location = new Point(2, 3);
		((TextBoxBase)gradientTextBox13).Multiline = true;
		((Control)gradientTextBox13).Name = "gradientTextBox13";
		((Control)gradientTextBox13).Size = new Size(289, 28);
		((Control)gradientTextBox13).TabIndex = 197;
		((Control)gradientTextBox13).Text = "User";
		((Control)borderedPanel12).BackColor = Color.OldLace;
		borderedPanel12.BorderColor = Color.Black;
		borderedPanel12.BorderWidth = 1;
		((Control)borderedPanel12).Controls.Add((Control)(object)gradientTextBox12);
		((Control)borderedPanel12).Controls.Add((Control)(object)textBox_Time1);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime3_Reset);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime1_Start);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime3_Start);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime1_Reset);
		((Control)borderedPanel12).Controls.Add((Control)(object)textBox_Time3);
		((Control)borderedPanel12).Controls.Add((Control)(object)textBox_Time2);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime2_Reset);
		((Control)borderedPanel12).Controls.Add((Control)(object)bnTime2_Start);
		((Control)borderedPanel12).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel12).Location = new Point(3, 3);
		((Control)borderedPanel12).Name = "borderedPanel12";
		((Control)borderedPanel12).Size = new Size(286, 394);
		((Control)borderedPanel12).TabIndex = 201;
		((TextBoxBase)gradientTextBox12).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox12).Enabled = false;
		((Control)gradientTextBox12).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox12).ForeColor = Color.White;
		gradientTextBox12.GradientAngle = 0f;
		gradientTextBox12.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox12.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox12).Location = new Point(2, 1);
		((TextBoxBase)gradientTextBox12).Multiline = true;
		((Control)gradientTextBox12).Name = "gradientTextBox12";
		((Control)gradientTextBox12).Size = new Size(282, 28);
		((Control)gradientTextBox12).TabIndex = 196;
		((Control)gradientTextBox12).Text = "Timer";
		((Control)textBox_Time1).Font = new Font("宋体", 18f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)textBox_Time1).ForeColor = SystemColors.WindowText;
		((Control)textBox_Time1).Location = new Point(6, 35);
		((Control)textBox_Time1).Name = "textBox_Time1";
		((Control)textBox_Time1).Size = new Size(263, 35);
		((Control)textBox_Time1).TabIndex = 1;
		((Control)textBox_Time1).Text = "0：0：0";
		textBox_Time1.TextAlign = (HorizontalAlignment)2;
		((Control)bnTime3_Reset).Location = new Point(164, 275);
		((Control)bnTime3_Reset).Name = "bnTime3_Reset";
		((Control)bnTime3_Reset).Size = new Size(76, 32);
		((Control)bnTime3_Reset).TabIndex = 9;
		((Control)bnTime3_Reset).Text = "Reset";
		((ButtonBase)bnTime3_Reset).UseVisualStyleBackColor = true;
		((Control)bnTime3_Reset).Click += bnTime3_Reset_Click;
		((Control)bnTime1_Start).BackColor = Color.Transparent;
		((Control)bnTime1_Start).ForeColor = SystemColors.WindowText;
		((Control)bnTime1_Start).Location = new Point(34, 77);
		((Control)bnTime1_Start).Name = "bnTime1_Start";
		((Control)bnTime1_Start).Size = new Size(76, 31);
		((Control)bnTime1_Start).TabIndex = 2;
		((Control)bnTime1_Start).Text = "Start";
		((ButtonBase)bnTime1_Start).UseVisualStyleBackColor = false;
		((Control)bnTime1_Start).Click += button1_Click;
		((Control)bnTime3_Start).Location = new Point(34, 276);
		((Control)bnTime3_Start).Name = "bnTime3_Start";
		((Control)bnTime3_Start).Size = new Size(76, 31);
		((Control)bnTime3_Start).TabIndex = 8;
		((Control)bnTime3_Start).Text = "Start";
		((ButtonBase)bnTime3_Start).UseVisualStyleBackColor = true;
		((Control)bnTime3_Start).Click += bnTime3_Start_Click;
		((Control)bnTime1_Reset).Location = new Point(164, 77);
		((Control)bnTime1_Reset).Name = "bnTime1_Reset";
		((Control)bnTime1_Reset).Size = new Size(76, 32);
		((Control)bnTime1_Reset).TabIndex = 3;
		((Control)bnTime1_Reset).Text = "Reset";
		((ButtonBase)bnTime1_Reset).UseVisualStyleBackColor = true;
		((Control)bnTime1_Reset).Click += button_Reset_Click;
		((Control)textBox_Time3).Font = new Font("宋体", 18f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)textBox_Time3).Location = new Point(6, 224);
		((Control)textBox_Time3).Name = "textBox_Time3";
		((Control)textBox_Time3).Size = new Size(263, 35);
		((Control)textBox_Time3).TabIndex = 7;
		((Control)textBox_Time3).Text = "0：0：0";
		textBox_Time3.TextAlign = (HorizontalAlignment)2;
		((Control)textBox_Time2).Font = new Font("宋体", 18f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)textBox_Time2).Location = new Point(6, 130);
		((Control)textBox_Time2).Name = "textBox_Time2";
		((Control)textBox_Time2).Size = new Size(263, 35);
		((Control)textBox_Time2).TabIndex = 4;
		((Control)textBox_Time2).Text = "0：0：0";
		textBox_Time2.TextAlign = (HorizontalAlignment)2;
		((Control)bnTime2_Reset).Location = new Point(164, 171);
		((Control)bnTime2_Reset).Name = "bnTime2_Reset";
		((Control)bnTime2_Reset).Size = new Size(76, 32);
		((Control)bnTime2_Reset).TabIndex = 6;
		((Control)bnTime2_Reset).Text = "Reset";
		((ButtonBase)bnTime2_Reset).UseVisualStyleBackColor = true;
		((Control)bnTime2_Reset).Click += bnTime2_Reset_Click;
		((Control)bnTime2_Start).Location = new Point(34, 170);
		((Control)bnTime2_Start).Name = "bnTime2_Start";
		((Control)bnTime2_Start).Size = new Size(76, 31);
		((Control)bnTime2_Start).TabIndex = 5;
		((Control)bnTime2_Start).Text = "Start";
		((ButtonBase)bnTime2_Start).UseVisualStyleBackColor = true;
		((Control)bnTime2_Start).Click += bnTime2_Start_Click;
		((TextBoxBase)gradientTextBox6_TD).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox6_TD).Enabled = false;
		((Control)gradientTextBox6_TD).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox6_TD).ForeColor = Color.White;
		gradientTextBox6_TD.GradientAngle = 0f;
		gradientTextBox6_TD.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox6_TD.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox6_TD).Location = new Point(2, 3);
		((TextBoxBase)gradientTextBox6_TD).Multiline = true;
		((Control)gradientTextBox6_TD).Name = "gradientTextBox6_TD";
		((Control)gradientTextBox6_TD).Size = new Size(290, 28);
		((Control)gradientTextBox6_TD).TabIndex = 194;
		((Control)gradientTextBox6_TD).Text = "Comp";
		((Control)borderedPanel4_TD).BackColor = Color.OldLace;
		borderedPanel4_TD.BorderColor = Color.Black;
		borderedPanel4_TD.BorderWidth = 1;
		((Control)borderedPanel4_TD).Controls.Add((Control)(object)num_EEV_3Drive);
		((Control)borderedPanel4_TD).Controls.Add((Control)(object)label_EEV_TD);
		((Control)borderedPanel4_TD).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel4_TD).Location = new Point(2, 321);
		((Control)borderedPanel4_TD).Name = "borderedPanel4_TD";
		((Control)borderedPanel4_TD).Size = new Size(290, 38);
		((Control)borderedPanel4_TD).TabIndex = 197;
		((Control)num_EEV_3Drive).Location = new Point(71, 10);
		num_EEV_3Drive.Maximum = new decimal(new int[4] { 600, 0, 0, 0 });
		((Control)num_EEV_3Drive).Name = "num_EEV_3Drive";
		((Control)num_EEV_3Drive).Size = new Size(150, 21);
		((Control)num_EEV_3Drive).TabIndex = 22;
		((UpDownBase)num_EEV_3Drive).TextAlign = (HorizontalAlignment)2;
		((Control)label_EEV_TD).AutoSize = true;
		((Control)label_EEV_TD).Location = new Point(28, 13);
		((Control)label_EEV_TD).Name = "label_EEV_TD";
		((Control)label_EEV_TD).Size = new Size(29, 15);
		((Control)label_EEV_TD).TabIndex = 15;
		((Control)label_EEV_TD).Text = "EEV";
		((Control)borderedPanel1_TD).BackColor = Color.OldLace;
		borderedPanel1_TD.BorderColor = Color.Black;
		borderedPanel1_TD.BorderWidth = 1;
		((Control)borderedPanel1_TD).Controls.Add((Control)(object)num_Comp_3Drive);
		((Control)borderedPanel1_TD).Controls.Add((Control)(object)CB_Comp_3Drive);
		((Control)borderedPanel1_TD).Controls.Add((Control)(object)label_Freq_TD);
		((Control)borderedPanel1_TD).Controls.Add((Control)(object)label1_TD);
		((Control)borderedPanel1_TD).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel1_TD).Location = new Point(2, 31);
		((Control)borderedPanel1_TD).Name = "borderedPanel1_TD";
		((Control)borderedPanel1_TD).Size = new Size(290, 43);
		((Control)borderedPanel1_TD).TabIndex = 196;
		((Control)num_Comp_3Drive).BackColor = SystemColors.Window;
		((Control)num_Comp_3Drive).Location = new Point(146, 13);
		num_Comp_3Drive.Maximum = new decimal(new int[4] { 120, 0, 0, 0 });
		num_Comp_3Drive.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		((Control)num_Comp_3Drive).Name = "num_Comp_3Drive";
		((Control)num_Comp_3Drive).Size = new Size(72, 21);
		((Control)num_Comp_3Drive).TabIndex = 20;
		((UpDownBase)num_Comp_3Drive).TextAlign = (HorizontalAlignment)2;
		num_Comp_3Drive.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		((Control)CB_Comp_3Drive).AutoSize = true;
		((Control)CB_Comp_3Drive).Location = new Point(17, 14);
		((Control)CB_Comp_3Drive).Name = "CB_Comp_3Drive";
		((Control)CB_Comp_3Drive).Size = new Size(59, 19);
		((Control)CB_Comp_3Drive).TabIndex = 1;
		((Control)CB_Comp_3Drive).Text = "Comp";
		((ButtonBase)CB_Comp_3Drive).UseVisualStyleBackColor = true;
		((Control)label_Freq_TD).AutoSize = true;
		((Control)label_Freq_TD).Location = new Point(108, 16);
		((Control)label_Freq_TD).Name = "label_Freq_TD";
		((Control)label_Freq_TD).Size = new Size(32, 15);
		((Control)label_Freq_TD).TabIndex = 6;
		((Control)label_Freq_TD).Text = "Freq";
		((Control)label1_TD).AutoSize = true;
		((Control)label1_TD).Location = new Point(225, 16);
		((Control)label1_TD).Name = "label1_TD";
		((Control)label1_TD).Size = new Size(22, 15);
		((Control)label1_TD).TabIndex = 17;
		((Control)label1_TD).Text = "HZ";
		((TextBoxBase)gradientTextBox1_TD).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox1_TD).Enabled = false;
		((Control)gradientTextBox1_TD).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox1_TD).ForeColor = Color.White;
		gradientTextBox1_TD.GradientAngle = 0f;
		gradientTextBox1_TD.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox1_TD.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox1_TD).Location = new Point(2, 77);
		((TextBoxBase)gradientTextBox1_TD).Multiline = true;
		((Control)gradientTextBox1_TD).Name = "gradientTextBox1_TD";
		((Control)gradientTextBox1_TD).Size = new Size(290, 28);
		((Control)gradientTextBox1_TD).TabIndex = 197;
		((Control)gradientTextBox1_TD).Text = "Fan Motor";
		((TextBoxBase)gradientTextBox3_TD).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox3_TD).Enabled = false;
		((Control)gradientTextBox3_TD).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox3_TD).ForeColor = Color.White;
		gradientTextBox3_TD.GradientAngle = 0f;
		gradientTextBox3_TD.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox3_TD.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox3_TD).Location = new Point(2, 293);
		((TextBoxBase)gradientTextBox3_TD).Multiline = true;
		((Control)gradientTextBox3_TD).Name = "gradientTextBox3_TD";
		((Control)gradientTextBox3_TD).Size = new Size(287, 28);
		((Control)gradientTextBox3_TD).TabIndex = 199;
		((Control)gradientTextBox3_TD).Text = "Other";
		((Control)borderedPanel2_TD).BackColor = Color.OldLace;
		borderedPanel2_TD.BorderColor = Color.Black;
		borderedPanel2_TD.BorderWidth = 1;
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)CB_IDUFanDir_3Drive);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)label19);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)num_IDUFanSpeed_3Drive);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)label20);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)CB_IDUFan_3Drive);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)CB_ODUFanDir_3Drive);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)label_FanType_TD);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)num_ODUFanSpeed_3Drive);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)label_DCFan_TD);
		((Control)borderedPanel2_TD).Controls.Add((Control)(object)CB_ODUFan_3Drive);
		((Control)borderedPanel2_TD).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel2_TD).Location = new Point(2, 105);
		((Control)borderedPanel2_TD).Name = "borderedPanel2_TD";
		((Control)borderedPanel2_TD).Size = new Size(290, 88);
		((Control)borderedPanel2_TD).TabIndex = 197;
		((ListControl)CB_IDUFanDir_3Drive).FormattingEnabled = true;
		CB_IDUFanDir_3Drive.Items.AddRange(new object[2] { "Forward", "Reverse" });
		((Control)CB_IDUFanDir_3Drive).Location = new Point(210, 29);
		((Control)CB_IDUFanDir_3Drive).Name = "CB_IDUFanDir_3Drive";
		((Control)CB_IDUFanDir_3Drive).Size = new Size(75, 23);
		((Control)CB_IDUFanDir_3Drive).TabIndex = 25;
		((Control)CB_IDUFanDir_3Drive).Text = "Forward";
		((Control)label19).AutoSize = true;
		((Control)label19).Location = new Point(150, 33);
		((Control)label19).Name = "label19";
		((Control)label19).Size = new Size(58, 15);
		((Control)label19).TabIndex = 23;
		((Control)label19).Text = "Direction";
		((Control)num_IDUFanSpeed_3Drive).Location = new Point(210, 62);
		num_IDUFanSpeed_3Drive.Maximum = new decimal(new int[4] { 2500, 0, 0, 0 });
		((Control)num_IDUFanSpeed_3Drive).Name = "num_IDUFanSpeed_3Drive";
		((Control)num_IDUFanSpeed_3Drive).Size = new Size(75, 21);
		((Control)num_IDUFanSpeed_3Drive).TabIndex = 26;
		((UpDownBase)num_IDUFanSpeed_3Drive).TextAlign = (HorizontalAlignment)2;
		((Control)label20).AutoSize = true;
		((Control)label20).Location = new Point(150, 64);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(54, 15);
		((Control)label20).TabIndex = 24;
		((Control)label20).Text = "FAN rpm";
		((Control)CB_IDUFan_3Drive).AutoSize = true;
		((Control)CB_IDUFan_3Drive).Location = new Point(150, 10);
		((Control)CB_IDUFan_3Drive).Name = "CB_IDUFan_3Drive";
		((Control)CB_IDUFan_3Drive).Size = new Size(68, 19);
		((Control)CB_IDUFan_3Drive).TabIndex = 22;
		((Control)CB_IDUFan_3Drive).Text = "IDU Fan";
		((ButtonBase)CB_IDUFan_3Drive).UseVisualStyleBackColor = true;
		((ListControl)CB_ODUFanDir_3Drive).FormattingEnabled = true;
		CB_ODUFanDir_3Drive.Items.AddRange(new object[2] { "Forward", "Reverse" });
		((Control)CB_ODUFanDir_3Drive).Location = new Point(65, 29);
		((Control)CB_ODUFanDir_3Drive).Name = "CB_ODUFanDir_3Drive";
		((Control)CB_ODUFanDir_3Drive).Size = new Size(75, 23);
		((Control)CB_ODUFanDir_3Drive).TabIndex = 12;
		((Control)CB_ODUFanDir_3Drive).Text = "Forward";
		((Control)label_FanType_TD).AutoSize = true;
		((Control)label_FanType_TD).Location = new Point(5, 33);
		((Control)label_FanType_TD).Name = "label_FanType_TD";
		((Control)label_FanType_TD).Size = new Size(58, 15);
		((Control)label_FanType_TD).TabIndex = 9;
		((Control)label_FanType_TD).Text = "Direction";
		((Control)num_ODUFanSpeed_3Drive).Location = new Point(65, 62);
		num_ODUFanSpeed_3Drive.Maximum = new decimal(new int[4] { 2500, 0, 0, 0 });
		((Control)num_ODUFanSpeed_3Drive).Name = "num_ODUFanSpeed_3Drive";
		((Control)num_ODUFanSpeed_3Drive).Size = new Size(75, 21);
		((Control)num_ODUFanSpeed_3Drive).TabIndex = 21;
		((UpDownBase)num_ODUFanSpeed_3Drive).TextAlign = (HorizontalAlignment)2;
		((Control)label_DCFan_TD).AutoSize = true;
		((Control)label_DCFan_TD).Location = new Point(5, 64);
		((Control)label_DCFan_TD).Name = "label_DCFan_TD";
		((Control)label_DCFan_TD).Size = new Size(54, 15);
		((Control)label_DCFan_TD).TabIndex = 11;
		((Control)label_DCFan_TD).Text = "FAN rpm";
		((Control)CB_ODUFan_3Drive).AutoSize = true;
		((Control)CB_ODUFan_3Drive).Location = new Point(5, 10);
		((Control)CB_ODUFan_3Drive).Name = "CB_ODUFan_3Drive";
		((Control)CB_ODUFan_3Drive).Size = new Size(74, 19);
		((Control)CB_ODUFan_3Drive).TabIndex = 2;
		((Control)CB_ODUFan_3Drive).Text = "ODU Fan";
		((ButtonBase)CB_ODUFan_3Drive).UseVisualStyleBackColor = true;
		((Control)borderedPanel3_TD).BackColor = Color.OldLace;
		borderedPanel3_TD.BorderColor = Color.Black;
		borderedPanel3_TD.BorderWidth = 1;
		((Control)borderedPanel3_TD).Controls.Add((Control)(object)CB_CA_3Drive);
		((Control)borderedPanel3_TD).Controls.Add((Control)(object)CB_PFC_3Drive);
		((Control)borderedPanel3_TD).Controls.Add((Control)(object)CB_AuxHeat_3Drive);
		((Control)borderedPanel3_TD).Controls.Add((Control)(object)CB_EnInject_3Drive);
		((Control)borderedPanel3_TD).Controls.Add((Control)(object)CB_FWV_3Drive);
		((Control)borderedPanel3_TD).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel3_TD).Location = new Point(2, 224);
		((Control)borderedPanel3_TD).Name = "borderedPanel3_TD";
		((Control)borderedPanel3_TD).Size = new Size(290, 66);
		((Control)borderedPanel3_TD).TabIndex = 197;
		((Control)CB_CA_3Drive).AutoSize = true;
		((Control)CB_CA_3Drive).Location = new Point(85, 14);
		((Control)CB_CA_3Drive).Name = "CB_CA_3Drive";
		((Control)CB_CA_3Drive).Size = new Size(42, 19);
		((Control)CB_CA_3Drive).TabIndex = 24;
		((Control)CB_CA_3Drive).Text = "CA";
		((ButtonBase)CB_CA_3Drive).UseVisualStyleBackColor = true;
		((Control)CB_PFC_3Drive).AutoSize = true;
		((Control)CB_PFC_3Drive).Location = new Point(226, 14);
		((Control)CB_PFC_3Drive).Name = "CB_PFC_3Drive";
		((Control)CB_PFC_3Drive).Size = new Size(48, 19);
		((Control)CB_PFC_3Drive).TabIndex = 5;
		((Control)CB_PFC_3Drive).Text = "PFC";
		((ButtonBase)CB_PFC_3Drive).UseVisualStyleBackColor = true;
		((Control)CB_AuxHeat_3Drive).AutoSize = true;
		((Control)CB_AuxHeat_3Drive).Location = new Point(137, 14);
		((Control)CB_AuxHeat_3Drive).Name = "CB_AuxHeat_3Drive";
		((Control)CB_AuxHeat_3Drive).Size = new Size(79, 19);
		((Control)CB_AuxHeat_3Drive).TabIndex = 19;
		((Control)CB_AuxHeat_3Drive).Text = "Elec Heat";
		((ButtonBase)CB_AuxHeat_3Drive).UseVisualStyleBackColor = true;
		((Control)CB_EnInject_3Drive).AutoSize = true;
		CB_EnInject_3Drive.Checked = true;
		CB_EnInject_3Drive.CheckState = (CheckState)1;
		((Control)CB_EnInject_3Drive).Location = new Point(17, 39);
		((Control)CB_EnInject_3Drive).Name = "CB_EnInject_3Drive";
		((Control)CB_EnInject_3Drive).Size = new Size(163, 19);
		((Control)CB_EnInject_3Drive).TabIndex = 3;
		((Control)CB_EnInject_3Drive).Text = "Low Freq Compensation";
		((ButtonBase)CB_EnInject_3Drive).UseVisualStyleBackColor = true;
		((Control)CB_FWV_3Drive).AutoSize = true;
		((Control)CB_FWV_3Drive).Location = new Point(17, 14);
		((Control)CB_FWV_3Drive).Name = "CB_FWV_3Drive";
		((Control)CB_FWV_3Drive).Size = new Size(58, 19);
		((Control)CB_FWV_3Drive).TabIndex = 4;
		((Control)CB_FWV_3Drive).Text = "4Way";
		((ButtonBase)CB_FWV_3Drive).UseVisualStyleBackColor = true;
		((TextBoxBase)gradientTextBox2_TD).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox2_TD).Enabled = false;
		((Control)gradientTextBox2_TD).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox2_TD).ForeColor = Color.White;
		gradientTextBox2_TD.GradientAngle = 0f;
		gradientTextBox2_TD.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox2_TD.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox2_TD).Location = new Point(2, 196);
		((TextBoxBase)gradientTextBox2_TD).Multiline = true;
		((Control)gradientTextBox2_TD).Name = "gradientTextBox2_TD";
		((Control)gradientTextBox2_TD).Size = new Size(290, 28);
		((Control)gradientTextBox2_TD).TabIndex = 198;
		((Control)gradientTextBox2_TD).Text = "OnOffStatus";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(300, 431);
		((Control)this).Controls.Add((Control)(object)tabControl1);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Control)this).Name = "CtrlForm";
		((Control)this).Text = "CtrlForm";
		((Form)this).Load += CtrlForm_Load;
		((Control)tabControl1).ResumeLayout(false);
		((Control)tabPage1).ResumeLayout(false);
		((Control)tabPage1).PerformLayout();
		((Control)tabPage3).ResumeLayout(false);
		((Control)tabPage3).PerformLayout();
		((Control)tabPage4).ResumeLayout(false);
		((Control)tabPage4).PerformLayout();
		((Control)tabPage5).ResumeLayout(false);
		((Control)tabPage5).PerformLayout();
		((Control)tabPage2).ResumeLayout(false);
		((Control)tabThreeDriveTest).ResumeLayout(false);
		((Control)tabThreeDriveTest).PerformLayout();
		((Control)borderedPanel4).ResumeLayout(false);
		((Control)borderedPanel4).PerformLayout();
		((ISupportInitialize)num_EEV).EndInit();
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)borderedPanel1).PerformLayout();
		((ISupportInitialize)num_Comp).EndInit();
		((Control)borderedPanel2).ResumeLayout(false);
		((Control)borderedPanel2).PerformLayout();
		((ISupportInitialize)num_DcFanSpeed).EndInit();
		((Control)borderedPanel3).ResumeLayout(false);
		((Control)borderedPanel3).PerformLayout();
		((Control)borderedPanel7).ResumeLayout(false);
		((Control)borderedPanel7).PerformLayout();
		((ISupportInitialize)TsData).EndInit();
		((Control)panel6).ResumeLayout(false);
		((Control)panel6).PerformLayout();
		((Control)panel10).ResumeLayout(false);
		((Control)panel10).PerformLayout();
		((Control)panel7).ResumeLayout(false);
		((Control)panel7).PerformLayout();
		((Control)borderedPanel6).ResumeLayout(false);
		((Control)borderedPanel6).PerformLayout();
		((Control)panel16).ResumeLayout(false);
		((Control)panel16).PerformLayout();
		((ISupportInitialize)HMaxData).EndInit();
		((Control)panel9).ResumeLayout(false);
		((Control)panel9).PerformLayout();
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((ISupportInitialize)HSwingData).EndInit();
		((ISupportInitialize)VSwingData).EndInit();
		((Control)borderedPanel5).ResumeLayout(false);
		((Control)borderedPanel5).PerformLayout();
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((ISupportInitialize)IDUFanData).EndInit();
		((Control)borderedPanel9).ResumeLayout(false);
		((Control)borderedPanel9).PerformLayout();
		((Control)panel12).ResumeLayout(false);
		((Control)panel12).PerformLayout();
		((Control)borderedPanel11).ResumeLayout(false);
		((Control)borderedPanel11).PerformLayout();
		((Control)groupBox3).ResumeLayout(false);
		((Control)groupBox3).PerformLayout();
		((Control)panel8).ResumeLayout(false);
		((Control)panel8).PerformLayout();
		((Control)panel5).ResumeLayout(false);
		((Control)panel5).PerformLayout();
		((ISupportInitialize)TdTargetData).EndInit();
		((ISupportInitialize)EEVData).EndInit();
		((Control)borderedPanel10).ResumeLayout(false);
		((Control)borderedPanel10).PerformLayout();
		((ISupportInitialize)ODUFanData).EndInit();
		((Control)panel4).ResumeLayout(false);
		((Control)panel4).PerformLayout();
		((Control)borderedPanel8).ResumeLayout(false);
		((Control)borderedPanel8).PerformLayout();
		((Control)panel3).ResumeLayout(false);
		((Control)panel3).PerformLayout();
		((ISupportInitialize)CompFreqData).EndInit();
		((Control)borderedPanel13).ResumeLayout(false);
		((Control)borderedPanel13).PerformLayout();
		((Control)panel15).ResumeLayout(false);
		((Control)panel15).PerformLayout();
		((ISupportInitialize)numericUpDown5).EndInit();
		((Control)panel14).ResumeLayout(false);
		((Control)panel14).PerformLayout();
		((ISupportInitialize)numericUpDown4).EndInit();
		((Control)panel13).ResumeLayout(false);
		((Control)panel13).PerformLayout();
		((ISupportInitialize)numericUpDown3).EndInit();
		((Control)panel11).ResumeLayout(false);
		((Control)panel11).PerformLayout();
		((ISupportInitialize)numericUpDown2).EndInit();
		((Control)borderedPanel12).ResumeLayout(false);
		((Control)borderedPanel12).PerformLayout();
		((Control)borderedPanel4_TD).ResumeLayout(false);
		((Control)borderedPanel4_TD).PerformLayout();
		((ISupportInitialize)num_EEV_3Drive).EndInit();
		((Control)borderedPanel1_TD).ResumeLayout(false);
		((Control)borderedPanel1_TD).PerformLayout();
		((ISupportInitialize)num_Comp_3Drive).EndInit();
		((Control)borderedPanel2_TD).ResumeLayout(false);
		((Control)borderedPanel2_TD).PerformLayout();
		((ISupportInitialize)num_IDUFanSpeed_3Drive).EndInit();
		((ISupportInitialize)num_ODUFanSpeed_3Drive).EndInit();
		((Control)borderedPanel3_TD).ResumeLayout(false);
		((Control)borderedPanel3_TD).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
