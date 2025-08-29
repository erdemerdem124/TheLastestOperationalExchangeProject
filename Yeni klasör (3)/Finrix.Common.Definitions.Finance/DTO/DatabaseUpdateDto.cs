using System.Collections.Generic;

namespace Finrix.Common.Definitions.Finance.DTO
{
    public class DatabaseUpdateDto
    {
        public List<string> UmsObjectIds { get; set; }
        public List<string> UmsObjectTypes { get; set; }
        public List<string> UmsDatabaseTableNames { get; set; }
        public string UmsTimestamps { get; set; }
        public List<string> UmsPropertyNames { get; set; }
        public string UmsValueType { get; set; }
        public string UmsValue { get; set; }
    }
}
