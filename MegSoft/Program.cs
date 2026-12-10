using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace MegSoft;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		Application.Run((Form)(object)new BaseMainWindow());
	}

	private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		string name = "MegSoft." + new AssemblyName(args.Name).Name + ".dll";
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		if (stream != null)
		{
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			return Assembly.Load(array);
		}
		return null;
	}
}
