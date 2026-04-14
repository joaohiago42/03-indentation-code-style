// ============================================================
// EXEMPLO BOM: Código "flat" com early returns e estilo consistente
// ============================================================
// O mesmo SyncService reescrito:
// - Nesting máximo de 2 níveis
// - Lógica extraída para métodos menores
// - Estilo de chaves consistente (Allman — sempre linha nova)
// - Espaçamento uniforme

namespace IndentationCodeStyle.Good;

public class SyncService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISiteRepository _repository;
    private readonly IExternalApi _api;
    private readonly ILogger<SyncService> _logger;

    public SyncService(
        IUnitOfWork unitOfWork,
        ISiteRepository repository,
        IExternalApi api,
        ILogger<SyncService> logger)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
        _api = api;
        _logger = logger;
    }

    public async Task SyncAllSitesAsync(List<Site> sites)
    {
        foreach (var site in sites)
        {
            await TrySyncSiteAsync(site);
        }
    }

    private async Task TrySyncSiteAsync(Site site)
    {
        if (!await TryAcquireLockAsync(site.Id))
            return;

        try
        {
            await SyncSiteEquipmentAsync(site.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao sincronizar site {SiteId}", site.Id);
        }
    }

    private async Task<bool> TryAcquireLockAsync(int siteId)
    {
        try
        {
            return await _unitOfWork.BeginTransactionAsync(siteId);
        }
        catch (LockedException)
        {
            return false;
        }
    }

    private async Task SyncSiteEquipmentAsync(int siteId)
    {
        var settings = await _repository.GetSettingsAsync(siteId);
        if (settings == null)
            return;

        var equipment = await _repository.GetEquipmentAsync(siteId);

        foreach (var item in equipment.Where(e => e.NeedsSync))
        {
            await SyncEquipmentItemAsync(item);
        }
    }

    private async Task SyncEquipmentItemAsync(Equipment item)
    {
        var data = await _api.FetchAsync(item.Id);
        if (data == null)
            return;

        await _repository.SaveAsync(data);

        item.LastSync = DateTime.UtcNow;
        await _repository.UpdateAsync(item);
    }
}

// Compare com a versão ruim:
//
// RUIM: 5 níveis de nesting num único método de 40 linhas
// BOM:  Máximo 2 níveis, cada método com uma responsabilidade
//
// RUIM: foreach > try > if > if > foreach > if > if
// BOM:  SyncAllSites > TrySyncSite > SyncSiteEquipment > SyncEquipmentItem
//
// Técnicas usadas:
// 1. Early return — "if X return" no topo elimina else e nesting
// 2. Extract method — cada nível de nesting virou um método
// 3. LINQ filter — .Where(e => e.NeedsSync) substitui if dentro do foreach
// 4. Estilo Allman — chaves sempre na linha nova, consistente em todo lugar
