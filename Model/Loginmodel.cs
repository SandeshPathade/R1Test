using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace R1TestAPI.Model
{
    public class Loginmodel
    {
        [Required]
        public string Username {  get; set; }
        [Required]
        public string Password { get; set; }
    }
}
