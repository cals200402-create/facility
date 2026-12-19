using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;

namespace WebGestoriaCore.Services;

public class S3Service
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;
    private readonly string _folderBasePath;
    private readonly bool _isConfigured;

    public S3Service(IConfiguration configuration)
    {
        // 🔧 FIX: Usar la ruta correcta de configuración AWS:S3:AccessKey
        string accessKey = configuration["AWS:S3:AccessKey"];
        string secretKey = configuration["AWS:S3:SecretKey"];
        string region = configuration["AWS:S3:Region"] ?? "mx-central-1";
        _bucketName = configuration["AWS:S3:BucketName"];
        _folderBasePath = "facility"; // Fijo, no desde configuración

        Console.WriteLine("=== INICIALIZANDO S3 SERVICE ===");
        Console.WriteLine("Bucket: " + _bucketName);
        Console.WriteLine("Región: " + region);
        Console.WriteLine("FolderBasePath: " + _folderBasePath);
        Console.WriteLine("AccessKey: " + (string.IsNullOrEmpty(accessKey) ? "❌ No configurada" : "✅ Configurada"));
        Console.WriteLine("SecretKey: " + (string.IsNullOrEmpty(secretKey) ? "❌ No configurada" : "✅ Configurada"));

        // Verificar que las credenciales estén configuradas
        if (!string.IsNullOrEmpty(accessKey) && !string.IsNullOrEmpty(secretKey) && !string.IsNullOrEmpty(_bucketName))
        {
            try
            {
                RegionEndpoint awsRegion = RegionEndpoint.GetBySystemName(region);
                _s3Client = new AmazonS3Client(accessKey, secretKey, awsRegion);
                _isConfigured = true;
                Console.WriteLine("✅ S3 Service inicializado correctamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al inicializar S3 Client: {ex.Message}");
                _s3Client = null;
                _isConfigured = false;
            }
        }
        else
        {
            Console.WriteLine("⚠️ Credenciales de S3 no configuradas correctamente");
            _s3Client = null;
            _isConfigured = false;
        }
    }

    public async Task<bool> SubirArchivoAsync(Stream stream, string key, string contentType = "image/jpeg")
    {
        if (!_isConfigured || _s3Client == null)
        {
            Console.WriteLine("❌ S3 no está configurado correctamente");
            return false;
        }

        try
        {
            string fullKey = key;
            if (!string.IsNullOrEmpty(_folderBasePath) && !key.StartsWith(_folderBasePath))
            {
                fullKey = _folderBasePath.TrimEnd('/') + "/" + key;
            }
            Console.WriteLine("⬆️ Subiendo archivo a S3: " + _bucketName + "/" + fullKey);
            PutObjectRequest request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = fullKey,
                InputStream = stream,
                ContentType = contentType,
                AutoCloseStream = false
            };
            PutObjectResponse response = await _s3Client.PutObjectAsync(request);
            bool exito = response.HttpStatusCode >= HttpStatusCode.OK && response.HttpStatusCode < HttpStatusCode.MultipleChoices;
            if (exito)
            {
                Console.WriteLine("✅ Archivo subido correctamente: " + fullKey);
            }
            else
            {
                Console.WriteLine($"❌ Error subiendo archivo. HTTP Status: {response.HttpStatusCode}");
            }
            return exito;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error en SubirArchivoAsync: " + ex.Message);
            return false;
        }
    }

    public string ObtenerUrlFirmada(string key)
    {
        if (!_isConfigured || _s3Client == null)
        {
            Console.WriteLine("❌ S3 no está configurado correctamente");
            return null;
        }

        try
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            if (key.StartsWith("http://") || key.StartsWith("https://"))
            {
                return key;
            }
            string fullKey = key;
            if (!string.IsNullOrEmpty(_folderBasePath) && !key.StartsWith(_folderBasePath))
            {
                fullKey = _folderBasePath.TrimEnd('/') + "/" + key;
            }
            Console.WriteLine("🔑 Generando URL firmada para: " + fullKey);
            GetPreSignedUrlRequest request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = fullKey,
                Expires = DateTime.UtcNow.AddHours(24.0),
                Protocol = Protocol.HTTPS
            };
            string url = _s3Client.GetPreSignedURL(request);
            Console.WriteLine("✅ URL generada (primeros 100 chars): " + url?.Substring(0, Math.Min(100, url?.Length ?? 0)) + "...");
            return url;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error generando URL firmada para " + key + ": " + ex.Message);
            return null;
        }
    }

    public string ObtenerUrlFirmadaPorId(string idInmueble, string nombreArchivo)
    {
        if (!_isConfigured || _s3Client == null)
        {
            return null;
        }

        try
        {
            if (string.IsNullOrEmpty(nombreArchivo))
            {
                return null;
            }
            string key = idInmueble + "/" + nombreArchivo;
            return ObtenerUrlFirmada(key);
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error en ObtenerUrlFirmadaPorId: " + ex.Message);
            return null;
        }
    }

    public string ObtenerUrlFirmadaPorNombre(string idInmueble, string nombreArchivo)
    {
        return ObtenerUrlFirmadaPorId(idInmueble, nombreArchivo);
    }

    public async Task<List<ImagenInfo>> ListarImagenesPorCarpeta(string idInmueble)
    {
        if (!_isConfigured || _s3Client == null)
        {
            Console.WriteLine("❌ S3 no está configurado correctamente");
            return new List<ImagenInfo>();
        }

        try
        {
            string prefix = (string.IsNullOrEmpty(_folderBasePath) ? (idInmueble + "/") : (_folderBasePath.TrimEnd('/') + "/" + idInmueble + "/"));
            Console.WriteLine("🔍 Buscando en: " + _bucketName + "/" + prefix);
            ListObjectsV2Request request = new ListObjectsV2Request
            {
                BucketName = _bucketName,
                Prefix = prefix,
                MaxKeys = 500
            };
            ListObjectsV2Response response = await _s3Client.ListObjectsV2Async(request);
            List<ImagenInfo> imagenes = new List<ImagenInfo>();
            List<S3Object> objetos = response?.S3Objects ?? new List<S3Object>();
            Console.WriteLine($"📊 Objetos encontrados: {objetos.Count}");
            foreach (S3Object obj in objetos)
            {
                if (!obj.Key.EndsWith("/") && EsArchivoImagen(obj.Key))
                {
                    string nombreArchivo = obj.Key.Substring(obj.Key.LastIndexOf('/') + 1);
                    string url = ObtenerUrlFirmada(obj.Key);
                    DateTime? fecha = ExtraerFechaDeNombre(nombreArchivo);
                    imagenes.Add(new ImagenInfo
                    {
                        Nombre = nombreArchivo,
                        Url = url,
                        Key = obj.Key,
                        Tamanio = obj.Size.GetValueOrDefault(),
                        UltimaModificacion = (obj.LastModified ?? DateTime.Now),
                        FechaImagen = fecha,
                        TipoImagen = ObtenerTipoImagen(nombreArchivo)
                    });
                    Console.WriteLine("✅ Imagen encontrada: " + nombreArchivo);
                }
            }
            Console.WriteLine($"🎯 Total imágenes: {imagenes.Count}");
            return imagenes;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error en ListarImagenesPorCarpeta: " + ex.Message);
            return new List<ImagenInfo>();
        }
    }

    public async Task<List<string>> ListarArchivosEnCarpeta(string idInmueble)
    {
        if (!_isConfigured || _s3Client == null)
        {
            return new List<string>();
        }

        try
        {
            List<string> archivos = new List<string>();
            string prefix = (string.IsNullOrEmpty(_folderBasePath) ? (idInmueble + "/") : (_folderBasePath.TrimEnd('/') + "/" + idInmueble + "/"));
            Console.WriteLine("📂 Listando archivos en: " + _bucketName + "/" + prefix);
            ListObjectsV2Request request = new ListObjectsV2Request
            {
                BucketName = _bucketName,
                Prefix = prefix,
                MaxKeys = 100
            };
            foreach (S3Object obj in (await _s3Client.ListObjectsV2Async(request)).S3Objects)
            {
                if (!obj.Key.EndsWith("/"))
                {
                    string nombreArchivo = obj.Key.Substring(obj.Key.LastIndexOf('/') + 1);
                    archivos.Add(nombreArchivo);
                    Console.WriteLine("📄 " + nombreArchivo);
                }
            }
            return archivos;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error listando archivos: " + ex.Message);
            return new List<string>();
        }
    }

    public async Task<bool> ExisteArchivo(string key)
    {
        if (!_isConfigured || _s3Client == null)
        {
            return false;
        }

        try
        {
            string fullKey = key;
            if (!string.IsNullOrEmpty(_folderBasePath) && !key.StartsWith(_folderBasePath))
            {
                fullKey = _folderBasePath.TrimEnd('/') + "/" + key;
            }
            GetObjectMetadataRequest request = new GetObjectMetadataRequest
            {
                BucketName = _bucketName,
                Key = fullKey
            };
            await _s3Client.GetObjectMetadataAsync(request);
            Console.WriteLine("✅ Archivo existe: " + fullKey);
            return true;
        }
        catch (AmazonS3Exception ex)
        {
            if (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine("⚠️ Archivo NO existe: " + key);
                return false;
            }
            Console.WriteLine("❌ Error verificando existencia: " + ex.Message);
            return false;
        }
        catch (Exception ex2)
        {
            Console.WriteLine("❌ Error en ExisteArchivo: " + ex2.Message);
            return false;
        }
    }

    public async Task<bool> EliminarArchivo(string key)
    {
        if (!_isConfigured || _s3Client == null)
        {
            return false;
        }

        try
        {
            string fullKey = key;
            if (!string.IsNullOrEmpty(_folderBasePath) && !key.StartsWith(_folderBasePath))
            {
                fullKey = _folderBasePath.TrimEnd('/') + "/" + key;
            }
            DeleteObjectRequest request = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = fullKey
            };
            DeleteObjectResponse response = await _s3Client.DeleteObjectAsync(request);
            bool exito = response.HttpStatusCode >= HttpStatusCode.OK && response.HttpStatusCode < HttpStatusCode.MultipleChoices;
            if (exito)
            {
                Console.WriteLine("✅ Archivo eliminado: " + fullKey);
            }
            else
            {
                Console.WriteLine("❌ Error eliminando archivo: " + fullKey);
            }
            return exito;
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error en EliminarArchivo: " + ex.Message);
            return false;
        }
    }

    private bool EsArchivoImagen(string key)
    {
        string[] extensiones = new string[6] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        string keyLower = key.ToLower();
        string[] array = extensiones;
        foreach (string ext in array)
        {
            if (keyLower.EndsWith(ext))
            {
                return true;
            }
        }
        return false;
    }

    private DateTime? ExtraerFechaDeNombre(string nombreArchivo)
    {
        try
        {
            Match match = Regex.Match(nombreArchivo, "(\\d{14})");
            if (match.Success)
            {
                string fechaStr = match.Groups[1].Value;
                if (fechaStr.Length == 14)
                {
                    return new DateTime(
                        int.Parse(fechaStr.Substring(0, 4)),
                        int.Parse(fechaStr.Substring(4, 2)),
                        int.Parse(fechaStr.Substring(6, 2)),
                        int.Parse(fechaStr.Substring(8, 2)),
                        int.Parse(fechaStr.Substring(10, 2)),
                        int.Parse(fechaStr.Substring(12, 2))
                    );
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error extrayendo fecha: " + ex.Message);
        }
        return null;
    }

    public string ObtenerTipoImagen(string nombre)
    {
        nombre = nombre.ToLower();
        if (nombre.Contains("fachada_inmueble_salida"))
            return "fachada_inmueble_salida";
        if (nombre.Contains("fachada_fraccionamiento"))
            return "fachada_fraccionamiento";
        if (nombre.Contains("fachada_inmueble"))
            return "fachada_inmueble";
        if (nombre.Contains("alrededor_1"))
            return "alrededor_1";
        if (nombre.Contains("alrededor_2"))
            return "alrededor_2";
        if (nombre.Contains("alrededor_3"))
            return "alrededor_3";
        if (nombre.Contains("sala_comedor"))
            return "sala_comedor";
        if (nombre.Contains("cocina"))
            return "cocina";
        if (nombre.Contains("medio_bano_1") || nombre.Contains("medio_baño_1"))
            return "medio_bano_1";
        if (nombre.Contains("medio_bano_2") || nombre.Contains("medio_baño_2"))
            return "medio_bano_2";
        if (nombre.Contains("bano_1") || nombre.Contains("baño_1"))
            return "bano_1";
        if (nombre.Contains("bano_2") || nombre.Contains("baño_2"))
            return "bano_2";
        if (nombre.Contains("bano_3") || nombre.Contains("baño_3"))
            return "bano_3";
        if (nombre.Contains("recamara_1") || nombre.Contains("recámara_1"))
            return "recamara_1";
        if (nombre.Contains("recamara_2") || nombre.Contains("recámara_2"))
            return "recamara_2";
        if (nombre.Contains("recamara_3") || nombre.Contains("recámara_3"))
            return "recamara_3";
        if (nombre.Contains("recamara_4") || nombre.Contains("recámara_4"))
            return "recamara_4";
        if (nombre.Contains("escaleras"))
            return "escaleras";
        if (nombre.Contains("patio_delantero"))
            return "patio_delantero";
        if (nombre.Contains("patio_trasero"))
            return "patio_trasero";
        if (nombre.Contains("estacionamiento"))
            return "estacionamiento";
        if (nombre.Contains("area_lavado") || nombre.Contains("área_lavado"))
            return "area_lavado";
        if (nombre.Contains("terraza"))
            return "terraza";
        if (nombre.Contains("medidor_agua"))
            return "medidor_agua";
        if (nombre.Contains("medidor_energia"))
            return "medidor_energia_electrica";
        if (nombre.Contains("medidor_gas"))
            return "medidor_gas";
        if (nombre.Contains("boiler"))
            return "boiler";
        if (nombre.Contains("amenidades"))
            return "amenidades";
        return "general";
    }
}


