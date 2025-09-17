using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    //this class will represent the database context for the application
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) //mandatory constructor
        {
        }
        //Database sets (tables) 
        public DbSet<Post> Posts { get; set; } //Posts table (create table named posts build like class post)
    }
}
