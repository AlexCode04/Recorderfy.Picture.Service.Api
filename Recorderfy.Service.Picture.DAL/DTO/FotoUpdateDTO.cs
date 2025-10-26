using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.DAL.DTO
{
    public class FotoUpdateDTO
    {
        public FotoUpdateDTO() { }
        public string NombreAsignado { get; set; } = null!;
        public string? Descripcion { get; set; }
    }
}
