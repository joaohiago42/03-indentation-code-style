// ============================================================
// EXEMPLO RUIM: Múltiplos estilos misturados no mesmo arquivo
// ============================================================
// Problemas:
// 1. Namespace com chaves (estilo antigo) vs file-scoped (estilo moderno)
// 2. Tabs misturados com espaços
// 3. Linhas longas demais sem quebra
// 4. Sem padrão para linhas em branco

namespace IndentationCodeStyle.Bad
{                                                       // Namespace com chaves (estilo antigo)
    public class MixedStyleService
    {
        private readonly IRepository _repo;
        private readonly ILogger _logger;
        public MixedStyleService(IRepository repo, ILogger logger)   // Sem linha em branco antes
        {
            _repo = repo;
            _logger = logger;
        }
        public async Task<Result> ProcessAsync(int id, string name, string description, DateTime createdAt, bool isActive, decimal price, int quantity)  // Linha de 150+ caracteres
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) { return Result.NotFound(); }          // One-liner com chaves
            if (item.IsActive)
                return Result.BadRequest("Already active");           // One-liner sem chaves
            if (item.Price <= 0)
            {
                return Result.BadRequest("Invalid price");            // Multi-linha com chaves
            }
            item.Name = name;item.Description = description;item.Price = price;  // Tudo numa linha!
            await _repo.UpdateAsync(item);
            return Result.Ok();
        }
    }
}

// Problemas:
// - 3 estilos diferentes de "if + return" no mesmo método!
//   1. if (...) { return ...; }     — one-liner com chaves
//   2. if (...)\n    return ...;    — sem chaves
//   3. if (...)\n{\n    return\n}   — multi-linha
// - Parâmetros do método numa linha de 150+ caracteres
// - Múltiplas atribuições numa única linha
// - Sem linhas em branco entre blocos lógicos
// - Namespace com chaves adiciona 1 nível de indentação desnecessário
