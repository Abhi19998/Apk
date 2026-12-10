using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using MegSoft.Properties;
using YourNamespace;

namespace MegSoft;

public class Expert : Form
{
	private SerialPort SComm;

	private Color color;

	private IContainer components;

	private GradientTextBox gradientTextBox8;

	private TextBox tb_WriteAdd;

	private TextBox tb_WriteData;

	private Label label1;

	private Label label2;

	private Button bt_Write;

	private GradientTextBox gradientTextBox1;

	private Label label3;

	private Label label4;

	private TextBox tb_ReadAdd1;

	private Label label5;

	private Label label6;

	private TextBox tb_ReadAdd2;

	private GradientTextBox gradientTextBox2;

	private BorderedPanel borderedPanel1;

	private BorderedPanel borderedPanel2;

	private BorderedPanel borderedPanel3;

	public DataGridView dataGridView1;

	private Button Bt_Reset;

	private Button Bt_CancelRead;

	public Button tb_ReadData;

	public TextBox tb_ReadAddr1;

	public TextBox tb_ReadAddr2;

	private TextBox textBox5;

	public TextBox textBox6;

	private Label label11;

	private Label label12;

	private Label label13;

	private Label label14;

	private TextBox textBox7;

	public TextBox textBox8;

	private TextBox textBox1;

	public TextBox textBox2;

	private Label label7;

	private Label label8;

	private Label label9;

	private Label label10;

	private TextBox textBox3;

	public TextBox textBox4;

	public Expert(SerialPort SerialComm)
	{
		InitializeComponent();
		SComm = SerialComm;
	}

	private void CheckDataLimits(DataGridView dataGridView)
	{
		for (int i = 1; i < dataGridView.Rows.Count; i++)
		{
			object value = dataGridView.Rows[i].Cells[1].Value;
			object value2 = dataGridView.Rows[i].Cells[2].Value;
			object value3 = dataGridView.Rows[i].Cells[3].Value;
			if (value != null && !(value is DBNull) && value2 != null && !(value2 is DBNull) && value3 != null && !(value3 is DBNull))
			{
				double num = Convert.ToDouble(value);
				double num2 = Convert.ToDouble(value2);
				double num3 = Convert.ToDouble(value3);
				dataGridView.Rows[i].Cells[3].Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
				dataGridView.Rows[i].Cells[3].Style.ForeColor = Color.Black;
				dataGridView.Rows[i].Cells[2].Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
				dataGridView.Rows[i].Cells[2].Style.ForeColor = Color.Black;
				dataGridView.Rows[i].Cells[1].Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
				dataGridView.Rows[i].Cells[1].Style.ForeColor = Color.Black;
				dataGridView.Rows[i].Cells[0].Style.BackColor = dataGridView.DefaultCellStyle.BackColor;
				dataGridView.Rows[i].Cells[0].Style.ForeColor = Color.Black;
				if (num < num2 || num > num3)
				{
					dataGridView.Rows[i].Cells[1].Style.BackColor = Color.Red;
					dataGridView.Rows[i].Cells[0].Style.BackColor = Color.Red;
					dataGridView.Rows[i].Cells[1].Style.ForeColor = Color.White;
					dataGridView.Rows[i].Cells[0].Style.ForeColor = Color.White;
					dataGridView.Rows[i].Cells[2].Style.BackColor = Color.Red;
					dataGridView.Rows[i].Cells[3].Style.BackColor = Color.Red;
					dataGridView.Rows[i].Cells[2].Style.ForeColor = Color.White;
					dataGridView.Rows[i].Cells[3].Style.ForeColor = Color.White;
				}
			}
		}
	}

