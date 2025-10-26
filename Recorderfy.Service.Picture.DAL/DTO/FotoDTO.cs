using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.DAL.DTO
{
    public class FotoDTO
    {
        public FotoDTO() { }

        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public string TipoFoto { get; set; } = null!;
        public string AccessUrl { get; set; } = null!;
        public string NombreOriginal { get; set; } = null!;
        public string NombreAsignado { get; set; } = null!;
        public string? Descripcion { get; set; }
        public JsonDocument? Metadata { get; set; }
        public DateTime CreadoEn { get; set; }
        public DateTime ActualizadoEn { get; set; }
    }
}
