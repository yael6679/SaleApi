using SaleApi.Models;
using SaleApi.Repo;
using System.ComponentModel.DataAnnotations;
using static SaleApi.Dto.DonerDto;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SaleApi.Services
{
    public class DonerServices
    {
        private readonly DonerRepo _donerRepo;
        public DonerServices(DonerRepo donerRepo)
        {
            _donerRepo = donerRepo;
        }

        //GetAllDoner
        public async Task<IEnumerable<Doner>> GetAllDoner()
        {
            var doner = await _donerRepo.GetAllDoner();
            return doner ?? Enumerable.Empty<Doner>();
        }

        //GetDonnerById
        public async Task<Doner> GetDonnerById(int id)
        {
            var doner = await _donerRepo.GetDonnerById(id);
            return doner;
        }


        //CreateDoner
        public async Task<CreateDonerDto> CreateDoner(CreateDonerDto dto)
        {
            var entity = new Doner
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.EMail,
            };

            var created = await _donerRepo.CreateDoner(entity);
            return new CreateDonerDto
            {
                FirstName = created.FirstName,
                LastName = created.LastName,
                EMail = created.Email
            };
        }

        //DeleteDoner
        public async Task DeleteDoner(int id)
        {
            await _donerRepo.DeleteDoner(id);
        }


        //UpdateDoner
        public async Task<Doner> UpdateDoner(UpdateDonerDto dto)
        {
            var existing = await _donerRepo.GetDonnerById(dto.Id);
            if (existing == null) return null;

                existing.FirstName = dto.FirstName ?? existing.FirstName;
                existing.LastName = dto.LastName ?? existing.LastName;
                existing.Email = dto.EMail ?? existing.Email;
           
            var updated = await _donerRepo.UpdateDoner(existing);
            if (updated == null) return null;
            return new UpdateDonerDto
            { Id = updated.Id, FirstName = updated.FirstName, LastName = updated.LastName, Email = updated.Email };
        }

    }

}
