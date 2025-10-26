using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Recorderfy.Service.Picture.DAL.DTO;

namespace Recorderfy.Service.Picture.BILL.Interfaces
{
    public interface IFotoService
    {
        Task<IEnumerable<FotoDTO>> GetAllAsync();
        Task<FotoDTO?> GetByIdAsync(Guid id);
        Task<FotoDTO> CreateAsync(FotoDTO foto);
        Task<bool> UpdateAsync(FotoUpdateDTO foto, Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}
