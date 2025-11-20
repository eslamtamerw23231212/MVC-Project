namespace MVC_Project.Interface
{
    public interface IAttachementService
    {
        public string Upload(IFormFile file, string FolderName);
        bool Delete(string FilePath);
    }
}
