using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EventEaseApp.Data
{
    public class BlobStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public BlobStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            // Ensure a unique filename to prevent overwriting
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
            
            // Define the path to wwwroot/uploads
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            
            // Create the directory if it does not exist
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save the file to the local file system
            using (var fileStreamOutput = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStreamOutput);
            }

            // Return the relative URL for the browser
            return "/uploads/" + uniqueFileName;
        }
    }
}
