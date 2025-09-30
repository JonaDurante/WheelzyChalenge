public void UpdateCustomersBalanceByInvoices(List<Invoice> invoices)
{
    // - Early exit if the invoice list is null or empty - Guard Clause -
    if (invoices == null || !invoices.Any())
    {
        return;
    }

    // - Extract unique and not null customer IDs from invoices -
    var customerIds = invoices
        .Where(i => i.CustomerId.HasValue)
        .Select(i => i.CustomerId.Value)
        .Distinct()
        .ToList();

    // - Get customers in a single query and put them into a dictionary for quick access. -
    var customersMap = dbContext.Customers
        .Where(c => customerIds.Contains(c.Id))
        .ToDictionary(c => c.Id);

    foreach (var invoice in invoices)
    {
        // - Obtain customer from customersMap and Update customer.Balance if customer exists. - 
        if (invoice.CustomerId.HasValue && customersMap.TryGetValue(invoice.CustomerId.Value, out var customer))
        {
            customer.Balance -= invoice.Total;
        }
    }
    // - Save all changes in a single transaction -
    dbContext.SaveChanges();
}
