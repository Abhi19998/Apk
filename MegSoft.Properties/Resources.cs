using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace MegSoft.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("MegSoft.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap ChartLine => (Bitmap)ResourceManager.GetObject("ChartLine", resourceCulture);

	internal static Bitmap Close => (Bitmap)ResourceManager.GetObject("Close", resourceCulture);

	internal static Bitmap ControlPanel => (Bitmap)ResourceManager.GetObject("ControlPanel", resourceCulture);

	internal static Bitmap EEPROM => (Bitmap)ResourceManager.GetObject("EEPROM", resourceCulture);

	internal static Bitmap green => (Bitmap)ResourceManager.GetObject("green", resourceCulture);

	internal static Bitmap monitor => (Bitmap)ResourceManager.GetObject("monitor", resourceCulture);

	internal static Bitmap Open1 => (Bitmap)ResourceManager.GetObject("Open1", resourceCulture);

	internal static Bitmap port => (Bitmap)ResourceManager.GetObject("port", resourceCulture);

	internal static Bitmap red => (Bitmap)ResourceManager.GetObject("red", resourceCulture);

	internal static Bitmap Reset => (Bitmap)ResourceManager.GetObject("Reset", resourceCulture);

	internal static Bitmap yellow => (Bitmap)ResourceManager.GetObject("yellow", resourceCulture);

	internal static Bitmap 下载 => (Bitmap)ResourceManager.GetObject("下载", resourceCulture);

	internal static Bitmap 专家模式 => (Bitmap)ResourceManager.GetObject("专家模式", resourceCulture);

	internal static Bitmap 串口 => (Bitmap)ResourceManager.GetObject("串口", resourceCulture);

	internal static Bitmap 主题 => (Bitmap)ResourceManager.GetObject("主题", resourceCulture);

	internal static Bitmap 加载 => (Bitmap)ResourceManager.GetObject("加载", resourceCulture);

	internal static Bitmap 复位__2_ => (Bitmap)ResourceManager.GetObject("复位 (2)", resourceCulture);

	internal static Bitmap 对 => (Bitmap)ResourceManager.GetObject("对", resourceCulture);

	internal static Bitmap 导出 => (Bitmap)ResourceManager.GetObject("导出", resourceCulture);

	internal static Bitmap 数据分析 => (Bitmap)ResourceManager.GetObject("数据分析", resourceCulture);

	internal static Bitmap 数据分析1 => (Bitmap)ResourceManager.GetObject("数据分析1", resourceCulture);

	internal static Bitmap 确认 => (Bitmap)ResourceManager.GetObject("确认", resourceCulture);

	internal static Bitmap 粉色 => (Bitmap)ResourceManager.GetObject("粉色", resourceCulture);

	internal static Bitmap 紫色 => (Bitmap)ResourceManager.GetObject("紫色", resourceCulture);

	internal static Bitmap 红色 => (Bitmap)ResourceManager.GetObject("红色", resourceCulture);

	internal static Bitmap 绿色 => (Bitmap)ResourceManager.GetObject("绿色", resourceCulture);

	internal static Bitmap 蓝色 => (Bitmap)ResourceManager.GetObject("蓝色", resourceCulture);

	internal static Bitmap 错误 => (Bitmap)ResourceManager.GetObject("错误", resourceCulture);

	internal Resources()
	{
	}
}
