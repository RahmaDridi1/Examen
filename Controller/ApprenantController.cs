using Examen.Data;
using Examen.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Examen.Controller
{
    [Route("/api/[Controller]")]
    [ApiController]
    public class ApprenantController : ControllerBase
    {
        public readonly Connexion context1;

        public ApprenantController(Connexion context)
        {
            context1 = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Apprenant>>> GetApprenant()
        {
            return await  context1.Aprenants.ToListAsync();

        }
        [HttpPost]
        public async Task<ActionResult<Apprenant>> PostApprenant(Apprenant apprenant)
        {
            await context1.Aprenants.AddAsync(apprenant);
            await context1.SaveChangesAsync();
            return Ok(apprenant);



        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutApprenant(int id,Apprenant apprenant)
        {
            var response = await context1.Aprenants.FindAsync(id);
            if (response == null) { 
            return BadRequest(response);
            }
      
            response.Nom = apprenant.Nom;
            response.Prénom = apprenant.Prénom;
            response.Email = apprenant.Email;
            response.DateInscri = apprenant.DateInscri;


            // context1.Entry(apprenant).State = EntityState.Modified;
            await context1.SaveChangesAsync();
            return Ok();


        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApprenant(int id)
        {
            var response = context1.Aprenants.Find(id);
            if (response == null)
            {
                return BadRequest(response);
            }
            context1.Aprenants.Remove(response);
            await context1.SaveChangesAsync();
            return Ok();    

        }

    }
}
