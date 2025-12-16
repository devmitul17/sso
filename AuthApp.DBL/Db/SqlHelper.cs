using System.IO;
using System.Reflection;
using System.Text;

namespace AuthApp.DBL.Db
{
    public static class SqlHelper
    {
        public static string GetSqlFromFile(string resourceName, string version)
        {
            return GetSqlFromFile(resourceName, resourceName, version);
        }

        public static string GetSqlFromFile(string folderName, string resourceName, string version)
        {
            var fileName = $"{resourceName}_{version}.sql";
            var assembly = Assembly.GetExecutingAssembly();
            using (var file = assembly.GetManifestResourceStream($"AuthApp.DBL.Db.Sql.{folderName}.{resourceName}.{fileName}"))
            {
                if (file == null)
                {
                    return null;
                }

                var reader = new StreamReader(file, Encoding.UTF8);
                return reader.ReadToEnd();
            }
        }
    }
}
