using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Prueba.Models;
using System.Data;

namespace Prueba.Controllers
{
    public class PaisController : ControllerBase
    {

        private readonly string _cadenaSql;

        public PaisController(IConfiguration config)
        {
            _cadenaSql = config.GetConnectionString("DefaultConnection");
        }
        [HttpGet]
        [Route("ObtenerPais/{id:int}")]
        public IActionResult Obtener(int id)
        {

            if (id <= 0)
            {
                return BadRequest(new { mensaje = "La persona no existe" });
            }
            try
            {
                using (SqlConnection con = new SqlConnection(_cadenaSql))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerPais", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdPais", id);

                        con.Open(); using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                var pais = new Pais
                                {
                                    IdPais = Convert.ToInt32(dr["IdPais"]),
                                    Nombre = dr["Nombre"].ToString(),
                                   
                                };

                                return Ok(pais);
                            }
                            else
                            {
                                return NotFound(new { mensaje = "Pais no encontrada." });
                            }
                        }
                    }
                }
                
            }       
            catch (Exception ex) 
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        [Route("ListarPaises")]
        public IActionResult ListarPaises()
        {
            List<Pais> lista = new List<Pais>();
            try
            {
                using (SqlConnection con = new SqlConnection(_cadenaSql))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerPaises", con))
                    {
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new Pais
                                {
                                    IdPais = Convert.ToInt32(dr["IdPais"]),
                                    Nombre = dr["Nombre"].ToString()
                                });
                            }
                        }
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex) { return StatusCode(500, new { mensaje = ex.Message }); }
        }

    }
}
