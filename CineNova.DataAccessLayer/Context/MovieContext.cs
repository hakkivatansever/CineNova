using CineNova.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;

namespace CineNova.DataAccessLayer.Context
{
    public class MovieContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS; initial catalog=CinaNovaDb; integrated security = true; trust server certificate=true");
        }

      
        public Microsoft.EntityFrameworkCore.DbSet<Category> Categories { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Review> Reviews { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Movie>Movies { get; set; }

        public Microsoft.EntityFrameworkCore.DbSet<Actor> Actors{ get; set; }


    }
}
