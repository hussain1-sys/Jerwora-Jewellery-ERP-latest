using CarRent.Api.Models.Jewellery;

namespace CarRent.Api.Repositories.Jewellery;

public interface IJewelleryKaratRepository
{
    Task<List<JewelleryKarat>> GetAllAsync();

    Task<JewelleryKarat?> GetByIdAsync(decimal karatId);
}