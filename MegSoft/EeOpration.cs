using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MegSoft.Properties;
using YourNamespace;

namespace MegSoft;

public class EeOpration : Form
{
	private string MyExcelAll = "";

	public int BinFileLength;

	public EEUpdate ODUEEUpdate;

	private byte[] OduEeBuffer = new byte[2048];

	public byte[] IduEeBuffer = new byte[512];

	private Color color;

	private IContainer components;

	private GradientTextBox gradientTextBox8;

	private BorderedPanel borderedPanel1;

	private Label label1;

	private Button Bt_Loader;

	private TextBox tb_EeFilePath;

	private Button bt_Downloader;

	private Label label5;

	private ComboBox Cb_Type;

	private Label label4;

	private TextBox tb_CheckSum;

	private Label label3;

	private TextBox tb_EeChip;

	private Label label2;

	private OpenFileDialog openFileDialog1;

	public TextBox tb_Status;

	private GradientTextBox gradientTextBox1;

	private DataGridView dataGridView1;

	private DataGridViewTextBoxColumn No;

	private DataGridViewTextBoxColumn EE_Address;

	private DataGridViewTextBoxColumn Data_name;

	private DataGridViewTextBoxColumn Data_Value;

	private DataGridViewTextBoxColumn Remarks;

	private TextBox tb_OduInfo;

	private Label label6;

	private TextBox tb_IduInfo;

	private Label label7;

	public EeOpration()
	{
		InitializeComponent();
	}

