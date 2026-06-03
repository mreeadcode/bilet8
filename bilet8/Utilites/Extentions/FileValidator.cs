namespace bilet8.Utilites.Extentions
{
    public static class FileValidator
    {
        public static bool ValidateType(this IFormFile file, string fileType)
        {
            if (file.ContentType.Contains(fileType))
            {
                return true;
            }
            return false;
        }
    }
}
