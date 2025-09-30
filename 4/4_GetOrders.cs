public async Task<List<OrderDTO>> GetOrders(DateTime? dateFrom, DateTime? dateTo, List<int> customerIds, List<int> statusIds, bool? isActive) 
{ 
    // - AsNoTracking for read-only queries to improve performance and avoid tracking changes by the context. -
    IQueryable<Order> query = _context.Orders
        .Include(o => o.Customer)
        .Include(o => o.OrderStatus)
        .AsNoTracking();  
    
    // - Apply filters based on provided parameters. - 
    if (dateFrom.HasValue)
    {
        query = query.Where(o => o.OrderDate >= dateFrom.Value);
    }
    
    if (dateTo.HasValue)
    {
        query = query.Where(o => o.OrderDate <= dateTo.Value);
    }
    
    if (customerIds != null && customerIds.Any())
    {
        query = query.Where(o => customerIds.Contains(o.CustomerId));
    }
    
    if (statusIds != null && statusIds.Any())
    {
        query = query.Where(o => statusIds.Contains(o.StatusId));
    }
    
    if (isActive.HasValue)
    {
        query = query.Where(o => o.IsActive == isActive.Value);
    }

    // - Project to DTO to avoid loading unnecessary data. - 
    var orders = await query
        .Select(o => new OrderDTO
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            OrderDate = o.OrderDate,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer.Name,
            StatusId = o.StatusId,
            StatusName = o.OrderStatus.Name,
            TotalAmount = o.TotalAmount,
            IsActive = o.IsActive
        })
        .ToListAsync();
    
    return orders;
} 
