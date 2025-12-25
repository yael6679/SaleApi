using Microsoft.EntityFrameworkCore;
using SaleApi.Models;
using System.Collections.Generic;

namespace SaleApi.Data
{
    public class SaleContextDB: DbContext
    {
        public SaleContextDB(DbContextOptions<SaleContextDB> options) : base(options) { }
        public DbSet<Bag> bags { get; set; }
        public DbSet<Doner> doners { get; set; }
        public DbSet<Gift> gifts { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Winner> winners { get; set; }
        public DbSet<Category> categorys { get; set; }
        public object Doners { get; internal set; }
    }
}

