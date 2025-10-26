using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json; // Agrega esta directiva using

namespace Recorderfy.Service.Picture.Model
{
    [Table("foto", Schema = "public")]
    public class Foto
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }

        [Required, MaxLength(100)]
        public string TipoFoto { get; set; } = null!;

        [Required]
        public string AccessUrl { get; set; } = null!;

        [Required, MaxLength(255)]
        public string NombreOriginal { get; set; } = null!;

        [Required, MaxLength(255)]
        public string NombreAsignado { get; set; } = null!;

        public string? Descripcion { get; set; }
        public JsonDocument? Metadata { get; set; }

        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;
    }
}
