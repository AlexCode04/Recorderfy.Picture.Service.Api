using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.BILL.Utils
{
    public class UtilsBILL
    {
        public UtilsBILL() { }
        public string? NormalizeJsonMetadata(string? metadata)
        {
            if (string.IsNullOrWhiteSpace(metadata))
                return null;
            try
            {
                var jsonElement = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(metadata);
                var normalizedJson = System.Text.Json.JsonSerializer.Serialize(jsonElement);
                return normalizedJson;
            }
            catch
            {
                return null;
            }
        }
    }
}
