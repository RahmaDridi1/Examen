using Examen.Data;
using Examen.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen.Controller
{
    [Route("/api/[controller]")]
    [ApiController]
    public class CoursController : ControllerBase
    {
        public readonly Connexion context;
        public CoursController(Connexion contexte)
        {
            context = contexte;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCours()
        {
           return  await context.Courses.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Cours>> PostCours(Cours cours)
        {
            await context.Courses.AddAsync(cours);
            await context.SaveChangesAsync();
            return Ok(cours);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCours(int id)
        {
            var response = await context.Courses.FindAsync(id);
            if (response == null)
            {
                return BadRequest();
            }
            context.Courses.Remove(response);
            await context.SaveChangesAsync();
            return Ok();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCours(int id,Cours cours)
        {
            var response = await context.Courses.FindAsync(id);
            if (response == null)
            {
                return BadRequest();
            }
            context.Entry(cours).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
