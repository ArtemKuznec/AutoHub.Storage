using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoHub.Storage.FS
{
    public class StorageSettings
    {
        public string StoragePath { get; set; }
        public int MaxFileSizeMB { get; set; }
        public string[] AllowedExtensions { get; set; }
    }
}
