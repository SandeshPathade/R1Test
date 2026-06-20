using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using R1Test.Model;
using System.Security.Claims;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace R1Test.Controllers
{
    // [Authorize]
    [ApiController]
    [Route("api/Account")]
    public class AccountController : ControllerBase
    {
        public readonly ApplicationDBcontext context;
        public AccountController(ApplicationDBcontext _context)
        {
            context = _context;
        }



        [HttpGet("User/{user}")]
        public async Task<IActionResult> GetAll(string user)
        {
            try
            {
                var list = await context.students
              .Where(x => x.CreatedBy == user)
              .ToListAsync();

                return Ok(list);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var result = await context.students.FindAsync(id);
                return Ok(result);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student model)
        {
            try
            {

                model.CreatedAt = DateTime.Now;
                context.students.Add(model);
                await context.SaveChangesAsync();

                return Ok(model);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> Update(Student model)
        {
            try
            {
                var result = await context.students.FindAsync(model.Id);
              if (result != null)
                {
                    result.Name=model.Name;
                    result.Email=model.Email;
                    result.Phone=model.Phone;
                    result.Age=model.Age;
                   result.UpdatedBy = model.UpdatedBy;
                    result.UpdatedAt =DateTime.Now;

                    context.students.Update(result);

                    var resp= await context.SaveChangesAsync();

                    return Ok(resp);

                }

                return Ok();
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {

                var student = await context.students.FindAsync(id);

                if (student == null)
                    return NotFound();

                context.students.Remove(student);
                await context.SaveChangesAsync();

                return Ok(student);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
