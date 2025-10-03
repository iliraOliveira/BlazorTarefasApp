namespace BlazorTarefas.Shared.Data
{
    public class TarefaDados
    {
        public static List<Tarefa> ObterTarefas() =>
        [
            new Tarefa { Descricao = "Estudar Blazor", Concluida = false, DataCriacao = DateTime.Now },
            new Tarefa { Descricao = "Fazer compras", Concluida = true, DataCriacao = DateTime.Now.AddDays(-1) },
            new Tarefa { Descricao = "Ler um livro", Concluida = false, DataCriacao = DateTime.Now.AddDays(-2) },
            new Tarefa { Descricao = "Praticar exercícios", Concluida = true, DataCriacao = DateTime.Now.AddDays(-3) },
            new Tarefa { Descricao = "Cozinhar jantar", Concluida = false, DataCriacao = DateTime.Now.AddDays(-4) },
            new Tarefa { Descricao = "Limpar a casa", Concluida = true, DataCriacao = DateTime.Now.AddDays(-5) },
            new Tarefa { Descricao = "Assistir a um filme", Concluida = false, DataCriacao = DateTime.Now.AddDays(-6) }
        ];
    }
}