	public void LoadData()
	{
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("名称", typeof(string));
		dataTable.Columns.Add("数据", typeof(object));
		dataTable.Columns.Add("下限", typeof(double));
		dataTable.Columns.Add("上限", typeof(double));
		dataTable.Rows.Add("外机项目", null, null, null);
		dataTable.Rows.Add("主循环时间", null, 1, 1000);
		dataTable.Rows.Add("EE重读次数", null, 0, 0);
		dataTable.Rows.Add("EE写次数", null, 0, 0);
		dataTable.Rows.Add("通讯重发次数", null, 0, 0);
		dataTable.Rows.Add("压机中断时间", null, 20, 110);
		dataTable.Rows.Add("PFC中断时间", null, 1, 10);
		dataTable.Rows.Add("风机中断时间", null, 0, 60);
		dataTable.Rows.Add("供电Relay", null, null, null);
		dataTable.Rows.Add("", null, null, null);
		dataTable.Rows.Add("内机项目", null, null, null);
		dataTable.Rows.Add("主循环时间", null, 1, 2000);
		dataTable.Rows.Add("EE读/写次数", null, 0, 10);
		dataGridView1.DataSource = dataTable;
		dataGridView1.Columns["名称"].Width = 125;
		((DataGridViewBand)dataGridView1.Columns["名称"]).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		dataGridView1.Columns["数据"].Width = 80;
		((DataGridViewBand)dataGridView1.Columns["数据"]).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		dataGridView1.Columns["下限"].Width = 80;
		((DataGridViewBand)dataGridView1.Columns["下限"]).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		dataGridView1.Columns["上限"].Width = 80;
		((DataGridViewBand)dataGridView1.Columns["上限"]).DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
		{
			DataGridViewRow val = item;
			((DataGridViewBand)val).DefaultCellStyle.Font = new Font("Arial", 9f);
			if (((DataGridViewBand)val).Index == 0)
			{
				((DataGridViewBand)val).DefaultCellStyle.BackColor = Color.LightCyan;
			}
			else if (((DataGridViewBand)val).Index == 1 || ((DataGridViewBand)val).Index == 2)
			{
				((DataGridViewBand)val).DefaultCellStyle.BackColor = Color.LightYellow;
			}
		}
	}

	public void DataGridView_Update(byte[] pInfo)
	{
		DataGridViewRow val = dataGridView1.Rows[1];
		val.Cells["名称"].Value = "主循环时间";
		val.Cells["数据"].Value = (pInfo[5] << 8) + pInfo[6];
		val = dataGridView1.Rows[2];
		val.Cells["名称"].Value = "EE重读次数";
		val.Cells["数据"].Value = pInfo[12];
		val = dataGridView1.Rows[3];
		val.Cells["名称"].Value = "EE写次数";
		val.Cells["数据"].Value = pInfo[13];
		val = dataGridView1.Rows[4];
		val.Cells["名称"].Value = "通讯重发次数";
		val.Cells["数据"].Value = pInfo[9];
		val = dataGridView1.Rows[5];
		val.Cells["名称"].Value = "压机中断时间";
		val.Cells["数据"].Value = pInfo[7];
		val = dataGridView1.Rows[6];
		val.Cells["名称"].Value = "PFC中断时间";
		val.Cells["数据"].Value = pInfo[8];
		val = dataGridView1.Rows[7];
		val.Cells["名称"].Value = "风机中断时间";
		val.Cells["数据"].Value = pInfo[11];
		val = dataGridView1.Rows[8];
		val.Cells["名称"].Value = "供电Relay";
		if ((pInfo[10] & 1) == 1)
		{
			val.Cells["数据"].Value = "ON";
			val.Cells["数据"].Style.BackColor = Color.Green;
			val.Cells["数据"].Style.ForeColor = Color.White;
		}
		else
		{
			val.Cells["数据"].Value = "OFF";
			val.Cells["数据"].Style.BackColor = Color.MistyRose;
			val.Cells["数据"].Style.ForeColor = Color.Black;
		}
		val = dataGridView1.Rows[11];
		val.Cells["名称"].Value = "主循环时间";
		val.Cells["数据"].Value = (pInfo[3] << 8) + pInfo[4];
		val = dataGridView1.Rows[12];
		val.Cells["名称"].Value = "EE读/写次数";
		val.Cells["数据"].Value = pInfo[2];
		CheckDataLimits(dataGridView1);
	}

	private void Bt_Reset_Click(object sender, EventArgs e)
	{
		byte[] array = new byte[5] { 170, 7, 0, 0, 0 };
		for (int i = 1; i < 3; i++)
		{
			array[3] += array[i];
		}
		int num = 255 - array[3] + 1;
		array[3] = (byte)num;
		array[4] = 85;
		SComm.Write(array, 0, 5);
	}

