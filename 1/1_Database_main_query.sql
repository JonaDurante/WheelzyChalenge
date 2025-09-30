SELECT 
    c.IdCar,
    c.Year,
    cm.MakeName,
    cmo.ModelName,
    ISNULL(csm.SubModelName, '') AS SubModelName,
    loc.ZipCode AS CarZipCode,
    ISNULL(b.Name, 'No Buyer') AS CurrentBuyerName,
    ISNULL(q.Amount, 0) AS CurrentQuoteAmount,  
    ISNULL(ss.StatusName, 'No Status') AS CurrentStatusName,
    sh.StatusDate AS CurrentStatusDate    
FROM Car AS c
INNER JOIN CarMake AS cm ON c.IdMake = cm.IdMake
INNER JOIN CarModel AS cmo ON c.IdModel = cmo.IdModel
LEFT JOIN CarSubModel AS csm ON c.IdSubModel = csm.IdSubModel
INNER JOIN Location AS loc ON c.IdLocation = loc.IdLocation
LEFT JOIN SaleCase AS sc ON sc.IdCar = c.IdCar AND sc.IsActive = 1
LEFT JOIN Quote AS q ON sc.IdCase = q.IdCase AND q.IsCurrent = 1
LEFT JOIN [User] AS b ON q.IdBuyer = b.IdUser
LEFT JOIN StatusHistory AS sh ON sc.IdCase = sh.IdCase AND sh.IsCurrent = 1
LEFT JOIN SaleStatus AS ss ON sh.IdStatus = ss.IdStatus;
