using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/estudantes")]
public class EstudantesController : ControllerBase
{
    private static List<Estudante> estudantes = new List<Estudante>
    {
        new Estudante { Id = 1, Nome = "Ana", Idade = 20, Curso = "Informática" },
        new Estudante { Id = 2, Nome = "Carlos", Idade = 22, Curso = "Engenharia" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Estudante>> ObterTodos()
    {
        return Ok(estudantes);
    }

    [HttpGet("{id}")]
    public ActionResult<Estudante> ObterPorId(int id)
    {
        var estudante = estudantes.FirstOrDefault(e => e.Id == id);
        if (estudante == null) return NotFound();
        return Ok(estudante);
    }

    [HttpPost]
    public ActionResult<Estudante> Criar(Estudante estudante)
    {
        estudante.Id = estudantes.Max(e => e.Id) + 1;
        estudantes.Add(estudante);
        return CreatedAtAction(nameof(ObterPorId), new { id = estudante.Id }, estudante);
    }
}