	private void bt_Write_Click(object sender, EventArgs e)
	{
		int num = Convert.ToInt32(((Control)tb_WriteAdd).Text, 16);
		int num2 = Convert.ToInt32(((Control)tb_WriteData).Text, 16);
		byte[] array = new byte[9]
		{
			170,
			35,
			4,
			(byte)((num >> 8) & 0xFF),
			(byte)(num & 0xFF),
			(byte)((num2 >> 8) & 0xFF),
			(byte)(num2 & 0xFF),
			0,
			0
		};
		for (int i = 1; i < 7; i++)
		{
			array[7] += array[i];
		}
		int num3 = 255 - array[7] + 1;
		array[7] = (byte)num3;
		array[8] = 85;
		SComm.Write(array, 0, 9);
	}

	private void tb_ReadData_Click(object sender, EventArgs e)
	{
		int num = Convert.ToInt32(((Control)tb_ReadAdd1).Text, 16);
		int num2 = Convert.ToInt32(((Control)tb_ReadAdd2).Text, 16);
		byte[] array = new byte[9]
		{
			170,
			37,
			4,
			(byte)((num >> 8) & 0xFF),
			(byte)(num & 0xFF),
			(byte)((num2 >> 8) & 0xFF),
			(byte)(num2 & 0xFF),
			0,
			0
		};
		for (int i = 1; i < 7; i++)
		{
			array[7] += array[i];
		}
		int num3 = 255 - array[7] + 1;
		array[7] = (byte)num3;
		array[8] = 85;
		SComm.Write(array, 0, 9);
		((Control)tb_ReadData).BackColor = Color.Red;
	}

