using Ecommerce529.API.Services.Interfaces;

namespace Ecommerce529.API.Services.Implementations
{
    public class FileHandler : IFileHandler
    {
        public string SaveFile(IFormFile ImageFile , string folderName)
        {
            try
            {
                //var fileName =  Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);  // folwer.jpg
                var fileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                //var filePath = "D:\\EraaSoft\\529\\project\\Ecommerce529\\Ecommerce529\\wwwroot\\images\\brand_images\\";

                var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
                if(!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath); 
                }
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName, fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errors {ex.Message}");
                return null;
            }

        }
        public bool RemoveFile(string folderName , string fileName)
        {
            try
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" , folderName, fileName);

                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errors {ex.Message}");
                return false;
            }

        }
    }
}
