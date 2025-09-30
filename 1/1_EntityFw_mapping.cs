public class CarDetailsDTO
{
    public int CarId { get; set; }
    public int Year { get; set; }
    public string MakeName { get; set; }
    public string ModelName { get; set; }
    public string SubModelName { get; set; }
    public string ZipCode { get; set; }
    public string CurrentBuyerName { get; set; }
    public decimal CurrentQuoteAmount { get; set; }
    public string CurrentStatusName { get; set; }
    public DateTime? CurrentStatusDate { get; set; }
}

public async Task<List<CarDetailsDTO>> GetCarDetailsAsync()
{
    return await _context.Cars
        .AsNoTracking()
        .Select(c => new CarDetailsDTO
        {
            CarId = c.IdCar,
            Year = c.Year,
            MakeName = c.Make.MakeName,
            ModelName = c.Model.ModelName,
            SubModelName = c.SubModel != null ? c.SubModel.SubModelName : "",
            ZipCode = c.Location.ZipCode,
            
            CurrentBuyerName = c.SaleCases
                .Where(sc => sc.IsActive)
                .SelectMany(sc => sc.Quotes.Where(q => q.IsCurrent))
                .Select(q => q.Buyer.Name)
                .FirstOrDefault() ?? "No Buyer",
                
            CurrentQuoteAmount = c.SaleCases
                .Where(sc => sc.IsActive)
                .SelectMany(sc => sc.Quotes.Where(q => q.IsCurrent))
                .Select(q => (decimal?)q.Amount)
                .FirstOrDefault() ?? 0,
                
            CurrentStatusName = c.SaleCases
                .Where(sc => sc.IsActive)
                .SelectMany(sc => sc.StatusHistories.Where(sh => sh.IsCurrent))
                .Select(sh => sh.Status.StatusName)
                .FirstOrDefault() ?? "No Status",
                
            CurrentStatusDate = c.SaleCases
                .Where(sc => sc.IsActive)
                .SelectMany(sc => sc.StatusHistories.Where(sh => sh.IsCurrent))
                .Select(sh => sh.StatusDate)
                .FirstOrDefault()
        })
        .ToListAsync();
}