	private void Bt_CancelRead_Click(object sender, EventArgs e)
	{
		int num = Convert.ToInt32(((Control)tb_ReadAdd1).Text, 16);
		int num2 = Convert.ToInt32(((Control)tb_ReadAdd2).Text, 16);
		byte[] array = new byte[9]
		{
			170,
			32,
			4,
			(byte)((num >> 8) & 0xFF),
			(byte)(num & 0xFF),
			(byte)((num2 >> 8) & 0xFF),
			(byte)(num2 & 0xFF),
			0,
			0
		};
		for (int i = 1; i < 7; i++)
		{
			array[7] += array[i];
		}
		int num3 = 255 - array[7] + 1;
		array[7] = (byte)num3;
		array[8] = 85;
		SComm.Write(array, 0, 9);
		((Control)tb_ReadData).BackColor = Color.White;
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
		gradientTextBox1.GradientColor1 = color;
		gradientTextBox2.GradientColor1 = color;
		borderedPanel1.BorderColor = color;
		borderedPanel2.BorderColor = color;
		borderedPanel3.BorderColor = color;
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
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
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Expected O, but got Unknown
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Expected O, but got Unknown
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Expected O, but got Unknown
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Expected O, but got Unknown
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Expected O, but got Unknown
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Expected O, but got Unknown
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0d: Expected O, but got Unknown
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Expected O, but got Unknown
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Expected O, but got Unknown
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Expected O, but got Unknown
		//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Expected O, but got Unknown
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd4: Expected O, but got Unknown
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Expected O, but got Unknown
		//IL_118b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1195: Expected O, but got Unknown
		//IL_1308: Unknown result type (might be due to invalid IL or missing references)
		//IL_1312: Expected O, but got Unknown
		//IL_138c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1396: Expected O, but got Unknown
		//IL_1414: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Expected O, but got Unknown
		//IL_149c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a6: Expected O, but got Unknown
		//IL_1676: Unknown result type (might be due to invalid IL or missing references)
		//IL_1680: Expected O, but got Unknown
		//IL_16fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1704: Expected O, but got Unknown
		//IL_1782: Unknown result type (might be due to invalid IL or missing references)
		//IL_178c: Expected O, but got Unknown
		//IL_180d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1817: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		borderedPanel3 = new BorderedPanel();
		Bt_Reset = new Button();
		dataGridView1 = new DataGridView();
		borderedPanel2 = new BorderedPanel();
		tb_ReadAdd1 = new TextBox();
		tb_ReadAddr1 = new TextBox();
		label4 = new Label();
		Bt_CancelRead = new Button();
		label3 = new Label();
		label5 = new Label();
		tb_ReadData = new Button();
		label6 = new Label();
		tb_ReadAdd2 = new TextBox();
		tb_ReadAddr2 = new TextBox();
		borderedPanel1 = new BorderedPanel();
		bt_Write = new Button();
		tb_WriteAdd = new TextBox();
		tb_WriteData = new TextBox();
		label1 = new Label();
		label2 = new Label();
		gradientTextBox2 = new GradientTextBox();
		gradientTextBox1 = new GradientTextBox();
		gradientTextBox8 = new GradientTextBox();
		textBox1 = new TextBox();
		textBox2 = new TextBox();
		label7 = new Label();
		label8 = new Label();
		label9 = new Label();
		label10 = new Label();
		textBox3 = new TextBox();
		textBox4 = new TextBox();
		textBox5 = new TextBox();
		textBox6 = new TextBox();
		label11 = new Label();
		label12 = new Label();
		label13 = new Label();
		label14 = new Label();
		textBox7 = new TextBox();
		textBox8 = new TextBox();
		((Control)borderedPanel3).SuspendLayout();
		((ISupportInitialize)dataGridView1).BeginInit();
		((Control)borderedPanel2).SuspendLayout();
		((Control)borderedPanel1).SuspendLayout();
		((Control)this).SuspendLayout();
		borderedPanel3.BorderColor = Color.Black;
		borderedPanel3.BorderWidth = 1;
		((Control)borderedPanel3).Controls.Add((Control)(object)Bt_Reset);
		((Control)borderedPanel3).Controls.Add((Control)(object)dataGridView1);
		((Control)borderedPanel3).Location = new Point(1, 316);
		((Control)borderedPanel3).Name = "borderedPanel3";
		((Control)borderedPanel3).Size = new Size(397, 280);
		((Control)borderedPanel3).TabIndex = 215;
		((Control)Bt_Reset).BackColor = Color.OldLace;
		((Control)Bt_Reset).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Reset).Image = (Image)(object)Resources.复位__2_;
		((ButtonBase)Bt_Reset).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Reset).Location = new Point(142, 244);
		((Control)Bt_Reset).Name = "Bt_Reset";
		((Control)Bt_Reset).Size = new Size(78, 32);
		((Control)Bt_Reset).TabIndex = 212;
		((Control)Bt_Reset).Text = "Reset";
		((ButtonBase)Bt_Reset).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Bt_Reset).UseVisualStyleBackColor = false;
		((Control)Bt_Reset).Click += Bt_Reset_Click;
		val.Alignment = (DataGridViewContentAlignment)32;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		dataGridView1.ColumnHeadersDefaultCellStyle = val;
		dataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		((Control)dataGridView1).Location = new Point(3, 0);
		((Control)dataGridView1).Name = "dataGridView1";
		dataGridView1.RowHeadersVisible = false;
		dataGridView1.RowTemplate.Height = 23;
		((Control)dataGridView1).Size = new Size(391, 238);
		((Control)dataGridView1).TabIndex = 0;
		((Control)borderedPanel2).BackColor = Color.OldLace;
		borderedPanel2.BorderColor = Color.Black;
		borderedPanel2.BorderWidth = 1;
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox5);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox6);
		((Control)borderedPanel2).Controls.Add((Control)(object)label11);
		((Control)borderedPanel2).Controls.Add((Control)(object)label12);
		((Control)borderedPanel2).Controls.Add((Control)(object)label13);
		((Control)borderedPanel2).Controls.Add((Control)(object)label14);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox7);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox8);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox1);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox2);
		((Control)borderedPanel2).Controls.Add((Control)(object)label7);
		((Control)borderedPanel2).Controls.Add((Control)(object)label8);
		((Control)borderedPanel2).Controls.Add((Control)(object)label9);
		((Control)borderedPanel2).Controls.Add((Control)(object)label10);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox3);
		((Control)borderedPanel2).Controls.Add((Control)(object)textBox4);
		((Control)borderedPanel2).Controls.Add((Control)(object)tb_ReadAdd1);
		((Control)borderedPanel2).Controls.Add((Control)(object)tb_ReadAddr1);
		((Control)borderedPanel2).Controls.Add((Control)(object)label4);
		((Control)borderedPanel2).Controls.Add((Control)(object)Bt_CancelRead);
		((Control)borderedPanel2).Controls.Add((Control)(object)label3);
		((Control)borderedPanel2).Controls.Add((Control)(object)label5);
		((Control)borderedPanel2).Controls.Add((Control)(object)tb_ReadData);
		((Control)borderedPanel2).Controls.Add((Control)(object)label6);
		((Control)borderedPanel2).Controls.Add((Control)(object)tb_ReadAdd2);
		((Control)borderedPanel2).Controls.Add((Control)(object)tb_ReadAddr2);
		((Control)borderedPanel2).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel2).Location = new Point(1, 109);
		((Control)borderedPanel2).Name = "borderedPanel2";
		((Control)borderedPanel2).Size = new Size(397, 172);
		((Control)borderedPanel2).TabIndex = 214;
		((Control)tb_ReadAdd1).Location = new Point(49, 8);
		((Control)tb_ReadAdd1).Name = "tb_ReadAdd1";
		((Control)tb_ReadAdd1).Size = new Size(74, 21);
		((Control)tb_ReadAdd1).TabIndex = 202;
		tb_ReadAdd1.TextAlign = (HorizontalAlignment)2;
		((Control)tb_ReadAddr1).Location = new Point(178, 8);
		((Control)tb_ReadAddr1).Name = "tb_ReadAddr1";
		((Control)tb_ReadAddr1).Size = new Size(74, 21);
		((Control)tb_ReadAddr1).TabIndex = 203;
		tb_ReadAddr1.TextAlign = (HorizontalAlignment)2;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(4, 11);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(45, 14);
		((Control)label4).TabIndex = 204;
		((Control)label4).Text = "地址1";
		((Control)Bt_CancelRead).BackColor = Color.OldLace;
		((Control)Bt_CancelRead).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_CancelRead).Image = (Image)(object)Resources.错误;
		((ButtonBase)Bt_CancelRead).ImageAlign = (ContentAlignment)16;
		((Control)Bt_CancelRead).Location = new Point(284, 87);
		((Control)Bt_CancelRead).Name = "Bt_CancelRead";
		((Control)Bt_CancelRead).Size = new Size(78, 32);
		((Control)Bt_CancelRead).TabIndex = 211;
		((Control)Bt_CancelRead).Text = "取消读";
		((ButtonBase)Bt_CancelRead).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Bt_CancelRead).UseVisualStyleBackColor = false;
		((Control)Bt_CancelRead).Click += Bt_CancelRead_Click;
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(131, 11);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(45, 14);
		((Control)label3).TabIndex = 205;
		((Control)label3).Text = "数据1";
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(131, 37);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(45, 14);
		((Control)label5).TabIndex = 210;
		((Control)label5).Text = "数据2";
		((Control)tb_ReadData).BackColor = Color.OldLace;
		((Control)tb_ReadData).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)tb_ReadData).Image = (Image)(object)Resources.对;
		((ButtonBase)tb_ReadData).ImageAlign = (ContentAlignment)16;
		((Control)tb_ReadData).Location = new Point(284, 48);
		((Control)tb_ReadData).Name = "tb_ReadData";
		((Control)tb_ReadData).Size = new Size(78, 32);
		((Control)tb_ReadData).TabIndex = 206;
		((Control)tb_ReadData).Text = " 读数据";
		((ButtonBase)tb_ReadData).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)tb_ReadData).UseVisualStyleBackColor = false;
		((Control)tb_ReadData).Click += tb_ReadData_Click;
		((Control)label6).AutoSize = true;
		((Control)label6).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label6).Location = new Point(4, 37);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(45, 14);
		((Control)label6).TabIndex = 209;
		((Control)label6).Text = "地址2";
		((Control)tb_ReadAdd2).Location = new Point(49, 34);
		((Control)tb_ReadAdd2).Name = "tb_ReadAdd2";
		((Control)tb_ReadAdd2).Size = new Size(74, 21);
		((Control)tb_ReadAdd2).TabIndex = 207;
		tb_ReadAdd2.TextAlign = (HorizontalAlignment)2;
		((Control)tb_ReadAddr2).Location = new Point(178, 34);
		((Control)tb_ReadAddr2).Name = "tb_ReadAddr2";
		((Control)tb_ReadAddr2).Size = new Size(74, 21);
		((Control)tb_ReadAddr2).TabIndex = 208;
		tb_ReadAddr2.TextAlign = (HorizontalAlignment)2;
		((Control)borderedPanel1).BackColor = Color.OldLace;
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 1;
		((Control)borderedPanel1).Controls.Add((Control)(object)bt_Write);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_WriteAdd);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_WriteData);
		((Control)borderedPanel1).Controls.Add((Control)(object)label1);
		((Control)borderedPanel1).Controls.Add((Control)(object)label2);
		((Control)borderedPanel1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel1).Location = new Point(1, 28);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(397, 48);
		((Control)borderedPanel1).TabIndex = 213;
		((Control)bt_Write).BackColor = Color.OldLace;
		((Control)bt_Write).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ButtonBase)bt_Write).Image = (Image)(object)Resources.对;
		((ButtonBase)bt_Write).ImageAlign = (ContentAlignment)16;
		((Control)bt_Write).Location = new Point(284, 8);
		((Control)bt_Write).Name = "bt_Write";
		((Control)bt_Write).Size = new Size(78, 32);
		((Control)bt_Write).TabIndex = 200;
		((Control)bt_Write).Text = " 写数据";
		((ButtonBase)bt_Write).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)bt_Write).UseVisualStyleBackColor = false;
		((Control)bt_Write).Click += bt_Write_Click;
		((Control)tb_WriteAdd).Location = new Point(49, 14);
		((Control)tb_WriteAdd).Name = "tb_WriteAdd";
		((Control)tb_WriteAdd).Size = new Size(74, 21);
		((Control)tb_WriteAdd).TabIndex = 196;
		tb_WriteAdd.TextAlign = (HorizontalAlignment)2;
		((Control)tb_WriteData).Location = new Point(178, 14);
		((Control)tb_WriteData).Name = "tb_WriteData";
		((Control)tb_WriteData).Size = new Size(74, 21);
		((Control)tb_WriteData).TabIndex = 197;
		tb_WriteData.TextAlign = (HorizontalAlignment)2;
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(12, 17);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(37, 14);
		((Control)label1).TabIndex = 198;
		((Control)label1).Text = "地址";
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(139, 17);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(37, 14);
		((Control)label2).TabIndex = 199;
		((Control)label2).Text = "数据";
		((TextBoxBase)gradientTextBox2).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox2).Enabled = false;
		((Control)gradientTextBox2).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox2).ForeColor = Color.White;
		gradientTextBox2.GradientAngle = 0f;
		gradientTextBox2.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox2.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox2).Location = new Point(0, 287);
		((TextBoxBase)gradientTextBox2).Multiline = true;
		((Control)gradientTextBox2).Name = "gradientTextBox2";
		((Control)gradientTextBox2).Size = new Size(401, 28);
		((Control)gradientTextBox2).TabIndex = 212;
		((Control)gradientTextBox2).Text = "整机项目";
		((TextBoxBase)gradientTextBox1).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox1).Enabled = false;
		((Control)gradientTextBox1).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox1).ForeColor = Color.White;
		gradientTextBox1.GradientAngle = 0f;
		gradientTextBox1.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox1.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox1).Location = new Point(0, 79);
		((TextBoxBase)gradientTextBox1).Multiline = true;
		((Control)gradientTextBox1).Name = "gradientTextBox1";
		((Control)gradientTextBox1).Size = new Size(401, 28);
		((Control)gradientTextBox1).TabIndex = 201;
		((Control)gradientTextBox1).Text = "读RAM";
		((TextBoxBase)gradientTextBox8).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox8).Enabled = false;
		((Control)gradientTextBox8).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox8).ForeColor = Color.White;
		gradientTextBox8.GradientAngle = 0f;
		gradientTextBox8.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox8.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox8).Location = new Point(0, 0);
		((TextBoxBase)gradientTextBox8).Multiline = true;
		((Control)gradientTextBox8).Name = "gradientTextBox8";
		((Control)gradientTextBox8).Size = new Size(401, 28);
		((Control)gradientTextBox8).TabIndex = 195;
		((Control)gradientTextBox8).Text = "写RAM";
		((Control)textBox1).Location = new Point(49, 60);
		((Control)textBox1).Name = "textBox1";
		((Control)textBox1).Size = new Size(74, 21);
		((Control)textBox1).TabIndex = 212;
		textBox1.TextAlign = (HorizontalAlignment)2;
		((Control)textBox2).Location = new Point(178, 60);
		((Control)textBox2).Name = "textBox2";
		((Control)textBox2).Size = new Size(74, 21);
		((Control)textBox2).TabIndex = 213;
		textBox2.TextAlign = (HorizontalAlignment)2;
		((Control)label7).AutoSize = true;
		((Control)label7).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(4, 63);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(45, 14);
		((Control)label7).TabIndex = 214;
		((Control)label7).Text = "地址3";
		((Control)label8).AutoSize = true;
		((Control)label8).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label8).Location = new Point(131, 63);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(45, 14);
		((Control)label8).TabIndex = 215;
		((Control)label8).Text = "数据3";
		((Control)label9).AutoSize = true;
		((Control)label9).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label9).Location = new Point(131, 90);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(45, 14);
		((Control)label9).TabIndex = 219;
		((Control)label9).Text = "数据4";
		((Control)label10).AutoSize = true;
		((Control)label10).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label10).Location = new Point(4, 90);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(45, 14);
		((Control)label10).TabIndex = 218;
		((Control)label10).Text = "地址4";
		((Control)textBox3).Location = new Point(49, 87);
		((Control)textBox3).Name = "textBox3";
		((Control)textBox3).Size = new Size(74, 21);
		((Control)textBox3).TabIndex = 216;
		textBox3.TextAlign = (HorizontalAlignment)2;
		((Control)textBox4).Location = new Point(178, 87);
		((Control)textBox4).Name = "textBox4";
		((Control)textBox4).Size = new Size(74, 21);
		((Control)textBox4).TabIndex = 217;
		textBox4.TextAlign = (HorizontalAlignment)2;
		((Control)textBox5).Location = new Point(49, 114);
		((Control)textBox5).Name = "textBox5";
		((Control)textBox5).Size = new Size(74, 21);
		((Control)textBox5).TabIndex = 220;
		textBox5.TextAlign = (HorizontalAlignment)2;
		((Control)textBox6).Location = new Point(178, 114);
		((Control)textBox6).Name = "textBox6";
		((Control)textBox6).Size = new Size(74, 21);
		((Control)textBox6).TabIndex = 221;
		textBox6.TextAlign = (HorizontalAlignment)2;
		((Control)label11).AutoSize = true;
		((Control)label11).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label11).Location = new Point(4, 117);
		((Control)label11).Name = "label11";
		((Control)label11).Size = new Size(45, 14);
		((Control)label11).TabIndex = 222;
		((Control)label11).Text = "地址5";
		((Control)label12).AutoSize = true;
		((Control)label12).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label12).Location = new Point(131, 117);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(45, 14);
		((Control)label12).TabIndex = 223;
		((Control)label12).Text = "数据5";
		((Control)label13).AutoSize = true;
		((Control)label13).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label13).Location = new Point(131, 144);
		((Control)label13).Name = "label13";
		((Control)label13).Size = new Size(45, 14);
		((Control)label13).TabIndex = 227;
		((Control)label13).Text = "数据6";
		((Control)label14).AutoSize = true;
		((Control)label14).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label14).Location = new Point(4, 144);
		((Control)label14).Name = "label14";
		((Control)label14).Size = new Size(45, 14);
		((Control)label14).TabIndex = 226;
		((Control)label14).Text = "地址6";
		((Control)textBox7).Location = new Point(49, 141);
		((Control)textBox7).Name = "textBox7";
		((Control)textBox7).Size = new Size(74, 21);
		((Control)textBox7).TabIndex = 224;
		textBox7.TextAlign = (HorizontalAlignment)2;
		((Control)textBox8).Location = new Point(178, 141);
		((Control)textBox8).Name = "textBox8";
		((Control)textBox8).Size = new Size(74, 21);
		((Control)textBox8).TabIndex = 225;
		textBox8.TextAlign = (HorizontalAlignment)2;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.OldLace;
		((Form)this).ClientSize = new Size(400, 600);
		((Control)this).Controls.Add((Control)(object)borderedPanel3);
		((Control)this).Controls.Add((Control)(object)borderedPanel2);
		((Control)this).Controls.Add((Control)(object)borderedPanel1);
		((Control)this).Controls.Add((Control)(object)gradientTextBox2);
		((Control)this).Controls.Add((Control)(object)gradientTextBox1);
		((Control)this).Controls.Add((Control)(object)gradientTextBox8);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Control)this).Name = "Expert";
		((Control)this).Text = "Expert";
		((Control)borderedPanel3).ResumeLayout(false);
		((ISupportInitialize)dataGridView1).EndInit();
		((Control)borderedPanel2).ResumeLayout(false);
		((Control)borderedPanel2).PerformLayout();
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)borderedPanel1).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
