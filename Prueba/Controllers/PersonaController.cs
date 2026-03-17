using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Prueba.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Prueba.Controllers
{
    [ApiController]
    [Route("api/v2/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly string _cadenaSql;

        public PersonaController(IConfiguration config)
        {
            _cadenaSql = config.GetConnectionString("DefaultConnection");
        }

        [HttpPost]
        [Route("Registro")]
        public IActionResult Registrar([FromBody] Personas personas)
        {
            SqlTransaction transaccion = null;
            try
            {
                using (var conexion = new SqlConnection(_cadenaSql))
                {
                    conexion.Open();
                    // Iniciamos una transacción
                    transaccion = conexion.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("sp_RegistrarPersona", conexion, transaccion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int idNumerico = Convert.ToInt32(personas.IdPersona);
                    // Aplicar máscara: Forzar 8 dígitos con ceros a la izquierda
                    string claveConMascara = personas.Clave.PadLeft(8, '0');
                    int idGeneradoPorSQL = 0;
                    cmd.Parameters.AddWithValue("@Clave", claveConMascara);
                    cmd.Parameters.AddWithValue("@ApPaterno", personas.ApPaterno);
                    cmd.Parameters.AddWithValue("@ApMaterno", personas.ApMaterno);
                    cmd.Parameters.AddWithValue("@Nombre", personas.Nombre);
                    cmd.Parameters.AddWithValue("@FechaNac", personas.FechaNacimiento);
                        cmd.Parameters.AddWithValue("@IdPais", personas.IdPais);


                    idGeneradoPorSQL = Convert.ToInt32(cmd.ExecuteScalar());
                    if(personas.MisEmpleos != null) 
                    { 
                        foreach (var emp in personas.MisEmpleos)
                        {
                            SqlCommand cmdEmp = new SqlCommand("sp_RegistrarEmpleo", conexion, transaccion);
                            cmdEmp.CommandType = CommandType.StoredProcedure;
                            cmdEmp.Parameters.AddWithValue("@IdPersona", idGeneradoPorSQL);
                            cmdEmp.Parameters.AddWithValue("@Empresa", emp.NombreEmpresa);
                            cmdEmp.Parameters.AddWithValue("@FechaIngreso", emp.FechaIngreso);
                            cmdEmp.Parameters.AddWithValue("@FechaBaja", (object)emp.FechaBaja ?? DBNull.Value);
                            cmdEmp.Parameters.AddWithValue("@Sueldo", emp.Sueldo);
                            cmdEmp.ExecuteNonQuery();
                        }
                        
                    }
                    transaccion.Commit();
                }
                return Ok(new { mensaje = "Persona registrada con éxito", edad = personas.EdadActual });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }
        [HttpGet]
        [Route("Obtener/{id:int}")]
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
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerPersona", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdPersona", id);

                        con.Open(); using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Mapeamos los datos de la BD al objeto Personas
                                var persona = new Personas
                                {
                                    IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                    Clave = dr["Clave"].ToString(),
                                    ApPaterno = dr["ApPaterno"].ToString(),
                                    ApMaterno = dr["ApMaterno"].ToString(),
                                    Nombre = dr["Nombre"].ToString(),
                                    FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                                    IdPais = Convert.ToInt32(dr["IdPais"]),
                                    PromedioSueldo = dr["PromedioSueldo"] != DBNull.Value
                                                     ? Convert.ToDecimal(dr["PromedioSueldo"])
                                                     : 0,
                                    MisEmpleos = new List<Empleos>()
                                };
                                if (dr.NextResult())
                                {
                                    while (dr.Read())
                                    {
                                        persona.MisEmpleos.Add(new Empleos
                                        {
                                            NombreEmpresa = dr["NombreEmpresa"].ToString(),
                                            Sueldo = Convert.ToDecimal(dr["Sueldo"]),
                                            FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                                            FechaBaja = dr["FechaBaja"] != DBNull.Value ? Convert.ToDateTime(dr["FechaBaja"]) : (DateTime?)null
                                        });
                                    }
                                }

                                return Ok(persona);
                            }
                            else
                            {
                                return NotFound(new { mensaje = "Persona no encontrada." });
                            }
                        } }

                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error: " + ex.Message });
            }
        }

        [HttpGet]
        [Route("Listar")]
        public IActionResult Listar()
        {
            List<Personas> lista = new List<Personas>();
            try
            {
                using (SqlConnection con = new SqlConnection(_cadenaSql))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarPersonas", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new Personas
                                {
                                    IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                    Clave = dr["Clave"].ToString(),
                                    Nombre = dr["Nombre"].ToString(),
                                    ApPaterno = dr["ApPaterno"].ToString(),
                                    ApMaterno = dr["ApMaterno"].ToString(),
                                    FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                                    IdPais = Convert.ToInt32(dr["IdPais"]),
                                    PromedioSueldo = Convert.ToDecimal(dr["PromedioSueldo"])
                                });
                            }
                        }
                    }
                }
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error: " + ex.Message });
            }
        }

        [HttpPut]
        [Route("Actualizar")]
        public IActionResult Actualizar([FromBody] Personas personas)
        {
            if (personas == null || personas.IdPersona <= 0)
            {
                return BadRequest(new { mensaje = "ID de persona no válido o datos incompletos." });
            }
            try
            {

                using (SqlConnection con = new SqlConnection(_cadenaSql))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ActualizarPersona", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdPersona", personas.IdPersona);

                        cmd.Parameters.AddWithValue("@Clave", personas.Clave);
                        cmd.Parameters.AddWithValue("@ApPaterno", personas.ApPaterno);
                        cmd.Parameters.AddWithValue("@ApMaterno", personas.ApMaterno);
                        cmd.Parameters.AddWithValue("@Nombre", personas.Nombre);
                        cmd.Parameters.AddWithValue("@FechaNac", personas.FechaNacimiento);
                        cmd.Parameters.AddWithValue("@IdPais", personas.IdPais);

                        con.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return Ok(new { mensaje = "Persona actualizada correctamente." });
                        }
                        else
                        {
                            return NotFound(new { mensaje = "No se encontró el registro con el ID proporcionado." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar: " + ex.Message });
            }
        }

        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public IActionResult Eliminar(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new { mensaje = "ID de persona no válido o datos incompletos." });
            }
            try
            {
                using (SqlConnection con = new SqlConnection(_cadenaSql))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_EliminarPersona", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = id;

                        con.Open();
                        var resultado = cmd.ExecuteScalar();
                        int filasAfectadas = (resultado != null) ? Convert.ToInt32(resultado) : 0;
                        if (filasAfectadas > 0)
                        {
                            return Ok(new { mensaje = "Persona eliminada exitosamente." });
                        }
                        else
                        {
                            return NotFound(new { mensaje = "No se pudo eliminar: El registro no existe en la base de datos." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al intentar eliminar: " + ex.Message });
            }
        }

        [HttpGet]
        [Route("ExportarExcel/{id:int}")]
        public IActionResult ExportarExcel(int id)
        {
            var personaResponse = Obtener(id) as OkObjectResult;
            if (personaResponse == null) return NotFound();

            var p = personaResponse.Value as Personas;

            using (var libro = new XLWorkbook())
            {
                var hoja = libro.Worksheets.Add("Reporte Detallado");

                
                hoja.Cell(1, 1).Value = "REPORTE DE INFORMACIÓN PERSONAL";
                hoja.Range("A1:D1").Merge().Style
                    .Font.SetBold()
                    .Font.SetFontSize(16)
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#212529"))
                    .Font.SetFontColor(XLColor.White);

                hoja.Cell(3, 1).Value = "Clave:"; hoja.Cell(3, 2).Value = p.Clave;
                hoja.Cell(4, 1).Value = "Nombre:"; hoja.Cell(4, 2).Value = $"{p.Nombre} {p.ApPaterno} {p.ApMaterno}";
                hoja.Cell(5, 1).Value = "Fecha Nac.:"; hoja.Cell(5, 2).Value = p.FechaNacimiento.ToShortDateString();
                hoja.Cell(6, 1).Value = "Edad Actual:"; hoja.Cell(6, 2).Value = p.EdadActual;
                hoja.Cell(7, 1).Value = "Sueldo Promedio:"; hoja.Cell(7, 2).Value = p.PromedioSueldo;
                hoja.Cell(7, 2).Style.NumberFormat.Format = "$#,##0.00";

                hoja.Range("A3:A7").Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.LightGray);

                if (p.MisEmpleos != null && p.MisEmpleos.Any())
                {
                    hoja.Cell(9, 1).Value = "HISTORIAL LABORAL";
                    hoja.Range("A9:D9").Merge().Style.Font.SetBold().Font.SetFontSize(14).Font.SetFontColor(XLColor.RoyalBlue);

               
                    int filaInicioTabla = 10;
                    hoja.Cell(filaInicioTabla, 1).Value = "Empresa";
                    hoja.Cell(filaInicioTabla, 2).Value = "Sueldo";
                    hoja.Cell(filaInicioTabla, 3).Value = "Fecha Ingreso";
                    hoja.Cell(filaInicioTabla, 4).Value = "Fecha Baja";

                    var rangoEncabezado = hoja.Range(filaInicioTabla, 1, filaInicioTabla, 4);
                    rangoEncabezado.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.Black).Font.SetFontColor(XLColor.White);

                    int fila = filaInicioTabla + 1;
                    foreach (var emp in p.MisEmpleos)
                    {
                        hoja.Cell(fila, 1).Value = emp.NombreEmpresa;
                        hoja.Cell(fila, 2).Value = emp.Sueldo;
                        hoja.Cell(fila, 2).Style.NumberFormat.Format = "$#,##0.00";
                        hoja.Cell(fila, 3).Value = emp.FechaIngreso.ToShortDateString();
                        hoja.Cell(fila, 4).Value = emp.FechaBaja.HasValue ? emp.FechaBaja.Value.ToShortDateString() : "ACTUAL";

                        
                        hoja.Range(fila, 1, fila, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        fila++;
                    }
                }
                else
                {
                    hoja.Cell(9, 1).Value = "Sin historial laboral registrado.";
                    hoja.Cell(9, 1).Style.Font.SetItalic().Font.SetFontColor(XLColor.Red);
                }

                hoja.Columns().AdjustToContents();

                using (var ms = new MemoryStream())
                {
                    libro.SaveAs(ms);
                    return File(ms.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Reporte_Completo_{p.Nombre}.xlsx");
                }
            }
        }
    }
}
