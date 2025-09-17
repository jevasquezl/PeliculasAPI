using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.Data.Common;

namespace PeliculasAPI.Servicios
{
    public class AlmacenadorArchivosAzure : IAlmacenadorArchivos
    {
        private readonly IConfiguration configuration;
        private readonly string connectionString;

        public AlmacenadorArchivosAzure(IConfiguration configuration)
        {
            this.configuration = configuration;
            connectionString = configuration.GetConnectionString("AzureStorageConnection")!;
        }

        public async Task<string> Almacenar(string contenedor, IFormFile archivo)
        {
            var cliente = new BlobContainerClient(connectionString, contenedor);
            await cliente.CreateIfNotExistsAsync();
            cliente.SetAccessPolicy(PublicAccessType.Blob);

            var extension = Path.GetExtension(archivo.FileName);
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var blob = cliente.GetBlobClient(nombreArchivo);

            var blobHttpHeader = new BlobHttpHeaders();
            blobHttpHeader.ContentType = archivo.ContentType;
            await blob.UploadAsync(archivo.OpenReadStream(), blobHttpHeader);
            return blob.Uri.ToString();
        }

        public async Task Borrar(string? ruta, string contenedor)
        {
           if (ruta is not null)
           {
               var cliente = new BlobContainerClient(connectionString, contenedor);
               await cliente.CreateIfNotExistsAsync();
               var nombreArchivo = Path.GetFileName(ruta);
               var blob = cliente.GetBlobClient(nombreArchivo);
               await blob.DeleteIfExistsAsync();
            }

            return;
        }
    }
}
