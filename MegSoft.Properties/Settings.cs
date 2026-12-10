using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace MegSoft.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.2.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

	public static Settings Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string user
	{
		get
		{
			return (string)((SettingsBase)this)["user"];
		}
		set
		{
			((SettingsBase)this)["user"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string pas
	{
		get
		{
			return (string)((SettingsBase)this)["pas"];
		}
		set
		{
			((SettingsBase)this)["pas"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://img.megmeet.com:8088/img/zzdq/bpjd/Setup/Mesburn/authentication.xml")]
	public string url
	{
		get
		{
			return (string)((SettingsBase)this)["url"];
		}
		set
		{
			((SettingsBase)this)["url"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string EE_SerieStr
	{
		get
		{
			return (string)((SettingsBase)this)["EE_SerieStr"];
		}
		set
		{
			((SettingsBase)this)["EE_SerieStr"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string ReportStr
	{
		get
		{
			return (string)((SettingsBase)this)["ReportStr"];
		}
		set
		{
			((SettingsBase)this)["ReportStr"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("C:\\MegSoftReport\\")]
	public string ReportPath
	{
		get
		{
			return (string)((SettingsBase)this)["ReportPath"];
		}
		set
		{
			((SettingsBase)this)["ReportPath"] = value;
		}
	}
}
