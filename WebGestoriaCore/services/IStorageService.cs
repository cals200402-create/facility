using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WebGestoriaCore.Services;

public interface IStorageService
{
	Task<string> UploadFileAsync(IFormFile file);
}
