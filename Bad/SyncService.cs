// ============================================================
// EXEMPLO RUIM: Indentação inconsistente e nesting excessivo
// ============================================================
// Problemas:
// 1. Mistura de estilos de chaves (mesma linha vs linha nova)
// 2. Nesting de 4+ níveis — difícil de acompanhar
// 3. Espaçamento inconsistente ao redor de operadores
// 4. Blocos lógicos sem separação visual

namespace IndentationCodeStyle.Bad;

public class SyncService
{
    public async Task SyncAllSitesAsync(List<Site> sites)
    {
        foreach (var site in sites)                                    // Nível 1
        {
            try {                                                      // Chave na mesma linha
                var locked = await _unitOfWork.BeginTransactionAsync(site.Id);
                if (locked==false)                                     // Sem espaço ao redor do ==
                {
                    continue;
                }
            }
            catch (LockedException) { continue; }

            try
            {                                                          // Chave na linha nova
                var settings = await _repository.GetSettingsAsync(site.Id);
                if (settings != null)                                  // Nível 2
                {
                    var equipment = await _repository.GetEquipmentAsync(site.Id);
                    if (equipment.Any())                               // Nível 3
                    {
                        foreach (var item in equipment)                // Nível 4
                        {
                            if (item.NeedsSync)                        // Nível 5!
                            {
                                var data=await _api.FetchAsync(item.Id);  // Sem espaço
                                if(data != null){                      // Chave colada no if
                                    await _repository.SaveAsync(data);
                                    item.LastSync=DateTime.UtcNow;     // Sem espaço
                                    await _repository.UpdateAsync(item);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao sincronizar site {SiteId}", site.Id);
            }
        }
    }
}

// Problemas visuais:
// - 5 níveis de nesting: foreach > try > if > if > foreach > if > if
// - Impossível saber onde cada bloco começa e termina
// - Chaves ora na mesma linha, ora na linha nova
// - Operadores grudados: "locked==false", "data=await", "if(data != null){"
// - Nenhuma linha em branco separando blocos lógicos
//
// Exemplo inspirado no SyncDataApplicationService.cs real do trackit-satellite
