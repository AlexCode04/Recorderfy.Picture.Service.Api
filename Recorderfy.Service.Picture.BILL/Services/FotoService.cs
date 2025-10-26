using Recorderfy.Service.Picture.BILL.Interfaces;
using Recorderfy.Service.Picture.BILL.Utils;
using Recorderfy.Service.Picture.DAL.DTO;
using Recorderfy.Service.Picture.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.BILL.Services
{
    public class FotoService : IFotoService
    {
        private readonly IFoto _fotoRepository;
        public UtilsBILL _utilsBILL = new UtilsBILL();

        public FotoService(IFoto fotoRepository)
        {
            _fotoRepository = fotoRepository;
        }

        public async Task<IEnumerable<FotoDTO>> GetAllAsync() =>
            await _fotoRepository.GetAllAsync();

        public async Task<FotoDTO?> GetByIdAsync(Guid id) =>
            await _fotoRepository.GetByIdAsync(id);

        public async Task<FotoDTO> CreateAsync(FotoDTO foto)
        {
            foto.Id = Guid.NewGuid();
            foto.CreadoEn = DateTime.UtcNow;
            foto.ActualizadoEn = DateTime.UtcNow;
            return await _fotoRepository.CreateAsync(foto);
        }

        public async Task<bool> UpdateAsync(FotoUpdateDTO foto, Guid Id)
        {
            return await _fotoRepository.UpdateAsync(foto, Id);
        }

        public async Task<bool> DeleteAsync(Guid id) =>
            await _fotoRepository.DeleteAsync(id);
    }
}
