using System;
using System.IO;
using System.Web;

public class FileUploadSimulator
{
	public string FileName { get; set; }
	public bool HasFile { get; set; }
	public byte[] FileBytes { get; set; }

	public FileUploadSimulator(string filePath)
	{
		if (File.Exists(filePath))
		{
			FileName = Path.GetFileName(filePath);
			HasFile = true;
			FileBytes = File.ReadAllBytes(filePath);
		}
		else
		{
			HasFile = false;
		}
	}

	public void SaveAs(string savePath)
	{
		if (HasFile)
		{
			File.WriteAllBytes(savePath, FileBytes);
		}
	}
}
