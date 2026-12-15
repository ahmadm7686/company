namespace company.PL.Helpers
{
    public static class DocumentSettings // no objects
    {
        public static string UploadFile(IFormFile file , string FolderName)
        {
            //var FolderPath = Directory.GetCurrentDirectory()+"\\wwwroot\\Files\\" + FolderName;

            // محتاج الباث ال هحط فيه الملف كامل وعشان اكريته لازم اوبجكت من فايل ستريم وبعمله فى الاخر كوبى هناك 

            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", FolderName);
            var FileName = $"{Guid.NewGuid()}{file.FileName}";

            var FilePath = Path.Combine(FolderPath, FileName);
            using var FileStream = new FileStream(FilePath, FileMode.Create);

            file.CopyTo(FileStream);


            return FileName;
             
        }

        public static void DeleteFile(string FolderName, string FileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", FolderName, FileName);
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
            
        }


    }
}
