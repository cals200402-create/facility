using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace WebGestoriaCore.Services;

public class LocalStorageService : IStorageService
{
	private readonly string _uploadsFolder;

	public LocalStorageService(IWebHostEnvironment env)
	{
		_uploadsFolder = Path.Combine(env.WebRootPath, "uploads");
		if (!Directory.Exists(_uploadsFolder))
		{
			Directory.CreateDirectory(_uploadsFolder);
		}
	}

	public async Task<string> UploadFileAsync(IFormFile file)
	{
		string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
		string filePath = Path.Combine(_uploadsFolder, fileName);
		using FileStream stream = new FileStream(filePath, FileMode.Create);
		await file.CopyToAsync(stream);
		return fileName;
	}
}
