using System;
using System.IO;

namespace RocksmithToolkitLib.Extensions
{
    public static class IOExtension
    {
        public static bool DeleteDirectory(string dirPath, bool includeSubDirs = true)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
                return false;

            try
            {
                if (!Directory.Exists(dirPath))
                    return false;

                Directory.Delete(dirPath, includeSubDirs);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
