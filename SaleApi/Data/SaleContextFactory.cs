
using Microsoft.EntityFrameworkCore;

namespace SaleApi.Data
{
    public class SaleContextFactory
    {

        private const string ConnectionString = ("Server=Srv2\\pupils;Database=sale6679;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;");
        public static SaleContextDB CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<SaleContextDB>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new SaleContextDB(optionsBuilder.Options);
        }
    }
}
