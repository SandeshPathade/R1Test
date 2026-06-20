using Microsoft.AspNetCore.Identity;

namespace R1Test.Model
{
    public class User:IdentityUser
    {
       
        public string? Name { get; set; }
        
    }
}
