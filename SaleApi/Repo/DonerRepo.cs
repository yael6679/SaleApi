using Microsoft.EntityFrameworkCore;
using SaleApi.Data;
using SaleApi.Dto;
using SaleApi.Models;
using static SaleApi.Dto.DonerDto;

namespace SaleApi.Repo
{
    public class DonerRepo 
    {
         SaleContextDB _context = SaleContextFactory.CreateContext();

        public DonerRepo(SaleContextDB saleContextDB)
        {
            _context = saleContextDB;
        }



        //GetAllDoner
        public async Task<IEnumerable<Doner>> GetAllDoner()
        {
            return await _context.doners.ToListAsync();
        }

        //GetDonerById
        public async Task<Doner> GetDonnerById(int id)
        {
            return await _context.doners.FindAsync(id);
        }


        //CreateDoner
        public async Task<Doner> CreateDoner(Doner doner)
        {
            _context.doners.Add(doner);
            await _context.SaveChangesAsync();
            return doner;
        }
       
        internal async Task CreateDoner(CreateDonerDto entity)
        {
            throw new NotImplementedException();
        }

        //DeleteDoner
        public async Task DeleteDoner(int id)
        {
            var doner = await _context.doners.FindAsync(id);
            if (doner != null)
            {
                _context.doners.Remove(doner);
                await _context.SaveChangesAsync();
            }
        }

        //UpdateDoner
        public async Task<Doner> UpdateDoner(Doner doner)
        {
            _context.doners.Update(doner);
            await _context.SaveChangesAsync();
            return doner;
        }



    }
}