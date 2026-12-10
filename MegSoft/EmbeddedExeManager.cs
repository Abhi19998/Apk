using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MegSoft;

public class EmbeddedExeManager
{
	private Dictionary<string, string> _extractedFiles = new Dictionary<string, string>();

	public Process RunEmbeddedExe(string resourceName, string arguments = null, bool waitForExit = false)
	{
		try
		{
			if (Assembly.GetExecutingAssembly().GetManifestResourceInfo(resourceName) == null)
			{
				throw new ArgumentException("资源 '" + resourceName + "' 不存在");
			}
			string orExtractExe = GetOrExtractExe(resourceName);
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = orExtractExe,
				Arguments = (arguments ?? string.Empty),
				UseShellExecute = true,
				WorkingDirectory = Path.GetDirectoryName(orExtractExe)
			});
			if (waitForExit)
			{
				process?.WaitForExit();
			}
			return process;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private string GetOrExtractExe(string resourceName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string fileName = Path.GetFileName(resourceName);
		string text = Path.Combine(Path.GetTempPath(), "MegSoft");
		string text2 = Path.Combine(text, fileName);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		if (IsFileInUse(text2))
		{
			return text2;
		}
		using (Stream stream = executingAssembly.GetManifestResourceStream(resourceName))
		{
			using FileStream destination = new FileStream(text2, FileMode.Create);
			stream.CopyTo(destination);
		}
		File.SetAttributes(text2, FileAttributes.Normal);
		_extractedFiles[resourceName] = text2;
		return text2;
	}

	private bool IsFileInUse(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return false;
		}
		try
		{
			using (new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
			{
			}
			return false;
		}
		catch (IOException)
		{
			return true;
		}
	}

	public void CleanupExtractedFiles()
	{
		foreach (string value in _extractedFiles.Values)
		{
			try
			{
				if (File.Exists(value))
				{
					File.Delete(value);
				}
			}
			catch
			{
			}
		}
		_extractedFiles.Clear();
	}

	public List<string> GetAllEmbeddedResources()
	{
		return Assembly.GetExecutingAssembly().GetManifestResourceNames().ToList();
	}

	public string GetExtractedExePath(string resourceName)
	{
		return GetOrExtractExe(resourceName);
	}
}
