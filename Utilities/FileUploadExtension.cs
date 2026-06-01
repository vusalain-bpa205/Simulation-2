using Microsoft.AspNetCore.Hosting;
using System.Runtime.CompilerServices;

namespace Sim3.Utilities
{
    public static class FileUploadExtension
    {
        public static string SaveImage(this IFormFile imageFile,
            IWebHostEnvironment env, string folder)
        { string path = Path.Combine(env.WebRootPath, folder);
            string filename = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            string fullPath = Path.Combine(path, filename);
            if (!Directory.Exists(path)) {
                Directory.CreateDirectory(path);
            }
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }
            return filename;
            }
        }
    }

