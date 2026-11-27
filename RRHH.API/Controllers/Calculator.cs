using Microsoft.AspNetCore.Mvc;

namespace RRHH.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpPost]
        public IActionResult Operations([FromBody] CalculatorModel model)
        {
            int result = model.Operator switch
            {
                "+" => model.Num1 + model.Num2,
                "-" => model.Num1 - model.Num2,
                "*" => model.Num1 * model.Num2,
                "/" => model.Num2 != 0 ? model.Num1 / model.Num2 : throw new DivideByZeroException("Cannot divide by zero"),
                _ => 0
            };
            

            return Ok(new
            {
                N1 = model.Num1,
                N2 = model.Num2,
                Operator = model.Operator,
                Result = result
            });
        }
    }
    public class CalculatorModel
        {
            public int Num1 { get; set; }
            public int Num2 { get; set; }

            // Inicializada para evitar el warning de nullable
            public string? Operator { get; set; } 
        }
}
/** 
DTO = Data Transfer Object => Objeto de transferencia de datos. Es un patrón de diseño que se utiliza para transferir datos entre diferentes capas de una aplicación, especialmente entre la capa de presentación y la capa de negocio o entre la capa de negocio y la capa de datos.
En el contexto de una API, un DTO se utiliza para definir la estructura de los datos que se envían y reciben a través de las solicitudes HTTP. Los DTOs ayudan a encapsular los datos y a evitar exponer directamente las entidades del modelo de dominio, lo que puede mejorar la seguridad y la mantenibilidad del código.
*/