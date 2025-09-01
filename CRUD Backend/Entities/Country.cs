using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Country
    {
        public Guid CountryID { get; set; }

        public string? CountryName { get; set; }

        public List<Person>? People { get; set; }
    }
}
