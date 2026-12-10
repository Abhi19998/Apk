using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MegSoft.Properties;
using Microsoft.VisualBasic;
using YourNamespace;

namespace MegSoft;

public class BaseMainWindow : Form
{
	public static int[] CompressorParam = new int[24];

	public static byte[] pInfo = new byte[64];

	private const byte sIDX = 30;

	private byte[] RecvBuf = new byte[2048];

	private int RecvFrame;

	private int ErrorData;

	private int ProtectData;

	private int LimitData;

	private byte DownFeqData;

	private string OduErrorCode = "";

	private int FanipmTemp;

	private Monitor monitor;

	private EeOpration EeOprationInterfance;

	private Expert expert;

	private WiFiDataForm wiFiDataForm;

	private ReportSetting reportseeting;

	private Theme theme;

	private CtrlForm DebugForm;

	private PortSetting portsetting;

	private List<string> _lastPorts = new List<string>();

	private DateTime _lastUpdate = DateTime.MinValue;

	private string _lastSelectedPort;

	private LogFileProcess LogFileDelegate;

	private bool lastCommunicateStatus;

	private int lastCommunicateTime = 10;

	private int DataUpdateFlag;

	private int CurveUpdateSec;

	private Curve.CurveValue[] cvalue = new Curve.CurveValue[18];

	private bool bHaveChart;

	private Curve RealChart = new Curve();

	private Curve.CurveValue[] Report_cvalue = new Curve.CurveValue[68];

	private int RealFreq;

	private int CompRpm;

	private byte CompNameReadFlag;

	private int NoComSec;

	private bool EeErrorQuerey;

	private int ChecksumRefreshSec;

	private int ReportOutputTime;

	private string Theme_Color = "Green";

	private ushort DATABYTENUM = 5;

	private string strs;

	private bool OutputFlag;

	private string filenameCopy;

	private EmbeddedExeManager _exeManager = new EmbeddedExeManager();

	private IContainer components;

	private Label label2;

	private PictureBox pictureBox_Led;

	private Label labelRealTime;

	private Timer timer_time;

	public SerialPort SerialPort1;

	private LineControl lineControl1;

	private LineControl lineControl2;

	private Label Label_PortName;

	private SplitContainer splitContainer1;

	private Panel panel_Menu;

	private Button Bt_DebugMode;

	private Button Bt_Theme;

	private Button Bt_Export;

	private Button Bt_expert;

	private Button Bt_EepromOpration;

	private Button Bt_Curve;

	private Button Bt_Monitor;

	private Button Bt_SerialOpen;

	private Label MegLabel;

	private Button Bt_SerialPort;

	private Button Bt_Anlysis;

	private static byte LastStopReason;

	private static byte LastSystemOnOff;

	private static byte BackDefrostFlag;

	private static byte BackReturnOilFlag;

	private static byte BackMildewFlag;

	private static byte BackECOFlag;

	private static byte BackForeverStopFlag;

	private static int BackFailureID;

	private static int BackProtectID;

	private static int BackLimitedID;

	private static int BackDownID;

	private static byte BackSysMode = 0;

	private static int FailureID;

	private static int ProtectID;

	private static byte LimitedID;

	private static byte DownID;

	private static byte SysMode;

	private static byte ProtectWindQ;

	private static byte ProtectWindS;

	public static string Disp_BasePlatform()
	{
		string text = "";
		return (pInfo[1] & 0xF0) switch
		{
			16 => "TI_F2802x", 
			32 => "TI_F2803x", 
			48 => "TI_F28002x", 
			64 => "Rx23Tx", 
			80 => "TI_F280013x", 
			96 => "HX_280013x", 
			112 => "Rx26T", 
			_ => "undefine", 
		};
	}

	public static byte GetWorkMode(string str)
	{
		byte result = 0;
		if (str == "待机模式")
		{
			result = 0;
		}
		if (str == "送风模式")
		{
			result = 3;
		}
		if (str == "制冷模式")
		{
			result = 1;
		}
		if (str == "除湿模式")
		{
			result = 4;
		}
		if (str == "制热模式")
		{
			result = 2;
		}
		if (str == "工装模式")
		{
			result = 5;
		}
		return result;
	}

	public static string GetFanlevel()
	{
		string result = "";
		if (pInfo[22] <= 10)
		{
			result = ((pInfo[22] == 1) ? "Low" : ((pInfo[22] == 2) ? "Middle" : ((pInfo[22] != 3) ? "Stop" : "High")));
		}
		return result;
	}

	public static byte GetSetTemp(string str)
	{
		return byte.Parse(str);
	}

	public static string Disp_WorkMode()
	{
		string text = "";
		return pInfo[2] switch
		{
			0 => "Standby", 
			1 => "Cool", 
			2 => "Heat", 
			3 => "Fan", 
			4 => "Dry", 
			5 => "None", 
			6 => "None", 
			7 => "Test", 
			8 => "Tool", 
			_ => "Fault", 
		};
	}

	public static string DisInnerFan(byte FanMode)
	{
		string text = "";
		return FanMode switch
		{
			0 => "Stop", 
			1 => "Weak", 
			2 => "SiLence", 
			3 => "Low", 
			4 => "Middle", 
			5 => "High", 
			6 => "Turbo", 
			_ => "Stop", 
		};
	}

	public static string Disp_ProductType()
	{
		string text = "";
		return (pInfo[32] >> 4) switch
		{
			1 => "Min", 
			2 => "Middle", 
			3 => "Rated", 
			4 => "Max", 
			5 => "LowTemp", 
			6 => "Force", 
			_ => "None", 
		};
	}

	public static string GetModelType(byte Type)
	{
		return "MachineType" + Type;
	}

	public static string GetCompType()
	{
		int num = 0;
		byte[] array = new byte[16];
		for (num = 0; num < 16; num++)
		{
			array[num] = pInfo[2 + num];
		}
		return Encoding.UTF8.GetString(array);
	}

	public static string GetFanType()
	{
		int num = 0;
		byte[] array = new byte[20];
		for (num = 0; num < 20; num++)
		{
			array[num] = pInfo[2 + num];
		}
		return Encoding.UTF8.GetString(array);
	}

	public static string Disp_ErrorCodeInfo()
	{
		string text = pInfo[17].ToString();
		return pInfo[17] switch
		{
			1 => "OverCurr-1", 
			2 => "OverCurr-2", 
			3 => "OverCurr-3", 
			4 => "OverVolt-1", 
			5 => "OverVolt-2", 
			6 => "OverVolt-3", 
			7 => "UnderVolt", 
			8 => "StepOut", 
			9 => "PhaseLoss", 
			10 => "IPMProtect", 
			16 => "Reverse", 
			19 => "CurrAbnormal", 
			_ => "", 
		};
	}

	public static string Disp_IDUFanErrorCodeInfo()
	{
		string text = pInfo[17].ToString();
		return pInfo[17] switch
		{
			61 => "OverCurr", 
			65 => "OverVolt", 
			67 => "UnderVolt", 
			68 => "StepOut-1", 
			69 => "PhaseLoss", 
			70 => "IPMProtect", 
			72 => "StepOut-2", 
			73 => "StepOut-3", 
			79 => "CurrAbnormal", 
			_ => "", 
		};
	}

	public static string Disp_ODUFanErrorCodeInfo()
	{
		string text = pInfo[19].ToString();
		return pInfo[19] switch
		{
			61 => "OverCurr", 
			64 => "OverVolt-1", 
			65 => "OverVolt-2", 
			66 => "OverVolt-3", 
			67 => "UnderVolt", 
			68 => "StepOut-1", 
			69 => "PhaseLoss", 
			70 => "IPMProtect", 
			72 => "StepOut-2", 
			73 => "StepOut-3", 
			76 => "Reverse", 
			79 => "CurrAbnormal", 
			80 => "Locked-Rotor", 
			81 => "StartUpFail", 
			82 => "HardOverCurr", 
			_ => "", 
		};
	}

	public static string Disp_TempdiffArea()
	{
		string result = "";
		switch (pInfo[24])
		{
		case 1:
			result = "A_area";
			break;
		case 2:
			result = "B_area";
			break;
		case 3:
			result = "C_area";
			break;
		case 4:
			result = "D_area";
			break;
		case 5:
			result = "E_area";
			break;
		case 6:
			result = "F_area";
			break;
		case 7:
			result = "G_area";
			break;
		case 8:
			result = "H_area";
			break;
		case 9:
			result = "I_area";
			break;
		case 10:
			result = "J_area";
			break;
		case 11:
			result = "k_area";
			break;
		}
		return result;
	}

	public static string Disp_BreakState(int BreakType)
	{
		string result = "";
		if ((BreakType & 0x80) > 0)
		{
			result = "IPM";
		}
		if ((BreakType & 0x40) > 0)
		{
			result = "Compressor";
		}
		if ((BreakType & 0x20) > 0)
		{
			result = "OutFan";
		}
		if ((BreakType & 0x10) > 0)
		{
			result = "Communication";
		}
		if ((BreakType & 8) > 0)
		{
			result = "Td Sensor";
		}
		if ((BreakType & 4) > 0)
		{
			result = "Tc Sensor";
		}
		if ((BreakType & 2) > 0)
		{
			result = "Ta Sensor";
		}
		if ((BreakType & 1) > 0)
		{
			result = "Select Type";
		}
		if ((BreakType & 0x4000) > 0)
		{
			result = "Td Permanent";
		}
		if ((BreakType & 0x2000) > 0)
		{
			result = "DCCur Permanent";
		}
		if ((BreakType & 0x1000) > 0)
		{
			result = "Comp Start Fault";
		}
		if ((BreakType & 0x800) > 0)
		{
			result = "Leak fluorine";
		}
		if ((BreakType & 0x400) > 0)
		{
			result = "Tsu Sensor";
		}
		if ((BreakType & 0x200) > 0)
		{
			result = "Comm to SC";
		}
		if ((BreakType & 0x100) > 0)
		{
			result = "DcFan IPM";
		}
		return result;
	}

	public static string Disp_ErrorCode(int BreakType)
	{
		string result = "";
		if ((BreakType & 0x80) > 0)
		{
			result = "IPM";
		}
		if ((BreakType & 0x40) > 0)
		{
			result = "ressor";
		}
		if ((BreakType & 0x20) > 0)
		{
			result = "OutFan";
		}
		if ((BreakType & 0x10) > 0)
		{
			result = "Communication";
		}
		if ((BreakType & 8) > 0)
		{
			result = "Td Sensor";
		}
		if ((BreakType & 4) > 0)
		{
			result = "Tc Sensor";
		}
		if ((BreakType & 2) > 0)
		{
			result = "Ta Sensor";
		}
		if ((BreakType & 1) > 0)
		{
			result = "Select Type";
		}
		if ((BreakType & 0x4000) > 0)
		{
			result = "Td Permanent";
		}
		if ((BreakType & 0x2000) > 0)
		{
			result = "DCCur Permanent";
		}
		if ((BreakType & 0x1000) > 0)
		{
			result = "Comp Start Fault";
		}
		if ((BreakType & 0x800) > 0)
		{
			result = "fluorine";
		}
		if ((BreakType & 0x400) > 0)
		{
			result = "Sensor";
		}
		if ((BreakType & 0x200) > 0)
		{
			result = "Comm to SC";
		}
		if ((BreakType & 0x100) > 0)
		{
			result = "DcFan IPM";
		}
		return result;
	}

	public static string DisProtectState(int ProtectType)
	{
		string result = "";
		if ((ProtectType & 0x80) > 0)
		{
			result = "Td Protect";
		}
		if ((ProtectType & 0x40) > 0)
		{
			result = "Comp Protect(permanent)";
		}
		if ((ProtectType & 0x20) > 0)
		{
			result = "AC Voltage";
		}
		if ((ProtectType & 0x10) > 0)
		{
			result = "AC Current";
		}
		if ((ProtectType & 8) > 0)
		{
			result = "Ta Protect";
		}
		if ((ProtectType & 4) > 0)
		{
			result = "Te Protect";
		}
		if ((ProtectType & 2) > 0)
		{
			result = "Tc Protect";
		}
		if ((ProtectType & 1) > 0)
		{
			result = "Tr Protect";
		}
		if ((ProtectType & 0x8000) > 0)
		{
			result = "FanIPM Temp Protect";
		}
		if ((ProtectType & 0x4000) > 0)
		{
			result = "Start Fail Preheat";
		}
		if ((ProtectType & 0x2000) > 0)
		{
			result = "IPM Protect(permanent)";
		}
		if ((ProtectType & 0x1000) > 0)
		{
			result = "IPM Temp Protect";
		}
		if ((ProtectType & 0x800) > 0)
		{
			result = "Te OverLoad Protect";
		}
		if ((ProtectType & 0x400) > 0)
		{
			result = "Te Freeze Protect";
		}
		if ((ProtectType & 0x200) > 0)
		{
			result = "DC Cur Protect";
		}
		if ((ProtectType & 0x100) > 0)
		{
			result = "DC Volt Protect";
		}
		return result;
	}

