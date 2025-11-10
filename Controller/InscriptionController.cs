using Examen.Data;
using Examen.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen.Controller
{
    [Route("/api/[controller]")]
    [ApiController]
    public class InscriptionController : ControllerBase
    {
        public readonly Connexion context;
        public InscriptionController(Connexion contexte)
        {
            context = contexte;
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInscription (int id ,Inscription inscription)
        {
            var response = await context.Inscriptions.FindAsync(id);
            if (response == null) {
                return BadRequest();
            }
            context.Entry(inscription).State=EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInscription(int id)
        {
            var response = await context.Inscriptions.FindAsync(id);
            if (response == null)
            {
                return BadRequest();
            }
            context.Inscriptions.Remove(response);
            await context.SaveChangesAsync();
            return Ok();
        }
        [HttpPost]
        public async Task<ActionResult<Inscription>> PostInscription(Inscription inscription)
        {

            await context.Inscriptions.AddAsync(inscription);
            await context.SaveChangesAsync();
            return Ok();
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscription()
        {
            return await context.Inscriptions.ToListAsync();   
        }
    }
}
