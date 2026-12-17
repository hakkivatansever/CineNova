using CineNova.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineNova.DataAccessLayer.Context
{
    public class MovieContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=; initial catalog=CinaNovaDb; integrated security = true; trust server certificate=true");
        }

        public DbContext<Category> Categories;
    }
}
