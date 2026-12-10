using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using MegSoft.Properties;
using Microsoft.VisualBasic;

namespace MegSoft;

public class EEsetting : Form
{
	private delegate void MyDelegate(int value);

	private List<string> strList = new List<string>();

	private static string encryptKey = "mmeg";

	private string passwd;

	private string filePath = "C:\\ccs_base\\seting.bin";

	private List<DataGridView> dg = new List<DataGridView>();

	private DataGridView dd;

	private string[] strclass;

	private int SetValueRowIndex;

	private int dgSetValueRowIndex;

	private bool Visibleflag;

	public string user;

	public bool ExportBinFlag;

	public string ExportBinFilePath;

	public byte Nextdata;

	public string CompOrFanName;

	private SerialPort SComm;

	private bool read_currentvalue_err;

	private int pageindex;

	private List<string> str_pushdata = new List<string>();

	private string pd;

	private int BinFileLength;

	private byte[] OduEeBuffer = new byte[2052];

	private bool SelectSetingFlag;

	private IContainer components;

	private Panel panel1;

	private GroupBox groupBox1;

	private Button button_default;

	private Button button_updatepasswd;

	private TextBox textBox_passwd;

	private Label label2;

	private Button button_delet;

	private Button button_save;

	private Button button_add;

	private ProgressBar progressBar1;

	private Panel panel2;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private DataGridView dataGridView1;

	private TabPage tabPage2;

	private TabPage tabPage3;

	private TabPage tabPage4;

	private TabPage tabPage5;

	private TabPage tabPage6;

	private TabPage tabPage7;

	private TabPage tabPage8;

	private TabPage tabPage9;

	private TabPage tabPage10;

	private TabPage tabPage11;

	private DataGridView dataGridView2;

	private DataGridView dataGridView3;

	private DataGridView dataGridView4;

	private DataGridView dataGridView5;

	private DataGridView dataGridView6;

	private DataGridView dataGridView7;

	private DataGridView dataGridView8;

	private DataGridView dataGridView9;

	private DataGridView dataGridView10;

	private DataGridView dataGridView11;

	private Button button_usedefault;

	private Button button_allread;

	private Button button_ExportBin;

	private Button button_Allwrite;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;

	private DataGridViewButtonColumn dataGridViewButtonColumn1;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;

	private DataGridViewButtonColumn dataGridViewButtonColumn2;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn30;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn31;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn32;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn33;

	private DataGridViewButtonColumn dataGridViewButtonColumn3;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn34;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn35;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn36;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn37;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn38;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn39;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn40;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn41;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn42;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn43;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn44;

	private DataGridViewButtonColumn dataGridViewButtonColumn4;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn45;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn46;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn47;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn48;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn49;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn50;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn51;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn52;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn53;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn54;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn55;

	private DataGridViewButtonColumn dataGridViewButtonColumn5;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn56;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn57;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn58;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn59;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn60;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn61;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn62;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn63;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn64;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn65;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn66;

	private DataGridViewButtonColumn dataGridViewButtonColumn6;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn67;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn68;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn69;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn70;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn71;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn72;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn73;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn74;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn75;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn76;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn77;

	private DataGridViewButtonColumn dataGridViewButtonColumn7;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn78;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn79;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn80;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn81;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn82;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn83;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn84;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn85;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn86;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn87;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn88;

	private DataGridViewButtonColumn dataGridViewButtonColumn8;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn89;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn90;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn91;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn92;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn93;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn94;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn95;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn96;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn97;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn98;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn99;

	private DataGridViewButtonColumn dataGridViewButtonColumn9;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn100;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn101;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn102;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn103;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn104;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn105;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn106;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn107;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn108;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn109;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn110;

	private DataGridViewButtonColumn dataGridViewButtonColumn10;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn10;

	private DataGridViewTextBoxColumn Number;

	private DataGridViewTextBoxColumn Address;

	private DataGridViewTextBoxColumn Parameter;

	private DataGridViewTextBoxColumn SetValue;

	private DataGridViewTextBoxColumn CurrentValue;

	private DataGridViewTextBoxColumn Conversion;

	private DataGridViewTextBoxColumn Default;

	private DataGridViewTextBoxColumn MinValue;

	private DataGridViewTextBoxColumn MaxValue;

	private DataGridViewTextBoxColumn Unit;

	private DataGridViewTextBoxColumn Remarks;

	private DataGridViewButtonColumn Write;

	private DataGridViewCheckBoxColumn EnableUser;

	private DataGridViewComboBoxColumn Class;

	private Button button_ImportBin;

	private Button button_ImportDefault;

	private ComboBox comboBox1;

	private Label label1;

