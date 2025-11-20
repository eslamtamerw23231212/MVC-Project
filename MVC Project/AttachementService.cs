using Microsoft.AspNetCore.Http.Features;
using MVC_Project.Interface;

namespace MVC_Project
{
    public class AttachementService : IAttachementService
    {
        const int MaxSize = 2_097_152;
        List<string> AllowedExtension = [".png", ".jpg", ".jpeg"];
        public bool Delete(string FilePath)
        {
            if (!File.Exists(FilePath))
            {
                return false;
            }
            else
            {
                File.Delete(FilePath);
                return true;
            }
        }

        public string ? Upload(IFormFile file, string FolderName)
        {
            //1-check extension
            var extension = Path.GetExtension(file.FileName);
            //2-CheckSize
            if (!AllowedExtension.Contains(extension)) return null;
            if(file.Length ==0 || file.Length > MaxSize)
            {
                return null;
            }
            //3-GetLocatedFolderPath
            var folders = Path.Combine(Directory.GetCurrentDirectory());
            //Make Attachement Name Unique
            var fileName = $"{Guid.NewGuid()} _{file.FileName}";
            //Get File Path
            var folderPath = Path.Combine(FolderName, extension);
            //create filestream to copy file
            using FileStream fileStream = new FileStream(folderPath, FileMode.Create);
            //use stream to copy file
            file.CopyTo(fileStream);
            return folderPath;
        }
    }
}
