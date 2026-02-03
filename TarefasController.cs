using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private static List<Tarefa> tarefas = new List<Tarefa>();

        [HttpGet]
        public IActionResult Get() => Ok(tarefas);

        [HttpPost]
        public IActionResult Post([FromBody] Tarefa novaTarefa)
        {
            novaTarefa.Id = tarefas.Count + 1;
            tarefas.Add(novaTarefa);
            return CreatedAtAction(nameof(Get), new { Id = novaTarefa.Id }, novaTarefa);
        }

        [HttpPut ("{id}")]
        public IActionResult Put(int Id, Tarefa tarefaAtualizada)
        {
            var tarefa = tarefas.Find(t => t.Id == Id);
            if (tarefa == null) return NotFound("Tarefa não encontrada");

            tarefa.Titulo = tarefaAtualizada.Titulo;
            tarefa.EstaConcluida = tarefaAtualizada.EstaConcluida;

            return NoContent();
        }

        [HttpDelete ("{id}")]
        public IActionResult Delete(int id)
        {
            var tarefa = tarefas.Find(t => t.Id == id);
            if (tarefa == null) return NotFound();

            tarefas.Remove(tarefa);
            return NoContent();
        }
    }

    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public bool EstaConcluida { get; set; }
    }
}