	public static string DisLimtState(int LimtType)
	{
		string result = "";
		if ((LimtType & 0x100) > 0)
		{
			result = "Limit";
		}
		if ((LimtType & 0x10) > 0)
		{
			result = "Ta Limit";
		}
		if ((LimtType & 0x80) > 0)
		{
			result = "Td Limit";
		}
		if ((LimtType & 0x40) > 0)
		{
			result = "AC Current";
		}
		if ((LimtType & 0x20) > 0)
		{
			result = "AC Voltage";
		}
		if ((LimtType & 8) > 0)
		{
			result = "Te Limit";
		}
		if ((LimtType & 4) > 0)
		{
			result = "Tc Limit";
		}
		if ((LimtType & 2) > 0)
		{
			result = "IPM Limit";
		}
		if ((LimtType & 1) > 0)
		{
			result = "Dc Cur Limit";
		}
		return result;
	}

	public static string DisDownState(byte DownType)
	{
		string result = "";
		if ((DownType & 1) > 0)
		{
			result = "Tc Down";
		}
		if ((DownType & 2) > 0)
		{
			result = "Te Down";
		}
		if ((DownType & 4) > 0)
		{
			result = "Td Down";
		}
		if ((DownType & 8) > 0)
		{
			result = "AC Current";
		}
		if ((DownType & 0x10) > 0)
		{
			result = "Phase Cur";
		}
		if ((DownType & 0x20) > 0)
		{
			result = "IPM Down";
		}
		if ((DownType & 0x40) > 0)
		{
			result = "Down";
		}
		return result;
	}

	public static string Disp_IDUError()
	{
		byte num = pInfo[8];
		byte b = pInfo[9];
		string result = "";
		if ((num & 0x80) > 0)
		{
			result = "Aion fault";
		}
		if ((num & 0x40) > 0)
		{
			result = "EE fault";
		}
		if ((num & 0x20) > 0)
		{
			result = "AC zero fault";
		}
		if ((num & 0x10) > 0)
		{
			result = "wifi fault";
		}
		if ((num & 8) > 0)
		{
			result = "Nofo Error";
		}
		if ((num & 4) > 0)
		{
			result = "Tr fault";
		}
		if ((num & 2) > 0)
		{
			result = "Te fault";
		}
		if ((num & 1) > 0)
		{
			result = "fan fault";
		}
		if ((b & 0x100) > 0)
		{
			result = "four-way fault";
		}
		return result;
	}

	public BaseMainWindow()
	{
		InitializeComponent();
		monitor = new Monitor();
		openPage((Form)(object)monitor);
		((Control)Bt_Monitor).Enabled = false;
		portsetting = new PortSetting();
		((Form)this).MaximizeBox = false;
		LogFileDelegate = LogFileFunction;
		timer_time.Start();
		string reportPath = Settings.Default.ReportPath;
		reportPath += "\\Report_Setting.txt";
		if (!File.Exists(reportPath))
		{
			using FileStream fileStream = File.Create(reportPath);
			StreamWriter streamWriter = new StreamWriter(fileStream);
			ReportOutputTime = 1;
			streamWriter.WriteLine("Time(minute):" + ReportOutputTime);
			streamWriter.WriteLine("Theme Color:" + Theme_Color);
			streamWriter.Close();
			fileStream.Close();
		}
		else
		{
			string[] array = File.ReadAllText(reportPath).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			ReportOutputTime = 1;
			if (array.Length != 0)
			{
				string text = array.FirstOrDefault((string l) => l.StartsWith("Time(minute):"));
				if (text != null)
				{
					string[] array2 = text.Split(new char[1] { ':' });
					if (array2.Length > 1)
					{
						int.TryParse(array2[1], out ReportOutputTime);
						if (ReportOutputTime > 1)
						{
							ReportOutputTime = 1;
						}
					}
				}
			}
			Theme_Color = "Green";
			if (array.Length != 0)
			{
				string text2 = array.FirstOrDefault((string l) => l.StartsWith("Theme Color:"));
				if (text2 != null)
				{
					string[] array3 = text2.Split(new char[1] { ':' });
					if (array3.Length > 1)
					{
						Theme_Color = array3[1];
					}
				}
			}
		}
		monitor.Set_Colour(Theme_Color);
	}

