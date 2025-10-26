using Recorderfy.Service.Picture.Model;
using Recorderfy.Service.Picture.DAL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.DAL.Utils
{
    public class UtilsDAL
    {
        public UtilsDAL() { }

        public FotoDTO GenerateFotoDTO(Foto foto)
        {
            return new FotoDTO
            {
                Id = foto.Id,
                UsuarioId = foto.UsuarioId,
                TipoFoto = foto.TipoFoto,
                AccessUrl = foto.AccessUrl,
                NombreOriginal = foto.NombreOriginal,
                NombreAsignado = foto.NombreAsignado,
                Descripcion = foto.Descripcion,
                Metadata = foto.Metadata,
                CreadoEn = foto.CreadoEn,
                ActualizadoEn = foto.ActualizadoEn
            };
        }

        public Foto GenerateFotoEntity(FotoDTO fotoDTO)
        {
            return new Foto
            {
                Id = fotoDTO.Id,
                UsuarioId = fotoDTO.UsuarioId,
                TipoFoto = fotoDTO.TipoFoto,
                AccessUrl = fotoDTO.AccessUrl,
                NombreOriginal = fotoDTO.NombreOriginal,
                NombreAsignado = fotoDTO.NombreAsignado,
                Descripcion = fotoDTO.Descripcion,
                Metadata = fotoDTO.Metadata,
                CreadoEn = fotoDTO.CreadoEn,
                ActualizadoEn = fotoDTO.ActualizadoEn
            };
        }


    }
}
