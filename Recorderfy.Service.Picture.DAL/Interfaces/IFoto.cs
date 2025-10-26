using Recorderfy.Service.Picture.DAL.DTO;
using Recorderfy.Service.Picture.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recorderfy.Service.Picture.DAL.Interfaces
{
    public interface IFoto
    {
        Task<IEnumerable<FotoDTO>> GetAllAsync();
        Task<FotoDTO?> GetByIdAsync(Guid id);
        Task<FotoDTO> CreateAsync(FotoDTO foto);
        Task<bool> UpdateAsync(FotoUpdateDTO foto, Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}
