namespace Ecommerce529.API.Services.Interfaces
{
    public interface IFileHandler
    {
        string SaveFile(IFormFile ImageFile, string folderName);
        bool RemoveFile(string folderName, string fileName);
    }
}
