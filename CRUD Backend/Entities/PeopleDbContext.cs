using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Entities
{
    public class PeopleDbContext : DbContext
    {
        public PeopleDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Person> People { get; set; }
        public DbSet<Country> Countries { get; set; }

        private void addSampleData<T>(string path, EntityTypeBuilder entityTypeBuilder)
        {
            string dataJson = System.IO.File.ReadAllText(path);
            List<T> data = JsonSerializer.Deserialize<List<T>>(dataJson) ?? new List<T>();
            foreach (T entry in data)
            {
                entityTypeBuilder.HasData(entry);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            addSampleData<Country>("./SeedData/countries.json", modelBuilder.Entity<Country>());
            addSampleData<Person>("./SeedData/persons.json", modelBuilder.Entity<Person>());
            modelBuilder.Entity<Person>().HasOne<Country>(p => p.Country).WithMany(c => c.People)
                .HasForeignKey(p => p.CountryID);
        }
    }
}