	public EEsetting(SerialPort SerialComm)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		SerachSetingBin();
		if (File.Exists(filePath))
		{
			((Control)comboBox1).Text = filePath;
		}
		if (comboBox1.Items.Count == 0)
		{
			MessageBox.Show("C:\\ccs_base\\seting.bin,The file does not exist!");
			((Component)this).Dispose();
			((Form)this).Close();
		}
		SComm = SerialComm;
	}

	private void SerachSetingBin()
	{
		string text = null;
		string[] files = Directory.GetFiles("C:\\ccs_base\\", "*.bin");
		foreach (string text2 in files)
		{
			string str = File.ReadAllText(text2, Encoding.Default);
			if (Decrypt(str).Split(new string[1] { "\r\n" }, StringSplitOptions.None)[0].Contains("PASSWORD"))
			{
				comboBox1.Items.Add((object)text2);
				((Control)comboBox1).Text = text2;
				filePath = text2;
				if (Settings.Default.EE_SerieStr == text2)
				{
					text = text2;
				}
			}
		}
		if (text != null)
		{
			((Control)comboBox1).Text = text;
			filePath = text;
		}
	}

	private string Encrypt(string str)
	{
		try
		{
			byte[] bytes = Encoding.Unicode.GetBytes(encryptKey);
			byte[] bytes2 = Encoding.Unicode.GetBytes(str);
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);
			cryptoStream.Write(bytes2, 0, bytes2.Length);
			cryptoStream.FlushFinalBlock();
			byte[] inArray = memoryStream.ToArray();
			cryptoStream.Close();
			memoryStream.Close();
			return Convert.ToBase64String(inArray);
		}
		catch
		{
			return str;
		}
	}

	private string Decrypt(string str)
	{
		try
		{
			byte[] bytes = Encoding.Unicode.GetBytes(encryptKey);
			byte[] array = Convert.FromBase64String(str);
			DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateDecryptor(bytes, bytes), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			byte[] bytes2 = memoryStream.ToArray();
			cryptoStream.Close();
			memoryStream.Close();
			return Encoding.Unicode.GetString(bytes2);
		}
		catch
		{
			return str;
		}
	}

	public void Set_progress(int value)
	{
		if (((Control)progressBar1).InvokeRequired)
		{
			MyDelegate myDelegate = Set_progress;
			((Control)this).Invoke((Delegate)myDelegate, new object[1] { value });
		}
		else
		{
			progressBar1.Value = value;
		}
	}

	public bool CRC_Check(int flag, byte[] byteData, ref byte[] cksum)
	{
		bool result = false;
		byte[] array = new byte[2];
		ushort num = ushort.MaxValue;
		for (int i = 0; i < byteData.Length - 2; i++)
		{
			num ^= Convert.ToUInt16(byteData[i]);
			for (int j = 0; j < 8; j++)
			{
				if ((num & 1) == 1)
				{
					num >>= 1;
					num ^= 0xA001;
				}
				else
				{
					num >>= 1;
				}
			}
		}
		array[1] = (byte)((num & 0xFF00) >> 8);
		array[0] = (byte)(num & 0xFF);
		if (flag == 1 && array[1] == byteData[^1] && array[0] == byteData[^2])
		{
			result = true;
		}
		cksum[0] = array[0];
		cksum[1] = array[1];
		return result;
	}

	private void dataGridView1_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		object value = Convert.ToInt32((string)e.CellValue1, 16);
		object value2 = Convert.ToInt32((string)e.CellValue2, 16);
		e.SortResult = ((Convert.ToDouble(value) - Convert.ToDouble(value2) > 0.0) ? 1 : ((Convert.ToDouble(value) - Convert.ToDouble(value2) < 0.0) ? (-1) : 0));
		((HandledEventArgs)(object)e).Handled = true;
	}

	public void hide_seting(bool value)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (!File.Exists(filePath))
		{
			MessageBox.Show("C:\\ccs_base\\seting.bin,The file does not exist!");
			((Component)this).Dispose();
			((Form)this).Close();
			return;
		}
		((Control)groupBox1).Visible = value;
		dg.Clear();
		foreach (TabPage tabPage in tabControl1.TabPages)
		{
			foreach (object item in (ArrangedElementCollection)((Control)tabPage).Controls)
			{
				DataGridView val = (DataGridView)((item is DataGridView) ? item : null);
				if (val != null)
				{
					dg.Add(val);
					for (int i = 0; i < ((BaseCollection)val.Columns).Count; i++)
					{
						((DataGridViewBand)val.Columns[i]).ReadOnly = !value;
					}
					((DataGridViewBand)val.Columns[4]).ReadOnly = true;
					((DataGridViewBand)val.Columns[3]).ReadOnly = false;
					((DataGridViewBand)val.Columns[0]).Visible = value;
					((DataGridViewBand)val.Columns[1]).Visible = value;
					((DataGridViewBand)val.Columns[5]).Visible = value;
					((DataGridViewBand)val.Columns[12]).Visible = false;
				}
			}
		}
		((DataGridViewBand)dataGridView1.Columns[12]).Visible = value;
		Visibleflag = value;
		if (!value)
		{
			((Control)tabPage1).Parent = null;
		}
		else
		{
			((Control)tabPage1).Parent = (Control)(object)tabControl1;
		}
	}

	public void set_setvalue()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			dataGridView1.Rows[SetValueRowIndex].Cells[3].Style.BackColor = Color.LightGreen;
			if (dd != null)
			{
				dd.Rows[dgSetValueRowIndex].Cells[3].Style.BackColor = Color.LightGreen;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	public void set_setvalue(ushort current_addr, byte data)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int num = 0;
			for (int i = 0; i < dataGridView1.RowCount; i++)
			{
				if (Convert.ToUInt16((string)dataGridView1.Rows[i].Cells[1].Value, 16) == current_addr)
				{
					num = i;
					break;
				}
			}
			DataGridViewCell val = dataGridView1.Rows[num].Cells[3];
			if (byte.TryParse(val.Value.ToString(), out var result))
			{
				if (result == data)
				{
					val.Style.BackColor = Color.LightGreen;
				}
				else
				{
					val.Style.BackColor = Color.Pink;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private double get_converdata(DataGridViewCell dc, ushort addr, int RowIndex, double data, bool flag, out bool Err)
	{
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		Err = false;
		if (dc.Value == null)
		{
			dc.Value = string.Empty;
		}
		string text = dc.Value.ToString();
		if (flag)
		{
			if (text[0] == ' ')
			{
				MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
			}
			else if (text[0] == '(')
			{
				int num2 = text.IndexOf(')');
				ushort result;
				if (text[1] == '*')
				{
					if (ushort.TryParse(text.Remove(0, 2).Remove(num2 - 2), out result))
					{
						num = data * (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[1] == '/')
				{
					if (ushort.TryParse(text.Remove(0, 2).Remove(num2 - 2), out result))
					{
						num = data / (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[1] == '+')
				{
					if (ushort.TryParse(text.Remove(0, 2).Remove(num2 - 2), out result))
					{
						num = data + (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[1] == '-')
				{
					if (ushort.TryParse(text.Remove(0, 2).Remove(num2 - 2), out result))
					{
						num = data - (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				if (text[num2 + 1] == '*')
				{
					if (ushort.TryParse(text.Remove(0, num2 + 2), out result))
					{
						num *= (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[num2 + 1] == '/')
				{
					if (ushort.TryParse(text.Remove(0, num2 + 2), out result))
					{
						num /= (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[num2 + 1] == '+')
				{
					if (ushort.TryParse(text.Remove(0, num2 + 2), out result))
					{
						num += (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
				else if (text[num2 + 1] == '-')
				{
					if (ushort.TryParse(text.Remove(0, num2 + 2), out result))
					{
						num -= (double)(int)result;
					}
					else
					{
						Err = true;
						MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
					}
				}
			}
			else if (text.Contains("*"))
			{
				if (ushort.TryParse(text.Split(new char[1] { '*' })[1], out var result2))
				{
					num = data * (double)(int)result2;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text.Contains("/"))
			{
				if (ushort.TryParse(text.Split(new char[1] { '/' })[1], out var result3))
				{
					if (result3 != 0)
					{
						num = data / (double)(int)result3;
					}
					else
					{
						Err = true;
						MessageBox.Show("0 can not be divisor");
					}
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text.Contains("+"))
			{
				if (ushort.TryParse(text.Split(new char[1] { '+' })[1], out var result4))
				{
					num = data + (double)(int)result4;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text.Contains("-"))
			{
				if (ushort.TryParse(text.Split(new char[1] { '-' })[1], out var result5))
				{
					num = data - (double)(int)result5;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text == string.Empty)
			{
				num = data;
			}
		}
		else if (text[0] == ' ')
		{
			MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
		}
		else if (text[0] == '(')
		{
			int num3 = text.IndexOf(')');
			ushort result6;
			if (text[num3 + 1] == '*')
			{
				if (ushort.TryParse(text.Remove(0, num3 + 2), out result6))
				{
					num = data / (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[num3 + 1] == '/')
			{
				if (ushort.TryParse(text.Remove(0, num3 + 2), out result6))
				{
					num = data * (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[num3 + 1] == '+')
			{
				if (ushort.TryParse(text.Remove(0, num3 + 2), out result6))
				{
					num = data - (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[num3 + 1] == '-')
			{
				if (ushort.TryParse(text.Remove(0, num3 + 2), out result6))
				{
					num = data + (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			if (text[1] == '*')
			{
				if (ushort.TryParse(text.Remove(0, 2).Remove(num3 - 2), out result6))
				{
					num /= (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[1] == '/')
			{
				if (ushort.TryParse(text.Remove(0, 2).Remove(num3 - 2), out result6))
				{
					num *= (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[1] == '+')
			{
				if (ushort.TryParse(text.Remove(0, 2).Remove(num3 - 2), out result6))
				{
					num -= (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
			else if (text[1] == '-')
			{
				if (ushort.TryParse(text.Remove(0, 2).Remove(num3 - 2), out result6))
				{
					num += (double)(int)result6;
				}
				else
				{
					Err = true;
					MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
				}
			}
		}
		else if (text.Contains("*"))
		{
			if (ushort.TryParse(text.Split(new char[1] { '*' })[1], out var result7))
			{
				if (result7 != 0)
				{
					num = data / (double)(int)result7;
				}
				else
				{
					Err = true;
					MessageBox.Show("0 can not be divisor");
				}
			}
			else
			{
				Err = true;
				MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
			}
		}
		else if (text.Contains("/"))
		{
			if (ushort.TryParse(text.Split(new char[1] { '/' })[1], out var result8))
			{
				num = data * (double)(int)result8;
			}
			else
			{
				Err = true;
				MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
			}
		}
		else if (text.Contains("+"))
		{
			if (ushort.TryParse(text.Split(new char[1] { '+' })[1], out var result9))
			{
				num = data - (double)(int)result9;
			}
			else
			{
				Err = true;
				MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
			}
		}
		else if (text.Contains("-"))
		{
			if (ushort.TryParse(text.Split(new char[1] { '-' })[1], out var result10))
			{
				num = data + (double)(int)result10;
			}
			else
			{
				Err = true;
				MessageBox.Show("0x" + addr.ToString("X") + " ,Please check whether the formula is correct, such as space");
			}
		}
		else if (text == string.Empty)
		{
			num = data;
		}
		return num;
	}

	public void set_currentvalue(ushort current_addr, byte data, bool value)
	{
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int num = 0;
		int index = 0;
		ushort num2 = 0;
		try
		{
			for (int i = 0; i < dataGridView1.RowCount; i++)
			{
				num2 = Convert.ToUInt16((string)dataGridView1.Rows[i].Cells[1].Value, 16);
				if (num2 == current_addr)
				{
					_ = 768;
					num = i;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				flag = false;
				DataGridViewCell val = dataGridView1.Rows[num].Cells[4];
				if (value)
				{
					flag = false;
					if (dataGridView1.Rows[num].Cells[5].Value.ToString().Contains("STR8"))
					{
						val.Value = CompOrFanName.Substring(0, 8);
					}
					else if (dataGridView1.Rows[num].Cells[5].Value.ToString().Contains("STR16"))
					{
						val.Value = CompOrFanName.Substring(0, 16);
					}
					else if (dataGridView1.Rows[num].Cells[5].Value.ToString().Contains("STR20"))
					{
						val.Value = CompOrFanName.Substring(0, 20);
					}
					else if (dataGridView1.Rows[num].Cells[5].Value.ToString().Contains("H16"))
					{
						val.Value = data * 256 + Nextdata;
					}
					else
					{
						val.Value = get_converdata(dataGridView1.Rows[num].Cells[5], num2, num, (int)data, flag: false, out read_currentvalue_err);
					}
					val.Style.BackColor = Color.LightGreen;
					if (read_currentvalue_err)
					{
						val.Value = null;
						val.Style.BackColor = Color.Pink;
					}
				}
				else
				{
					val.Value = null;
					val.Style.BackColor = Color.Pink;
				}
			}
			for (int j = 0; j < dg.Count; j++)
			{
				for (int k = 0; k < dg[j].RowCount; k++)
				{
					num2 = Convert.ToUInt16((string)dg[j].Rows[k].Cells[1].Value, 16);
					if (num2 == current_addr)
					{
						index = j;
						num = k;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			flag = false;
			DataGridViewCell val2 = dg[index].Rows[num].Cells[4];
			if (value)
			{
				flag = false;
				if (dg[index].Rows[num].Cells[5].Value.ToString().Contains("STR8"))
				{
					val2.Value = CompOrFanName.Substring(0, 8);
				}
				else if (dg[index].Rows[num].Cells[5].Value.ToString().Contains("STR16"))
				{
					val2.Value = CompOrFanName;
				}
				else if (dg[index].Rows[num].Cells[5].Value.ToString().Contains("H16"))
				{
					val2.Value = data * 256 + Nextdata;
				}
				else
				{
					val2.Value = get_converdata(dg[index].Rows[num].Cells[5], num2, num, (int)data, flag: false, out read_currentvalue_err);
				}
				val2.Style.BackColor = Color.LightGreen;
				if (read_currentvalue_err)
				{
					val2.Value = null;
					val2.Style.BackColor = Color.Pink;
				}
			}
			else
			{
				val2.Value = null;
				val2.Style.BackColor = Color.Pink;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	public string get_passwd()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		string result = null;
		try
		{
			string str = File.ReadAllText(filePath, Encoding.Default);
			if (!File.Exists(filePath))
			{
				MessageBox.Show(filePath + ",The file does not exist!");
				return null;
			}
			string[] array = Decrypt(str).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			if (array[0].Contains("PASSWORD"))
			{
				string[] array2 = array[0].Split(new char[1] { ':' });
				if (array2.Length == 2)
				{
					result = array2[1];
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
		return result;
	}

	private void read_seting()
	{
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Expected O, but got Unknown
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Expected O, but got Unknown
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected O, but got Unknown
		try
		{
			string str = File.ReadAllText(filePath, Encoding.Default);
			if (!File.Exists(filePath))
			{
				MessageBox.Show(filePath + ",The file does not exist!");
				((Component)this).Dispose();
				((Form)this).Close();
			}
			string[] array = Decrypt(str).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			string[] array2 = null;
			if (array[0].Contains("PASSWORD"))
			{
				string[] array3 = array[0].Split(new char[1] { ':' });
				if (array3.Length == 2)
				{
					passwd = array3[1];
					((Control)textBox_passwd).Text = passwd;
					if (array[^2].Contains("classname"))
					{
						string[] array4 = array[^2].Split(new char[1] { ':' });
						if (array4.Length >= 2)
						{
							strclass = array4[1].Split(new char[1] { '#' });
							((Control)tabPage1).Text = strclass[0];
							((Control)tabPage2).Text = strclass[1];
							((Control)tabPage3).Text = strclass[2];
							((Control)tabPage4).Text = strclass[3];
							((Control)tabPage5).Text = strclass[4];
							((Control)tabPage6).Text = strclass[5];
							((Control)tabPage7).Text = strclass[6];
							((Control)tabPage8).Text = strclass[7];
							((Control)tabPage9).Text = strclass[8];
							((Control)tabPage10).Text = strclass[9];
							((Control)tabPage11).Text = strclass[10];
							if (Visibleflag)
							{
								Class.Items.Clear();
								for (int i = 1; i < tabControl1.TabPages.Count; i++)
								{
									Class.Items.Add((object)((Control)tabControl1.TabPages[i]).Text);
								}
							}
							else
							{
								Class.Items.Clear();
								for (int j = 0; j < tabControl1.TabPages.Count; j++)
								{
									Class.Items.Add((object)((Control)tabControl1.TabPages[j]).Text);
								}
							}
						}
						array[^2] = null;
					}
					foreach (string item in from x in array.Skip(1)
						where !string.IsNullOrWhiteSpace(x)
						orderby Convert.ToUInt16(x.Split(new char[1] { '#' })[1], 16)
						select x)
					{
						array2 = item.Split(new char[1] { '#' });
						if (array2[8] == "备注")
						{
							array2[8] = "Remarks";
						}
						if (Visibleflag)
						{
							DataGridViewRow val = new DataGridViewRow();
							int num = dataGridView1.Rows.Add(val);
							dataGridView1.Rows[num].Cells[0].Value = array2[0];
							((DataGridViewCell)dataGridView1.Rows[num].HeaderCell).Value = array2[0];
							dataGridView1.Rows[num].Cells[1].Value = array2[1];
							dataGridView1.Rows[num].Cells[2].Value = array2[2];
							dataGridView1.Rows[num].Cells[5].Value = array2[3];
							dataGridView1.Rows[num].Cells[6].Value = array2[4];
							dataGridView1.Rows[num].Cells[7].Value = array2[5];
							dataGridView1.Rows[num].Cells[8].Value = array2[6];
							dataGridView1.Rows[num].Cells[9].Value = array2[7];
							dataGridView1.Rows[num].Cells[10].Value = array2[8];
							if (array2[9].ToUpper().Contains("TRUE"))
							{
								dataGridView1.Rows[num].Cells[12].Value = true;
							}
							else
							{
								dataGridView1.Rows[num].Cells[12].Value = false;
							}
							if (array2.Length <= 10)
							{
								continue;
							}
							for (int num2 = 0; num2 < Class.Items.Count; num2++)
							{
								if (!(Class.Items[num2].ToString().ToUpper() == array2[10].ToString().ToUpper().ToString()
									.ToUpper()))
								{
									continue;
								}
								dataGridView1.Rows[num].Cells[13].Value = Class.Items[num2].ToString();
								for (int num3 = 0; num3 < strclass.Length - 1; num3++)
								{
									if (strclass[num3].ToUpper() == array2[10].ToString().ToUpper())
									{
										DataGridViewRow val2 = new DataGridViewRow();
										int num4 = dg[num3].Rows.Add(val2);
										dg[num3].Rows[num4].Cells[0].Value = array2[0];
										dg[num3].Rows[num4].Cells[1].Value = array2[1];
										dg[num3].Rows[num4].Cells[2].Value = array2[2];
										dg[num3].Rows[num4].Cells[5].Value = array2[3];
										dg[num3].Rows[num4].Cells[6].Value = array2[4];
										dg[num3].Rows[num4].Cells[7].Value = array2[5];
										dg[num3].Rows[num4].Cells[8].Value = array2[6];
										dg[num3].Rows[num4].Cells[9].Value = array2[7];
										dg[num3].Rows[num4].Cells[10].Value = array2[8];
										break;
									}
								}
							}
						}
						else
						{
							if (!array2[9].ToUpper().Contains("TRUE"))
							{
								continue;
							}
							DataGridViewRow val3 = new DataGridViewRow();
							int num5 = dataGridView1.Rows.Add(val3);
							dataGridView1.Rows[num5].Cells[0].Value = array2[0];
							dataGridView1.Rows[num5].Cells[1].Value = array2[1];
							dataGridView1.Rows[num5].Cells[2].Value = array2[2];
							dataGridView1.Rows[num5].Cells[5].Value = array2[3];
							dataGridView1.Rows[num5].Cells[6].Value = array2[4];
							dataGridView1.Rows[num5].Cells[7].Value = array2[5];
							dataGridView1.Rows[num5].Cells[8].Value = array2[6];
							dataGridView1.Rows[num5].Cells[9].Value = array2[7];
							dataGridView1.Rows[num5].Cells[10].Value = array2[8];
							if (array2.Length <= 10)
							{
								continue;
							}
							for (int num6 = 0; num6 < Class.Items.Count; num6++)
							{
								if (!(Class.Items[num6].ToString().ToUpper() == array2[10].ToString().ToUpper().ToString()
									.ToUpper()))
								{
									continue;
								}
								dataGridView1.Rows[num5].Cells[13].Value = Class.Items[num6].ToString();
								for (int num7 = 0; num7 < strclass.Length - 1; num7++)
								{
									if (strclass[num7].ToUpper() == array2[10].ToString().ToUpper())
									{
										DataGridViewRow val4 = new DataGridViewRow();
										int num8 = dg[num7].Rows.Add(val4);
										dg[num7].Rows[num8].Cells[0].Value = array2[0];
										dg[num7].Rows[num8].Cells[1].Value = array2[1];
										dg[num7].Rows[num8].Cells[2].Value = array2[2];
										dg[num7].Rows[num8].Cells[5].Value = array2[3];
										dg[num7].Rows[num8].Cells[6].Value = array2[4];
										dg[num7].Rows[num8].Cells[7].Value = array2[5];
										dg[num7].Rows[num8].Cells[8].Value = array2[6];
										dg[num7].Rows[num8].Cells[9].Value = array2[7];
										dg[num7].Rows[num8].Cells[10].Value = array2[8];
										break;
									}
								}
							}
						}
					}
					if (dataGridView1.RowCount > 0)
					{
						dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;
					}
				}
				else
				{
					MessageBox.Show("Error02,密码不能带有：，请重新设置");
				}
			}
			else
			{
				MessageBox.Show("Error01,配置错误，无法解析配置");
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void button_add_Click(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		if (dataGridView1.RowCount > 0)
		{
			DataGridViewRow val = new DataGridViewRow();
			int num = dataGridView1.Rows.Add(val);
			int result = 0;
			int.TryParse((string)dataGridView1.Rows[num - 1].Cells[0].Value, out result);
			dataGridView1.Rows[num].Cells[0].Value = (result + 1).ToString();
			result = Convert.ToInt32(dataGridView1.Rows[num - 1].Cells[1].Value.ToString(), 16);
			dataGridView1.Rows[num].Cells[1].Value = "0x" + (result + 1).ToString("X");
			dataGridView1.Rows[num].Cells[2].Value = dataGridView1.Rows[num - 1].Cells[2].Value;
			dataGridView1.Rows[num].Cells[5].Value = dataGridView1.Rows[num - 1].Cells[5].Value;
			dataGridView1.Rows[num].Cells[6].Value = dataGridView1.Rows[num - 1].Cells[6].Value;
			dataGridView1.Rows[num].Cells[7].Value = dataGridView1.Rows[num - 1].Cells[7].Value;
			dataGridView1.Rows[num].Cells[8].Value = dataGridView1.Rows[num - 1].Cells[8].Value;
			dataGridView1.Rows[num].Cells[9].Value = dataGridView1.Rows[num - 1].Cells[9].Value;
			dataGridView1.Rows[num].Cells[10].Value = dataGridView1.Rows[num - 1].Cells[10].Value;
		}
		else
		{
			string[] array = "序号#EE地址#参数名称#公式+0#默认值#最小值#最大值#单位#备注".Split(new char[1] { '#' });
			if (array.Length > 10)
			{
				MessageBox.Show("当前填写数据大于9,只能填写9个数据,请检查是否有多余空格");
				return;
			}
			DataGridViewRow val2 = new DataGridViewRow();
			int num2 = dataGridView1.Rows.Add(val2);
			dataGridView1.Rows[num2].Cells[0].Value = array[0];
			dataGridView1.Rows[num2].Cells[1].Value = array[1];
			dataGridView1.Rows[num2].Cells[2].Value = array[2];
			dataGridView1.Rows[num2].Cells[5].Value = array[3];
			dataGridView1.Rows[num2].Cells[6].Value = array[4];
			dataGridView1.Rows[num2].Cells[7].Value = array[5];
			dataGridView1.Rows[num2].Cells[8].Value = array[6];
			dataGridView1.Rows[num2].Cells[9].Value = array[7];
			dataGridView1.Rows[num2].Cells[10].Value = array[8];
		}
		if (dataGridView1.RowCount > 0)
		{
			dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.Rows.Count - 1;
		}
	}

	private void save_setfile()
	{
		string text = null;
		string text2 = null;
		strList.Add("password:" + passwd);
		string text3 = null;
		for (int i = 0; i < dataGridView1.Rows.Count; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				text3 = text3 + dataGridView1.Rows[i].Cells[j].Value.ToString() + "#";
			}
			for (int k = 5; k < 11; k++)
			{
				text3 = text3 + dataGridView1.Rows[i].Cells[k].Value.ToString() + "#";
			}
			text3 = ((dataGridView1.Rows[i].Cells[12].Value == null) ? (text3 + " #") : (text3 + dataGridView1.Rows[i].Cells[12].Value.ToString() + "#"));
			if (dataGridView1.Rows[i].Cells[13].Value != null)
			{
				text3 += dataGridView1.Rows[i].Cells[13].Value.ToString();
			}
			strList.Add(text3);
			text3 = null;
		}
		text3 = "classname:";
		for (int l = 0; l < tabControl1.TabPages.Count; l++)
		{
			text3 = ((((Control)tabControl1.TabPages[l]).Text == null) ? (text3 + " #") : (text3 + ((Control)tabControl1.TabPages[l]).Text + "#"));
		}
		strList.Add(text3);
		for (int m = 0; m < strList.Count; m++)
		{
			text = ((m != 0) ? (text + strList[m] + "\r\n") : (text + strList[m].ToUpper() + "\r\n"));
		}
		text2 = Encrypt(text);
		strList.Clear();
		File.WriteAllText(filePath, text2);
		string str = File.ReadAllText(filePath, Encoding.Default);
		string[] array = Decrypt(str).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		for (int n = 0; n < array.Length; n++)
		{
		}
	}

	private void button_save_Click(object sender, EventArgs e)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		if (!Visibleflag)
		{
			return;
		}
		if (user.Contains("00000302") || user.Contains("00000913") || user.Contains("00000278") || user.Contains("00028389"))
		{
			if ((int)MessageBox.Show("恭喜你获得直存权限,需要保存吗？", "保存", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
			{
				save_setfile();
				MessageBox.Show("验证成功！已保存配置文件");
			}
		}
		else if ((int)MessageBox.Show("需要保存吗？(保存会发给主管进行审核，填写验证码后才会进行保存操作)", "保存", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
		{
			SendNetPush();
		}
	}

	private void button_delet_Click(object sender, EventArgs e)
	{
		int rowIndex = dataGridView1.SelectedCells[0].RowIndex;
		dataGridView1.Rows.RemoveAt(rowIndex);
	}

	private void button_updatepasswd_Click(object sender, EventArgs e)
	{
		passwd = ((Control)textBox_passwd).Text;
		button_save_Click(null, null);
	}

	private void button_default_Click(object sender, EventArgs e)
	{
		new Thread(read_default).Start();
	}

	private void read_default()
	{
		int num = 0;
		int num2 = 0;
		bool savefalg = false;
		((Control)this).Invoke((Delegate)(EventHandler)delegate
		{
			button_allread_Click(null, null);
		});
		do
		{
			Thread.Sleep(100);
			if (progressBar1.Value >= 100)
			{
				if (read_currentvalue_err)
				{
					break;
				}
				((Control)this).Invoke((Delegate)(EventHandler)delegate
				{
					//IL_010a: Unknown result type (might be due to invalid IL or missing references)
					for (int i = 0; i < dataGridView1.RowCount; i++)
					{
						dataGridView1.Rows[i].Cells[6].Value = dataGridView1.Rows[i].Cells[4].Value;
					}
					for (int j = 0; j < dg.Count; j++)
					{
						for (int k = 0; k < dg[j].RowCount; k++)
						{
							dg[j].Rows[k].Cells[6].Value = dg[j].Rows[k].Cells[4].Value;
						}
					}
					savefalg = true;
					MessageBox.Show("已经将当前值作为默认值");
					progressBar1.Value = 0;
				});
				break;
			}
			if (num2 != progressBar1.Value)
			{
				num = 0;
				num2 = progressBar1.Value;
			}
			num++;
		}
		while (num <= 1000);
		if (!read_currentvalue_err && savefalg)
		{
			savefalg = false;
			((Control)this).Invoke((Delegate)(EventHandler)delegate
			{
				button_save_Click(null, null);
			});
		}
	}

	private bool WriteEEdebug(DataGridView dv, int RowIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		DataGridViewCell val = dv.Rows[RowIndex].Cells[1];
		if (val.Value == null)
		{
			MessageBox.Show("EE address value not filled in");
			return true;
		}
		ushort num = Convert.ToUInt16((string)val.Value, 16);
		DataGridViewCell val2 = dv.Rows[RowIndex].Cells[3];
		DataGridViewCell val3 = dv.Rows[RowIndex].Cells[8];
		DataGridViewCell val4 = dv.Rows[RowIndex].Cells[7];
		if (dv.Rows[RowIndex].Cells[4].Value == val2.Value)
		{
			return true;
		}
		if (val2.Value == null)
		{
			return true;
		}
		if (!double.TryParse(val2.Value.ToString(), out var result))
		{
			MessageBox.Show("Please fill in the valid figures");
			return true;
		}
		if (!double.TryParse(val3.Value.ToString(), out var result2))
		{
			MessageBox.Show("Please fill in the valid figures");
			return true;
		}
		if (!double.TryParse(val4.Value.ToString(), out var result3))
		{
			MessageBox.Show("Please fill in the valid figures");
			return true;
		}
		if (result > result2)
		{
			MessageBox.Show("The maximum set range is exceeded");
			return true;
		}
		if (result < result3)
		{
			MessageBox.Show("Below the minimum set range");
			return true;
		}
		if (dv.Rows[RowIndex].Cells[5].Value.ToString().Contains("H16"))
		{
			byte b = (byte)(result / 256.0);
			byte[] array = new byte[10]
			{
				170,
				4,
				5,
				(byte)(num >> 8),
				(byte)(num & 0xFF),
				b,
				0,
				0,
				0,
				0
			};
			for (int i = 1; i < 8; i++)
			{
				array[8] += array[i];
			}
			array[8] = (byte)(~array[8] + 1);
			array[9] = 85;
			SComm.Write(array, 0, array.Length);
			Thread.Sleep(100);
			b = (byte)(result - (double)(b * 256));
			array = new byte[10]
			{
				170,
				4,
				5,
				(byte)(num + 1 >> 8),
				(byte)((num + 1) & 0xFF),
				b,
				0,
				0,
				0,
				0
			};
			for (int j = 1; j < 8; j++)
			{
				array[8] += array[j];
			}
			array[8] = (byte)(~array[8] + 1);
			array[9] = 85;
			SComm.Write(array, 0, array.Length);
		}
		else
		{
			bool Err = false;
			byte b2 = (byte)get_converdata(dv.Rows[RowIndex].Cells[5], num, RowIndex, result, flag: true, out Err);
			if (Err)
			{
				return true;
			}
			byte[] array2 = new byte[10]
			{
				170,
				4,
				5,
				(byte)(num >> 8),
				(byte)(num & 0xFF),
				b2,
				0,
				0,
				0,
				0
			};
			for (int k = 1; k < 8; k++)
			{
				array2[8] += array2[k];
			}
			array2[8] = (byte)(~array2[8] + 1);
			array2[9] = 85;
			SComm.Write(array2, 0, array2.Length);
		}
		dv.Rows[RowIndex].Cells[3].Style.BackColor = Color.Yellow;
		SetValueRowIndex = RowIndex;
		return false;
	}

	private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (e.ColumnIndex == 11)
			{
				WriteEEdebug(dataGridView1, e.RowIndex);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void button_allread_Click(object sender, EventArgs e)
	{
		byte[] array = new byte[9];
		_ = new byte[2];
		array[0] = 170;
		array[1] = 3;
		array[2] = 4;
		array[3] = 0;
		array[4] = 0;
		array[5] = 0;
		array[6] = 0;
		for (int i = 1; i < 7; i++)
		{
			array[7] += array[i];
		}
		array[7] = (byte)(~array[7] + 1);
		array[8] = 85;
		SComm.Write(array, 0, array.Length);
		for (int j = 0; j < dataGridView1.RowCount; j++)
		{
			dataGridView1.Rows[j].Cells[4].Style.BackColor = Color.Pink;
		}
		progressBar1.Value = 0;
	}

	private string ShowSaveFileDialog()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		string result = null;
		SaveFileDialog val = new SaveFileDialog();
		((FileDialog)val).Filter = "EE File（*.bin）|*.bin";
		((FileDialog)val).FilterIndex = 1;
		((FileDialog)val).RestoreDirectory = true;
		((FileDialog)val).SupportMultiDottedExtensions = false;
		((FileDialog)val).DefaultExt = "bin";
		((FileDialog)val).AddExtension = true;
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			result = ((FileDialog)val).FileName.ToString();
		}
		return result;
	}

	private void button_ExportBin_Click(object sender, EventArgs e)
	{
		if (!ExportBinFlag)
		{
			ExportBinFlag = true;
			string text = ShowSaveFileDialog();
			if (text != null)
			{
				ExportBinFilePath = text;
				button_allread_Click(null, null);
			}
			Console.WriteLine(text);
		}
	}

	private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 3 && e.RowIndex >= 0 && e.RowIndex < dataGridView1.RowCount)
		{
			dataGridView1.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Lavender;
		}
	}

	private void button_Allwrite_Click(object sender, EventArgs e)
	{
		new Thread(Allwrtie).Start();
	}

	private void Allwrtie()
	{
		bool Wrtieflag = true;
		int i = 0;
		int j = 0;
		int overtime = 0;
		if (Visibleflag)
		{
			dataGridView1.EndEdit();
			dataGridView1.ClearSelection();
			while (i < dataGridView1.RowCount)
			{
				DataGridViewCell obj = dataGridView1.Rows[i].Cells[3];
				if (Wrtieflag)
				{
					Wrtieflag = false;
					((Control)this).Invoke((Delegate)(EventHandler)delegate
					{
						if (WriteEEdebug(dataGridView1, i))
						{
							i++;
							overtime = 0;
							Wrtieflag = true;
						}
					});
				}
				Thread.Sleep(1);
				Console.WriteLine(obj.Style.BackColor.ToString());
				if (obj.Style.BackColor == Color.LightGreen)
				{
					overtime = 0;
					Wrtieflag = true;
					i++;
				}
				overtime++;
				if (overtime <= 1000)
				{
					Set_progress(i * 100 / dataGridView1.RowCount);
					continue;
				}
				break;
			}
			return;
		}
		for (j = 0; j < dg.Count; j++)
		{
			dg[j].EndEdit();
			dg[j].ClearSelection();
			i = 0;
			Wrtieflag = true;
			while (i < dg[j].RowCount)
			{
				DataGridViewCell obj2 = dg[j].Rows[i].Cells[3];
				if (Wrtieflag)
				{
					Wrtieflag = false;
					((Control)this).Invoke((Delegate)(EventHandler)delegate
					{
						dd = dg[j];
						dgSetValueRowIndex = i;
						if (WriteEEdebug(dg[j], i))
						{
							i++;
							overtime = 0;
							Wrtieflag = true;
						}
					});
				}
				Thread.Sleep(100);
				Console.WriteLine(obj2.Style.BackColor.ToString());
				if (obj2.Style.BackColor == Color.LightGreen)
				{
					overtime = 0;
					Wrtieflag = true;
					i++;
				}
				overtime++;
				if (overtime > 1000)
				{
					break;
				}
			}
		}
	}

	private void EEsetting_FormClosed(object sender, FormClosedEventArgs e)
	{
		button_save_Click(null, null);
	}

	private void EEsetting_Load(object sender, EventArgs e)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		dataGridView1.Rows.Clear();
		for (int i = 0; i < dg.Count; i++)
		{
			dg[i].Rows.Clear();
		}
		Class.Items.Clear();
		read_seting();
		for (int j = 1; j < tabControl1.TabPages.Count; j++)
		{
			Class.Items.Add((object)((Control)tabControl1.TabPages[j]).Text);
		}
		for (int k = 0; k < dg.Count; k++)
		{
			dg[k].Columns[2].AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
			dg[k].RowHeadersWidth = 55;
			((DataGridViewCell)dg[k].TopLeftHeaderCell).Value = "No.";
		}
		MessageBox.Show("Currently selecting EE series:" + filePath);
	}

	private void tabControl1_Selected(object sender, TabControlEventArgs e)
	{
		pageindex = e.TabPageIndex;
	}

	private void tabControl1_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		if (!Visibleflag)
		{
			return;
		}
		string text = ((Control)tabControl1.TabPages[pageindex]).Text;
		string text2 = Interaction.InputBox("修改分类名称", "修改名称", "", 100, 100);
		if (text2 == "")
		{
			return;
		}
		((Control)tabControl1.TabPages[pageindex]).Text = text2;
		Class.Items[pageindex] = text2;
		for (int i = 0; i < dataGridView1.Rows.Count; i++)
		{
			if (dataGridView1.Rows[i].Cells[13].Value != null && dataGridView1.Rows[i].Cells[13].Value.ToString() == text)
			{
				dataGridView1.Rows[i].Cells[13].Value = text2;
			}
		}
	}

	private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			dd = (DataGridView)sender;
			if (e.ColumnIndex != 11)
			{
				return;
			}
			Console.WriteLine(dd.Rows[e.RowIndex].Cells[1].Value.ToString());
			for (int i = 0; i < dataGridView1.RowCount; i++)
			{
				if (dataGridView1.Rows[i].Cells[1].Value == dd.Rows[e.RowIndex].Cells[1].Value)
				{
					dgSetValueRowIndex = e.RowIndex;
					dataGridView1.Rows[i].Cells[3].Value = dd.Rows[e.RowIndex].Cells[3].Value;
					WriteEEdebug(dataGridView1, i);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void button_usedefault_Click(object sender, EventArgs e)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dataGridView1.RowCount; i++)
		{
			dataGridView1.Rows[i].Cells[3].Value = dataGridView1.Rows[i].Cells[6].Value;
		}
		for (int j = 0; j < dg.Count; j++)
		{
			for (int k = 0; k < dg[j].RowCount; k++)
			{
				dg[j].Rows[k].Cells[3].Value = dg[j].Rows[k].Cells[6].Value;
			}
		}
		MessageBox.Show("You have used the default value as the setting value");
	}

	public string HttpPost(string url, string data)
	{
		try
		{
			HttpWebRequest obj = (HttpWebRequest)WebRequest.Create(url);
			obj.Method = "POST";
			obj.ContentType = "application/json;charset=UTF-8";
			byte[] bytes = Encoding.UTF8.GetBytes(data);
			obj.ContentLength = bytes.Length;
			Stream requestStream = obj.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			requestStream.Close();
			HttpWebResponse obj2 = (HttpWebResponse)obj.GetResponse();
			Stream responseStream = obj2.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			obj2.Close();
			return result;
		}
		catch (Exception)
		{
			return "";
		}
	}

	private string RandomNum(int Digit)
	{
		ArrayList arrayList = new ArrayList();
		Random random = new Random();
		string text = null;
		int num = Digit;
		while (num > 0)
		{
			int num2 = random.Next(0, 9);
			if (!arrayList.Contains(num2))
			{
				arrayList.Add(num2);
				num--;
			}
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			text += arrayList[i].ToString();
		}
		return text;
	}

	private void SendNetPush()
	{
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		string url = "http://www.pushplus.plus/send/";
		string item = "\"token\":\"998c6dc743b5459d8ea2c9bebe96d419\",";
		string item2 = "\"content\":\"|  NO  | EEaddress  |Parameter name|Convers|Default|Min|Max|Unit|Remarks|\n |  ----  | ----  | ----  | ----  | ----  | ----  | ----  | ----  | ----  |\n ";
		string text = DateTime.Now.ToString("G");
		string item3 = "##### 申请人：" + user.ToUpper() + " 日期：" + text + "\n";
		string text2 = user.ToUpper();
		string item4 = "\"title\":\"" + text2 + "\",";
		string text3 = (pd = RandomNum(6));
		Console.WriteLine(text3);
		string item5 = "##### 核发通过密码:" + text3 + "（确认无误后，将密码发给申请人进行下一步操作）\",";
		string item6 = "\"template\":\"markdown\"";
		string text4 = null;
		string item7 = "\"topic\":\"MesDebugEE\",";
		string text5 = null;
		str_pushdata.Clear();
		str_pushdata.Add("{");
		str_pushdata.Add(item);
		str_pushdata.Add(item4);
		str_pushdata.Add(item2);
		for (int i = 0; i < dataGridView1.Rows.Count; i++)
		{
			if (dataGridView1.Rows[i].Cells[12].Value == null)
			{
				str_pushdata.Add("有新增一行配置，但未勾选,该条不会开放给客户\n");
			}
			else if (dataGridView1.Rows[i].Cells[12].Value.ToString().ToUpper() == "TRUE")
			{
				string text6 = dataGridView1.Rows[i].Cells[0].Value.ToString();
				string text7 = dataGridView1.Rows[i].Cells[1].Value.ToString();
				string text8 = dataGridView1.Rows[i].Cells[2].Value.ToString();
				string text9 = dataGridView1.Rows[i].Cells[5].Value.ToString();
				string text10 = dataGridView1.Rows[i].Cells[6].Value.ToString();
				string text11 = dataGridView1.Rows[i].Cells[7].Value.ToString();
				string text12 = dataGridView1.Rows[i].Cells[8].Value.ToString();
				string text13 = dataGridView1.Rows[i].Cells[9].Value.ToString();
				string text14 = dataGridView1.Rows[i].Cells[10].Value.ToString();
				text5 = "|" + text6 + "|" + text7 + "|" + text8 + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "|" + text13 + "|" + text14 + "|\n";
				str_pushdata.Add(text5);
			}
		}
		str_pushdata.Add(item3);
		str_pushdata.Add(item5);
		str_pushdata.Add(item7);
		str_pushdata.Add(item6);
		str_pushdata.Add("}");
		for (int j = 0; j < str_pushdata.Count; j++)
		{
			text4 += str_pushdata[j];
		}
		string text15 = HttpPost(url, text4);
		Console.WriteLine(text15);
		if (text15.Contains("\"code\":200"))
		{
			if (Interaction.InputBox("申请发送成功，请联系主管审核，由主管下发验证码", "填写验证码", "", 100, 100).ToUpper() == text3.ToUpper())
			{
				save_setfile();
				MessageBox.Show("验证成功！已保存配置文件");
			}
			else
			{
				MessageBox.Show("验证失败！未保存配置文件");
			}
		}
		else
		{
			MessageBox.Show(text15);
		}
	}

	private void button_ImportBin_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).Filter = "EE File（*.bin）|*.bin";
		((FileDialog)val).RestoreDirectory = false;
		((FileDialog)val).FilterIndex = 1;
		val.Multiselect = false;
		((FileDialog)val).CheckFileExists = true;
		((FileDialog)val).DefaultExt = "bin";
		if ((int)((CommonDialog)val).ShowDialog() != 1)
		{
			return;
		}
		if (((FileDialog)val).FileName.ToLower().Contains(".bin"))
		{
			FileStream fileStream = new FileStream(((FileDialog)val).FileName, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			try
			{
				int num = 0;
				int num2 = 0;
				BinFileLength = 0;
				BinFileLength = (int)binaryReader.BaseStream.Length;
				for (int i = 0; i < OduEeBuffer.Length; i++)
				{
					OduEeBuffer[i] = 0;
				}
				while (num < BinFileLength)
				{
					OduEeBuffer[num] = binaryReader.ReadByte();
					num2 += OduEeBuffer[num];
					num++;
					Set_progress(num * 100 / (BinFileLength - 1));
				}
				byte[] array = new byte[20];
				for (int j = 0; j < BinFileLength; j++)
				{
					if (j + 1 < BinFileLength + 4)
					{
						Nextdata = OduEeBuffer[j + 1];
					}
					if (j + 1 < BinFileLength + 4 - 20)
					{
						for (int k = 0; k < 20; k++)
						{
							array[k] = OduEeBuffer[j + 1 + k];
						}
					}
					CompOrFanName = Encoding.UTF8.GetString(array);
					set_currentvalue((ushort)j, OduEeBuffer[j], value: true);
				}
				binaryReader.Close();
				fileStream.Close();
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				return;
			}
		}
		MessageBox.Show("Please load the bin file!");
	}

	private void button_ImportDefault_Click(object sender, EventArgs e)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dataGridView1.RowCount; i++)
		{
			dataGridView1.Rows[i].Cells[6].Value = dataGridView1.Rows[i].Cells[4].Value;
		}
		for (int j = 0; j < dg.Count; j++)
		{
			for (int k = 0; k < dg[j].RowCount; k++)
			{
				dg[j].Rows[k].Cells[6].Value = dg[j].Rows[k].Cells[4].Value;
			}
			Set_progress(j * 100 / (dg.Count - 1));
		}
		MessageBox.Show("The current value has been used as the default");
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (SelectSetingFlag)
		{
			SelectSetingFlag = false;
			filePath = ((Control)comboBox1).Text;
			Settings.Default.EE_SerieStr = ((Control)comboBox1).Text;
			((SettingsBase)Settings.Default).Save();
			EEsetting_Load(null, null);
		}
	}

	private void ComboBox1_DropDownClosed(object sender, EventArgs e)
	{
		SelectSetingFlag = true;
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected O, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected O, but got Unknown
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected O, but got Unknown
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected O, but got Unknown
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected O, but got Unknown
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Expected O, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected O, but got Unknown
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected O, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Expected O, but got Unknown
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected O, but got Unknown
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Expected O, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Expected O, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected O, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Expected O, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected O, but got Unknown
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected O, but got Unknown
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Expected O, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Expected O, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected O, but got Unknown
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected O, but got Unknown
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected O, but got Unknown
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Expected O, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Expected O, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Expected O, but got Unknown
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected O, but got Unknown
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Expected O, but got Unknown
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Expected O, but got Unknown
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Expected O, but got Unknown
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Expected O, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Expected O, but got Unknown
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Expected O, but got Unknown
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Expected O, but got Unknown
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Expected O, but got Unknown
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Expected O, but got Unknown
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Expected O, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Expected O, but got Unknown
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Expected O, but got Unknown
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected O, but got Unknown
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Expected O, but got Unknown
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Expected O, but got Unknown
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Expected O, but got Unknown
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Expected O, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Expected O, but got Unknown
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Expected O, but got Unknown
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected O, but got Unknown
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected O, but got Unknown
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Expected O, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Expected O, but got Unknown
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Expected O, but got Unknown
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Expected O, but got Unknown
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Expected O, but got Unknown
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Expected O, but got Unknown
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Expected O, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected O, but got Unknown
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Expected O, but got Unknown
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Expected O, but got Unknown
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected O, but got Unknown
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Expected O, but got Unknown
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Expected O, but got Unknown
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Expected O, but got Unknown
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Expected O, but got Unknown
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Expected O, but got Unknown
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Expected O, but got Unknown
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected O, but got Unknown
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Expected O, but got Unknown
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Expected O, but got Unknown
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Expected O, but got Unknown
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Expected O, but got Unknown
		//IL_075d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Expected O, but got Unknown
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Expected O, but got Unknown
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Expected O, but got Unknown
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Expected O, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected O, but got Unknown
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Expected O, but got Unknown
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Expected O, but got Unknown
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Expected O, but got Unknown
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Expected O, but got Unknown
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Expected O, but got Unknown
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Expected O, but got Unknown
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Expected O, but got Unknown
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Expected O, but got Unknown
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Expected O, but got Unknown
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Expected O, but got Unknown
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Expected O, but got Unknown
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Expected O, but got Unknown
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Expected O, but got Unknown
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Expected O, but got Unknown
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Expected O, but got Unknown
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Expected O, but got Unknown
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Expected O, but got Unknown
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Expected O, but got Unknown
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Expected O, but got Unknown
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Expected O, but got Unknown
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Expected O, but got Unknown
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Expected O, but got Unknown
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Expected O, but got Unknown
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Expected O, but got Unknown
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Expected O, but got Unknown
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Expected O, but got Unknown
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Expected O, but got Unknown
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Expected O, but got Unknown
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Expected O, but got Unknown
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15da: Expected O, but got Unknown
		//IL_15e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f1: Expected O, but got Unknown
		//IL_1631: Unknown result type (might be due to invalid IL or missing references)
		//IL_17df: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e9: Expected O, but got Unknown
		//IL_17f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1800: Expected O, but got Unknown
		//IL_180d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1817: Expected O, but got Unknown
		//IL_1bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfd: Expected O, but got Unknown
		//IL_1cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea5: Expected O, but got Unknown
		//IL_1eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebc: Expected O, but got Unknown
		//IL_2279: Unknown result type (might be due to invalid IL or missing references)
		//IL_2283: Expected O, but got Unknown
		//IL_2316: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Expected O, but got Unknown
		//IL_2881: Unknown result type (might be due to invalid IL or missing references)
		//IL_288b: Expected O, but got Unknown
		//IL_291e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2acc: Expected O, but got Unknown
		//IL_2e89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e93: Expected O, but got Unknown
		//IL_2f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d4: Expected O, but got Unknown
		//IL_3491: Unknown result type (might be due to invalid IL or missing references)
		//IL_349b: Expected O, but got Unknown
		//IL_352e: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_36dc: Expected O, but got Unknown
		//IL_3a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa3: Expected O, but got Unknown
		//IL_3b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ce4: Expected O, but got Unknown
		//IL_40a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_40ab: Expected O, but got Unknown
		//IL_413e: Unknown result type (might be due to invalid IL or missing references)
		//IL_42e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ec: Expected O, but got Unknown
		//IL_46a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_46b3: Expected O, but got Unknown
		//IL_4746: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_48f4: Expected O, but got Unknown
		//IL_4cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cbb: Expected O, but got Unknown
		//IL_4d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4efd: Expected O, but got Unknown
		//IL_52ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_52c4: Expected O, but got Unknown
		//IL_5357: Unknown result type (might be due to invalid IL or missing references)
		//IL_54fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5506: Expected O, but got Unknown
		//IL_58c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_58cd: Expected O, but got Unknown
		//IL_5991: Unknown result type (might be due to invalid IL or missing references)
		//IL_599b: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		DataGridViewCellStyle val7 = new DataGridViewCellStyle();
		DataGridViewCellStyle val8 = new DataGridViewCellStyle();
		DataGridViewCellStyle val9 = new DataGridViewCellStyle();
		DataGridViewCellStyle val10 = new DataGridViewCellStyle();
		DataGridViewCellStyle val11 = new DataGridViewCellStyle();
		DataGridViewCellStyle val12 = new DataGridViewCellStyle();
		DataGridViewCellStyle val13 = new DataGridViewCellStyle();
		DataGridViewCellStyle val14 = new DataGridViewCellStyle();
		DataGridViewCellStyle val15 = new DataGridViewCellStyle();
		DataGridViewCellStyle val16 = new DataGridViewCellStyle();
		DataGridViewCellStyle val17 = new DataGridViewCellStyle();
		DataGridViewCellStyle val18 = new DataGridViewCellStyle();
		DataGridViewCellStyle val19 = new DataGridViewCellStyle();
		DataGridViewCellStyle val20 = new DataGridViewCellStyle();
		DataGridViewCellStyle val21 = new DataGridViewCellStyle();
		DataGridViewCellStyle val22 = new DataGridViewCellStyle();
		DataGridViewCellStyle val23 = new DataGridViewCellStyle();
		DataGridViewCellStyle val24 = new DataGridViewCellStyle();
		DataGridViewCellStyle val25 = new DataGridViewCellStyle();
		DataGridViewCellStyle val26 = new DataGridViewCellStyle();
		DataGridViewCellStyle val27 = new DataGridViewCellStyle();
		DataGridViewCellStyle val28 = new DataGridViewCellStyle();
		DataGridViewCellStyle val29 = new DataGridViewCellStyle();
		DataGridViewCellStyle val30 = new DataGridViewCellStyle();
		DataGridViewCellStyle val31 = new DataGridViewCellStyle();
		DataGridViewCellStyle val32 = new DataGridViewCellStyle();
		DataGridViewCellStyle val33 = new DataGridViewCellStyle();
		DataGridViewCellStyle val34 = new DataGridViewCellStyle();
		panel1 = new Panel();
		comboBox1 = new ComboBox();
		label1 = new Label();
		button_ImportDefault = new Button();
		button_ImportBin = new Button();
		button_ExportBin = new Button();
		button_Allwrite = new Button();
		button_allread = new Button();
		groupBox1 = new GroupBox();
		button_usedefault = new Button();
		button_default = new Button();
		button_updatepasswd = new Button();
		textBox_passwd = new TextBox();
		label2 = new Label();
		button_delet = new Button();
		button_save = new Button();
		button_add = new Button();
		progressBar1 = new ProgressBar();
		panel2 = new Panel();
		tabControl1 = new TabControl();
		tabPage1 = new TabPage();
		dataGridView1 = new DataGridView();
		Number = new DataGridViewTextBoxColumn();
		Address = new DataGridViewTextBoxColumn();
		Parameter = new DataGridViewTextBoxColumn();
		SetValue = new DataGridViewTextBoxColumn();
		CurrentValue = new DataGridViewTextBoxColumn();
		Conversion = new DataGridViewTextBoxColumn();
		Default = new DataGridViewTextBoxColumn();
		MinValue = new DataGridViewTextBoxColumn();
		MaxValue = new DataGridViewTextBoxColumn();
		Unit = new DataGridViewTextBoxColumn();
		Remarks = new DataGridViewTextBoxColumn();
		Write = new DataGridViewButtonColumn();
		EnableUser = new DataGridViewCheckBoxColumn();
		Class = new DataGridViewComboBoxColumn();
		tabPage2 = new TabPage();
		dataGridView2 = new DataGridView();
		dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn1 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
		tabPage3 = new TabPage();
		dataGridView3 = new DataGridView();
		dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		tabPage4 = new TabPage();
		dataGridView4 = new DataGridView();
		dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		tabPage5 = new TabPage();
		dataGridView5 = new DataGridView();
		dataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
		tabPage6 = new TabPage();
		dataGridView6 = new DataGridView();
		dataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn46 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn47 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn50 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn51 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn52 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn53 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn54 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn55 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn5 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn5 = new DataGridViewCheckBoxColumn();
		tabPage7 = new TabPage();
		dataGridView7 = new DataGridView();
		dataGridViewTextBoxColumn56 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn57 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn58 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn59 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn60 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn61 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn62 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn63 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn64 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn65 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn66 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn6 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn6 = new DataGridViewCheckBoxColumn();
		tabPage8 = new TabPage();
		dataGridView8 = new DataGridView();
		dataGridViewTextBoxColumn67 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn68 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn69 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn70 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn71 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn72 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn73 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn74 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn75 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn76 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn77 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn7 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn7 = new DataGridViewCheckBoxColumn();
		tabPage9 = new TabPage();
		dataGridView9 = new DataGridView();
		dataGridViewTextBoxColumn78 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn79 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn80 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn81 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn82 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn83 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn84 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn85 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn86 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn87 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn88 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn8 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn8 = new DataGridViewCheckBoxColumn();
		tabPage10 = new TabPage();
		dataGridView10 = new DataGridView();
		dataGridViewTextBoxColumn89 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn90 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn91 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn92 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn93 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn94 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn95 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn96 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn97 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn98 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn99 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn9 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn9 = new DataGridViewCheckBoxColumn();
		tabPage11 = new TabPage();
		dataGridView11 = new DataGridView();
		dataGridViewTextBoxColumn100 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn101 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn102 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn103 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn104 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn105 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn106 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn107 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn108 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn109 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn110 = new DataGridViewTextBoxColumn();
		dataGridViewButtonColumn10 = new DataGridViewButtonColumn();
		dataGridViewCheckBoxColumn10 = new DataGridViewCheckBoxColumn();
		((Control)panel1).SuspendLayout();
		((Control)groupBox1).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((Control)tabControl1).SuspendLayout();
		((Control)tabPage1).SuspendLayout();
		((ISupportInitialize)dataGridView1).BeginInit();
		((Control)tabPage2).SuspendLayout();
		((ISupportInitialize)dataGridView2).BeginInit();
		((Control)tabPage3).SuspendLayout();
		((ISupportInitialize)dataGridView3).BeginInit();
		((Control)tabPage4).SuspendLayout();
		((ISupportInitialize)dataGridView4).BeginInit();
		((Control)tabPage5).SuspendLayout();
		((ISupportInitialize)dataGridView5).BeginInit();
		((Control)tabPage6).SuspendLayout();
		((ISupportInitialize)dataGridView6).BeginInit();
		((Control)tabPage7).SuspendLayout();
		((ISupportInitialize)dataGridView7).BeginInit();
		((Control)tabPage8).SuspendLayout();
		((ISupportInitialize)dataGridView8).BeginInit();
		((Control)tabPage9).SuspendLayout();
		((ISupportInitialize)dataGridView9).BeginInit();
		((Control)tabPage10).SuspendLayout();
		((ISupportInitialize)dataGridView10).BeginInit();
		((Control)tabPage11).SuspendLayout();
		((ISupportInitialize)dataGridView11).BeginInit();
		((Control)this).SuspendLayout();
		((Control)panel1).Controls.Add((Control)(object)comboBox1);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)button_ImportDefault);
		((Control)panel1).Controls.Add((Control)(object)button_ImportBin);
		((Control)panel1).Controls.Add((Control)(object)button_ExportBin);
		((Control)panel1).Controls.Add((Control)(object)button_Allwrite);
		((Control)panel1).Controls.Add((Control)(object)button_allread);
		((Control)panel1).Controls.Add((Control)(object)groupBox1);
		((Control)panel1).Controls.Add((Control)(object)progressBar1);
		((Control)panel1).Dock = (DockStyle)2;
		((Control)panel1).Location = new Point(0, 572);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1433, 89);
		((Control)panel1).TabIndex = 18;
		((ListControl)comboBox1).FormattingEnabled = true;
		((Control)comboBox1).Location = new Point(606, 51);
		((Control)comboBox1).Name = "comboBox1";
		((Control)comboBox1).Size = new Size(449, 20);
		((Control)comboBox1).TabIndex = 24;
		comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
		comboBox1.DropDownClosed += ComboBox1_DropDownClosed;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(606, 30);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(59, 24);
		((Control)label1).TabIndex = 23;
		((Control)label1).Text = "EE series\n\n";
		((Control)button_ImportDefault).Dock = (DockStyle)4;
		((Control)button_ImportDefault).Location = new Point(1058, 10);
		((Control)button_ImportDefault).Margin = new Padding(10);
		((Control)button_ImportDefault).Name = "button_ImportDefault";
		((Control)button_ImportDefault).Size = new Size(75, 79);
		((Control)button_ImportDefault).TabIndex = 22;
		((Control)button_ImportDefault).Text = "Use Import Default";
		((ButtonBase)button_ImportDefault).UseVisualStyleBackColor = true;
		((Control)button_ImportDefault).Click += button_ImportDefault_Click;
		((Control)button_ImportBin).Dock = (DockStyle)4;
		((Control)button_ImportBin).Location = new Point(1133, 10);
		((Control)button_ImportBin).Margin = new Padding(10);
		((Control)button_ImportBin).Name = "button_ImportBin";
		((Control)button_ImportBin).Size = new Size(75, 79);
		((Control)button_ImportBin).TabIndex = 21;
		((Control)button_ImportBin).Text = "Import Bin";
		((ButtonBase)button_ImportBin).UseVisualStyleBackColor = true;
		((Control)button_ImportBin).Click += button_ImportBin_Click;
		((Control)button_ExportBin).Dock = (DockStyle)4;
		((Control)button_ExportBin).Location = new Point(1208, 10);
		((Control)button_ExportBin).Margin = new Padding(10);
		((Control)button_ExportBin).Name = "button_ExportBin";
		((Control)button_ExportBin).Size = new Size(75, 79);
		((Control)button_ExportBin).TabIndex = 20;
		((Control)button_ExportBin).Text = "Export Bin";
		((ButtonBase)button_ExportBin).UseVisualStyleBackColor = true;
		((Control)button_ExportBin).Click += button_ExportBin_Click;
		((Control)button_Allwrite).Dock = (DockStyle)4;
		((Control)button_Allwrite).Location = new Point(1283, 10);
		((Control)button_Allwrite).Margin = new Padding(10);
		((Control)button_Allwrite).Name = "button_Allwrite";
		((Control)button_Allwrite).Size = new Size(75, 79);
		((Control)button_Allwrite).TabIndex = 18;
		((Control)button_Allwrite).Text = "All Write";
		((ButtonBase)button_Allwrite).UseVisualStyleBackColor = true;
		((Control)button_Allwrite).Click += button_Allwrite_Click;
		((Control)button_allread).Dock = (DockStyle)4;
		((Control)button_allread).Location = new Point(1358, 10);
		((Control)button_allread).Margin = new Padding(10);
		((Control)button_allread).Name = "button_allread";
		((Control)button_allread).Size = new Size(75, 79);
		((Control)button_allread).TabIndex = 17;
		((Control)button_allread).Text = "All Read";
		((ButtonBase)button_allread).UseVisualStyleBackColor = true;
		((Control)button_allread).Click += button_allread_Click;
		((Control)groupBox1).Controls.Add((Control)(object)button_usedefault);
		((Control)groupBox1).Controls.Add((Control)(object)button_default);
		((Control)groupBox1).Controls.Add((Control)(object)button_updatepasswd);
		((Control)groupBox1).Controls.Add((Control)(object)textBox_passwd);
		((Control)groupBox1).Controls.Add((Control)(object)label2);
		((Control)groupBox1).Controls.Add((Control)(object)button_delet);
		((Control)groupBox1).Controls.Add((Control)(object)button_save);
		((Control)groupBox1).Controls.Add((Control)(object)button_add);
		((Control)groupBox1).Location = new Point(5, 19);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(595, 65);
		((Control)groupBox1).TabIndex = 16;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "配置区域";
		((Control)button_usedefault).Location = new Point(509, 29);
		((Control)button_usedefault).Name = "button_usedefault";
		((Control)button_usedefault).Size = new Size(75, 23);
		((Control)button_usedefault).TabIndex = 16;
		((Control)button_usedefault).Text = "使用默认值";
		((ButtonBase)button_usedefault).UseVisualStyleBackColor = true;
		((Control)button_usedefault).Click += button_usedefault_Click;
		((Control)button_default).Location = new Point(428, 29);
		((Control)button_default).Name = "button_default";
		((Control)button_default).Size = new Size(75, 23);
		((Control)button_default).TabIndex = 15;
		((Control)button_default).Text = "生成默认值";
		((ButtonBase)button_default).UseVisualStyleBackColor = true;
		((Control)button_default).Click += button_default_Click;
		((Control)button_updatepasswd).Location = new Point(152, 29);
		((Control)button_updatepasswd).Name = "button_updatepasswd";
		((Control)button_updatepasswd).Size = new Size(62, 23);
		((Control)button_updatepasswd).TabIndex = 14;
		((Control)button_updatepasswd).Text = "更新密码";
		((ButtonBase)button_updatepasswd).UseVisualStyleBackColor = true;
		((Control)button_updatepasswd).Click += button_updatepasswd_Click;
		((Control)textBox_passwd).Location = new Point(65, 29);
		((Control)textBox_passwd).Name = "textBox_passwd";
		((Control)textBox_passwd).Size = new Size(81, 21);
		((Control)textBox_passwd).TabIndex = 13;
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(6, 32);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(53, 12);
		((Control)label2).TabIndex = 12;
		((Control)label2).Text = "用户密码";
		((Control)button_delet).Location = new Point(292, 29);
		((Control)button_delet).Name = "button_delet";
		((Control)button_delet).Size = new Size(75, 23);
		((Control)button_delet).TabIndex = 11;
		((Control)button_delet).Text = "删除选中行";
		((ButtonBase)button_delet).UseVisualStyleBackColor = true;
		((Control)button_delet).Click += button_delet_Click;
		((Control)button_save).Location = new Point(373, 29);
		((Control)button_save).Name = "button_save";
		((Control)button_save).Size = new Size(49, 23);
		((Control)button_save).TabIndex = 10;
		((Control)button_save).Text = "保存";
		((ButtonBase)button_save).UseVisualStyleBackColor = true;
		((Control)button_save).Click += button_save_Click;
		((Control)button_add).Location = new Point(234, 29);
		((Control)button_add).Name = "button_add";
		((Control)button_add).Size = new Size(52, 23);
		((Control)button_add).TabIndex = 9;
		((Control)button_add).Text = "添加行";
		((ButtonBase)button_add).UseVisualStyleBackColor = true;
		((Control)button_add).Click += button_add_Click;
		((Control)progressBar1).Dock = (DockStyle)1;
		((Control)progressBar1).Location = new Point(0, 0);
		progressBar1.MarqueeAnimationSpeed = 0;
		((Control)progressBar1).Name = "progressBar1";
		((Control)progressBar1).Size = new Size(1433, 10);
		((Control)progressBar1).TabIndex = 15;
		((Control)panel2).Controls.Add((Control)(object)tabControl1);
		((Control)panel2).Dock = (DockStyle)5;
		((Control)panel2).Location = new Point(0, 0);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(1433, 572);
		((Control)panel2).TabIndex = 19;
		((Control)tabControl1).Controls.Add((Control)(object)tabPage1);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage2);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage3);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage4);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage5);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage6);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage7);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage8);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage9);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage10);
		((Control)tabControl1).Controls.Add((Control)(object)tabPage11);
		((Control)tabControl1).Dock = (DockStyle)5;
		((Control)tabControl1).Location = new Point(0, 0);
		((Control)tabControl1).Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		((Control)tabControl1).Size = new Size(1433, 572);
		((Control)tabControl1).TabIndex = 0;
		tabControl1.Selected += new TabControlEventHandler(tabControl1_Selected);
		((Control)tabControl1).MouseDoubleClick += new MouseEventHandler(tabControl1_MouseDoubleClick);
		((Control)tabPage1).Controls.Add((Control)(object)dataGridView1);
		tabPage1.Location = new Point(4, 22);
		((Control)tabPage1).Name = "tabPage1";
		((Control)tabPage1).Padding = new Padding(3);
		((Control)tabPage1).Size = new Size(1425, 546);
		tabPage1.TabIndex = 0;
		((Control)tabPage1).Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		dataGridView1.AllowUserToAddRows = false;
		dataGridView1.AllowUserToDeleteRows = false;
		dataGridView1.AllowUserToResizeRows = false;
		dataGridView1.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[14]
		{
			(DataGridViewColumn)Number,
			(DataGridViewColumn)Address,
			(DataGridViewColumn)Parameter,
			(DataGridViewColumn)SetValue,
			(DataGridViewColumn)CurrentValue,
			(DataGridViewColumn)Conversion,
			(DataGridViewColumn)Default,
			(DataGridViewColumn)MinValue,
			(DataGridViewColumn)MaxValue,
			(DataGridViewColumn)Unit,
			(DataGridViewColumn)Remarks,
			(DataGridViewColumn)Write,
			(DataGridViewColumn)EnableUser,
			(DataGridViewColumn)Class
		});
		((Control)dataGridView1).Dock = (DockStyle)5;
		dataGridView1.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView1).Location = new Point(3, 3);
		dataGridView1.MultiSelect = false;
		((Control)dataGridView1).Name = "dataGridView1";
		dataGridView1.RowTemplate.Height = 23;
		((Control)dataGridView1).Size = new Size(1419, 540);
		((Control)dataGridView1).TabIndex = 18;
		dataGridView1.CellClick += new DataGridViewCellEventHandler(dataGridView1_CellClick);
		dataGridView1.CellContentClick += new DataGridViewCellEventHandler(dataGridView1_CellContentClick);
		dataGridView1.SortCompare += new DataGridViewSortCompareEventHandler(dataGridView1_SortCompare);
		((DataGridViewColumn)Number).HeaderText = "No.";
		((DataGridViewColumn)Number).Name = "Number";
		((DataGridViewBand)Number).ReadOnly = true;
		((DataGridViewColumn)Number).Width = 50;
		((DataGridViewColumn)Address).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)Address).HeaderText = "EE Address";
		((DataGridViewColumn)Address).Name = "Address";
		((DataGridViewBand)Address).ReadOnly = true;
		((DataGridViewColumn)Address).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)Address).Width = 83;
		((DataGridViewColumn)Parameter).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)Parameter).HeaderText = "Parameter name";
		((DataGridViewColumn)Parameter).Name = "Parameter";
		((DataGridViewBand)Parameter).ReadOnly = true;
		Parameter.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Parameter).Width = 86;
		val.BackColor = Color.Lavender;
		((DataGridViewBand)SetValue).DefaultCellStyle = val;
		((DataGridViewColumn)SetValue).HeaderText = "Set parameters";
		((DataGridViewColumn)SetValue).Name = "SetValue";
		SetValue.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)SetValue).Width = 50;
		((DataGridViewColumn)CurrentValue).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)CurrentValue).FillWeight = 200f;
		((DataGridViewColumn)CurrentValue).HeaderText = "Current value";
		((DataGridViewColumn)CurrentValue).Name = "CurrentValue";
		((DataGridViewBand)CurrentValue).ReadOnly = true;
		CurrentValue.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)CurrentValue).Width = 53;
		((DataGridViewColumn)Conversion).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)Conversion).HeaderText = "Conversion";
		((DataGridViewColumn)Conversion).Name = "Conversion";
		Conversion.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Conversion).Width = 71;
		((DataGridViewColumn)Default).HeaderText = "Default";
		((DataGridViewColumn)Default).Name = "Default";
		((DataGridViewBand)Default).ReadOnly = true;
		Default.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Default).Width = 50;
		((DataGridViewColumn)MinValue).HeaderText = "Min";
		((DataGridViewColumn)MinValue).Name = "MinValue";
		((DataGridViewBand)MinValue).ReadOnly = true;
		MinValue.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)MinValue).Width = 50;
		((DataGridViewColumn)MaxValue).HeaderText = "Max";
		((DataGridViewColumn)MaxValue).Name = "MaxValue";
		((DataGridViewBand)MaxValue).ReadOnly = true;
		MaxValue.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)MaxValue).Width = 50;
		((DataGridViewColumn)Unit).HeaderText = "Unit";
		((DataGridViewColumn)Unit).Name = "Unit";
		((DataGridViewBand)Unit).ReadOnly = true;
		Unit.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Unit).Width = 50;
		((DataGridViewColumn)Remarks).HeaderText = "Remarks";
		((DataGridViewColumn)Remarks).Name = "Remarks";
		((DataGridViewBand)Remarks).ReadOnly = true;
		Remarks.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Remarks).Width = 200;
		val2.Alignment = (DataGridViewContentAlignment)32;
		val2.BackColor = Color.FromArgb(192, 192, 255);
		val2.SelectionBackColor = Color.Green;
		((DataGridViewBand)Write).DefaultCellStyle = val2;
		Write.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)Write).HeaderText = "Write Button";
		((DataGridViewColumn)Write).Name = "Write";
		Write.Text = "Write";
		((DataGridViewColumn)Write).Width = 50;
		val3.Alignment = (DataGridViewContentAlignment)32;
		val3.BackColor = Color.PowderBlue;
		val3.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val3.NullValue = false;
		val3.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)EnableUser).DefaultCellStyle = val3;
		((DataGridViewColumn)EnableUser).HeaderText = "Enable";
		((DataGridViewColumn)EnableUser).Name = "EnableUser";
		((DataGridViewColumn)EnableUser).Width = 50;
		((DataGridViewColumn)Class).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		val4.BackColor = Color.PowderBlue;
		((DataGridViewBand)Class).DefaultCellStyle = val4;
		Class.DisplayStyle = (DataGridViewComboBoxDisplayStyle)0;
		((DataGridViewColumn)Class).HeaderText = "Class";
		Class.MaxDropDownItems = 10;
		((DataGridViewColumn)Class).Name = "Class";
		((DataGridViewColumn)Class).Width = 41;
		((Control)tabPage2).Controls.Add((Control)(object)dataGridView2);
		tabPage2.Location = new Point(4, 22);
		((Control)tabPage2).Name = "tabPage2";
		((Control)tabPage2).Padding = new Padding(3);
		((Control)tabPage2).Size = new Size(1425, 546);
		tabPage2.TabIndex = 1;
		((Control)tabPage2).Text = "tabPage2";
		tabPage2.UseVisualStyleBackColor = true;
		dataGridView2.AllowUserToAddRows = false;
		dataGridView2.AllowUserToDeleteRows = false;
		dataGridView2.AllowUserToResizeRows = false;
		dataGridView2.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView2.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn1,
			(DataGridViewColumn)dataGridViewTextBoxColumn2,
			(DataGridViewColumn)dataGridViewTextBoxColumn3,
			(DataGridViewColumn)dataGridViewTextBoxColumn4,
			(DataGridViewColumn)dataGridViewTextBoxColumn5,
			(DataGridViewColumn)dataGridViewTextBoxColumn6,
			(DataGridViewColumn)dataGridViewTextBoxColumn7,
			(DataGridViewColumn)dataGridViewTextBoxColumn8,
			(DataGridViewColumn)dataGridViewTextBoxColumn9,
			(DataGridViewColumn)dataGridViewTextBoxColumn10,
			(DataGridViewColumn)dataGridViewTextBoxColumn11,
			(DataGridViewColumn)dataGridViewButtonColumn1,
			(DataGridViewColumn)dataGridViewCheckBoxColumn1
		});
		((Control)dataGridView2).Dock = (DockStyle)5;
		dataGridView2.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView2).Location = new Point(3, 3);
		dataGridView2.MultiSelect = false;
		((Control)dataGridView2).Name = "dataGridView2";
		dataGridView2.RowTemplate.Height = 23;
		((Control)dataGridView2).Size = new Size(1419, 540);
		((Control)dataGridView2).TabIndex = 19;
		dataGridView2.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		dataGridView2.SortCompare += new DataGridViewSortCompareEventHandler(dataGridView1_SortCompare);
		((DataGridViewColumn)dataGridViewTextBoxColumn1).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn1).Name = "dataGridViewTextBoxColumn1";
		((DataGridViewBand)dataGridViewTextBoxColumn1).ReadOnly = true;
		dataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn1).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn2).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn2).Name = "dataGridViewTextBoxColumn2";
		((DataGridViewBand)dataGridViewTextBoxColumn2).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn2).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn2).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn3).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn3).Name = "dataGridViewTextBoxColumn3";
		((DataGridViewBand)dataGridViewTextBoxColumn3).ReadOnly = true;
		dataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn3).Width = 550;
		val5.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn4).DefaultCellStyle = val5;
		((DataGridViewColumn)dataGridViewTextBoxColumn4).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn4).Name = "dataGridViewTextBoxColumn4";
		dataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn4).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn5).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn5).Name = "dataGridViewTextBoxColumn5";
		((DataGridViewBand)dataGridViewTextBoxColumn5).ReadOnly = true;
		dataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn5).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn6).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn6).Name = "dataGridViewTextBoxColumn6";
		dataGridViewTextBoxColumn6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn6).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn7).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn7).Name = "dataGridViewTextBoxColumn7";
		((DataGridViewBand)dataGridViewTextBoxColumn7).ReadOnly = true;
		dataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn7).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn8).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn8).Name = "dataGridViewTextBoxColumn8";
		((DataGridViewBand)dataGridViewTextBoxColumn8).ReadOnly = true;
		dataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn8).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn9).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn9).Name = "dataGridViewTextBoxColumn9";
		((DataGridViewBand)dataGridViewTextBoxColumn9).ReadOnly = true;
		dataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn9).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn10).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn10).Name = "dataGridViewTextBoxColumn10";
		((DataGridViewBand)dataGridViewTextBoxColumn10).ReadOnly = true;
		dataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn10).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn11).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn11).Name = "dataGridViewTextBoxColumn11";
		((DataGridViewBand)dataGridViewTextBoxColumn11).ReadOnly = true;
		dataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn11).Width = 200;
		val6.Alignment = (DataGridViewContentAlignment)32;
		val6.BackColor = Color.FromArgb(192, 192, 255);
		val6.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn1).DefaultCellStyle = val6;
		dataGridViewButtonColumn1.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn1).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn1).Name = "dataGridViewButtonColumn1";
		dataGridViewButtonColumn1.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn1).Width = 50;
		val7.Alignment = (DataGridViewContentAlignment)32;
		val7.BackColor = Color.PowderBlue;
		val7.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val7.NullValue = false;
		val7.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn1).DefaultCellStyle = val7;
		((DataGridViewColumn)dataGridViewCheckBoxColumn1).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn1).Name = "dataGridViewCheckBoxColumn1";
		((DataGridViewColumn)dataGridViewCheckBoxColumn1).Width = 50;
		((Control)tabPage3).Controls.Add((Control)(object)dataGridView3);
		tabPage3.Location = new Point(4, 22);
		((Control)tabPage3).Name = "tabPage3";
		((Control)tabPage3).Padding = new Padding(3);
		((Control)tabPage3).Size = new Size(1425, 546);
		tabPage3.TabIndex = 2;
		((Control)tabPage3).Text = "tabPage3";
		tabPage3.UseVisualStyleBackColor = true;
		dataGridView3.AllowUserToAddRows = false;
		dataGridView3.AllowUserToDeleteRows = false;
		dataGridView3.AllowUserToResizeRows = false;
		dataGridView3.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView3.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn12,
			(DataGridViewColumn)dataGridViewTextBoxColumn13,
			(DataGridViewColumn)dataGridViewTextBoxColumn14,
			(DataGridViewColumn)dataGridViewTextBoxColumn15,
			(DataGridViewColumn)dataGridViewTextBoxColumn16,
			(DataGridViewColumn)dataGridViewTextBoxColumn17,
			(DataGridViewColumn)dataGridViewTextBoxColumn18,
			(DataGridViewColumn)dataGridViewTextBoxColumn19,
			(DataGridViewColumn)dataGridViewTextBoxColumn20,
			(DataGridViewColumn)dataGridViewTextBoxColumn21,
			(DataGridViewColumn)dataGridViewTextBoxColumn22,
			(DataGridViewColumn)dataGridViewButtonColumn2,
			(DataGridViewColumn)dataGridViewCheckBoxColumn2
		});
		((Control)dataGridView3).Dock = (DockStyle)5;
		dataGridView3.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView3).Location = new Point(3, 3);
		dataGridView3.MultiSelect = false;
		((Control)dataGridView3).Name = "dataGridView3";
		dataGridView3.RowTemplate.Height = 23;
		((Control)dataGridView3).Size = new Size(1419, 540);
		((Control)dataGridView3).TabIndex = 20;
		dataGridView3.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn12).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn12).Name = "dataGridViewTextBoxColumn12";
		((DataGridViewBand)dataGridViewTextBoxColumn12).ReadOnly = true;
		dataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn12).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn13).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn13).Name = "dataGridViewTextBoxColumn13";
		((DataGridViewBand)dataGridViewTextBoxColumn13).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn13).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn13).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn14).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn14).Name = "dataGridViewTextBoxColumn14";
		((DataGridViewBand)dataGridViewTextBoxColumn14).ReadOnly = true;
		dataGridViewTextBoxColumn14.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn14).Width = 550;
		val8.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn15).DefaultCellStyle = val8;
		((DataGridViewColumn)dataGridViewTextBoxColumn15).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn15).Name = "dataGridViewTextBoxColumn15";
		dataGridViewTextBoxColumn15.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn15).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn16).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn16).Name = "dataGridViewTextBoxColumn16";
		((DataGridViewBand)dataGridViewTextBoxColumn16).ReadOnly = true;
		dataGridViewTextBoxColumn16.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn16).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn17).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn17).Name = "dataGridViewTextBoxColumn17";
		dataGridViewTextBoxColumn17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn17).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn18).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn18).Name = "dataGridViewTextBoxColumn18";
		((DataGridViewBand)dataGridViewTextBoxColumn18).ReadOnly = true;
		dataGridViewTextBoxColumn18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn18).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn19).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn19).Name = "dataGridViewTextBoxColumn19";
		((DataGridViewBand)dataGridViewTextBoxColumn19).ReadOnly = true;
		dataGridViewTextBoxColumn19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn19).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn20).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn20).Name = "dataGridViewTextBoxColumn20";
		((DataGridViewBand)dataGridViewTextBoxColumn20).ReadOnly = true;
		dataGridViewTextBoxColumn20.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn20).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn21).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn21).Name = "dataGridViewTextBoxColumn21";
		((DataGridViewBand)dataGridViewTextBoxColumn21).ReadOnly = true;
		dataGridViewTextBoxColumn21.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn21).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn22).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn22).Name = "dataGridViewTextBoxColumn22";
		((DataGridViewBand)dataGridViewTextBoxColumn22).ReadOnly = true;
		dataGridViewTextBoxColumn22.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn22).Width = 200;
		val9.Alignment = (DataGridViewContentAlignment)32;
		val9.BackColor = Color.FromArgb(192, 192, 255);
		val9.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn2).DefaultCellStyle = val9;
		dataGridViewButtonColumn2.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn2).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn2).Name = "dataGridViewButtonColumn2";
		dataGridViewButtonColumn2.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn2).Width = 50;
		val10.Alignment = (DataGridViewContentAlignment)32;
		val10.BackColor = Color.PowderBlue;
		val10.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val10.NullValue = false;
		val10.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn2).DefaultCellStyle = val10;
		((DataGridViewColumn)dataGridViewCheckBoxColumn2).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn2).Name = "dataGridViewCheckBoxColumn2";
		((DataGridViewColumn)dataGridViewCheckBoxColumn2).Width = 50;
		((Control)tabPage4).Controls.Add((Control)(object)dataGridView4);
		tabPage4.Location = new Point(4, 22);
		((Control)tabPage4).Name = "tabPage4";
		((Control)tabPage4).Padding = new Padding(3);
		((Control)tabPage4).Size = new Size(1425, 546);
		tabPage4.TabIndex = 3;
		((Control)tabPage4).Text = "tabPage4";
		tabPage4.UseVisualStyleBackColor = true;
		dataGridView4.AllowUserToAddRows = false;
		dataGridView4.AllowUserToDeleteRows = false;
		dataGridView4.AllowUserToResizeRows = false;
		dataGridView4.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView4.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn23,
			(DataGridViewColumn)dataGridViewTextBoxColumn24,
			(DataGridViewColumn)dataGridViewTextBoxColumn25,
			(DataGridViewColumn)dataGridViewTextBoxColumn26,
			(DataGridViewColumn)dataGridViewTextBoxColumn27,
			(DataGridViewColumn)dataGridViewTextBoxColumn28,
			(DataGridViewColumn)dataGridViewTextBoxColumn29,
			(DataGridViewColumn)dataGridViewTextBoxColumn30,
			(DataGridViewColumn)dataGridViewTextBoxColumn31,
			(DataGridViewColumn)dataGridViewTextBoxColumn32,
			(DataGridViewColumn)dataGridViewTextBoxColumn33,
			(DataGridViewColumn)dataGridViewButtonColumn3,
			(DataGridViewColumn)dataGridViewCheckBoxColumn3
		});
		((Control)dataGridView4).Dock = (DockStyle)5;
		dataGridView4.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView4).Location = new Point(3, 3);
		dataGridView4.MultiSelect = false;
		((Control)dataGridView4).Name = "dataGridView4";
		dataGridView4.RowTemplate.Height = 23;
		((Control)dataGridView4).Size = new Size(1419, 540);
		((Control)dataGridView4).TabIndex = 20;
		dataGridView4.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn23).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn23).Name = "dataGridViewTextBoxColumn23";
		((DataGridViewBand)dataGridViewTextBoxColumn23).ReadOnly = true;
		dataGridViewTextBoxColumn23.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn23).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn24).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn24).Name = "dataGridViewTextBoxColumn24";
		((DataGridViewBand)dataGridViewTextBoxColumn24).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn24).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn24).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn25).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn25).Name = "dataGridViewTextBoxColumn25";
		((DataGridViewBand)dataGridViewTextBoxColumn25).ReadOnly = true;
		dataGridViewTextBoxColumn25.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn25).Width = 550;
		val11.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn26).DefaultCellStyle = val11;
		((DataGridViewColumn)dataGridViewTextBoxColumn26).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn26).Name = "dataGridViewTextBoxColumn26";
		dataGridViewTextBoxColumn26.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn26).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn27).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn27).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn27).Name = "dataGridViewTextBoxColumn27";
		((DataGridViewBand)dataGridViewTextBoxColumn27).ReadOnly = true;
		dataGridViewTextBoxColumn27.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn27).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn28).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn28).Name = "dataGridViewTextBoxColumn28";
		dataGridViewTextBoxColumn28.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn28).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn29).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn29).Name = "dataGridViewTextBoxColumn29";
		((DataGridViewBand)dataGridViewTextBoxColumn29).ReadOnly = true;
		dataGridViewTextBoxColumn29.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn29).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn30).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn30).Name = "dataGridViewTextBoxColumn30";
		((DataGridViewBand)dataGridViewTextBoxColumn30).ReadOnly = true;
		dataGridViewTextBoxColumn30.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn30).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn31).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn31).Name = "dataGridViewTextBoxColumn31";
		((DataGridViewBand)dataGridViewTextBoxColumn31).ReadOnly = true;
		dataGridViewTextBoxColumn31.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn31).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn32).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn32).Name = "dataGridViewTextBoxColumn32";
		((DataGridViewBand)dataGridViewTextBoxColumn32).ReadOnly = true;
		dataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn32).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn33).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn33).Name = "dataGridViewTextBoxColumn33";
		((DataGridViewBand)dataGridViewTextBoxColumn33).ReadOnly = true;
		dataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn33).Width = 200;
		val12.Alignment = (DataGridViewContentAlignment)32;
		val12.BackColor = Color.FromArgb(192, 192, 255);
		val12.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn3).DefaultCellStyle = val12;
		dataGridViewButtonColumn3.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn3).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn3).Name = "dataGridViewButtonColumn3";
		dataGridViewButtonColumn3.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn3).Width = 50;
		val13.Alignment = (DataGridViewContentAlignment)32;
		val13.BackColor = Color.PowderBlue;
		val13.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val13.NullValue = false;
		val13.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn3).DefaultCellStyle = val13;
		((DataGridViewColumn)dataGridViewCheckBoxColumn3).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn3).Name = "dataGridViewCheckBoxColumn3";
		((DataGridViewColumn)dataGridViewCheckBoxColumn3).Width = 50;
		((Control)tabPage5).Controls.Add((Control)(object)dataGridView5);
		tabPage5.Location = new Point(4, 22);
		((Control)tabPage5).Name = "tabPage5";
		((Control)tabPage5).Padding = new Padding(3);
		((Control)tabPage5).Size = new Size(1425, 546);
		tabPage5.TabIndex = 4;
		((Control)tabPage5).Text = "tabPage5";
		tabPage5.UseVisualStyleBackColor = true;
		dataGridView5.AllowUserToAddRows = false;
		dataGridView5.AllowUserToDeleteRows = false;
		dataGridView5.AllowUserToResizeRows = false;
		dataGridView5.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView5.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn34,
			(DataGridViewColumn)dataGridViewTextBoxColumn35,
			(DataGridViewColumn)dataGridViewTextBoxColumn36,
			(DataGridViewColumn)dataGridViewTextBoxColumn37,
			(DataGridViewColumn)dataGridViewTextBoxColumn38,
			(DataGridViewColumn)dataGridViewTextBoxColumn39,
			(DataGridViewColumn)dataGridViewTextBoxColumn40,
			(DataGridViewColumn)dataGridViewTextBoxColumn41,
			(DataGridViewColumn)dataGridViewTextBoxColumn42,
			(DataGridViewColumn)dataGridViewTextBoxColumn43,
			(DataGridViewColumn)dataGridViewTextBoxColumn44,
			(DataGridViewColumn)dataGridViewButtonColumn4,
			(DataGridViewColumn)dataGridViewCheckBoxColumn4
		});
		((Control)dataGridView5).Dock = (DockStyle)5;
		dataGridView5.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView5).Location = new Point(3, 3);
		dataGridView5.MultiSelect = false;
		((Control)dataGridView5).Name = "dataGridView5";
		dataGridView5.RowTemplate.Height = 23;
		((Control)dataGridView5).Size = new Size(1419, 540);
		((Control)dataGridView5).TabIndex = 20;
		dataGridView5.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn34).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn34).Name = "dataGridViewTextBoxColumn34";
		((DataGridViewBand)dataGridViewTextBoxColumn34).ReadOnly = true;
		dataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn34).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn35).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn35).Name = "dataGridViewTextBoxColumn35";
		((DataGridViewBand)dataGridViewTextBoxColumn35).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn35).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn35).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn36).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn36).Name = "dataGridViewTextBoxColumn36";
		((DataGridViewBand)dataGridViewTextBoxColumn36).ReadOnly = true;
		dataGridViewTextBoxColumn36.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn36).Width = 550;
		val14.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn37).DefaultCellStyle = val14;
		((DataGridViewColumn)dataGridViewTextBoxColumn37).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn37).Name = "dataGridViewTextBoxColumn37";
		dataGridViewTextBoxColumn37.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn37).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn38).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn38).Name = "dataGridViewTextBoxColumn38";
		((DataGridViewBand)dataGridViewTextBoxColumn38).ReadOnly = true;
		dataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn38).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn39).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn39).Name = "dataGridViewTextBoxColumn39";
		dataGridViewTextBoxColumn39.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn39).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn40).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn40).Name = "dataGridViewTextBoxColumn40";
		((DataGridViewBand)dataGridViewTextBoxColumn40).ReadOnly = true;
		dataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn40).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn41).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn41).Name = "dataGridViewTextBoxColumn41";
		((DataGridViewBand)dataGridViewTextBoxColumn41).ReadOnly = true;
		dataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn41).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn42).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn42).Name = "dataGridViewTextBoxColumn42";
		((DataGridViewBand)dataGridViewTextBoxColumn42).ReadOnly = true;
		dataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn42).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn43).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn43).Name = "dataGridViewTextBoxColumn43";
		((DataGridViewBand)dataGridViewTextBoxColumn43).ReadOnly = true;
		dataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn43).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn44).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn44).Name = "dataGridViewTextBoxColumn44";
		((DataGridViewBand)dataGridViewTextBoxColumn44).ReadOnly = true;
		dataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn44).Width = 200;
		val15.Alignment = (DataGridViewContentAlignment)32;
		val15.BackColor = Color.FromArgb(192, 192, 255);
		val15.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn4).DefaultCellStyle = val15;
		dataGridViewButtonColumn4.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn4).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn4).Name = "dataGridViewButtonColumn4";
		dataGridViewButtonColumn4.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn4).Width = 50;
		val16.Alignment = (DataGridViewContentAlignment)32;
		val16.BackColor = Color.PowderBlue;
		val16.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val16.NullValue = false;
		val16.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn4).DefaultCellStyle = val16;
		((DataGridViewColumn)dataGridViewCheckBoxColumn4).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn4).Name = "dataGridViewCheckBoxColumn4";
		((DataGridViewColumn)dataGridViewCheckBoxColumn4).Width = 50;
		((Control)tabPage6).Controls.Add((Control)(object)dataGridView6);
		tabPage6.Location = new Point(4, 22);
		((Control)tabPage6).Name = "tabPage6";
		((Control)tabPage6).Padding = new Padding(3);
		((Control)tabPage6).Size = new Size(1425, 546);
		tabPage6.TabIndex = 5;
		((Control)tabPage6).Text = "tabPage6";
		tabPage6.UseVisualStyleBackColor = true;
		dataGridView6.AllowUserToAddRows = false;
		dataGridView6.AllowUserToDeleteRows = false;
		dataGridView6.AllowUserToResizeRows = false;
		dataGridView6.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView6.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn45,
			(DataGridViewColumn)dataGridViewTextBoxColumn46,
			(DataGridViewColumn)dataGridViewTextBoxColumn47,
			(DataGridViewColumn)dataGridViewTextBoxColumn48,
			(DataGridViewColumn)dataGridViewTextBoxColumn49,
			(DataGridViewColumn)dataGridViewTextBoxColumn50,
			(DataGridViewColumn)dataGridViewTextBoxColumn51,
			(DataGridViewColumn)dataGridViewTextBoxColumn52,
			(DataGridViewColumn)dataGridViewTextBoxColumn53,
			(DataGridViewColumn)dataGridViewTextBoxColumn54,
			(DataGridViewColumn)dataGridViewTextBoxColumn55,
			(DataGridViewColumn)dataGridViewButtonColumn5,
			(DataGridViewColumn)dataGridViewCheckBoxColumn5
		});
		((Control)dataGridView6).Dock = (DockStyle)5;
		dataGridView6.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView6).Location = new Point(3, 3);
		dataGridView6.MultiSelect = false;
		((Control)dataGridView6).Name = "dataGridView6";
		dataGridView6.RowTemplate.Height = 23;
		((Control)dataGridView6).Size = new Size(1419, 540);
		((Control)dataGridView6).TabIndex = 20;
		dataGridView6.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn45).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn45).Name = "dataGridViewTextBoxColumn45";
		((DataGridViewBand)dataGridViewTextBoxColumn45).ReadOnly = true;
		dataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn45).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn46).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn46).Name = "dataGridViewTextBoxColumn46";
		((DataGridViewBand)dataGridViewTextBoxColumn46).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn46).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn46).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn47).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn47).Name = "dataGridViewTextBoxColumn47";
		((DataGridViewBand)dataGridViewTextBoxColumn47).ReadOnly = true;
		dataGridViewTextBoxColumn47.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn47).Width = 550;
		val17.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn48).DefaultCellStyle = val17;
		((DataGridViewColumn)dataGridViewTextBoxColumn48).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn48).Name = "dataGridViewTextBoxColumn48";
		dataGridViewTextBoxColumn48.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn48).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn49).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn49).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn49).Name = "dataGridViewTextBoxColumn49";
		((DataGridViewBand)dataGridViewTextBoxColumn49).ReadOnly = true;
		dataGridViewTextBoxColumn49.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn49).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn50).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn50).Name = "dataGridViewTextBoxColumn50";
		dataGridViewTextBoxColumn50.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn50).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn51).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn51).Name = "dataGridViewTextBoxColumn51";
		((DataGridViewBand)dataGridViewTextBoxColumn51).ReadOnly = true;
		dataGridViewTextBoxColumn51.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn51).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn52).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn52).Name = "dataGridViewTextBoxColumn52";
		((DataGridViewBand)dataGridViewTextBoxColumn52).ReadOnly = true;
		dataGridViewTextBoxColumn52.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn52).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn53).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn53).Name = "dataGridViewTextBoxColumn53";
		((DataGridViewBand)dataGridViewTextBoxColumn53).ReadOnly = true;
		dataGridViewTextBoxColumn53.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn53).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn54).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn54).Name = "dataGridViewTextBoxColumn54";
		((DataGridViewBand)dataGridViewTextBoxColumn54).ReadOnly = true;
		dataGridViewTextBoxColumn54.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn54).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn55).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn55).Name = "dataGridViewTextBoxColumn55";
		((DataGridViewBand)dataGridViewTextBoxColumn55).ReadOnly = true;
		dataGridViewTextBoxColumn55.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn55).Width = 200;
		val18.Alignment = (DataGridViewContentAlignment)32;
		val18.BackColor = Color.FromArgb(192, 192, 255);
		val18.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn5).DefaultCellStyle = val18;
		dataGridViewButtonColumn5.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn5).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn5).Name = "dataGridViewButtonColumn5";
		dataGridViewButtonColumn5.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn5).Width = 50;
		val19.Alignment = (DataGridViewContentAlignment)32;
		val19.BackColor = Color.PowderBlue;
		val19.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val19.NullValue = false;
		val19.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn5).DefaultCellStyle = val19;
		((DataGridViewColumn)dataGridViewCheckBoxColumn5).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn5).Name = "dataGridViewCheckBoxColumn5";
		((DataGridViewColumn)dataGridViewCheckBoxColumn5).Width = 50;
		((Control)tabPage7).Controls.Add((Control)(object)dataGridView7);
		tabPage7.Location = new Point(4, 22);
		((Control)tabPage7).Name = "tabPage7";
		((Control)tabPage7).Padding = new Padding(3);
		((Control)tabPage7).Size = new Size(1425, 546);
		tabPage7.TabIndex = 6;
		((Control)tabPage7).Text = "tabPage7";
		tabPage7.UseVisualStyleBackColor = true;
		dataGridView7.AllowUserToAddRows = false;
		dataGridView7.AllowUserToDeleteRows = false;
		dataGridView7.AllowUserToResizeRows = false;
		dataGridView7.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView7.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView7.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn56,
			(DataGridViewColumn)dataGridViewTextBoxColumn57,
			(DataGridViewColumn)dataGridViewTextBoxColumn58,
			(DataGridViewColumn)dataGridViewTextBoxColumn59,
			(DataGridViewColumn)dataGridViewTextBoxColumn60,
			(DataGridViewColumn)dataGridViewTextBoxColumn61,
			(DataGridViewColumn)dataGridViewTextBoxColumn62,
			(DataGridViewColumn)dataGridViewTextBoxColumn63,
			(DataGridViewColumn)dataGridViewTextBoxColumn64,
			(DataGridViewColumn)dataGridViewTextBoxColumn65,
			(DataGridViewColumn)dataGridViewTextBoxColumn66,
			(DataGridViewColumn)dataGridViewButtonColumn6,
			(DataGridViewColumn)dataGridViewCheckBoxColumn6
		});
		((Control)dataGridView7).Dock = (DockStyle)5;
		dataGridView7.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView7).Location = new Point(3, 3);
		dataGridView7.MultiSelect = false;
		((Control)dataGridView7).Name = "dataGridView7";
		dataGridView7.RowTemplate.Height = 23;
		((Control)dataGridView7).Size = new Size(1419, 540);
		((Control)dataGridView7).TabIndex = 20;
		dataGridView7.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn56).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn56).Name = "dataGridViewTextBoxColumn56";
		((DataGridViewBand)dataGridViewTextBoxColumn56).ReadOnly = true;
		dataGridViewTextBoxColumn56.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn56).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn57).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn57).Name = "dataGridViewTextBoxColumn57";
		((DataGridViewBand)dataGridViewTextBoxColumn57).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn57).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn57).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn58).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn58).Name = "dataGridViewTextBoxColumn58";
		((DataGridViewBand)dataGridViewTextBoxColumn58).ReadOnly = true;
		dataGridViewTextBoxColumn58.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn58).Width = 550;
		val20.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn59).DefaultCellStyle = val20;
		((DataGridViewColumn)dataGridViewTextBoxColumn59).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn59).Name = "dataGridViewTextBoxColumn59";
		dataGridViewTextBoxColumn59.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn59).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn60).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn60).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn60).Name = "dataGridViewTextBoxColumn60";
		((DataGridViewBand)dataGridViewTextBoxColumn60).ReadOnly = true;
		dataGridViewTextBoxColumn60.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn60).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn61).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn61).Name = "dataGridViewTextBoxColumn61";
		dataGridViewTextBoxColumn61.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn61).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn62).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn62).Name = "dataGridViewTextBoxColumn62";
		((DataGridViewBand)dataGridViewTextBoxColumn62).ReadOnly = true;
		dataGridViewTextBoxColumn62.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn62).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn63).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn63).Name = "dataGridViewTextBoxColumn63";
		((DataGridViewBand)dataGridViewTextBoxColumn63).ReadOnly = true;
		dataGridViewTextBoxColumn63.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn63).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn64).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn64).Name = "dataGridViewTextBoxColumn64";
		((DataGridViewBand)dataGridViewTextBoxColumn64).ReadOnly = true;
		dataGridViewTextBoxColumn64.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn64).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn65).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn65).Name = "dataGridViewTextBoxColumn65";
		((DataGridViewBand)dataGridViewTextBoxColumn65).ReadOnly = true;
		dataGridViewTextBoxColumn65.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn65).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn66).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn66).Name = "dataGridViewTextBoxColumn66";
		((DataGridViewBand)dataGridViewTextBoxColumn66).ReadOnly = true;
		dataGridViewTextBoxColumn66.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn66).Width = 200;
		val21.Alignment = (DataGridViewContentAlignment)32;
		val21.BackColor = Color.FromArgb(192, 192, 255);
		val21.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn6).DefaultCellStyle = val21;
		dataGridViewButtonColumn6.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn6).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn6).Name = "dataGridViewButtonColumn6";
		dataGridViewButtonColumn6.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn6).Width = 50;
		val22.Alignment = (DataGridViewContentAlignment)32;
		val22.BackColor = Color.PowderBlue;
		val22.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val22.NullValue = false;
		val22.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn6).DefaultCellStyle = val22;
		((DataGridViewColumn)dataGridViewCheckBoxColumn6).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn6).Name = "dataGridViewCheckBoxColumn6";
		((DataGridViewColumn)dataGridViewCheckBoxColumn6).Width = 50;
		((Control)tabPage8).Controls.Add((Control)(object)dataGridView8);
		tabPage8.Location = new Point(4, 22);
		((Control)tabPage8).Name = "tabPage8";
		((Control)tabPage8).Padding = new Padding(3);
		((Control)tabPage8).Size = new Size(1425, 546);
		tabPage8.TabIndex = 7;
		((Control)tabPage8).Text = "tabPage8";
		tabPage8.UseVisualStyleBackColor = true;
		dataGridView8.AllowUserToAddRows = false;
		dataGridView8.AllowUserToDeleteRows = false;
		dataGridView8.AllowUserToResizeRows = false;
		dataGridView8.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView8.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView8.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn67,
			(DataGridViewColumn)dataGridViewTextBoxColumn68,
			(DataGridViewColumn)dataGridViewTextBoxColumn69,
			(DataGridViewColumn)dataGridViewTextBoxColumn70,
			(DataGridViewColumn)dataGridViewTextBoxColumn71,
			(DataGridViewColumn)dataGridViewTextBoxColumn72,
			(DataGridViewColumn)dataGridViewTextBoxColumn73,
			(DataGridViewColumn)dataGridViewTextBoxColumn74,
			(DataGridViewColumn)dataGridViewTextBoxColumn75,
			(DataGridViewColumn)dataGridViewTextBoxColumn76,
			(DataGridViewColumn)dataGridViewTextBoxColumn77,
			(DataGridViewColumn)dataGridViewButtonColumn7,
			(DataGridViewColumn)dataGridViewCheckBoxColumn7
		});
		((Control)dataGridView8).Dock = (DockStyle)5;
		dataGridView8.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView8).Location = new Point(3, 3);
		dataGridView8.MultiSelect = false;
		((Control)dataGridView8).Name = "dataGridView8";
		dataGridView8.RowTemplate.Height = 23;
		((Control)dataGridView8).Size = new Size(1419, 540);
		((Control)dataGridView8).TabIndex = 20;
		dataGridView8.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn67).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn67).Name = "dataGridViewTextBoxColumn67";
		((DataGridViewBand)dataGridViewTextBoxColumn67).ReadOnly = true;
		dataGridViewTextBoxColumn67.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn67).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn68).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn68).Name = "dataGridViewTextBoxColumn68";
		((DataGridViewBand)dataGridViewTextBoxColumn68).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn68).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn68).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn69).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn69).Name = "dataGridViewTextBoxColumn69";
		((DataGridViewBand)dataGridViewTextBoxColumn69).ReadOnly = true;
		dataGridViewTextBoxColumn69.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn69).Width = 550;
		val23.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn70).DefaultCellStyle = val23;
		((DataGridViewColumn)dataGridViewTextBoxColumn70).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn70).Name = "dataGridViewTextBoxColumn70";
		dataGridViewTextBoxColumn70.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn70).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn71).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn71).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn71).Name = "dataGridViewTextBoxColumn71";
		((DataGridViewBand)dataGridViewTextBoxColumn71).ReadOnly = true;
		dataGridViewTextBoxColumn71.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn71).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn72).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn72).Name = "dataGridViewTextBoxColumn72";
		dataGridViewTextBoxColumn72.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn72).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn73).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn73).Name = "dataGridViewTextBoxColumn73";
		((DataGridViewBand)dataGridViewTextBoxColumn73).ReadOnly = true;
		dataGridViewTextBoxColumn73.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn73).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn74).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn74).Name = "dataGridViewTextBoxColumn74";
		((DataGridViewBand)dataGridViewTextBoxColumn74).ReadOnly = true;
		dataGridViewTextBoxColumn74.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn74).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn75).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn75).Name = "dataGridViewTextBoxColumn75";
		((DataGridViewBand)dataGridViewTextBoxColumn75).ReadOnly = true;
		dataGridViewTextBoxColumn75.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn75).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn76).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn76).Name = "dataGridViewTextBoxColumn76";
		((DataGridViewBand)dataGridViewTextBoxColumn76).ReadOnly = true;
		dataGridViewTextBoxColumn76.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn76).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn77).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn77).Name = "dataGridViewTextBoxColumn77";
		((DataGridViewBand)dataGridViewTextBoxColumn77).ReadOnly = true;
		dataGridViewTextBoxColumn77.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn77).Width = 200;
		val24.Alignment = (DataGridViewContentAlignment)32;
		val24.BackColor = Color.FromArgb(192, 192, 255);
		val24.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn7).DefaultCellStyle = val24;
		dataGridViewButtonColumn7.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn7).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn7).Name = "dataGridViewButtonColumn7";
		dataGridViewButtonColumn7.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn7).Width = 50;
		val25.Alignment = (DataGridViewContentAlignment)32;
		val25.BackColor = Color.PowderBlue;
		val25.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val25.NullValue = false;
		val25.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn7).DefaultCellStyle = val25;
		((DataGridViewColumn)dataGridViewCheckBoxColumn7).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn7).Name = "dataGridViewCheckBoxColumn7";
		((DataGridViewColumn)dataGridViewCheckBoxColumn7).Width = 50;
		((Control)tabPage9).Controls.Add((Control)(object)dataGridView9);
		tabPage9.Location = new Point(4, 22);
		((Control)tabPage9).Name = "tabPage9";
		((Control)tabPage9).Padding = new Padding(3);
		((Control)tabPage9).Size = new Size(1425, 546);
		tabPage9.TabIndex = 8;
		((Control)tabPage9).Text = "tabPage9";
		tabPage9.UseVisualStyleBackColor = true;
		dataGridView9.AllowUserToAddRows = false;
		dataGridView9.AllowUserToDeleteRows = false;
		dataGridView9.AllowUserToResizeRows = false;
		dataGridView9.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView9.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn78,
			(DataGridViewColumn)dataGridViewTextBoxColumn79,
			(DataGridViewColumn)dataGridViewTextBoxColumn80,
			(DataGridViewColumn)dataGridViewTextBoxColumn81,
			(DataGridViewColumn)dataGridViewTextBoxColumn82,
			(DataGridViewColumn)dataGridViewTextBoxColumn83,
			(DataGridViewColumn)dataGridViewTextBoxColumn84,
			(DataGridViewColumn)dataGridViewTextBoxColumn85,
			(DataGridViewColumn)dataGridViewTextBoxColumn86,
			(DataGridViewColumn)dataGridViewTextBoxColumn87,
			(DataGridViewColumn)dataGridViewTextBoxColumn88,
			(DataGridViewColumn)dataGridViewButtonColumn8,
			(DataGridViewColumn)dataGridViewCheckBoxColumn8
		});
		((Control)dataGridView9).Dock = (DockStyle)5;
		dataGridView9.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView9).Location = new Point(3, 3);
		dataGridView9.MultiSelect = false;
		((Control)dataGridView9).Name = "dataGridView9";
		dataGridView9.RowTemplate.Height = 23;
		((Control)dataGridView9).Size = new Size(1419, 540);
		((Control)dataGridView9).TabIndex = 20;
		dataGridView9.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn78).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn78).Name = "dataGridViewTextBoxColumn78";
		((DataGridViewBand)dataGridViewTextBoxColumn78).ReadOnly = true;
		dataGridViewTextBoxColumn78.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn78).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn79).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn79).Name = "dataGridViewTextBoxColumn79";
		((DataGridViewBand)dataGridViewTextBoxColumn79).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn79).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn79).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn80).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn80).Name = "dataGridViewTextBoxColumn80";
		((DataGridViewBand)dataGridViewTextBoxColumn80).ReadOnly = true;
		dataGridViewTextBoxColumn80.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn80).Width = 550;
		val26.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn81).DefaultCellStyle = val26;
		((DataGridViewColumn)dataGridViewTextBoxColumn81).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn81).Name = "dataGridViewTextBoxColumn81";
		dataGridViewTextBoxColumn81.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn81).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn82).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn82).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn82).Name = "dataGridViewTextBoxColumn82";
		((DataGridViewBand)dataGridViewTextBoxColumn82).ReadOnly = true;
		dataGridViewTextBoxColumn82.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn82).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn83).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn83).Name = "dataGridViewTextBoxColumn83";
		dataGridViewTextBoxColumn83.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn83).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn84).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn84).Name = "dataGridViewTextBoxColumn84";
		((DataGridViewBand)dataGridViewTextBoxColumn84).ReadOnly = true;
		dataGridViewTextBoxColumn84.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn84).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn85).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn85).Name = "dataGridViewTextBoxColumn85";
		((DataGridViewBand)dataGridViewTextBoxColumn85).ReadOnly = true;
		dataGridViewTextBoxColumn85.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn85).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn86).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn86).Name = "dataGridViewTextBoxColumn86";
		((DataGridViewBand)dataGridViewTextBoxColumn86).ReadOnly = true;
		dataGridViewTextBoxColumn86.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn86).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn87).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn87).Name = "dataGridViewTextBoxColumn87";
		((DataGridViewBand)dataGridViewTextBoxColumn87).ReadOnly = true;
		dataGridViewTextBoxColumn87.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn87).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn88).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn88).Name = "dataGridViewTextBoxColumn88";
		((DataGridViewBand)dataGridViewTextBoxColumn88).ReadOnly = true;
		dataGridViewTextBoxColumn88.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn88).Width = 200;
		val27.Alignment = (DataGridViewContentAlignment)32;
		val27.BackColor = Color.FromArgb(192, 192, 255);
		val27.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn8).DefaultCellStyle = val27;
		dataGridViewButtonColumn8.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn8).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn8).Name = "dataGridViewButtonColumn8";
		dataGridViewButtonColumn8.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn8).Width = 50;
		val28.Alignment = (DataGridViewContentAlignment)32;
		val28.BackColor = Color.PowderBlue;
		val28.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val28.NullValue = false;
		val28.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn8).DefaultCellStyle = val28;
		((DataGridViewColumn)dataGridViewCheckBoxColumn8).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn8).Name = "dataGridViewCheckBoxColumn8";
		((DataGridViewColumn)dataGridViewCheckBoxColumn8).Width = 50;
		((Control)tabPage10).Controls.Add((Control)(object)dataGridView10);
		tabPage10.Location = new Point(4, 22);
		((Control)tabPage10).Name = "tabPage10";
		((Control)tabPage10).Padding = new Padding(3);
		((Control)tabPage10).Size = new Size(1425, 546);
		tabPage10.TabIndex = 9;
		((Control)tabPage10).Text = "tabPage10";
		tabPage10.UseVisualStyleBackColor = true;
		dataGridView10.AllowUserToAddRows = false;
		dataGridView10.AllowUserToDeleteRows = false;
		dataGridView10.AllowUserToResizeRows = false;
		dataGridView10.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView10.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView10.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn89,
			(DataGridViewColumn)dataGridViewTextBoxColumn90,
			(DataGridViewColumn)dataGridViewTextBoxColumn91,
			(DataGridViewColumn)dataGridViewTextBoxColumn92,
			(DataGridViewColumn)dataGridViewTextBoxColumn93,
			(DataGridViewColumn)dataGridViewTextBoxColumn94,
			(DataGridViewColumn)dataGridViewTextBoxColumn95,
			(DataGridViewColumn)dataGridViewTextBoxColumn96,
			(DataGridViewColumn)dataGridViewTextBoxColumn97,
			(DataGridViewColumn)dataGridViewTextBoxColumn98,
			(DataGridViewColumn)dataGridViewTextBoxColumn99,
			(DataGridViewColumn)dataGridViewButtonColumn9,
			(DataGridViewColumn)dataGridViewCheckBoxColumn9
		});
		((Control)dataGridView10).Dock = (DockStyle)5;
		dataGridView10.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView10).Location = new Point(3, 3);
		dataGridView10.MultiSelect = false;
		((Control)dataGridView10).Name = "dataGridView10";
		dataGridView10.RowTemplate.Height = 23;
		((Control)dataGridView10).Size = new Size(1419, 540);
		((Control)dataGridView10).TabIndex = 20;
		dataGridView10.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn89).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn89).Name = "dataGridViewTextBoxColumn89";
		((DataGridViewBand)dataGridViewTextBoxColumn89).ReadOnly = true;
		dataGridViewTextBoxColumn89.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn89).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn90).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn90).Name = "dataGridViewTextBoxColumn90";
		((DataGridViewBand)dataGridViewTextBoxColumn90).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn90).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn90).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn91).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn91).Name = "dataGridViewTextBoxColumn91";
		((DataGridViewBand)dataGridViewTextBoxColumn91).ReadOnly = true;
		dataGridViewTextBoxColumn91.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn91).Width = 550;
		val29.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn92).DefaultCellStyle = val29;
		((DataGridViewColumn)dataGridViewTextBoxColumn92).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn92).Name = "dataGridViewTextBoxColumn92";
		dataGridViewTextBoxColumn92.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn92).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn93).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn93).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn93).Name = "dataGridViewTextBoxColumn93";
		((DataGridViewBand)dataGridViewTextBoxColumn93).ReadOnly = true;
		dataGridViewTextBoxColumn93.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn93).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn94).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn94).Name = "dataGridViewTextBoxColumn94";
		dataGridViewTextBoxColumn94.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn94).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn95).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn95).Name = "dataGridViewTextBoxColumn95";
		((DataGridViewBand)dataGridViewTextBoxColumn95).ReadOnly = true;
		dataGridViewTextBoxColumn95.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn95).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn96).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn96).Name = "dataGridViewTextBoxColumn96";
		((DataGridViewBand)dataGridViewTextBoxColumn96).ReadOnly = true;
		dataGridViewTextBoxColumn96.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn96).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn97).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn97).Name = "dataGridViewTextBoxColumn97";
		((DataGridViewBand)dataGridViewTextBoxColumn97).ReadOnly = true;
		dataGridViewTextBoxColumn97.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn97).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn98).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn98).Name = "dataGridViewTextBoxColumn98";
		((DataGridViewBand)dataGridViewTextBoxColumn98).ReadOnly = true;
		dataGridViewTextBoxColumn98.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn98).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn99).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn99).Name = "dataGridViewTextBoxColumn99";
		((DataGridViewBand)dataGridViewTextBoxColumn99).ReadOnly = true;
		dataGridViewTextBoxColumn99.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn99).Width = 200;
		val30.Alignment = (DataGridViewContentAlignment)32;
		val30.BackColor = Color.FromArgb(192, 192, 255);
		val30.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn9).DefaultCellStyle = val30;
		dataGridViewButtonColumn9.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn9).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn9).Name = "dataGridViewButtonColumn9";
		dataGridViewButtonColumn9.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn9).Width = 50;
		val31.Alignment = (DataGridViewContentAlignment)32;
		val31.BackColor = Color.PowderBlue;
		val31.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val31.NullValue = false;
		val31.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn9).DefaultCellStyle = val31;
		((DataGridViewColumn)dataGridViewCheckBoxColumn9).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn9).Name = "dataGridViewCheckBoxColumn9";
		((DataGridViewColumn)dataGridViewCheckBoxColumn9).Width = 50;
		((Control)tabPage11).Controls.Add((Control)(object)dataGridView11);
		tabPage11.Location = new Point(4, 22);
		((Control)tabPage11).Name = "tabPage11";
		((Control)tabPage11).Padding = new Padding(3);
		((Control)tabPage11).Size = new Size(1425, 546);
		tabPage11.TabIndex = 10;
		((Control)tabPage11).Text = "tabPage11";
		tabPage11.UseVisualStyleBackColor = true;
		dataGridView11.AllowUserToAddRows = false;
		dataGridView11.AllowUserToDeleteRows = false;
		dataGridView11.AllowUserToResizeRows = false;
		dataGridView11.ClipboardCopyMode = (DataGridViewClipboardCopyMode)0;
		dataGridView11.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dataGridView11.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)dataGridViewTextBoxColumn100,
			(DataGridViewColumn)dataGridViewTextBoxColumn101,
			(DataGridViewColumn)dataGridViewTextBoxColumn102,
			(DataGridViewColumn)dataGridViewTextBoxColumn103,
			(DataGridViewColumn)dataGridViewTextBoxColumn104,
			(DataGridViewColumn)dataGridViewTextBoxColumn105,
			(DataGridViewColumn)dataGridViewTextBoxColumn106,
			(DataGridViewColumn)dataGridViewTextBoxColumn107,
			(DataGridViewColumn)dataGridViewTextBoxColumn108,
			(DataGridViewColumn)dataGridViewTextBoxColumn109,
			(DataGridViewColumn)dataGridViewTextBoxColumn110,
			(DataGridViewColumn)dataGridViewButtonColumn10,
			(DataGridViewColumn)dataGridViewCheckBoxColumn10
		});
		((Control)dataGridView11).Dock = (DockStyle)5;
		dataGridView11.EditMode = (DataGridViewEditMode)0;
		((Control)dataGridView11).Location = new Point(3, 3);
		dataGridView11.MultiSelect = false;
		((Control)dataGridView11).Name = "dataGridView11";
		dataGridView11.RowTemplate.Height = 23;
		((Control)dataGridView11).Size = new Size(1419, 540);
		((Control)dataGridView11).TabIndex = 20;
		dataGridView11.CellContentClick += new DataGridViewCellEventHandler(dataGridView2_CellContentClick);
		((DataGridViewColumn)dataGridViewTextBoxColumn100).HeaderText = "No.";
		((DataGridViewColumn)dataGridViewTextBoxColumn100).Name = "dataGridViewTextBoxColumn100";
		((DataGridViewBand)dataGridViewTextBoxColumn100).ReadOnly = true;
		dataGridViewTextBoxColumn100.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn100).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn101).HeaderText = "EE Address";
		((DataGridViewColumn)dataGridViewTextBoxColumn101).Name = "dataGridViewTextBoxColumn101";
		((DataGridViewBand)dataGridViewTextBoxColumn101).ReadOnly = true;
		((DataGridViewColumn)dataGridViewTextBoxColumn101).ToolTipText = "点击此处，可以进行排序，排序完成再保存下即可";
		((DataGridViewColumn)dataGridViewTextBoxColumn101).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn102).HeaderText = "Parameter name";
		((DataGridViewColumn)dataGridViewTextBoxColumn102).Name = "dataGridViewTextBoxColumn102";
		((DataGridViewBand)dataGridViewTextBoxColumn102).ReadOnly = true;
		dataGridViewTextBoxColumn102.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn102).Width = 550;
		val32.BackColor = Color.Lavender;
		((DataGridViewBand)dataGridViewTextBoxColumn103).DefaultCellStyle = val32;
		((DataGridViewColumn)dataGridViewTextBoxColumn103).HeaderText = "Set parameters";
		((DataGridViewColumn)dataGridViewTextBoxColumn103).Name = "dataGridViewTextBoxColumn103";
		dataGridViewTextBoxColumn103.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn103).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn104).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)dataGridViewTextBoxColumn104).HeaderText = "Current value";
		((DataGridViewColumn)dataGridViewTextBoxColumn104).Name = "dataGridViewTextBoxColumn104";
		((DataGridViewBand)dataGridViewTextBoxColumn104).ReadOnly = true;
		dataGridViewTextBoxColumn104.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn104).Width = 53;
		((DataGridViewColumn)dataGridViewTextBoxColumn105).HeaderText = "Conversion";
		((DataGridViewColumn)dataGridViewTextBoxColumn105).Name = "dataGridViewTextBoxColumn105";
		dataGridViewTextBoxColumn105.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn105).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn106).HeaderText = "Default";
		((DataGridViewColumn)dataGridViewTextBoxColumn106).Name = "dataGridViewTextBoxColumn106";
		((DataGridViewBand)dataGridViewTextBoxColumn106).ReadOnly = true;
		dataGridViewTextBoxColumn106.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn106).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn107).HeaderText = "Min";
		((DataGridViewColumn)dataGridViewTextBoxColumn107).Name = "dataGridViewTextBoxColumn107";
		((DataGridViewBand)dataGridViewTextBoxColumn107).ReadOnly = true;
		dataGridViewTextBoxColumn107.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn107).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn108).HeaderText = "Max";
		((DataGridViewColumn)dataGridViewTextBoxColumn108).Name = "dataGridViewTextBoxColumn108";
		((DataGridViewBand)dataGridViewTextBoxColumn108).ReadOnly = true;
		dataGridViewTextBoxColumn108.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn108).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn109).HeaderText = "Unit";
		((DataGridViewColumn)dataGridViewTextBoxColumn109).Name = "dataGridViewTextBoxColumn109";
		((DataGridViewBand)dataGridViewTextBoxColumn109).ReadOnly = true;
		dataGridViewTextBoxColumn109.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn109).Width = 50;
		((DataGridViewColumn)dataGridViewTextBoxColumn110).HeaderText = "Remarks";
		((DataGridViewColumn)dataGridViewTextBoxColumn110).Name = "dataGridViewTextBoxColumn110";
		((DataGridViewBand)dataGridViewTextBoxColumn110).ReadOnly = true;
		dataGridViewTextBoxColumn110.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)dataGridViewTextBoxColumn110).Width = 200;
		val33.Alignment = (DataGridViewContentAlignment)32;
		val33.BackColor = Color.FromArgb(192, 192, 255);
		val33.SelectionBackColor = Color.Green;
		((DataGridViewBand)dataGridViewButtonColumn10).DefaultCellStyle = val33;
		dataGridViewButtonColumn10.FlatStyle = (FlatStyle)0;
		((DataGridViewColumn)dataGridViewButtonColumn10).HeaderText = "Write Button";
		((DataGridViewColumn)dataGridViewButtonColumn10).Name = "dataGridViewButtonColumn10";
		dataGridViewButtonColumn10.Text = "Write";
		((DataGridViewColumn)dataGridViewButtonColumn10).Width = 50;
		val34.Alignment = (DataGridViewContentAlignment)32;
		val34.BackColor = Color.PowderBlue;
		val34.Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		val34.NullValue = false;
		val34.SelectionBackColor = Color.PowderBlue;
		((DataGridViewBand)dataGridViewCheckBoxColumn10).DefaultCellStyle = val34;
		((DataGridViewColumn)dataGridViewCheckBoxColumn10).HeaderText = "Enable";
		((DataGridViewColumn)dataGridViewCheckBoxColumn10).Name = "dataGridViewCheckBoxColumn10";
		((DataGridViewColumn)dataGridViewCheckBoxColumn10).Width = 50;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1433, 661);
		((Control)this).Controls.Add((Control)(object)panel2);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Control)this).Name = "EEsetting";
		((Control)this).Text = "EEsetting";
		((Form)this).FormClosed += new FormClosedEventHandler(EEsetting_FormClosed);
		((Form)this).Load += EEsetting_Load;
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)panel2).ResumeLayout(false);
		((Control)tabControl1).ResumeLayout(false);
		((Control)tabPage1).ResumeLayout(false);
		((ISupportInitialize)dataGridView1).EndInit();
		((Control)tabPage2).ResumeLayout(false);
		((ISupportInitialize)dataGridView2).EndInit();
		((Control)tabPage3).ResumeLayout(false);
		((ISupportInitialize)dataGridView3).EndInit();
		((Control)tabPage4).ResumeLayout(false);
		((ISupportInitialize)dataGridView4).EndInit();
		((Control)tabPage5).ResumeLayout(false);
		((ISupportInitialize)dataGridView5).EndInit();
		((Control)tabPage6).ResumeLayout(false);
		((ISupportInitialize)dataGridView6).EndInit();
		((Control)tabPage7).ResumeLayout(false);
		((ISupportInitialize)dataGridView7).EndInit();
		((Control)tabPage8).ResumeLayout(false);
		((ISupportInitialize)dataGridView8).EndInit();
		((Control)tabPage9).ResumeLayout(false);
		((ISupportInitialize)dataGridView9).EndInit();
		((Control)tabPage10).ResumeLayout(false);
		((ISupportInitialize)dataGridView10).EndInit();
		((Control)tabPage11).ResumeLayout(false);
		((ISupportInitialize)dataGridView11).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
