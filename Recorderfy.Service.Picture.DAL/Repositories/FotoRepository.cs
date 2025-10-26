using Microsoft.EntityFrameworkCore;
using Recorderfy.Service.Picture.DAL.DTO;
using Recorderfy.Service.Picture.DAL.Interfaces;
using Recorderfy.Service.Picture.DAL.Utils;
using Recorderfy.Service.Picture.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.DAL.Repository
{
    public class FotoRepository : IFoto
    {
        private readonly AppDbContext _context;
        public UtilsDAL _utilsDAL = new UtilsDAL();

        public FotoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FotoDTO>> GetAllAsync() => (await _context.Fotos.ToListAsync()).Select(f => _utilsDAL.GenerateFotoDTO(f)).ToList();

        public async Task<FotoDTO?> GetByIdAsync(Guid id)
        {
            var ft = await _context.Fotos.FindAsync(id);

            if (ft != null)
            {
                FotoDTO fotoDTO = _utilsDAL.GenerateFotoDTO(ft);
                return fotoDTO;
            }

            return null;
        }

        public async Task<FotoDTO> CreateAsync(FotoDTO foto)
        {
            var ft = _utilsDAL.GenerateFotoEntity(foto);

            _context.Fotos.Add(ft);
            await _context.SaveChangesAsync();
            return foto;
        }

        public async Task<bool> UpdateAsync(FotoUpdateDTO foto, Guid Id)
        {
            var ftOriginal = await _context.Fotos.FindAsync(Id);

            if (ftOriginal is null) return false;

            ftOriginal.NombreAsignado = foto.NombreAsignado;
            ftOriginal.Descripcion = foto.Descripcion;
            ftOriginal.ActualizadoEn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var foto = await _context.Fotos.FindAsync(id);
            if (foto is null) return false;

            _context.Fotos.Remove(foto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
