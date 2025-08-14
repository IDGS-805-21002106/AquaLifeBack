using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace AquaLifeBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CotizacionController : ControllerBase
    {
        [HttpPost("EnviarCorreoCotizacion")]
        public async Task<IActionResult> EnviarCorreoCotizacion([FromBody] CorreoCotizacionDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Para) || string.IsNullOrEmpty(dto.Asunto) || string.IsNullOrEmpty(dto.Cuerpo))
                return BadRequest("Faltan datos para enviar el correo.");

            try
            {
                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("cruzvazquezj9111@gmail.com", "bhws xtye ysst eabe"), // ⚠️ Usa la clave generada en Google
                    EnableSsl = true
                };

                var mail = new MailMessage
                {
                    From = new MailAddress("cruzvazquezj9111@gmail.com", "AquaLife"),
                    Subject = dto.Asunto,
                    Body = dto.Cuerpo,
                    IsBodyHtml = true
                };

                mail.To.Add(dto.Para);

                await smtp.SendMailAsync(mail);

                return Ok(new { mensaje = "Correo enviado correctamente." });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { error = "Error al enviar correo", detalle = ex.Message });
            }
        }
    }

    public class CorreoCotizacionDTO
    {
        public string Para { get; set; }     
        public string Asunto { get; set; }   
        public string Cuerpo { get; set; }   
    }
}
