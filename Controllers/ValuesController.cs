using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class FibonacciController : ControllerBase
{
    private readonly FibonacciService _service;

    public FibonacciController(FibonacciService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retorna os X primeiros números da sequência de Fibonacci
    /// </summary>
    /// <param name="count">Quantidade de elementos</param>
    /// <returns>Lista de números Fibonacci</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] int count)
    {
        // Validação básica
        if (count <= 0)
            return BadRequest("Informe um número maior que zero");

        var result = _service.GetSequence(count);

        return Ok(new
        {
            quantidade = count,
            sequencia = result
        });
    }
}