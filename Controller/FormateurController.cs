using Examen.Data;
using Examen.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen.Controller
{
    [Route("/api/[controller]")]
    [ApiController]
    public class FormateurController : ControllerBase
    {
        public readonly Connexion context;
        public FormateurController(Connexion contexte)
        {
            context = contexte;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Formateur>>> GetFormateur()
        {
            return await  context.Formateurs.ToArrayAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Formateur>> PostFormateur(Formateur formateur)
        {
            await context.Formateurs.AddAsync(formateur);
            await context.SaveChangesAsync();
            return Ok(formateur);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFormateur( int id, Formateur formateur)
        {
            var response = await context.Formateurs.FindAsync(id);
            if (response == null)
            {
                return BadRequest();
            }
            context.Entry(formateur).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFormateur(int id)
        {
            var response = await context.Formateurs.FindAsync(id);
            if (response == null)
            {
                return BadRequest();
            }
            context.Formateurs.Remove(response);
            await context.SaveChangesAsync();
            return Ok();
        }

    }
}
