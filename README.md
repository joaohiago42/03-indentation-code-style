# 1.3 Indentation and Code Style (Indentação e Estilo de Código)

> **Fase 1 — Escrevendo Código Limpo** | Roadmap: Software Design & Architecture

## O Conceito

Indentação e estilo de código são as **regras visuais** que tornam o código legível. Não é estética — é **comunicação**. A indentação mostra a hierarquia lógica: o que está dentro de quê, o que depende de quê.

**Analogia:** Pense num livro sem parágrafos, sem capítulos, sem espaçamento. Todas as palavras grudadas num bloco gigante. O conteúdo é o mesmo, mas ler vira tortura. Indentação e estilo são a **tipografia do código** — organizam visualmente a informação para que o cérebro processe com menos esforço.

## As Regras Mais Importantes

### 1. Indentação consistente (4 espaços no C#)

```csharp
// Bom — hierarquia visual clara
public async Task ProcessAsync()
{
    var items = await _repository.GetAllAsync();

    foreach (var item in items)
    {
        await HandleItemAsync(item);
    }
}
```

### 2. Estilo de chaves — escolha um e siga

**Allman (padrão no C#/.NET)** — chaves na linha nova:

```csharp
if (condition)
{
    DoSomething();
}
```

**K&R (comum em Java/JS)** — chave de abertura na mesma linha:

```csharp
if (condition) {
    DoSomething();
}
```

No ecossistema .NET, o padrão é **Allman**. O importante é não misturar os dois.

### 3. Limite de nesting — máximo 2-3 níveis

```csharp
// Ruim — 5 níveis
foreach (var site in sites)
{
    if (site.IsActive)
    {
        foreach (var item in site.Items)
        {
            if (item.NeedsSync)
            {
                if (item.Data != null)      // Perdido na indentação
                {
                    // ...
                }
            }
        }
    }
}

// Bom — early return + extract method
foreach (var site in sites.Where(s => s.IsActive))
{
    await SyncSiteItemsAsync(site);
}
```

### 4. Parâmetros longos — quebre em múltiplas linhas

```csharp
// Ruim — linha de 150+ caracteres
public async Task<Result> ProcessAsync(int id, string name, string description, DateTime createdAt, bool isActive, decimal price)

// Bom — cada parâmetro numa linha
public async Task<Result> ProcessAsync(
    int id,
    string name,
    string description,
    DateTime createdAt,
    bool isActive,
    decimal price)
```

### 5. Linhas em branco — separe blocos lógicos

```csharp
public async Task<Result> CreateOrderAsync(CreateOrderRequest request)
{
    // Validação
    var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
    if (customer == null)
        return Result.NotFound("Customer not found");

    // Criação
    var order = new Order(customer, request.Items);
    await _orderRepository.AddAsync(order);

    // Notificação
    await _emailService.SendOrderConfirmationAsync(order);

    return Result.Ok(order.Id);
}
```

### 6. Um estilo para if/return — não misture

```csharp
// Ruim — 3 estilos no mesmo método
if (x == null) { return Result.NotFound(); }   // one-liner com chaves
if (x.IsActive)
    return Result.BadRequest("Active");          // sem chaves
if (x.Price <= 0)
{
    return Result.BadRequest("Invalid");         // multi-linha
}

// Bom — um estilo só
if (x == null)
    return Result.NotFound();

if (x.IsActive)
    return Result.BadRequest("Active");

if (x.Price <= 0)
    return Result.BadRequest("Invalid");
```

## .editorconfig — Automatize o Estilo

O arquivo `.editorconfig` na raiz do projeto faz a IDE aplicar as regras automaticamente. Veja o exemplo incluído neste projeto.

Regras mais importantes para C#:

```ini
[*.cs]
indent_style = space
indent_size = 4
csharp_style_namespace_declarations = file_scoped:warning
csharp_new_line_before_open_brace = all
```

Com `.editorconfig`, o estilo não depende de disciplina individual — é **automático**.

## Estrutura do Projeto

```text
03-indentation-code-style/
  Bad/
    SyncService.cs         # 5 níveis de nesting, espaçamento inconsistente
    MixedStyleService.cs   # 3 estilos de if/return no mesmo método
  Good/
    SyncService.cs         # Mesmo serviço: early returns, métodos extraídos
    ProductService.cs      # Estilo uniforme, parâmetros quebrados
  .editorconfig            # Exemplo de configuração para projetos C#
  README.md
```

## Exemplos Reais do Código de Trabalho (Aiko)

### Bom: .editorconfig em uso

O `trackit-mxt-shared` usa `.editorconfig` para forçar padrões:

```ini
[*.cs]
tab_width = 4
indent_size = 4
csharp_style_namespace_declarations = file_scoped:warning
```

Isso garante que todos os devs usam o mesmo estilo, independente da IDE.

### Bom: Formatação limpa com hierarquia clara

`OperationalStateObservationLowDataMessageTranslator.cs`:

```csharp
public override OperationalStateObservationLowDataMessageDto Translate()
{
    Setup();
    var baseLowDataMessage = BaseTranslate();

    var isInvalidOperationalStateObservation =
        IndexOfOperationalStateObservationSID +
        NumberOfBytesOfOperationalStateObservationSID > MessageSize;

    if (isInvalidOperationalStateObservation)
    {
        throw new InvalidLowDataPayloadException(...);
    }

    return new OperationalStateObservationLowDataMessageDto { ... };
}
```

Early return, espaçamento claro, variável booleana com nome descritivo para condição complexa.

### Ruim: Nesting excessivo

`SyncDataApplicationService.cs` — foreach > try > if > if > while — 4+ níveis de nesting num único método. Difícil de acompanhar onde cada bloco começa e termina.

### Ruim: Estilos misturados entre projetos

- `BaseProcessor.cs` usa namespace com chaves (estilo antigo)
- `LowDataMessageApplicationService.cs` usa file-scoped namespace (estilo moderno)
- No mesmo repositório!

## Técnicas para Reduzir Nesting

| Técnica | Antes | Depois |
|---------|-------|--------|
| Early return | `if (x != null) { ... }` | `if (x == null) return;` |
| Extract method | Código inline com 5 níveis | Método separado com 1-2 níveis |
| LINQ filter | `foreach + if` | `.Where(x => x.IsActive)` |
| Guard clause | `if` no começo com else gigante | `if (!valid) return;` no topo |

## Regra de Ouro

> **Se você precisa contar os espaços para saber onde está, o código tem nesting demais.**
>
> Máximo 2-3 níveis. Acima disso, extraia um método.

## Checklist

- [ ] Indentação é consistente (4 espaços, sem misturar tabs)?
- [ ] Estilo de chaves é o mesmo em todo o projeto?
- [ ] Nesting máximo de 2-3 níveis?
- [ ] Linhas têm no máximo ~120 caracteres?
- [ ] Blocos lógicos estão separados por linhas em branco?
- [ ] Existe `.editorconfig` no projeto?
- [ ] if/return segue um único estilo?

## Referência

- Clean Code (Robert C. Martin) — Cap. 5: Formatting
- [Roadmap.sh — Clean Code](https://roadmap.sh/software-design-architecture)
- [EditorConfig](https://editorconfig.org/)
