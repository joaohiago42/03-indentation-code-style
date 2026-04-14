// ============================================================
// EXEMPLO BOM: Estilo uniforme e formatação limpa
// ============================================================
// Regras seguidas:
// - File-scoped namespace (sem nível extra de indentação)
// - Allman brace style (chaves na linha nova)
// - 4 espaços de indentação
// - Linhas de até ~120 caracteres
// - Linhas em branco separando blocos lógicos
// - Um único estilo para if/return

namespace IndentationCodeStyle.Good;

public class ProductService
{
    private readonly IProductRepository _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository repository,
        ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result> ProcessAsync(
        int id,
        string name,
        string description,
        DateTime createdAt,
        bool isActive,
        decimal price,
        int quantity)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return Result.NotFound();

        if (item.IsActive)
            return Result.BadRequest("Already active");

        if (item.Price <= 0)
            return Result.BadRequest("Invalid price");

        item.Name = name;
        item.Description = description;
        item.Price = price;

        await _repository.UpdateAsync(item);

        return Result.Ok();
    }
}

// Compare com a versão ruim (MixedStyleService):
//
// RUIM                                      BOM
// namespace X {                         ->  namespace X;  (file-scoped)
// ProcessAsync(int id, string name,     ->  ProcessAsync(
//   string desc, DateTime...) [150+]         int id,
//                                             string name,
//                                             ...) [cada param numa linha]
//
// if (...) { return ...; }              ->  if (...)
// if (...)\n  return ...;                    return ...;  [UM estilo só]
// if (...)\n{\n  return\n}
//
// item.Name=x;item.Desc=y;item.P=z;    ->  item.Name = name;
//                                            item.Description = description;
//                                            item.Price = price;
