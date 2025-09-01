using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTOS
{
    public class AddCountryRequest
    {
        public AddCountryRequest() { }
        [Required]
        public string? CountryName { get; set; }

        public Country ToCountry()
        {
            return new Country
            {
                CountryName = this.CountryName
            };
        }
    }
}