	private void Bt_Loader_Click(object sender, EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((FileDialog)openFileDialog1).Filter = "bin文件(*.bin)|*.bin";
			if ((int)((CommonDialog)openFileDialog1).ShowDialog() != 1)
			{
				return;
			}
			MyExcelAll = ((FileDialog)openFileDialog1).FileName;
			((Control)tb_EeFilePath).Text = MyExcelAll;
			FileStream fileStream = new FileStream(MyExcelAll, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			try
			{
				int i = 0;
				int num = 0;
				BinFileLength = 0;
				BinFileLength = (int)binaryReader.BaseStream.Length;
				if (BinFileLength <= 256)
				{
					for (int j = 0; j < 512; j++)
					{
						IduEeBuffer[j] = 0;
					}
					for (; i < BinFileLength; i++)
					{
						IduEeBuffer[i] = binaryReader.ReadByte();
						num += IduEeBuffer[i];
					}
					if (BinFileLength == 256)
					{
						((Control)tb_EeChip).Text = "24C02";
					}
					else
					{
						((Control)tb_EeChip).Text = "Length error" + BinFileLength;
					}
					TextBox obj = tb_CheckSum;
					((Control)obj).Text = ((Control)obj).Text + "0x" + num.ToString("X4");
				}
				else
				{
					ODUEEUpdate = new EEUpdate(binaryReader.ReadBytes(BinFileLength), BinFileLength);
					((Control)tb_EeChip).Text = ODUEEUpdate.EEType;
					((Control)tb_CheckSum).Text = "0x" + ODUEEUpdate.EEChecksum.ToString("X4");
					if (!ODUEEUpdate.EECheckSuccess)
					{
						((Control)tb_Status).Text = "EE data page" + ODUEEUpdate.EECheckFailPageNum + " check fail";
					}
				}
				binaryReader.Close();
				fileStream.Close();
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void bt_Downloader_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		BaseMainWindow baseMainWindow = (BaseMainWindow)(object)((ContainerControl)this).ParentForm;
		if (((ListControl)Cb_Type).SelectedIndex == -1)
		{
			MessageBox.Show("Please select the update type");
		}
		else if (baseMainWindow.SerialPort1.IsOpen)
		{
			if (((ListControl)Cb_Type).SelectedIndex == 0)
			{
				((Control)tb_Status).Text = " ";
				byte[] array = new byte[5] { 170, 160, 0, 0, 0 };
				for (int i = 1; i < 3; i++)
				{
					array[3] += array[i];
				}
				int num = 255 - array[3] + 1;
				array[3] = (byte)num;
				array[4] = 85;
				baseMainWindow.SerialPort1.Write(array, 0, 5);
			}
			else if (!ODUEEUpdate.EECheckSuccess)
			{
				MessageBox.Show("Please check the EE file");
			}
			else
			{
				((Control)tb_Status).Text = " ";
				byte[] array2 = new byte[5] { 170, 176, 0, 0, 0 };
				for (int j = 1; j < 3; j++)
				{
					array2[3] += array2[j];
				}
				int num2 = 255 - array2[3] + 1;
				array2[3] = (byte)num2;
				array2[4] = 85;
				baseMainWindow.SerialPort1.Write(array2, 0, 5);
			}
		}
		else
		{
			MessageBox.Show("Plese open serial port!!!");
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
			color = (color = Color.FromArgb(12, 179, 241));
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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Expected O, but got Unknown
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Expected O, but got Unknown
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Expected O, but got Unknown
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Expected O, but got Unknown
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Expected O, but got Unknown
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Expected O, but got Unknown
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Expected O, but got Unknown
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Expected O, but got Unknown
		//IL_0eae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		openFileDialog1 = new OpenFileDialog();
		dataGridView1 = new DataGridView();
		No = new DataGridViewTextBoxColumn();
		EE_Address = new DataGridViewTextBoxColumn();
		Data_name = new DataGridViewTextBoxColumn();
		Data_Value = new DataGridViewTextBoxColumn();
		Remarks = new DataGridViewTextBoxColumn();
		gradientTextBox1 = new GradientTextBox();
		borderedPanel1 = new BorderedPanel();
		tb_Status = new TextBox();
		label5 = new Label();
		Cb_Type = new ComboBox();
		label4 = new Label();
		tb_CheckSum = new TextBox();
		label3 = new Label();
		tb_EeChip = new TextBox();
		label2 = new Label();
		bt_Downloader = new Button();
		Bt_Loader = new Button();
		tb_EeFilePath = new TextBox();
		label1 = new Label();
		gradientTextBox8 = new GradientTextBox();
		tb_IduInfo = new TextBox();
		label7 = new Label();
		tb_OduInfo = new TextBox();
		label6 = new Label();
		((ISupportInitialize)dataGridView1).BeginInit();
		((Control)borderedPanel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((FileDialog)openFileDialog1).FileName = "openFileDialog1";
		val.Alignment = (DataGridViewContentAlignment)32;
		dataGridView1.AlternatingRowsDefaultCellStyle = val;
		dataGridView1.BackgroundColor = Color.OldLace;
		val2.Alignment = (DataGridViewContentAlignment)32;
		val2.BackColor = SystemColors.ActiveCaption;
		val2.Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		dataGridView1.ColumnHeadersDefaultCellStyle = val2;
		dataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[5]
		{
			(DataGridViewColumn)No,
			(DataGridViewColumn)EE_Address,
			(DataGridViewColumn)Data_name,
			(DataGridViewColumn)Data_Value,
			(DataGridViewColumn)Remarks
		});
		((Control)dataGridView1).Location = new Point(1, 168);
		((Control)dataGridView1).Name = "dataGridView1";
		dataGridView1.RowTemplate.Height = 23;
		((Control)dataGridView1).Size = new Size(808, 404);
		((Control)dataGridView1).TabIndex = 199;
		val3.Alignment = (DataGridViewContentAlignment)32;
		((DataGridViewBand)No).DefaultCellStyle = val3;
		((DataGridViewColumn)No).FillWeight = 80f;
		((DataGridViewColumn)No).HeaderText = "No";
		((DataGridViewColumn)No).Name = "No";
		((DataGridViewColumn)No).Width = 60;
		((DataGridViewColumn)EE_Address).HeaderText = "EE Address";
		((DataGridViewColumn)EE_Address).Name = "EE_Address";
		((DataGridViewBand)EE_Address).ReadOnly = true;
		((DataGridViewColumn)EE_Address).Width = 180;
		((DataGridViewColumn)Data_name).HeaderText = "Data Name";
		((DataGridViewColumn)Data_name).Name = "Data_name";
		((DataGridViewBand)Data_name).ReadOnly = true;
		((DataGridViewColumn)Data_name).Width = 180;
		((DataGridViewColumn)Data_Value).HeaderText = "Data Value";
		((DataGridViewColumn)Data_Value).Name = "Data_Value";
		((DataGridViewBand)Data_Value).ReadOnly = true;
		((DataGridViewColumn)Data_Value).Width = 180;
		((DataGridViewColumn)Remarks).HeaderText = "Remarks";
		((DataGridViewColumn)Remarks).Name = "Remarks";
		((DataGridViewBand)Remarks).ReadOnly = true;
		((DataGridViewColumn)Remarks).Width = 150;
		((TextBoxBase)gradientTextBox1).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox1).Enabled = false;
		((Control)gradientTextBox1).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox1).ForeColor = Color.White;
		gradientTextBox1.GradientAngle = 0f;
		gradientTextBox1.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox1.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox1).Location = new Point(1, 141);
		((TextBoxBase)gradientTextBox1).Multiline = true;
		((Control)gradientTextBox1).Name = "gradientTextBox1";
		((Control)gradientTextBox1).Size = new Size(808, 24);
		((Control)gradientTextBox1).TabIndex = 198;
		((Control)gradientTextBox1).Text = "EE Information";
		((Control)borderedPanel1).BackColor = Color.OldLace;
		borderedPanel1.BorderColor = Color.Black;
		borderedPanel1.BorderWidth = 1;
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_OduInfo);
		((Control)borderedPanel1).Controls.Add((Control)(object)label6);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_IduInfo);
		((Control)borderedPanel1).Controls.Add((Control)(object)label7);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_Status);
		((Control)borderedPanel1).Controls.Add((Control)(object)label5);
		((Control)borderedPanel1).Controls.Add((Control)(object)Cb_Type);
		((Control)borderedPanel1).Controls.Add((Control)(object)label4);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_CheckSum);
		((Control)borderedPanel1).Controls.Add((Control)(object)label3);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_EeChip);
		((Control)borderedPanel1).Controls.Add((Control)(object)label2);
		((Control)borderedPanel1).Controls.Add((Control)(object)bt_Downloader);
		((Control)borderedPanel1).Controls.Add((Control)(object)Bt_Loader);
		((Control)borderedPanel1).Controls.Add((Control)(object)tb_EeFilePath);
		((Control)borderedPanel1).Controls.Add((Control)(object)label1);
		((Control)borderedPanel1).Font = new Font("Arial", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)borderedPanel1).Location = new Point(1, 26);
		((Control)borderedPanel1).Name = "borderedPanel1";
		((Control)borderedPanel1).Size = new Size(811, 113);
		((Control)borderedPanel1).TabIndex = 197;
		((Control)tb_Status).Location = new Point(544, 52);
		((Control)tb_Status).Name = "tb_Status";
		((Control)tb_Status).Size = new Size(174, 21);
		((Control)tb_Status).TabIndex = 11;
		tb_Status.TextAlign = (HorizontalAlignment)2;
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label5).Location = new Point(492, 54);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(52, 16);
		((Control)label5).TabIndex = 10;
		((Control)label5).Text = "Status";
		((ListControl)Cb_Type).FormattingEnabled = true;
		Cb_Type.ItemHeight = 15;
		Cb_Type.Items.AddRange(new object[2] { "IDU", "ODU" });
		((Control)Cb_Type).Location = new Point(389, 50);
		((Control)Cb_Type).Name = "Cb_Type";
		((Control)Cb_Type).Size = new Size(85, 23);
		((Control)Cb_Type).TabIndex = 9;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label4).Location = new Point(349, 54);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(40, 16);
		((Control)label4).TabIndex = 8;
		((Control)label4).Text = "Type";
		((Control)tb_CheckSum).Location = new Point(243, 52);
		((Control)tb_CheckSum).Name = "tb_CheckSum";
		((Control)tb_CheckSum).Size = new Size(98, 21);
		((Control)tb_CheckSum).TabIndex = 7;
		tb_CheckSum.TextAlign = (HorizontalAlignment)2;
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label3).Location = new Point(138, 54);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(104, 16);
		((Control)label3).TabIndex = 6;
		((Control)label3).Text = "EE CheckSum";
		label3.TextAlign = (ContentAlignment)2;
		((Control)tb_EeChip).Location = new Point(76, 52);
		((Control)tb_EeChip).Name = "tb_EeChip";
		((Control)tb_EeChip).Size = new Size(61, 21);
		((Control)tb_EeChip).TabIndex = 5;
		tb_EeChip.TextAlign = (HorizontalAlignment)2;
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label2).Location = new Point(10, 54);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(62, 16);
		((Control)label2).TabIndex = 4;
		((Control)label2).Text = "EE Chip";
		((Control)bt_Downloader).BackColor = SystemColors.ButtonHighlight;
		((Control)bt_Downloader).ForeColor = SystemColors.ControlText;
		((ButtonBase)bt_Downloader).Image = (Image)(object)Resources.下载;
		((ButtonBase)bt_Downloader).ImageAlign = (ContentAlignment)16;
		((Control)bt_Downloader).Location = new Point(724, 45);
		((Control)bt_Downloader).Name = "bt_Downloader";
		((Control)bt_Downloader).Size = new Size(81, 33);
		((Control)bt_Downloader).TabIndex = 3;
		((Control)bt_Downloader).Text = "Down";
		((ButtonBase)bt_Downloader).TextAlign = (ContentAlignment)64;
		((ButtonBase)bt_Downloader).UseVisualStyleBackColor = false;
		((Control)bt_Downloader).Click += bt_Downloader_Click;
		((Control)Bt_Loader).BackColor = SystemColors.ButtonHighlight;
		((Control)Bt_Loader).ForeColor = SystemColors.ControlText;
		((ButtonBase)Bt_Loader).Image = (Image)(object)Resources.加载;
		((ButtonBase)Bt_Loader).ImageAlign = (ContentAlignment)16;
		((Control)Bt_Loader).Location = new Point(724, 7);
		((Control)Bt_Loader).Name = "Bt_Loader";
		((Control)Bt_Loader).Size = new Size(81, 33);
		((Control)Bt_Loader).TabIndex = 2;
		((Control)Bt_Loader).Text = "Loader";
		((ButtonBase)Bt_Loader).TextAlign = (ContentAlignment)64;
		((ButtonBase)Bt_Loader).UseVisualStyleBackColor = false;
		((Control)Bt_Loader).Click += Bt_Loader_Click;
		((Control)tb_EeFilePath).Location = new Point(77, 9);
		((TextBoxBase)tb_EeFilePath).Multiline = true;
		((Control)tb_EeFilePath).Name = "tb_EeFilePath";
		((Control)tb_EeFilePath).Size = new Size(641, 30);
		((Control)tb_EeFilePath).TabIndex = 1;
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label1).Location = new Point(16, 16);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(56, 16);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "EE File";
		((TextBoxBase)gradientTextBox8).BorderStyle = (BorderStyle)0;
		((Control)gradientTextBox8).Enabled = false;
		((Control)gradientTextBox8).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)gradientTextBox8).ForeColor = Color.White;
		gradientTextBox8.GradientAngle = 0f;
		gradientTextBox8.GradientColor1 = Color.LightSeaGreen;
		gradientTextBox8.GradientColor2 = SystemColors.ButtonFace;
		((Control)gradientTextBox8).Location = new Point(-1, 0);
		((TextBoxBase)gradientTextBox8).Multiline = true;
		((Control)gradientTextBox8).Name = "gradientTextBox8";
		((Control)gradientTextBox8).Size = new Size(813, 28);
		((Control)gradientTextBox8).TabIndex = 194;
		((Control)gradientTextBox8).Text = "EE Download";
		((Control)tb_IduInfo).Location = new Point(76, 89);
		((Control)tb_IduInfo).Name = "tb_IduInfo";
		((Control)tb_IduInfo).Size = new Size(265, 21);
		((Control)tb_IduInfo).TabIndex = 13;
		tb_IduInfo.TextAlign = (HorizontalAlignment)2;
		((Control)label7).AutoSize = true;
		((Control)label7).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label7).Location = new Point(10, 91);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(63, 16);
		((Control)label7).TabIndex = 12;
		((Control)label7).Text = "IDU Info";
		((Control)tb_OduInfo).Location = new Point(453, 89);
		((Control)tb_OduInfo).Name = "tb_OduInfo";
		((Control)tb_OduInfo).Size = new Size(265, 21);
		((Control)tb_OduInfo).TabIndex = 15;
		tb_OduInfo.TextAlign = (HorizontalAlignment)2;
		((Control)label6).AutoSize = true;
		((Control)label6).Font = new Font("Arial", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)label6).Location = new Point(387, 91);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(68, 16);
		((Control)label6).TabIndex = 14;
		((Control)label6).Text = "Odu Info";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = Color.OldLace;
		((Form)this).ClientSize = new Size(814, 575);
		((Control)this).Controls.Add((Control)(object)dataGridView1);
		((Control)this).Controls.Add((Control)(object)gradientTextBox1);
		((Control)this).Controls.Add((Control)(object)borderedPanel1);
		((Control)this).Controls.Add((Control)(object)gradientTextBox8);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).Name = "EeOpration";
		((Control)this).Text = "EeOpration";
		((ISupportInitialize)dataGridView1).EndInit();
		((Control)borderedPanel1).ResumeLayout(false);
		((Control)borderedPanel1).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