	private void BaseMainWindow_Load(object sender, EventArgs e)
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		string text = "Connect Error，Please Connect Again!";
		string[] portNames = SerialPort.GetPortNames();
		TextBox mainBox = monitor.MainBox;
		((Control)mainBox).Text = ((Control)mainBox).Text + "——" + DateTime.Now.ToLongTimeString() + " >> MegMeet monitor and debug tool start!";
		saveLogFile(((Control)monitor.MainBox).Text);
		string[] array = portNames;
		foreach (string text2 in array)
		{
			portsetting.comboBox_PortName.Items.Add((object)text2);
			((Control)portsetting.comboBox_PortName).Text = text2;
			SerialPort1.PortName = text2;
			try
			{
				SerialPort1.Open();
				SerialPort1.Close();
			}
			catch
			{
				continue;
			}
			text = text2;
		}
		if (text == "Connect Error，Please Connect Again!")
		{
			((Control)this).Text = ((Control)this).Text + "---" + text;
			if ((int)MessageBox.Show("Connect Error，Please Connect Again!", "Confirm Message", (MessageBoxButtons)1) == 1)
			{
				Application.Exit();
			}
			((Control)Label_PortName).Text = "Close";
			return;
		}
		InitComm(text);
		((Control)portsetting.comboBox_PortName).Text = text;
		((Control)Bt_SerialPort).Enabled = false;
		((ButtonBase)Bt_SerialOpen).Image = (Image)(object)Resources.Close;
		((Control)Bt_SerialOpen).Text = "Close";
		((Control)Label_PortName).Text = text.ToString() + "|" + SerialPort1.BaudRate + "," + ((object)SerialPort1.Parity/*cast due to .constrained prefix*/).ToString() + "," + SerialPort1.DataBits + "," + ((object)SerialPort1.StopBits/*cast due to .constrained prefix*/).ToString() + "|Open";
		((Control)this).Text = ((Control)this).Text + "---" + text + " Used.";
	}

	private void WriteSettingInfo()
	{
		FileStream fileStream = new FileStream(Settings.Default.ReportPath + "\\Report_Setting.txt", FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine("Time(minute):" + ReportOutputTime);
		string text = Theme_Color.Replace(" ", "");
		streamWriter.WriteLine("Theme Color:" + text);
		streamWriter.Close();
		fileStream.Close();
	}

	private void CloseOtherForms()
	{
		Form[] array = ((IEnumerable)Application.OpenForms).Cast<Form>().ToArray();
		foreach (Form val in array)
		{
			if (((Control)val).Name != "BaseMainWindow")
			{
				val.Close();
			}
		}
	}

	private void openPage(Form form)
	{
		CloseOtherForms();
		((Control)form).Dock = (DockStyle)5;
		form.TopLevel = false;
		((Control)form).Show();
		((Control)splitContainer1.Panel2).Controls.Clear();
		((Control)splitContainer1.Panel2).Controls.Add((Control)(object)form);
	}

	private void SerialPortForm_Close(object sender, EventArgs e)
	{
		if (portsetting.comboBox_PortName.SelectedItem != null)
		{
			_lastSelectedPort = portsetting.comboBox_PortName.SelectedItem.ToString();
		}
		if (portsetting.comboBox_PortName.SelectedItem != null && ((Control)portsetting.textBox_Baud).Text != "" && portsetting.comboBox_Parity.SelectedItem != null && ((Control)portsetting.textBox_DataBit).Text != "" && portsetting.comboBox_StopBit.SelectedItem != null)
		{
			SerialPort1.PortName = ((Control)portsetting.comboBox_PortName).Text;
			SerialPort1.BaudRate = Convert.ToInt32(((Control)portsetting.textBox_Baud).Text);
			SerialPort1.DataBits = Convert.ToInt32(((Control)portsetting.textBox_DataBit).Text);
			if (((Control)portsetting.comboBox_Parity).Text == "None")
			{
				SerialPort1.Parity = (Parity)0;
			}
			else if (((Control)portsetting.comboBox_Parity).Text == "Odd")
			{
				SerialPort1.Parity = (Parity)1;
			}
			else
			{
				SerialPort1.Parity = (Parity)2;
			}
			if (((Control)portsetting.comboBox_StopBit).Text == "One")
			{
				SerialPort1.StopBits = (StopBits)1;
			}
			else
			{
				SerialPort1.StopBits = (StopBits)2;
			}
		}
		((Form)portsetting).Close();
	}

	private void Bt_SerialOpen_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		if (!SerialPort1.IsOpen)
		{
			try
			{
				try
				{
					SerialPort1.Open();
					((Control)Bt_SerialOpen).Text = "Close";
					((ButtonBase)Bt_SerialOpen).Image = (Image)(object)Resources.Close;
					((Control)Bt_SerialPort).Enabled = false;
					((Control)Label_PortName).Text = SerialPort1.PortName + "|" + SerialPort1.BaudRate + "," + ((object)SerialPort1.Parity/*cast due to .constrained prefix*/).ToString() + "," + SerialPort1.DataBits + "," + ((object)SerialPort1.StopBits/*cast due to .constrained prefix*/).ToString() + "|Open";
					_lastSelectedPort = SerialPort1.PortName;
					SerialPort1.DataReceived += new SerialDataReceivedEventHandler(DataReceived);
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Serial Port Error！" + ex.Message);
					return;
				}
			}
			catch (Exception ex2)
			{
				MessageBox.Show(ex2.Message);
				return;
			}
		}
		try
		{
			SerialPort1.Close();
			_lastSelectedPort = SerialPort1.PortName;
			((Control)Bt_SerialOpen).Text = "Open";
			((Control)Label_PortName).Text = "Close";
			((ButtonBase)Bt_SerialOpen).Image = (Image)(object)Resources.Open1;
			((Control)Bt_SerialPort).Enabled = true;
		}
		catch (Exception ex3)
		{
			MessageBox.Show(ex3.Message);
		}
	}

	private void Bt_SerialPort_Click(object sender, EventArgs e)
	{
		if (portsetting != null && !((Control)portsetting).IsDisposed)
		{
			((Form)portsetting).Close();
		}
		portsetting = new PortSetting();
		((Form)portsetting).Deactivate += SerialPortForm_Close;
		Point location = ((Control)Bt_SerialPort).PointToScreen(new Point(0, ((Control)Bt_SerialPort).Height));
		((Form)portsetting).Location = location;
		((Form)portsetting).StartPosition = (FormStartPosition)0;
		((Form)portsetting).FormBorderStyle = (FormBorderStyle)0;
		((Form)portsetting).TopMost = true;
		((Form)portsetting).ShowInTaskbar = false;
		((Control)portsetting).Show();
		string[] portNames = SerialPort.GetPortNames();
		string text = _lastSelectedPort;
		if (string.IsNullOrEmpty(text) && SerialPort1.IsOpen)
		{
			text = SerialPort1.PortName;
		}
		UpdateComboBox(portNames, text);
	}

	private void InitComm(string Port)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		SerialPort1.PortName = Port;
		SerialPort1.BaudRate = 2400;
		SerialPort1.DataBits = 8;
		SerialPort1.Parity = (Parity)2;
		SerialPort1.StopBits = (StopBits)1;
		SerialPort1.ReceivedBytesThreshold = 1;
		SerialPort1.DataReceived += new SerialDataReceivedEventHandler(DataReceived);
		try
		{
			SerialPort1.Open();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Serial Port Error！" + ex.Message);
		}
	}

	private void UpdateComboBox(string[] ports, string preferredPort = null)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		string value = preferredPort ?? portsetting.comboBox_PortName.SelectedItem?.ToString();
		portsetting.comboBox_PortName.BeginUpdate();
		portsetting.comboBox_PortName.Items.Clear();
		foreach (string text in ports)
		{
			portsetting.comboBox_PortName.Items.Add((object)text);
		}
		if (!string.IsNullOrEmpty(value))
		{
			int num = Array.IndexOf(ports, value);
			if (num >= 0)
			{
				((ListControl)portsetting.comboBox_PortName).SelectedIndex = num;
			}
			else if (portsetting.comboBox_PortName.Items.Count > 0)
			{
				((ListControl)portsetting.comboBox_PortName).SelectedIndex = 0;
			}
		}
		else if (portsetting.comboBox_PortName.Items.Count > 0)
		{
			((ListControl)portsetting.comboBox_PortName).SelectedIndex = 0;
		}
		portsetting.comboBox_PortName.EndUpdate();
		((Control)portsetting.textBox_Baud).Text = SerialPort1.BaudRate.ToString();
		((Control)portsetting.comboBox_Parity).Text = ((object)SerialPort1.Parity/*cast due to .constrained prefix*/).ToString();
		((Control)portsetting.textBox_DataBit).Text = SerialPort1.DataBits.ToString();
		((Control)portsetting.comboBox_StopBit).Text = ((object)SerialPort1.StopBits/*cast due to .constrained prefix*/).ToString();
	}

	private void CheckAutoSendCode(bool conn)
	{
		if (conn || lastCommunicateStatus)
		{
			lastCommunicateStatus = conn;
			lastCommunicateTime = 0;
		}
		else if (lastCommunicateTime++ > 10 && SerialPort1 != null && SerialPort1.IsOpen)
		{
			SerialPort1.Write(new byte[5] { 170, 5, 0, 251, 85 }, 0, 5);
		}
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		double[] array = new double[cvalue.Length];
		((Control)labelRealTime).Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss");
		if (CurveUpdateSec < 300)
		{
			CurveUpdateSec++;
		}
		if (NoComSec < 200)
		{
			NoComSec++;
		}
		CheckAutoSendCode(DataUpdateFlag == 1);
		if (ChecksumRefreshSec++ >= 60)
		{
			ChecksumRefreshSec = 0;
			CompNameReadFlag = 0;
		}
		if (DataUpdateFlag == 1 && pInfo[1] != 20 && pInfo[0] == 170)
		{
			CurveUpdateSec = 0;
			array[0] = (pInfo[11] - 60) / 2;
			array[1] = (pInfo[14] - 60) / 2;
			array[2] = pInfo[12] - 30;
			array[3] = (double)(pInfo[15] * pInfo[16]) / 5.0;
			array[4] = pInfo[15] * 2;
			array[5] = (double)(int)pInfo[16] / 10.0;
			array[6] = (int)pInfo[3];
			array[7] = (int)pInfo[21];
			array[8] = (pInfo[9] - 60) / 2;
			array[9] = (pInfo[10] - 60) / 2;
			array[10] = (pInfo[13] - 60) / 2;
			array[11] = pInfo[33] * 10;
			if (pInfo[22] > 10)
			{
				array[12] = pInfo[22] * 10;
			}
			else
			{
				array[12] = (int)pInfo[22];
			}
			array[13] = pInfo[20] * 2;
			array[14] = pInfo[25] * 2;
			array[15] = 0.0;
			array[16] = (int)pInfo[26];
			array[17] = FanipmTemp;
			for (int i = 0; i < cvalue.Length; i++)
			{
				cvalue[i].Value = array[i];
			}
			if (bHaveChart)
			{
				RealChart.Updata(cvalue);
			}
			Report_UpdateData();
			SaveCsvData();
			DataUpdateFlag = 0;
		}
	}

	private void timer_Report_Tick(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (DebugForm == null || ((Control)DebugForm).IsDisposed)
		{
			DebugForm = new CtrlForm(SerialPort1);
			((Control)DebugForm).Show();
		}
		else
		{
			((Form)DebugForm).Activate();
		}
		DebugForm.Set_Colour(Theme_Color);
	}

	private void ReportForm_Close(object sender, EventArgs e)
	{
		ReportOutputTime = reportseeting.Get_ReportTime();
		WriteSettingInfo();
		((Form)reportseeting).Close();
	}

	private void ThemeForm_Close(object sender, EventArgs e)
	{
		Theme_Color = theme.Get_Color();
		if (monitor != null && !((Control)monitor).IsDisposed)
		{
			monitor.Set_Colour(Theme_Color);
		}
		if (DebugForm != null && !((Control)DebugForm).IsDisposed)
		{
			DebugForm.Set_Colour(Theme_Color);
		}
		if (EeOprationInterfance != null && !((Control)EeOprationInterfance).IsDisposed)
		{
			EeOprationInterfance.Set_Colour(Theme_Color);
		}
		if (expert != null && !((Control)expert).IsDisposed)
		{
			expert.Set_Colour(Theme_Color);
		}
		WriteSettingInfo();
		((Form)theme).Close();
	}

	private void Bt_Curve_Click(object sender, EventArgs e)
	{
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!bHaveChart || RealChart == null || ((Control)RealChart).IsDisposed)
			{
				RealChart = new Curve();
				cvalue[0].Name = "Ta_OutAmbientTemp";
				cvalue[0].Unit = "℃";
				cvalue[0].Value = 0;
				cvalue[1].Name = "Tc_OutCoilTemp";
				cvalue[1].Unit = "℃";
				cvalue[1].Value = 0;
				cvalue[2].Name = "Td_OutDischargeTemp";
				cvalue[2].Unit = "℃";
				cvalue[2].Value = 0;
				cvalue[3].Name = "Power";
				cvalue[3].Unit = "W";
				cvalue[3].Value = 0;
				cvalue[4].Name = "AC_Voltage";
				cvalue[4].Unit = "V";
				cvalue[4].Value = 0;
				cvalue[5].Name = "AC_Current";
				cvalue[5].Unit = "A";
				cvalue[5].Value = 0;
				cvalue[6].Name = "Frequency";
				cvalue[6].Unit = "Hz";
				cvalue[6].Value = 0;
				cvalue[7].Name = "Comp_Current";
				cvalue[7].Unit = "A";
				cvalue[7].Value = 0;
				cvalue[8].Name = "Ts_Setting_Temp";
				cvalue[8].Unit = "℃";
				cvalue[8].Value = 0;
				cvalue[9].Name = "Tr_InRoomTemp";
				cvalue[9].Unit = "℃";
				cvalue[9].Value = 0;
				cvalue[10].Name = "Te_InCoilTemp";
				cvalue[10].Unit = "℃";
				cvalue[10].Value = 0;
				cvalue[11].Name = "In_FanRPM";
				cvalue[11].Unit = "rpm";
				cvalue[11].Value = 0;
				cvalue[12].Name = "Out_FanRPM";
				cvalue[12].Unit = "rpm";
				cvalue[12].Value = 0;
				cvalue[13].Name = "DC_Voltage";
				cvalue[13].Unit = "V";
				cvalue[13].Value = 0;
				cvalue[14].Name = "EEV";
				cvalue[14].Unit = "Step";
				cvalue[14].Value = 0;
				cvalue[15].Name = "Tsu_Temp";
				cvalue[15].Unit = "℃";
				cvalue[15].Value = 0;
				cvalue[16].Name = "IPM_Temp";
				cvalue[16].Unit = "℃";
				cvalue[16].Value = 0;
				cvalue[17].Name = "FanIPM_Temp";
				cvalue[17].Unit = "℃";
				cvalue[17].Value = 0;
				RealChart.Initdata(cvalue);
				bHaveChart = true;
				((Control)RealChart).Show();
			}
			else
			{
				((Control)RealChart).Show();
				((Control)RealChart).Focus();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private void Bt_Monitor_Click(object sender, EventArgs e)
	{
		monitor = new Monitor();
		openPage((Form)(object)monitor);
		monitor.Set_Colour(Theme_Color);
		((Control)Bt_Curve).Enabled = true;
		((Control)Bt_Monitor).Enabled = false;
		((Control)Bt_EepromOpration).Enabled = true;
		CompNameReadFlag = 0;
	}

	private void Bt_EepromOpration_Click(object sender, EventArgs e)
	{
		EeOprationInterfance = new EeOpration();
		openPage((Form)(object)EeOprationInterfance);
		EeOprationInterfance.Set_Colour(Theme_Color);
		((Control)Bt_Curve).Enabled = true;
		((Control)Bt_Monitor).Enabled = true;
		((Control)Bt_EepromOpration).Enabled = false;
	}

	private void bt_expert_Click(object sender, EventArgs e)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		string text = "61397";
		string text2 = Interaction.InputBox("Please input the password：", "Password verification", "", ((Control)this).Left + 100, ((Control)this).Top + 100);
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		if (text2 == text)
		{
			if (expert == null || ((Control)expert).IsDisposed)
			{
				expert = new Expert(SerialPort1);
				expert.LoadData();
				((Control)expert).Show();
			}
			else
			{
				((Form)expert).Activate();
			}
			expert.Set_Colour(Theme_Color);
		}
		else
		{
			MessageBox.Show("Password error！", "Error", (MessageBoxButtons)0, (MessageBoxIcon)16);
		}
	}

	private void btn_WiFiData_Click(object sender, EventArgs e)
	{
		if (wiFiDataForm == null || ((Control)wiFiDataForm).IsDisposed)
		{
			wiFiDataForm = new WiFiDataForm();
			((Control)wiFiDataForm).Show();
		}
		else
		{
			((Form)wiFiDataForm).Activate();
		}
	}

	private void Bt_Export_Click(object sender, EventArgs e)
	{
		if (reportseeting != null && !((Control)reportseeting).IsDisposed)
		{
			((Form)reportseeting).Close();
		}
		reportseeting = new ReportSetting();
		((Form)reportseeting).Deactivate += ReportForm_Close;
		Point location = ((Control)Bt_Export).PointToScreen(new Point(0, ((Control)Bt_Export).Height));
		((Form)reportseeting).Location = location;
		((Form)reportseeting).StartPosition = (FormStartPosition)0;
		((Form)reportseeting).FormBorderStyle = (FormBorderStyle)0;
		((Form)reportseeting).TopMost = true;
		((Form)reportseeting).ShowInTaskbar = false;
		reportseeting.Set_RadioButton(ReportOutputTime);
		((Control)reportseeting).Show();
	}

	private void Bt_Theme_Click(object sender, EventArgs e)
	{
		if (theme != null && !((Control)theme).IsDisposed)
		{
			((Form)theme).Close();
		}
		theme = new Theme();
		theme.Set_Color(Theme_Color);
		((Form)theme).Deactivate += ThemeForm_Close;
		Point location = ((Control)Bt_Theme).PointToScreen(new Point(0, ((Control)Bt_Theme).Height));
		((Form)theme).Location = location;
		((Form)theme).StartPosition = (FormStartPosition)0;
		((Form)theme).FormBorderStyle = (FormBorderStyle)0;
		((Form)theme).TopMost = true;
		((Form)theme).ShowInTaskbar = false;
		((Control)theme).Show();
	}

	public void DataReceived(object sender, SerialDataReceivedEventArgs e)
	{
		ushort num = 0;
		while (SerialPort1.BytesToRead >= 5)
		{
			RecvBuf[0] = (byte)SerialPort1.ReadByte();
			if (RecvBuf[0] != 170 && RecvBuf[0] != 187 && RecvBuf[0] != 204 && RecvBuf[0] != 221)
			{
				break;
			}
			int num2 = 0;
			int num3 = 0;
			DATABYTENUM = 5;
			while (num2 < DATABYTENUM)
			{
				if (SerialPort1.BytesToRead > 0)
				{
					num3 = 0;
					RecvBuf[num2 + 1] = (byte)SerialPort1.ReadByte();
					if (RecvBuf[0] == 221 && RecvBuf[1] == 238 && num2 >= 2)
					{
						DATABYTENUM = (ushort)(RecvBuf[2] + 3);
					}
					else if (num2 >= 3)
					{
						if (RecvBuf[0] == 170 && RecvBuf[1] == 3)
						{
							num = (ushort)(RecvBuf[2] * 256 + RecvBuf[3]);
							DATABYTENUM = (ushort)(num + 4);
						}
						else
						{
							DATABYTENUM = 37;
						}
					}
					num2++;
				}
				else
				{
					Thread.Sleep(10);
					if (num3++ >= 5)
					{
						return;
					}
				}
			}
			byte b = 0;
			for (int i = 1; i < DATABYTENUM; i++)
			{
				b += RecvBuf[i];
			}
			if (RecvBuf[0] == 170 && RecvBuf[1] == 160)
			{
				NoComSec = 1;
			}
			if (b != RecvBuf[DATABYTENUM])
			{
				while (SerialPort1.BytesToRead > 0)
				{
					SerialPort1.ReadByte();
				}
				break;
			}
			if (NoComSec > 3)
			{
				CompNameReadFlag = 0;
			}
			NoComSec = 0;
			if (RecvBuf[0] == 221 && RecvBuf[1] == 238)
			{
				ProcessWiFiData(RecvBuf, RecvBuf[2]);
				continue;
			}
			if (RecvBuf[0] == 170)
			{
				DataUpdateFlag = 1;
			}
			((Control)this).BeginInvoke((Delegate)LogFileDelegate, new object[1] { RecvBuf });
		}
	}

	private void ProcessWiFiData(byte[] frame, int dataLen)
	{
		if (wiFiDataForm != null && !((Control)wiFiDataForm).IsDisposed)
		{
			string text = frame[3] switch
			{
				1 => "TXD: ", 
				2 => "RXD: ", 
				_ => "UNK: ", 
			};
			StringBuilder stringBuilder = new StringBuilder();
			int num = dataLen - 1;
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(frame[4 + i].ToString("X2"));
				stringBuilder.Append(" ");
			}
			wiFiDataForm.AppendLine(text + stringBuilder.ToString().Trim());
		}
	}

	private void LogFileFunction(byte[] dbuf)
	{
		int num = 0;
		byte b = 0;
		int num2 = 0;
		if (RecvFrame++ % 2 == 0)
		{
			pictureBox_Led.Image = (Image)(object)Resources.red;
		}
		else
		{
			pictureBox_Led.Image = (Image)(object)Resources.green;
		}
		if (monitor == null)
		{
			return;
		}
		if (CompNameReadFlag < 3 || NoComSec > 10 || EeErrorQuerey)
		{
			byte[] array = new byte[5];
			if (NoComSec > 10)
			{
				((Control)monitor.tB_CompType).Text = "";
				CompNameReadFlag = 0;
				NoComSec = 0;
			}
			if (EeErrorQuerey)
			{
				EeErrorQuerey = false;
				CompNameReadFlag = 0;
			}
			array[0] = 170;
			if (CompNameReadFlag == 0)
			{
				array[1] = 5;
			}
			else if (CompNameReadFlag == 1)
			{
				array[1] = 6;
			}
			else if (CompNameReadFlag == 2)
			{
				array[1] = 102;
			}
			CompNameReadFlag++;
			array[2] = 0;
			array[3] = 0;
			for (num = 1; num < 3; num++)
			{
				array[3] += array[num];
			}
			int num3 = 255 - array[3] + 1;
			array[3] = (byte)num3;
			array[4] = 85;
			SerialPort1.Write(array, 0, 5);
		}
		pInfo = dbuf;
		if (pInfo[0] == 170)
		{
			if (pInfo[1] == 20)
			{
				((Control)monitor.tB_CompType).Text = GetCompType();
				if (pInfo[32] == 0)
				{
					((Control)monitor.tB_IduSwCheckSum).Text = "0x" + pInfo[33].ToString("X2") + pInfo[34].ToString("X2");
				}
				else
				{
					((Control)monitor.tB_IduSwCheckSum).Text = "0x" + pInfo[32].ToString("X2") + pInfo[33].ToString("X2") + pInfo[34].ToString("X2");
				}
				((Control)monitor.tb_IduEeCheckSum).Text = "0x" + pInfo[35].ToString("X2") + pInfo[36].ToString("X2");
				((Control)monitor.tB_OduSwCheckSum).Text = "0x" + pInfo[28].ToString("X2") + pInfo[29].ToString("X2");
				((Control)monitor.Tb_OduEeCheckSum).Text = "0x" + pInfo[30].ToString("X2") + pInfo[31].ToString("X2");
				return;
			}
			if (pInfo[1] == 21)
			{
				((Control)monitor.tB_ODUFanType).Text = GetFanType();
				if (pInfo[22] < 100 && pInfo[23] <= 12 && pInfo[24] <= 31)
				{
					if (pInfo[22] != 0 && pInfo[23] != 0 && pInfo[24] != 0)
					{
						((Control)monitor.tb_IduSwData).Text = "20" + pInfo[22] + "-" + pInfo[23] + "-" + pInfo[24];
					}
					else
					{
						((Control)monitor.tb_IduSwData).Text = "No data";
					}
					if (pInfo[26] != 0)
					{
						((Control)monitor.tb_IduSwVer).Text = "V" + pInfo[26] / 10 + "." + pInfo[26] % 10;
					}
					else
					{
						((Control)monitor.tb_IduSwVer).Text = "No data";
					}
					if (pInfo[25] != 0)
					{
						((Control)monitor.tb_IduEeVer).Text = "V" + pInfo[25] / 10 + "." + pInfo[25] % 10;
					}
					else
					{
						((Control)monitor.tb_IduEeVer).Text = "No data";
					}
					if (pInfo[27] != 0)
					{
						((Control)monitor.tb_OduEeVer).Text = "V" + pInfo[27] / 10 + "." + pInfo[27] % 10;
					}
					else
					{
						((Control)monitor.tb_OduEeVer).Text = "No data";
					}
					if (pInfo[28] != 0 || pInfo[29] != 0)
					{
						((Control)monitor.tb_IduSubCheckSum).Text = "0x" + pInfo[28].ToString("X2") + pInfo[29].ToString("X2");
					}
					else
					{
						((Control)monitor.tb_IduSubCheckSum).Text = "No data";
					}
					if (pInfo[30] != 0 || pInfo[31] != 0)
					{
						((Control)monitor.tb_OduSubCheckSum).Text = "0x" + pInfo[30].ToString("X2") + pInfo[31].ToString("X2");
					}
					else
					{
						((Control)monitor.tb_OduSubCheckSum).Text = "No data";
					}
				}
				else
				{
					((Control)monitor.tb_IduSwData).Text = "No data";
					((Control)monitor.tb_IduSwVer).Text = "No data";
					((Control)monitor.tb_IduEeVer).Text = "No data";
					((Control)monitor.tb_OduEeVer).Text = "No data";
					((Control)monitor.tb_IduSubCheckSum).Text = "No data";
					((Control)monitor.tb_OduSubCheckSum).Text = "No data";
				}
				return;
			}
			if (pInfo[1] == 103)
			{
				((Control)monitor.tB_IDUFanType).Text = GetFanType();
				return;
			}
			if (pInfo[1] == 160)
			{
				num2 = pInfo[2] + 1;
				byte b2 = pInfo[3];
				((Control)EeOprationInterfance.tb_Status).Text = "EE Length is " + num2;
				if (65 == num2 || 90 == num2)
				{
					for (num = 0; num < 64; num++)
					{
						b += EeOprationInterfance.IduEeBuffer[num];
					}
					if (b != EeOprationInterfance.IduEeBuffer[64])
					{
						TextBox tb_Status = EeOprationInterfance.tb_Status;
						((Control)tb_Status).Text = ((Control)tb_Status).Text + "bin文件校验错误(参数区)";
						return;
					}
					if (num2 > 65)
					{
						b = 0;
						for (num = 65; num < num2 - 1; num++)
						{
							b += EeOprationInterfance.IduEeBuffer[num];
						}
						b += EeOprationInterfance.IduEeBuffer[num2 - 1];
						if (b != byte.MaxValue)
						{
							TextBox tb_Status2 = EeOprationInterfance.tb_Status;
							((Control)tb_Status2).Text = ((Control)tb_Status2).Text + "bin文件校验错误(掉电记忆区)";
							return;
						}
					}
				}
				else
				{
					for (num = 0; num < 62; num++)
					{
						b += EeOprationInterfance.IduEeBuffer[num];
					}
					if (b != EeOprationInterfance.IduEeBuffer[62])
					{
						TextBox tb_Status3 = EeOprationInterfance.tb_Status;
						((Control)tb_Status3).Text = ((Control)tb_Status3).Text + "bin文件校验错误(参数区)";
						return;
					}
					if (num2 > 63)
					{
						b = 0;
						for (num = 63; num < num2 - 1; num++)
						{
							b += EeOprationInterfance.IduEeBuffer[num];
						}
						b += EeOprationInterfance.IduEeBuffer[num2 - 1];
						if (b != byte.MaxValue)
						{
							TextBox tb_Status4 = EeOprationInterfance.tb_Status;
							((Control)tb_Status4).Text = ((Control)tb_Status4).Text + "bin文件校验错误(掉电记忆区)";
							return;
						}
					}
				}
				((Control)EeOprationInterfance.tb_Status).Text = "IDU EE Programing...";
				byte[] array2 = new byte[600];
				byte[] array3 = new byte[300];
				byte b3 = 0;
				array3[0] = b2;
				array3[1] = 238;
				array3[2] = (byte)(num2 + 1);
				b3 += array3[1];
				b3 += array3[2];
				array3[3] = 0;
				b3 += array3[3];
				int num4 = 0;
				for (num = array3[3]; num < num2 + array3[3]; num++)
				{
					array3[4 + num4] = EeOprationInterfance.IduEeBuffer[num];
					b3 += EeOprationInterfance.IduEeBuffer[num];
					num4++;
				}
				int num5 = 255 - b3 + 1;
				array3[4 + num2] = (byte)num5;
				array3[5 + num2] = 85;
				array2[0] = 170;
				array2[1] = 161;
				array2[2] = (byte)(num2 + 6);
				byte b4 = 0;
				b4 += array2[1];
				b4 += array2[2];
				for (num = 0; num < num2 + 6; num++)
				{
					array2[3 + num] = array3[num];
					b4 += array3[num];
				}
				int num6 = 255 - b4 + 1;
				array2[3 + num2 + 6] = (byte)num6;
				array2[4 + num2 + 6] = 85;
				SerialPort1.Write(array2, 0, 4 + num2 + 6 + 1);
				return;
			}
			if (pInfo[1] == 162)
			{
				if (EeOprationInterfance != null && pInfo[3] > 0)
				{
					if (pInfo[3] == 5)
					{
						((Control)EeOprationInterfance.tb_Status).Text = "IDU Download Success,please power off 1 min";
					}
					else
					{
						((Control)EeOprationInterfance.tb_Status).Text = "IDU Download Fail,Press Start Button and try again";
					}
					byte[] array4 = new byte[5] { 170, 162, 0, 0, 0 };
					for (num = 1; num < 3; num++)
					{
						array4[3] += array4[num];
					}
					int num7 = 255 - array4[3] + 1;
					array4[3] = (byte)num7;
					array4[4] = 85;
					SerialPort1.Write(array4, 0, 5);
				}
				return;
			}
			if (pInfo[1] == 176)
			{
				if (EeOprationInterfance == null)
				{
					return;
				}
				int num8 = pInfo[2] * 256 + pInfo[3];
				if (EeOprationInterfance.BinFileLength == 256)
				{
					if (num8 > 256)
					{
						((Control)EeOprationInterfance.tb_Status).Text = "Error:EE data length is smaller than EE Chip size";
						return;
					}
				}
				else
				{
					if (EeOprationInterfance.BinFileLength != 512 && EeOprationInterfance.BinFileLength != 1280 && EeOprationInterfance.BinFileLength != 768 && EeOprationInterfance.BinFileLength != 2048)
					{
						((Control)EeOprationInterfance.tb_Status).Text = "EE data missed";
						return;
					}
					if (num8 < 256 || EeOprationInterfance.BinFileLength < num8)
					{
						((Control)EeOprationInterfance.tb_Status).Text = "Error:EE data length is bigger than EE Chip size";
						return;
					}
				}
				((Control)EeOprationInterfance.tb_Status).Text = "ODU EE Programing,please wait...";
				byte[] array5 = new byte[100 + num8];
				int num9 = 0;
				byte b5 = 0;
				if (num8 > 512)
				{
					num9 = 1;
				}
				array5[0] = 170;
				if (num9 == 1)
				{
					array5[1] = 179;
					array5[2] = (byte)((num8 & 0xFF00) >> 8);
					array5[3] = (byte)(num8 & 0xFF);
					b5 += array5[3];
				}
				else
				{
					array5[1] = 177;
					array5[2] = (byte)(num8 >> 2);
				}
				b5 += array5[1];
				b5 += array5[2];
				for (num = 0; num < num8; num++)
				{
					array5[3 + num + num9] = EeOprationInterfance.ODUEEUpdate.EEBuffer[num];
					b5 += EeOprationInterfance.ODUEEUpdate.EEBuffer[num];
				}
				int num10 = 255 - b5 + 1;
				array5[3 + num8 + num9] = (byte)num10;
				array5[4 + num8 + num9] = 85;
				SerialPort1.Write(array5, 0, 5 + num8 + num9);
				return;
			}
			if (pInfo[1] == 178)
			{
				if (EeOprationInterfance == null)
				{
					return;
				}
				if (pInfo[2] > 0)
				{
					if (pInfo[2] == 5)
					{
						((Control)EeOprationInterfance.tb_Status).Text = "ODU Download Success,please power off 1 min";
						EeOprationInterfance.ODUEEUpdate = null;
					}
					else
					{
						((Control)EeOprationInterfance.tb_Status).Text = "ODU Download Fail,Press Start Button and try again";
					}
					byte[] array6 = new byte[5] { 170, 178, 0, 0, 0 };
					for (num = 1; num < 3; num++)
					{
						array6[3] += array6[num];
					}
					int num11 = 255 - array6[3] + 1;
					array6[3] = (byte)num11;
					array6[4] = 85;
					SerialPort1.Write(array6, 0, 5);
					CompNameReadFlag = 0;
					return;
				}
			}
		}
		if (pInfo[0] == 187 && pInfo[1] == 2)
		{
			ErrorData = (ErrorData & 0xFF) | (pInfo[2] << 8);
			ProtectData = (ProtectData & 0xFF) | (pInfo[3] << 8);
			LimitData = (LimitData & 0xFF) | (dbuf[36] << 8);
			if ((ErrorData & 0x2000) != 0)
			{
				((Control)monitor.tB_CompCurrent).Text = "0A";
			}
		}
		else if (pInfo[0] == 170 && (pInfo[1] == 80 || pInfo[1] == 16 || pInfo[1] == 32 || pInfo[1] == 48 || pInfo[1] == 64 || pInfo[1] == 96))
		{
			ErrorData = (ErrorData & 0xFF00) | pInfo[6];
			ProtectData = (ProtectData & 0xFF00) | pInfo[7];
			LimitData = (LimitData & 0xFF00) | dbuf[8];
			DownFeqData = dbuf[28];
		}
		if (ErrorData == 0)
		{
			((Control)monitor.bT_Fault).BackColor = Color.MistyRose;
		}
		else
		{
			((Control)monitor.bT_Fault).BackColor = Color.Green;
		}
		if (ProtectData == 0)
		{
			((Control)monitor.bT_Protect).BackColor = Color.MistyRose;
		}
		else
		{
			((Control)monitor.bT_Protect).BackColor = Color.Green;
		}
		if (LimitData == 0)
		{
			((Control)monitor.bT_Limited).BackColor = Color.MistyRose;
		}
		else
		{
			((Control)monitor.bT_Limited).BackColor = Color.Green;
		}
		if (DownFeqData == 0)
		{
			((Control)monitor.bT_DownFreq).BackColor = Color.MistyRose;
		}
		else
		{
			((Control)monitor.bT_DownFreq).BackColor = Color.Green;
		}
		((Control)monitor.labelE).Text = Disp_BreakState(ErrorData);
		OduErrorCode = Disp_ErrorCode(ErrorData);
		if (((Control)monitor.labelE).Text == "")
		{
			((Control)monitor.labelP).Text = DisProtectState(ProtectData);
		}
		else
		{
			((Control)monitor.labelP).Text = "";
		}
		if (((Control)monitor.labelE).Text == "" && ((Control)monitor.labelP).Text == "")
		{
			((Control)monitor.labelL).Text = DisLimtState(LimitData);
		}
		else
		{
			((Control)monitor.labelL).Text = "";
		}
		if (((Control)monitor.labelE).Text == "")
		{
			((Control)monitor.labelDown).Text = DisDownState(DownFeqData);
		}
		else
		{
			((Control)monitor.labelDown).Text = "";
		}
		if (pInfo[0] == 204)
		{
			if (pInfo[1] == 179)
			{
				if (expert != null && !((Control)expert).IsDisposed)
				{
					expert.DataGridView_Update(pInfo);
				}
				((Control)monitor.tb_IduIPM).Text = dbuf[14] + "℃";
				((Control)monitor.tb_DcVol).Text = dbuf[15] * 2 + "V";
				((Control)monitor.tb_IduDcCur).Text = (double)(int)dbuf[16] / 10.0 + "A";
				((Control)monitor.tb_IDUFanDiverErrorCode).Text = Disp_IDUFanErrorCodeInfo();
				if (dbuf[18] == 0)
				{
					((Control)monitor.tB_DiverErrorCode).Text = Disp_ODUFanErrorCodeInfo();
				}
				return;
			}
		}
		else if (pInfo[0] == 187 && pInfo[1] == 2)
		{
			((Control)monitor.tB_tFanIPM).Text = dbuf[7] + "℃";
			FanipmTemp = dbuf[7];
			if (1 == (pInfo[4] & 1))
			{
				((Control)monitor.tB_CompTime).Text = "On[";
			}
			else
			{
				((Control)monitor.tB_CompTime).Text = "Off[";
			}
			TextBox tB_CompTime = monitor.tB_CompTime;
			((Control)tB_CompTime).Text = ((Control)tB_CompTime).Text + ((pInfo[5] << 8) + pInfo[6]) + "]Sec";
			((Control)monitor.tB_IDUError).Text = Disp_IDUError();
			if ((pInfo[8] & 1) > 0)
			{
				((Control)monitor.bT_IDUFanFault).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_IDUFanFault).BackColor = Color.MistyRose;
			}
			if (monitor.radioButtonCool.Checked)
			{
				((Control)monitor.tB_F1).Text = pInfo[10].ToString();
				((Control)monitor.tB_F2).Text = pInfo[11].ToString();
				((Control)monitor.tB_F3).Text = pInfo[12].ToString();
				((Control)monitor.tB_F4).Text = pInfo[13].ToString();
				((Control)monitor.tB_F5).Text = pInfo[14].ToString();
				((Control)monitor.tB_F6).Text = pInfo[15].ToString();
				((Control)monitor.tB_F7).Text = pInfo[16].ToString();
				((Control)monitor.tB_F8).Text = pInfo[17].ToString();
				((Control)monitor.tB_F9).Text = pInfo[18].ToString();
				((Control)monitor.tB_F10).Text = pInfo[19].ToString();
				((Control)monitor.tB_F11).Text = pInfo[20].ToString();
				((Control)monitor.tB_F12).Text = pInfo[21].ToString();
				((Control)monitor.tB_F13).Text = pInfo[22].ToString();
			}
			else if (monitor.radioButtonHeat.Checked)
			{
				((Control)monitor.tB_F1).Text = pInfo[23].ToString();
				((Control)monitor.tB_F2).Text = pInfo[24].ToString();
				((Control)monitor.tB_F3).Text = pInfo[25].ToString();
				((Control)monitor.tB_F4).Text = pInfo[26].ToString();
				((Control)monitor.tB_F5).Text = pInfo[27].ToString();
				((Control)monitor.tB_F6).Text = pInfo[28].ToString();
				((Control)monitor.tB_F7).Text = pInfo[29].ToString();
				((Control)monitor.tB_F8).Text = pInfo[30].ToString();
				((Control)monitor.tB_F9).Text = pInfo[31].ToString();
				((Control)monitor.tB_F10).Text = pInfo[32].ToString();
				((Control)monitor.tB_F11).Text = pInfo[33].ToString();
				((Control)monitor.tB_F12).Text = pInfo[34].ToString();
				((Control)monitor.tB_F13).Text = pInfo[35].ToString();
			}
		}
		string stateEvent = GetStateEvent();
		if (stateEvent != "")
		{
			TextBox mainBox = monitor.MainBox;
			((Control)mainBox).Text = ((Control)mainBox).Text + Environment.NewLine;
			TextBox mainBox2 = monitor.MainBox;
			((Control)mainBox2).Text = ((Control)mainBox2).Text + DateTime.Now.ToLongTimeString() + " >> " + stateEvent;
			((Control)monitor.MainBox).Focus();
			((TextBoxBase)monitor.MainBox).Select(((Control)monitor.MainBox).Text.Length, 0);
			((TextBoxBase)monitor.MainBox).ScrollToCaret();
			saveLogFile(stateEvent);
		}
		if (pInfo[0] != 187 && pInfo[0] != 204)
		{
			stateEvent = GetOcEvent();
			if (stateEvent != "")
			{
				TextBox mainBox3 = monitor.MainBox;
				((Control)mainBox3).Text = ((Control)mainBox3).Text + Environment.NewLine;
				TextBox mainBox4 = monitor.MainBox;
				((Control)mainBox4).Text = ((Control)mainBox4).Text + DateTime.Now.ToLongTimeString() + " >> " + stateEvent;
				((Control)monitor.MainBox).Focus();
				((TextBoxBase)monitor.MainBox).Select(((Control)monitor.MainBox).Text.Length, 0);
				((TextBoxBase)monitor.MainBox).ScrollToCaret();
				saveLogFile(stateEvent);
			}
			stateEvent = GetStopReason();
			if (stateEvent != "")
			{
				TextBox mainBox5 = monitor.MainBox;
				((Control)mainBox5).Text = ((Control)mainBox5).Text + Environment.NewLine;
				TextBox mainBox6 = monitor.MainBox;
				((Control)mainBox6).Text = ((Control)mainBox6).Text + DateTime.Now.ToLongTimeString() + " >> " + stateEvent;
				((Control)monitor.MainBox).Focus();
				((TextBoxBase)monitor.MainBox).Select(((Control)monitor.MainBox).Text.Length, 0);
				((TextBoxBase)monitor.MainBox).ScrollToCaret();
				saveLogFile(stateEvent);
			}
			if ((dbuf[18] & 0x80) != 0)
			{
				((Control)monitor.bT_Comp).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_Comp).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 8) > 0)
			{
				((Control)monitor.bT_4Way).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_4Way).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 0x20) > 0)
			{
				((Control)monitor.bT_OutFan).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_OutFan).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 1) > 0)
			{
				((Control)monitor.bT_AuxHeat).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_AuxHeat).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 4) > 0)
			{
				((Control)monitor.bT_Doforst).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_Doforst).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 0x40) > 0)
			{
				((Control)monitor.bT_ReOile).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_ReOile).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 2) > 0)
			{
				((Control)monitor.bT_TestRun).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_TestRun).BackColor = Color.MistyRose;
			}
			if ((dbuf[18] & 0x10) > 0)
			{
				((Control)monitor.bT_RecyForn).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_RecyForn).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 1) > 0)
			{
				((Control)monitor.bn_StopForever).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bn_StopForever).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 2) > 0)
			{
				((Control)monitor.bn_IndoorFault).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bn_IndoorFault).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 0x10) > 0)
			{
				((Control)monitor.bn_PFC).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bn_PFC).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 8) > 0)
			{
				((Control)monitor.bn_ECO).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bn_ECO).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 0x20) > 0)
			{
				((Control)monitor.bT_IDUFanFlag).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_IDUFanFlag).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 0x40) > 0)
			{
				((Control)monitor.bT_ODUFanFault).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_ODUFanFault).BackColor = Color.MistyRose;
			}
			if ((dbuf[27] & 0x80) > 0)
			{
				((Control)monitor.bT_IDUFanFault).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_IDUFanFault).BackColor = Color.MistyRose;
			}
			((Control)monitor.textFreqGoal).Text = "F" + dbuf[4];
			((Control)monitor.textFreqSet).Text = "F" + dbuf[5];
			RealFreq = dbuf[3];
			CompRpm = dbuf[3] * 60;
			((Control)monitor.textFreqReal).Text = dbuf[3] * 60 + "rpm/(" + dbuf[3] + "Hz)";
			((Control)monitor.tB_SysMode).Text = Disp_WorkMode();
			((Control)monitor.tB_TempRoom).Text = (double)(dbuf[10] - 60) / 2.0 + "℃";
			((Control)monitor.tB_TempSet).Text = (double)(dbuf[9] - 60) / 2.0 + "℃";
			((Control)monitor.tB_TempInCoil).Text = (double)(dbuf[13] - 60) / 2.0 + "℃";
			((Control)monitor.tB_ProductType).Text = Disp_ProductType();
			((Control)monitor.tB_InfanSpeedLevel).Text = DisInnerFan(dbuf[19]);
			((Control)monitor.tB_InfanSpeed).Text = dbuf[33] * 10 + "rpm";
			if (dbuf[33] > 20)
			{
				((Control)monitor.bT_IDUFanFlag).BackColor = Color.Tomato;
			}
			else
			{
				((Control)monitor.bT_IDUFanFlag).BackColor = Color.MistyRose;
			}
			((Control)monitor.tB_Product).Text = GetModelType(dbuf[23]);
			((Control)monitor.tB_TempOutSuctionGas).Text = (double)(dbuf[31] - 60) / 2.0 + "℃";
			((Control)monitor.tB_TempOutSide).Text = (double)(dbuf[11] - 60) / 2.0 + "℃";
			((Control)monitor.tB_TempOutCoil).Text = (double)(dbuf[14] - 60) / 2.0 + "℃";
			((Control)monitor.tB_TempVent).Text = dbuf[12] - 30 + "℃";
			if (dbuf[22] < 4)
			{
				((Control)monitor.tB_OutfanSpeed).Text = dbuf[22].ToString();
			}
			else
			{
				((Control)monitor.tB_OutfanSpeed).Text = (dbuf[22] * 10).ToString();
			}
			((Control)monitor.tB_TempdiffArea).Text = Disp_TempdiffArea();
			((Control)monitor.tB_DiverErrorCode).Text = Disp_ErrorCodeInfo();
			if ((ErrorData & 0x2000) != 0)
			{
				((Control)monitor.tB_CompCurrent).Text = "0A";
			}
			else
			{
				((Control)monitor.tB_CompCurrent).Text = (double)(int)dbuf[21] / 10.0 + "A";
			}
			((Control)monitor.tB_DCbus).Text = dbuf[20] * 2 + "V";
			((Control)monitor.tB_ACcurrent).Text = (double)(int)dbuf[16] / 10.0 + "A";
			((Control)monitor.tB_ACVoltage).Text = dbuf[15] * 2 + "V";
			((Control)monitor.tB_ExvOpen).Text = dbuf[25] * 2 + "P";
			((Control)monitor.tB_NtcTemp).Text = dbuf[26] + "℃";
			if (dbuf[29] != 0)
			{
				((Control)monitor.tb_OduSwVer).Text = "V" + dbuf[29] + "." + dbuf[30];
			}
			else
			{
				((Control)monitor.tb_OduSwVer).Text = "No data";
			}
			if (dbuf[34] > 10 && dbuf[34] < 100 && dbuf[35] > 0 && dbuf[35] <= 12 && dbuf[36] > 0 && dbuf[36] <= 31)
			{
				((Control)monitor.tb_OduSwData).Text = "20" + dbuf[34] + "-" + dbuf[35] + "-" + dbuf[36];
			}
			else
			{
				((Control)monitor.tb_OduSwData).Text = "No data";
			}
			if (expert == null || ((Control)expert).IsDisposed)
			{
				((Control)monitor.tB_Platform).Text = Disp_BasePlatform();
			}
			else if (((Control)expert.tb_ReadData).BackColor == Color.Red)
			{
				uint num12 = (uint)((dbuf[1] << 8) + dbuf[34]);
				((Control)expert.tb_ReadAddr1).Text = num12.ToString("X4");
				num12 = (uint)((dbuf[35] << 8) + dbuf[36]);
				((Control)expert.tb_ReadAddr2).Text = num12.ToString("X4");
			}
		}
	}

	private void Report_UpdateData()
	{
		int num = 0;
		if (monitor != null)
		{
			Report_cvalue[num].Name = "Date";
			Report_cvalue[num++].Value = DateTime.Now.ToString("HH:mm:ss");
			Report_cvalue[num].Name = "Comp Time";
			Report_cvalue[num++].Value = ((Control)monitor.tB_CompTime).Text;
			Report_cvalue[num].Name = "Mode";
			if (((Control)monitor.tB_SysMode).Text.Length > 0)
			{
				Report_cvalue[num++].Value = ((Control)monitor.tB_SysMode).Text;
			}
			else
			{
				Report_cvalue[num++].Value = "none";
			}
			Report_cvalue[num].Name = "Rated mode";
			Report_cvalue[num++].Value = ((Control)monitor.tB_ProductType).Text;
			Report_cvalue[num].Name = "Ta Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempOutSide).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Tc Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempOutCoil).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Td Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempVent).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Set Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempSet).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Indoor Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempRoom).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Te Temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_TempInCoil).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Target Freq";
			Report_cvalue[num++].Value = ((Control)monitor.textFreqGoal).Text;
			Report_cvalue[num].Name = "Set Freq";
			Report_cvalue[num++].Value = ((Control)monitor.textFreqSet).Text;
			Report_cvalue[num].Name = "Run Freq Hz";
			Report_cvalue[num++].Value = RealFreq;
			Report_cvalue[num].Name = "Run Freq rpm";
			Report_cvalue[num++].Value = CompRpm;
			Report_cvalue[num].Name = "AC volt";
			Report_cvalue[num++].Value = ((Control)monitor.tB_ACVoltage).Text.Replace("V", "");
			Report_cvalue[num].Name = "AC cur";
			Report_cvalue[num++].Value = ((Control)monitor.tB_ACcurrent).Text.Replace("A", "");
			Report_cvalue[num].Name = "Power";
			Report_cvalue[num++].Value = (double.Parse(((Control)monitor.tB_ACVoltage).Text.Replace("V", "")) * double.Parse(((Control)monitor.tB_ACcurrent).Text.Replace("A", ""))).ToString();
			Report_cvalue[num].Name = "Dc Volt";
			Report_cvalue[num++].Value = ((Control)monitor.tB_DCbus).Text.Replace("V", "");
			Report_cvalue[num].Name = "Dc cur";
			Report_cvalue[num++].Value = ((Control)monitor.tB_CompCurrent).Text.Replace("A", "");
			Report_cvalue[num].Name = "ODU Fan Speed";
			Report_cvalue[num++].Value = ((Control)monitor.tB_OutfanSpeed).Text.Replace("rpm", "");
			Report_cvalue[num].Name = "IDU Fan Speed";
			Report_cvalue[num++].Value = ((Control)monitor.tB_InfanSpeed).Text.Replace("rpm", "");
			Report_cvalue[num].Name = "IDU Fan Level";
			if (((Control)monitor.tB_InfanSpeedLevel).Text.Length > 0)
			{
				Report_cvalue[num++].Value = ((Control)monitor.tB_InfanSpeedLevel).Text.Remove(0, 1);
			}
			else
			{
				Report_cvalue[num++].Value = "none";
			}
			Report_cvalue[num].Name = "Comp IPM temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_NtcTemp).Text.Replace("℃", "");
			Report_cvalue[num].Name = "Fan IPM temp";
			Report_cvalue[num++].Value = ((Control)monitor.tB_tFanIPM).Text.Replace("℃", "");
			Report_cvalue[num].Name = "EEV angle";
			Report_cvalue[num++].Value = ((Control)monitor.tB_ExvOpen).Text.Replace("P", "");
			Report_cvalue[num].Name = "Model";
			Report_cvalue[num++].Value = ((Control)monitor.tB_Product).Text;
			Report_cvalue[num].Name = "IDU Error";
			Report_cvalue[num++].Value = ((Control)monitor.tB_IDUError).Text;
			Report_cvalue[num].Name = "ODU Error";
			Report_cvalue[num++].Value = OduErrorCode;
			Report_cvalue[num].Name = "Comp Error";
			Report_cvalue[num++].Value = ((Control)monitor.tB_DiverErrorCode).Text;
			Report_cvalue[num].Name = "Protect Status";
			Report_cvalue[num++].Value = ((Control)monitor.labelP).Text;
			Report_cvalue[num].Name = "Down freq Status";
			Report_cvalue[num++].Value = ((Control)monitor.labelDown).Text;
			Report_cvalue[num].Name = "Limit Status";
			Report_cvalue[num++].Value = ((Control)monitor.labelL).Text;
			Report_cvalue[num].Name = "PCB model";
			Report_cvalue[num++].Value = ((Control)monitor.tB_Platform).Text;
			Report_cvalue[num].Name = "Fan name";
			Report_cvalue[num++].Value = ((Control)monitor.tB_ODUFanType).Text;
			Report_cvalue[num].Name = "Comp name";
			Report_cvalue[num++].Value = ((Control)monitor.tB_CompType).Text;
			Report_cvalue[num].Name = "IDU Data";
			Report_cvalue[num++].Value = ((Control)monitor.tb_IduSwData).Text;
			Report_cvalue[num].Name = "IDU Software version";
			Report_cvalue[num++].Value = ((Control)monitor.tb_IduSwVer).Text;
			Report_cvalue[num].Name = "IDU EE checksum";
			Report_cvalue[num++].Value = ((Control)monitor.tb_IduEeCheckSum).Text;
			Report_cvalue[num].Name = "IDU EE Version";
			Report_cvalue[num++].Value = ((Control)monitor.tb_IduEeVer).Text;
			Report_cvalue[num].Name = "IDU Main CheckSum";
			Report_cvalue[num++].Value = ((Control)monitor.tB_IduSwCheckSum).Text;
			Report_cvalue[num].Name = "IDU Sub CheckSum";
			Report_cvalue[num++].Value = ((Control)monitor.tb_IduSubCheckSum).Text;
			Report_cvalue[num].Name = "ODU Data";
			Report_cvalue[num++].Value = ((Control)monitor.tb_OduSwData).Text;
			Report_cvalue[num].Name = "ODU Software version";
			Report_cvalue[num++].Value = ((Control)monitor.tb_OduSwVer).Text;
			Report_cvalue[num].Name = "ODU EE checksum";
			Report_cvalue[num++].Value = ((Control)monitor.Tb_OduEeCheckSum).Text;
			Report_cvalue[num].Name = "ODU EE Version";
			Report_cvalue[num++].Value = ((Control)monitor.tb_OduEeVer).Text;
			Report_cvalue[num].Name = "ODU Main CheckSum";
			Report_cvalue[num++].Value = ((Control)monitor.tB_OduSwCheckSum).Text;
			Report_cvalue[num].Name = "ODU Sub CheckSum";
			Report_cvalue[num++].Value = ((Control)monitor.tb_OduSubCheckSum).Text;
			Report_cvalue[num].Name = "Comp OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_Comp).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "Defrost OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_Doforst).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "Four way OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_4Way).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "Return oil OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_ReOile).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "ODU fan OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_OutFan).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "TestMode OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_TestRun).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "PreHeat OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_AuxHeat).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "CollectF OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bT_RecyForn).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "PFC OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bn_PFC).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "ECO OnOff flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bn_ECO).BackColor == Color.Tomato) ? "Y" : "N");
			Report_cvalue[num].Name = "Fover stop flag";
			Report_cvalue[num++].Value = ((((Control)monitor.bn_StopForever).BackColor == Color.Tomato) ? "Y" : "N");
			if (expert != null && !((Control)expert).IsDisposed)
			{
				DataGridViewRow val = expert.dataGridView1.Rows[1];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[2];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[3];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[4];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[5];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[6];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[7];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[8];
				Report_cvalue[num].Name = "Odu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[11];
				Report_cvalue[num].Name = "Idu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
				val = expert.dataGridView1.Rows[12];
				Report_cvalue[num].Name = "Idu_" + (string)val.Cells["名称"].Value;
				Report_cvalue[num++].Value = val.Cells["数据"].Value;
			}
		}
	}

	public void SaveCsvData()
	{
		string reportPath = Settings.Default.ReportPath;
		int minute = DateTime.Now.Minute;
		string text = reportPath + SerialPort1.PortName.ToString() + " " + DateTime.Now.ToString("yyyy-MM-dd_HH");
		if (ReportOutputTime == 0)
		{
			if (!OutputFlag)
			{
				text = text + "_" + minute;
				text += ".csv";
			}
			else
			{
				text = filenameCopy;
			}
		}
		else
		{
			text += ".csv";
		}
		try
		{
			if (!Directory.Exists(reportPath))
			{
				Directory.CreateDirectory(reportPath);
			}
			if (!File.Exists(text))
			{
				strs = null;
				string text2 = "";
				for (int i = 0; i < Report_cvalue.Length; i++)
				{
					text2 = text2 + Report_cvalue[i].Name + ",";
				}
				text2 += "\r\n";
				strs = text2;
			}
			else if (strs == null)
			{
				strs = Settings.Default.ReportStr;
			}
			for (int j = 0; j < Report_cvalue.Length; j++)
			{
				strs = strs + Report_cvalue[j].Value?.ToString() + ",";
			}
			strs += "\r\n";
			Settings.Default.ReportStr = strs;
			((SettingsBase)Settings.Default).Save();
			FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.ReadWrite);
			OutputFlag = true;
			filenameCopy = text;
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Default);
			streamWriter.Write(strs);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}
		catch
		{
		}
	}

	private void saveLogFile(string pLog)
	{
		FileStream fileStream = new FileStream(Application.StartupPath + "\\" + DateTime.Now.ToString("yyyy'-'MM'-'dd") + "log.txt", FileMode.Append);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine(DateTime.Now.ToLongTimeString() + " >> " + pLog);
		streamWriter.Close();
		fileStream.Close();
	}

	private void button2_Click(object sender, EventArgs e)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string text = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "MegSoft_DataAnalysis.exe");
			if (File.Exists(text))
			{
				Process.Start(text);
				return;
			}
			((Control)this).Cursor = Cursors.WaitCursor;
			Task.Run(() => _exeManager.RunEmbeddedExe("MegSoft.MegSoft_DataAnalysis.exe")).ContinueWith(delegate(Task<Process> t)
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				((Control)this).Cursor = Cursors.Default;
				if (t.Result == null)
				{
					MessageBox.Show("MegSoft_DataAnalysis.exe 启动失败！", "Prompt");
				}
			}, TaskScheduler.FromCurrentSynchronizationContext());
		}
		catch (Exception ex)
		{
			MessageBox.Show("MegSoft_DataAnalysis exe file startup failed.：" + ex.Message, "Error");
		}
	}

	private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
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
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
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
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Expected O, but got Unknown
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected O, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Expected O, but got Unknown
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Expected O, but got Unknown
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Expected O, but got Unknown
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Expected O, but got Unknown
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7f: Expected O, but got Unknown
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c81: Expected O, but got Unknown
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Expected O, but got Unknown
		//IL_0db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Expected O, but got Unknown
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0f: Expected O, but got Unknown
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe0: Expected O, but got Unknown
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffb: Expected O, but got Unknown
		//IL_123d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1247: Expected O, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BaseMainWindow));
		label2 = new Label();
		labelRealTime = new Label();
		timer_time = new Timer(components);
		SerialPort1 = new SerialPort(components);
		Label_PortName = new Label();
		splitContainer1 = new SplitContainer();
		panel_Menu = new Panel();
		Bt_Anlysis = new Button();
		Bt_DebugMode = new Button();
		Bt_Theme = new Button();
		Bt_Export = new Button();
		Bt_expert = new Button();
		Bt_EepromOpration = new Button();
		Bt_Curve = new Button();
		Bt_Monitor = new Button();
		Bt_SerialOpen = new Button();
		MegLabel = new Label();
		Bt_SerialPort = new Button();
		pictureBox_Led = new PictureBox();
		lineControl2 = new LineControl();
		lineControl1 = new LineControl();
		((ISupportInitialize)splitContainer1).BeginInit();
		((Control)splitContainer1.Panel1).SuspendLayout();
		((Control)splitContainer1).SuspendLayout();
		((Control)panel_Menu).SuspendLayout();
		((ISupportInitialize)pictureBox_Led).BeginInit();
		((Control)this).SuspendLayout();
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(500, 715);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(135, 14);
		((Control)label2).TabIndex = 2;
		((Control)label2).Text = "Version:20260922";
		((Control)labelRealTime).AutoSize = true;
		((Control)labelRealTime).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)labelRealTime).Location = new Point(645, 715);
		((Control)labelRealTime).Name = "labelRealTime";
		((Control)labelRealTime).Size = new Size(167, 14);
		((Control)labelRealTime).TabIndex = 99;
		((Control)labelRealTime).Text = "2026-06-05  08:30:00";
		timer_time.Interval = 1000;
		timer_time.Tick += Timer_Tick;
		((Control)Label_PortName).AutoSize = true;
		((Control)Label_PortName).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)Label_PortName).Location = new Point(25, 715);
		((Control)Label_PortName).Name = "Label_PortName";
		((Control)Label_PortName).Size = new Size(31, 14);
		((Control)Label_PortName).TabIndex = 102;
		((Control)Label_PortName).Text = "111";
		splitContainer1.FixedPanel = (FixedPanel)1;
		splitContainer1.IsSplitterFixed = true;
		((Control)splitContainer1).Location = new Point(0, 0);
		((Control)splitContainer1).Name = "splitContainer1";
		splitContainer1.Orientation = (Orientation)0;
		((Control)splitContainer1.Panel1).Controls.Add((Control)(object)panel_Menu);
		((Control)splitContainer1.Panel2).BackColor = Color.OldLace;
		((Control)splitContainer1.Panel2).Paint += new PaintEventHandler(splitContainer1_Panel2_Paint);
		((Control)splitContainer1).Size = new Size(815, 710);
		splitContainer1.SplitterDistance = 65;
		((Control)splitContainer1).TabIndex = 103;
		((Control)panel_Menu).BackColor = Color.OldLace;
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_Anlysis);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_DebugMode);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_Theme);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_Export);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_expert);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_EepromOpration);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_Curve);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_Monitor);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_SerialOpen);
		((Control)panel_Menu).Controls.Add((Control)(object)MegLabel);
		((Control)panel_Menu).Controls.Add((Control)(object)Bt_SerialPort);
		((Control)panel_Menu).Location = new Point(0, 0);
		((Control)panel_Menu).Margin = new Padding(4, 2, 4, 2);
		((Control)panel_Menu).Name = "panel_Menu";
		((Control)panel_Menu).Size = new Size(815, 68);
		((Control)panel_Menu).TabIndex = 3;
		((Control)Bt_Anlysis).AutoSize = true;
		((Control)Bt_Anlysis).BackColor = SystemColors.Control;
		((ButtonBase)Bt_Anlysis).FlatStyle = (FlatStyle)1;
		((Control)Bt_Anlysis).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Anlysis).Image = (Image)(object)Resources.数据分析;
		((ButtonBase)Bt_Anlysis).ImageAlign = (ContentAlignment)2;
		((Control)Bt_Anlysis).Location = new Point(508, 2);
		((Control)Bt_Anlysis).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_Anlysis).Name = "Bt_Anlysis";
		((Control)Bt_Anlysis).Size = new Size(56, 60);
		((Control)Bt_Anlysis).TabIndex = 180;
		((Control)Bt_Anlysis).Text = "Anlysis";
		((ButtonBase)Bt_Anlysis).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_Anlysis).UseVisualStyleBackColor = false;
		((Control)Bt_Anlysis).Click += button2_Click;
		((Control)Bt_DebugMode).AutoSize = true;
		((Control)Bt_DebugMode).BackColor = SystemColors.Control;
		((ButtonBase)Bt_DebugMode).FlatStyle = (FlatStyle)1;
		((Control)Bt_DebugMode).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_DebugMode).Image = (Image)(object)Resources.ControlPanel;
		((ButtonBase)Bt_DebugMode).ImageAlign = (ContentAlignment)2;
		((Control)Bt_DebugMode).Location = new Point(250, 2);
		((Control)Bt_DebugMode).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_DebugMode).Name = "Bt_DebugMode";
		((Control)Bt_DebugMode).Size = new Size(84, 60);
		((Control)Bt_DebugMode).TabIndex = 1;
		((Control)Bt_DebugMode).Text = "DebugMode";
		((ButtonBase)Bt_DebugMode).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_DebugMode).UseVisualStyleBackColor = false;
		((Control)Bt_DebugMode).Click += button1_Click;
		((Control)Bt_Theme).AutoSize = true;
		((Control)Bt_Theme).BackColor = SystemColors.Control;
		((ButtonBase)Bt_Theme).FlatStyle = (FlatStyle)1;
		((Control)Bt_Theme).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Theme).Image = (Image)(object)Resources.主题;
		((ButtonBase)Bt_Theme).ImageAlign = (ContentAlignment)2;
		((Control)Bt_Theme).Location = new Point(133, 2);
		((Control)Bt_Theme).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_Theme).Name = "Bt_Theme";
		((Control)Bt_Theme).Size = new Size(56, 60);
		((Control)Bt_Theme).TabIndex = 179;
		((Control)Bt_Theme).Text = "Theme";
		((ButtonBase)Bt_Theme).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_Theme).UseVisualStyleBackColor = false;
		((Control)Bt_Theme).Click += Bt_Theme_Click;
		((Control)Bt_Export).AutoSize = true;
		((Control)Bt_Export).BackColor = SystemColors.Control;
		((ButtonBase)Bt_Export).FlatStyle = (FlatStyle)1;
		((Control)Bt_Export).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Export).Image = (Image)(object)Resources.导出;
		((ButtonBase)Bt_Export).ImageAlign = (ContentAlignment)2;
		((Control)Bt_Export).Location = new Point(455, 2);
		((Control)Bt_Export).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_Export).Name = "Bt_Export";
		((Control)Bt_Export).Size = new Size(51, 60);
		((Control)Bt_Export).TabIndex = 178;
		((Control)Bt_Export).Text = "Export";
		((ButtonBase)Bt_Export).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_Export).UseVisualStyleBackColor = false;
		((Control)Bt_Export).Click += Bt_Export_Click;
		((Control)Bt_expert).AutoSize = true;
		((Control)Bt_expert).BackColor = SystemColors.Control;
		((ButtonBase)Bt_expert).FlatStyle = (FlatStyle)1;
		((Control)Bt_expert).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_expert).Image = (Image)(object)Resources.专家模式;
		((ButtonBase)Bt_expert).ImageAlign = (ContentAlignment)2;
		((Control)Bt_expert).Location = new Point(566, 2);
		((Control)Bt_expert).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_expert).Name = "Bt_expert";
		((Control)Bt_expert).Size = new Size(51, 60);
		((Control)Bt_expert).TabIndex = 177;
		((Control)Bt_expert).Text = "Expert";
		((ButtonBase)Bt_expert).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_expert).UseVisualStyleBackColor = false;
		((Control)Bt_expert).Click += bt_expert_Click;
		((Control)Bt_EepromOpration).AutoSize = true;
		((Control)Bt_EepromOpration).BackColor = SystemColors.Control;
		((ButtonBase)Bt_EepromOpration).FlatStyle = (FlatStyle)1;
		((Control)Bt_EepromOpration).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_EepromOpration).Image = (Image)(object)Resources.EEPROM;
		((ButtonBase)Bt_EepromOpration).ImageAlign = (ContentAlignment)2;
		((Control)Bt_EepromOpration).Location = new Point(385, 2);
		((Control)Bt_EepromOpration).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_EepromOpration).Name = "Bt_EepromOpration";
		((Control)Bt_EepromOpration).Size = new Size(68, 60);
		((Control)Bt_EepromOpration).TabIndex = 176;
		((Control)Bt_EepromOpration).Text = "EEPROM";
		((ButtonBase)Bt_EepromOpration).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_EepromOpration).UseVisualStyleBackColor = false;
		((Control)Bt_EepromOpration).Click += Bt_EepromOpration_Click;
		((Control)Bt_Curve).AutoSize = true;
		((Control)Bt_Curve).BackColor = SystemColors.Control;
		((ButtonBase)Bt_Curve).FlatStyle = (FlatStyle)1;
		((Control)Bt_Curve).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Curve).Image = (Image)(object)Resources.ChartLine;
		((ButtonBase)Bt_Curve).ImageAlign = (ContentAlignment)2;
		((Control)Bt_Curve).Location = new Point(335, 2);
		((Control)Bt_Curve).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_Curve).Name = "Bt_Curve";
		((Control)Bt_Curve).Size = new Size(49, 60);
		((Control)Bt_Curve).TabIndex = 175;
		((Control)Bt_Curve).Text = "Curve";
		((ButtonBase)Bt_Curve).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_Curve).UseVisualStyleBackColor = false;
		((Control)Bt_Curve).Click += Bt_Curve_Click;
		((Control)Bt_Monitor).AutoSize = true;
		((Control)Bt_Monitor).BackColor = SystemColors.Control;
		((ButtonBase)Bt_Monitor).FlatStyle = (FlatStyle)1;
		((Control)Bt_Monitor).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_Monitor).Image = (Image)(object)Resources.monitor;
		((ButtonBase)Bt_Monitor).ImageAlign = (ContentAlignment)2;
		((Control)Bt_Monitor).Location = new Point(191, 2);
		((Control)Bt_Monitor).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_Monitor).Name = "Bt_Monitor";
		((Control)Bt_Monitor).Size = new Size(57, 60);
		((Control)Bt_Monitor).TabIndex = 3;
		((Control)Bt_Monitor).Text = "Monitor";
		((ButtonBase)Bt_Monitor).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_Monitor).UseVisualStyleBackColor = false;
		((Control)Bt_Monitor).Click += Bt_Monitor_Click;
		((Control)Bt_SerialOpen).AutoSize = true;
		((Control)Bt_SerialOpen).BackColor = SystemColors.Control;
		((ButtonBase)Bt_SerialOpen).FlatStyle = (FlatStyle)1;
		((Control)Bt_SerialOpen).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_SerialOpen).Image = (Image)(object)Resources.Open1;
		((ButtonBase)Bt_SerialOpen).ImageAlign = (ContentAlignment)2;
		((Control)Bt_SerialOpen).Location = new Point(3, 2);
		((Control)Bt_SerialOpen).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_SerialOpen).Name = "Bt_SerialOpen";
		((Control)Bt_SerialOpen).Size = new Size(47, 60);
		((Control)Bt_SerialOpen).TabIndex = 2;
		((Control)Bt_SerialOpen).Text = "Open";
		((ButtonBase)Bt_SerialOpen).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_SerialOpen).UseVisualStyleBackColor = false;
		((Control)Bt_SerialOpen).Click += Bt_SerialOpen_Click;
		((Control)MegLabel).AutoSize = true;
		((Control)MegLabel).Font = new Font("Arial Black", 32.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)MegLabel).ForeColor = Color.MediumSeaGreen;
		((Control)MegLabel).Location = new Point(683, 2);
		((Control)MegLabel).Name = "MegLabel";
		((Control)MegLabel).Size = new Size(133, 60);
		((Control)MegLabel).TabIndex = 174;
		((Control)MegLabel).Text = "MEG";
		((Control)Bt_SerialPort).AutoSize = true;
		((Control)Bt_SerialPort).BackColor = SystemColors.Control;
		((ButtonBase)Bt_SerialPort).FlatStyle = (FlatStyle)1;
		((Control)Bt_SerialPort).Font = new Font("Arial", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ButtonBase)Bt_SerialPort).Image = (Image)(object)Resources.port;
		((ButtonBase)Bt_SerialPort).ImageAlign = (ContentAlignment)2;
		((Control)Bt_SerialPort).Location = new Point(51, 2);
		((Control)Bt_SerialPort).Margin = new Padding(4, 2, 4, 2);
		((Control)Bt_SerialPort).Name = "Bt_SerialPort";
		((Control)Bt_SerialPort).Size = new Size(80, 60);
		((Control)Bt_SerialPort).TabIndex = 0;
		((Control)Bt_SerialPort).Text = "Port Setting";
		((ButtonBase)Bt_SerialPort).TextAlign = (ContentAlignment)512;
		((ButtonBase)Bt_SerialPort).UseVisualStyleBackColor = false;
		((Control)Bt_SerialPort).Click += Bt_SerialPort_Click;
		pictureBox_Led.Image = (Image)componentResourceManager.GetObject("pictureBox_Led.Image");
		pictureBox_Led.InitialImage = (Image)componentResourceManager.GetObject("pictureBox_Led.InitialImage");
		((Control)pictureBox_Led).Location = new Point(3, 715);
		((Control)pictureBox_Led).Name = "pictureBox_Led";
		((Control)pictureBox_Led).Size = new Size(16, 16);
		pictureBox_Led.TabIndex = 98;
		pictureBox_Led.TabStop = false;
		((Control)lineControl2).BackColor = Color.Transparent;
		lineControl2.LineThickness = 2;
		((Control)lineControl2).Location = new Point(735, 715);
		((Control)lineControl2).MinimumSize = new Size(2, 10);
		((Control)lineControl2).Name = "lineControl2";
		lineControl2.Orientation = LineControl.LineOrientation.Vertical;
		((Control)lineControl2).Size = new Size(2, 16);
		((Control)lineControl2).TabIndex = 100;
		((Control)lineControl2).Text = "lineControl2";
		((Control)lineControl1).BackColor = Color.Transparent;
		lineControl1.LineThickness = 2;
		((Control)lineControl1).Location = new Point(640, 715);
		((Control)lineControl1).MinimumSize = new Size(2, 10);
		((Control)lineControl1).Name = "lineControl1";
		lineControl1.Orientation = LineControl.LineOrientation.Vertical;
		((Control)lineControl1).Size = new Size(2, 16);
		((Control)lineControl1).TabIndex = 0;
		((Control)lineControl1).Text = "lineControl1";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).BackColor = SystemColors.ButtonHighlight;
		((Form)this).ClientSize = new Size(819, 736);
		((Control)this).Controls.Add((Control)(object)splitContainer1);
		((Control)this).Controls.Add((Control)(object)Label_PortName);
		((Control)this).Controls.Add((Control)(object)lineControl2);
		((Control)this).Controls.Add((Control)(object)lineControl1);
		((Control)this).Controls.Add((Control)(object)labelRealTime);
		((Control)this).Controls.Add((Control)(object)pictureBox_Led);
		((Control)this).Controls.Add((Control)(object)label2);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Control)this).Name = "BaseMainWindow";
		((Control)this).Text = "MegSoft";
		((Form)this).Load += BaseMainWindow_Load;
		((Control)splitContainer1.Panel1).ResumeLayout(false);
		((ISupportInitialize)splitContainer1).EndInit();
		((Control)splitContainer1).ResumeLayout(false);
		((Control)panel_Menu).ResumeLayout(false);
		((Control)panel_Menu).PerformLayout();
		((ISupportInitialize)pictureBox_Led).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	public static string GetStopReason()
	{
		byte b = (byte)(pInfo[32] & 0xF);
		byte num = (byte)(pInfo[18] & 0x80);
		string result = "";
		if (num != 0 && LastSystemOnOff == 0)
		{
			result = "Outdoor system running";
		}
		if (LastStopReason != b)
		{
			switch (b)
			{
			case 1:
				result = "Receive indoor instructions standby";
				break;
			case 2:
				result = "Mode change,Compressor stop";
				break;
			case 3:
				result = "Indoor room temp reach to stop";
				break;
			case 4:
				result = "Ac Curr protect,Compressor stop";
				break;
			case 5:
				result = "Indoor FAN motor fault,Compressor stop";
				break;
			case 6:
				result = "Indoor Evaporator sensor fault";
				break;
			case 7:
				result = "Indoor Room Sensor Fault";
				break;
			default:
				result = "Stop reason" + b;
				break;
			case 0:
				break;
			}
		}
		LastStopReason = b;
		LastSystemOnOff = num;
		return result;
	}

	public static string GetOcEvent()
	{
		byte b = (byte)(pInfo[18] & 4);
		byte b2 = (byte)(pInfo[18] & 0x40);
		byte b3 = (byte)(pInfo[27] & 4);
		byte b4 = (byte)(pInfo[27] & 8);
		byte b5 = (byte)(pInfo[27] & 1);
		string result = "";
		if (b5 != BackForeverStopFlag && b5 != 0)
		{
			result = "Permanent stop，need to cut off power to start again！！";
		}
		if (b != BackDefrostFlag)
		{
			result = ((b == 0) ? ("Exit defrost，Condenser temperature：" + (pInfo[14] - 60) / 2 + "℃") : ("Enter defrost，Condenser temperature：" + (pInfo[14] - 60) / 2 + "℃"));
		}
		if (b2 != BackReturnOilFlag)
		{
			result = ((b2 == 0) ? "Exit oil return" : "Enter oil return");
		}
		if (b3 != BackMildewFlag)
		{
			result = ((b3 == 0) ? ("Exit mildew,evaporator temperature：" + (pInfo[13] - 60) / 2 + "℃") : ("Enter mildew,evaporator temperature：" + (pInfo[13] - 60) / 2 + "℃"));
		}
		if (b4 != BackECOFlag)
		{
			result = ((b4 == 0) ? "Exit ECO function" : "Enter ECO function");
		}
		BackDefrostFlag = b;
		BackReturnOilFlag = b2;
		BackMildewFlag = b3;
		BackECOFlag = b4;
		BackForeverStopFlag = b5;
		return result;
	}

	public static string GetStateEvent()
	{
		if (pInfo[0] == 187 && pInfo[1] == 2)
		{
			FailureID = (FailureID & 0xFF) | (pInfo[2] << 8);
			ProtectID = (ProtectID & 0xFF) | (pInfo[3] << 8);
			ProtectWindQ = pInfo[21];
		}
		if (pInfo[0] == 170 && (pInfo[1] == 80 || pInfo[1] == 16 || pInfo[1] == 32 || pInfo[1] == 48 || pInfo[1] == 64))
		{
			FailureID = (FailureID & 0xFF00) | pInfo[6];
			ProtectID = (ProtectID & 0xFF00) | pInfo[7];
			LimitedID = pInfo[8];
			DownID = pInfo[28];
			SysMode = pInfo[2];
		}
		string result = "";
		if (BackDownID != DownID)
		{
			if ((DownID & 1) != (BackDownID & 1))
			{
				if ((DownID & 1) != 0)
				{
					result = "Condenser temp down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 1) != 0)
				{
					result = "Condenser temp down freq remove。OPT:" + (pInfo[14] - 60) / 2 + "℃";
				}
			}
			if ((DownID & 2) != (BackDownID & 2))
			{
				if ((DownID & 2) != 0)
				{
					result = "Evaporator temp down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 2) != 0)
				{
					result = "Evaporator temp down freq remove。IPT:" + (pInfo[13] - 60) / 2 + "℃";
				}
			}
			if ((DownID & 4) != (BackDownID & 4))
			{
				if ((DownID & 4) != 0)
				{
					result = "Compressor discharge temp down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 4) != 0)
				{
					result = "Compressor discharge temp down freq remove。OHT:" + (pInfo[12] - 30) + "℃";
				}
			}
			if ((DownID & 8) != (BackDownID & 8))
			{
				if ((DownID & 8) != 0)
				{
					result = "AC curr down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 8) != 0)
				{
					result = "AC curr down freq remove";
				}
			}
			if ((DownID & 0x10) != (BackDownID & 0x10))
			{
				if ((DownID & 0x10) != 0)
				{
					result = "Compressor phase curr down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 0x10) != 0)
				{
					result = "Compressor phase curr down freq remove";
				}
			}
			if ((DownID & 0x20) != (BackDownID & 0x20))
			{
				if ((DownID & 0x20) != 0)
				{
					result = "IPM temperature down freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackDownID & 0x20) != 0)
				{
					result = "IPM temperature down freq remove";
				}
			}
		}
		if (BackLimitedID != LimitedID && DownID == 0)
		{
			if ((LimitedID & 0x80) != (BackLimitedID & 0x80))
			{
				if ((LimitedID & 0x80) != 0)
				{
					result = "Compressor discharge temp Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 0x80) != 0)
				{
					result = "Compressor discharge temp Limit freq remove。 OHT:" + (pInfo[12] - 30) + "℃";
				}
			}
			if ((LimitedID & 0x40) != (BackLimitedID & 0x40))
			{
				if ((LimitedID & 0x40) != 0)
				{
					result = "AC curr Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 0x40) != 0)
				{
					result = "AC curr Limit freq remove。";
				}
			}
			if ((LimitedID & 0x20) != (BackLimitedID & 0x20))
			{
				if ((LimitedID & 0x20) != 0)
				{
					result = "AC volt Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 0x20) != 0)
				{
					result = "AC volt Limit freq  remove。 Volt:" + pInfo[15] * 2 + "V";
				}
			}
			if ((LimitedID & 0x10) != (BackLimitedID & 0x10))
			{
				if ((LimitedID & 0x10) != 0)
				{
					result = "Outdoor environment temp Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 0x10) != 0)
				{
					result = "Outdoor environment temp Limit remove。 OAT:" + (double)(pInfo[11] - 60) / 2.0 + "℃";
				}
			}
			if ((LimitedID & 8) != (BackLimitedID & 8))
			{
				if ((LimitedID & 8) != 0)
				{
					result = "Evaporator temp Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 8) != 0)
				{
					result = "Evaporator temp Limit freq remove。";
				}
			}
			if ((LimitedID & 4) != (BackLimitedID & 4))
			{
				if ((LimitedID & 4) != 0)
				{
					result = "Condenser temp Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 4) != 0)
				{
					result = "Condenser temp Limit freq remove。";
				}
			}
			if ((LimitedID & 2) != (BackLimitedID & 2))
			{
				if ((LimitedID & 2) != 0)
				{
					result = "IPM Temp Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 4) != 0)
				{
					result = "IPM Temp Limit freq remove。";
				}
			}
			if ((LimitedID & 1) != (BackLimitedID & 1))
			{
				if ((LimitedID & 4) != 0)
				{
					result = "DC Current Limit freq。 Limit F" + pInfo[5] + "Run";
				}
				else if ((BackLimitedID & 4) != 0)
				{
					result = "DC Current Limit freq remove。";
				}
			}
		}
		if (BackProtectID != ProtectID)
		{
			if ((BackProtectID & 0x2000) != (ProtectID & 0x2000))
			{
				result = (((ProtectID & 0x2000) != 0) ? "IPM Permanent to stop。" : "IPM Permanent stop protect remove。");
			}
			if ((BackProtectID & 0x1000) != (ProtectID & 0x1000))
			{
				result = (((ProtectID & 0x1000) != 0) ? "IPM Over temp protect to stop。" : "IPM Over temp protect remove。");
			}
			if ((BackProtectID & 0x800) != (ProtectID & 0x800))
			{
				result = (((ProtectID & 0x800) != 0) ? "Te overload protect to stop。" : "Te overload protect remove。");
			}
			if ((BackProtectID & 0x400) != (ProtectID & 0x400))
			{
				result = (((ProtectID & 0x400) != 0) ? "Te freeze protect to stop。" : "Te freeze protect remove。");
			}
			if ((BackProtectID & 0x200) != (ProtectID & 0x200))
			{
				result = (((ProtectID & 0x200) != 0) ? "DC current protect to stop。" : "DC current protect remove。");
			}
			if ((BackProtectID & 0x100) != (ProtectID & 0x100))
			{
				result = (((ProtectID & 0x100) != 0) ? "DC volt protect to stop。" : "DC volt protect remove。");
			}
			if ((BackProtectID & 0x80) != (ProtectID & 0x80))
			{
				result = (((ProtectID & 0x80) != 0) ? "Compressor discharge temp protect to stop。" : "Compressor discharge temp protect remove。");
			}
			if ((BackProtectID & 0x40) != (ProtectID & 0x40))
			{
				result = (((ProtectID & 0x40) != 0) ? ("Compressor fault protect to stop。\u3000" + Disp_ErrorCodeInfo()) : "Compressor fault protect remove。");
			}
			if ((BackProtectID & 0x20) != (ProtectID & 0x20))
			{
				result = (((ProtectID & 0x20) != 0) ? ("AC volt protct to stop, Vac:" + pInfo[15] * 2 + "V") : " AC volt protct remove。");
			}
			if ((BackProtectID & 0x10) != (ProtectID & 0x10))
			{
				result = (((ProtectID & 0x10) != 0) ? "AC curr protect to stop。" : "AC curr protect remove。");
			}
			if ((BackProtectID & 8) != (ProtectID & 8))
			{
				result = (((ProtectID & 8) != 0) ? "Outdoor environment temp protect to stop。" : "Outdoor environment temp protect remove。");
			}
			if ((BackProtectID & 4) != (ProtectID & 4))
			{
				result = (((ProtectID & 4) != 0) ? "Evaporator temp protect to stop。" : "Evaporator temp protect remove。");
			}
			if ((BackProtectID & 2) != (ProtectID & 2))
			{
				result = (((ProtectID & 2) != 0) ? "Condenser temp protect to stop。" : "Condenser temp protect remove。");
			}
			if ((BackProtectID & 1) != (ProtectID & 1))
			{
				result = (((ProtectID & 1) != 0) ? "Indoor room temp protect to stop。" : "Indoor room temp protect remove。");
			}
		}
		if (ProtectWindQ != ProtectWindS)
		{
			if (ProtectWindQ == 1)
			{
				result = "Enter the protection of windfree mode-Zone1。";
			}
			else if (ProtectWindQ == 2)
			{
				result = "Enter the protection of windfree mode-Zone2 (1step)。";
			}
			else if (ProtectWindQ == 4)
			{
				result = "Enter the protection of windfree mode-Zone2 (2step)。";
			}
		}
		if (BackSysMode != SysMode)
		{
			if (SysMode == 0)
			{
				result = "Receive indoor instruction，standby。";
			}
			if (SysMode == 1)
			{
				result = "Receive indoor instruction，cool_mode。";
			}
			if (SysMode == 2)
			{
				result = "Receive indoor instruction，heat_mode。";
			}
			if (SysMode == 3)
			{
				result = "Receive indoor instruction，fan_mode。";
			}
			if (SysMode == 4)
			{
				result = "Receive indoor instruction，dry_mode。";
			}
		}
		if (BackFailureID != FailureID)
		{
			if ((FailureID & 0x80) != 0)
			{
				result = "IPM fault";
			}
			if ((FailureID & 0x40) != 0)
			{
				result = "Compressor Driver fault,-" + Disp_ErrorCodeInfo() + pInfo[15] * 2 + ":" + pInfo[27];
			}
			if ((FailureID & 0x20) != 0)
			{
				result = "Outfan motor fault";
			}
			if ((FailureID & 0x10) != 0)
			{
				result = " Communication with indoor fault";
			}
			if ((FailureID & 8) != 0)
			{
				result = "Compressor discharge sensor fault";
			}
			if ((FailureID & 4) != 0)
			{
				result = "Outdoor Condenser sensor fault";
			}
			if ((FailureID & 2) != 0)
			{
				result = "Outdoor environment sensor fault";
			}
			if ((FailureID & 1) != 0)
			{
				result = "model select fault";
			}
			if ((FailureID & 0x4000) > 0)
			{
				result = "Td Permanent";
			}
			if ((FailureID & 0x2000) > 0)
			{
				result = "DCCur Permanent";
			}
			if ((FailureID & 0x1000) > 0)
			{
				result = "Comp Start Fault";
			}
			if ((FailureID & 0x800) > 0)
			{
				result = "Leak fluorine";
			}
			if ((FailureID & 0x400) > 0)
			{
				result = "Tsu Sensor";
			}
			if ((FailureID & 0x200) > 0)
			{
				result = "Communicate to driver";
			}
			if ((FailureID & 0x100) > 0)
			{
				result = "DcFan IPM";
			}
		}
		BackFailureID = FailureID;
		BackProtectID = ProtectID;
		BackLimitedID = LimitedID;
		BackDownID = DownID;
		ProtectWindS = ProtectWindQ;
		BackSysMode = SysMode;
		return result;
	}
}
