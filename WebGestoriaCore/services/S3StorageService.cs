using System;
using System.IO;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace WebGestoriaCore.Services;

public class S3StorageService : IStorageService
{
	private readonly string _bucketName;

	private readonly string _bucketUrl;

	private readonly IAmazonS3 _s3Client;

	public S3StorageService(IConfiguration config)
	{
		IConfigurationSection s3Config = config.GetSection("AWS:S3");
		_bucketName = s3Config["BucketName"];
		_bucketUrl = s3Config["BucketUrl"];
		_s3Client = new AmazonS3Client(s3Config["AccessKey"], s3Config["SecretKey"], RegionEndpoint.GetBySystemName(s3Config["Region"]));
	}

	public async Task<string> UploadFileAsync(IFormFile file)
	{
		string key = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
		using Stream stream = file.OpenReadStream();
		TransferUtilityUploadRequest request = new TransferUtilityUploadRequest
		{
			InputStream = stream,
			Key = key,
			BucketName = _bucketName,
			CannedACL = S3CannedACL.PublicRead
		};
		TransferUtility transferUtility = new TransferUtility(_s3Client);
		await transferUtility.UploadAsync(request);
		return _bucketUrl + key;
	}
}
