using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARJETA_CREDITO_BE.MODELO;

namespace TARJETA_CREDITO_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarjetaController : ControllerBase
    {
        private readonly APP_DB_CONTEXT _CONTEXT;
        public TarjetaController(APP_DB_CONTEXT c) 
        { 
            _CONTEXT = c;
        }

        // GET: metodo para obtener la lista de los registros en la base de datos
        [HttpGet]
        public async Task <IActionResult> Get()
        {
            try
            {
                var ListTarjetas = await _CONTEXT.TARJETA_DB.ToListAsync();
                
                return Ok(ListTarjetas);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        // POST: metodo para insertar registros en la base de datos
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TARJETA_CREDITO TARJETA)
        {
            try
            {
                _CONTEXT.Add(TARJETA);
                await _CONTEXT.SaveChangesAsync();
                
                return Ok(TARJETA);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        // PUT: metodo para editar registros en la base de datos
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] TARJETA_CREDITO TARJETA)
        {
            try
            {
                if (id != TARJETA.ID)
                { 
                    return NotFound(); 
                }

                _CONTEXT.Update(TARJETA);
                await _CONTEXT.SaveChangesAsync();
                
                return Ok(new { message = "La tarjeta fue actualizada con éxito" });
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        // DELETE: metodo para borrar registros en la base de datos
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var TARJETA = await _CONTEXT.TARJETA_DB.FindAsync(id);

                if (TARJETA == null)
                {
                    return NotFound();
                }

                _CONTEXT.TARJETA_DB.Remove(TARJETA);
                await _CONTEXT.SaveChangesAsync();

                return Ok(new { message = "La tarjeta fue eliminada con éxito" });

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}
