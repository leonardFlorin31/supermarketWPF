using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class StocProdusService
{
    private string connectionString;

    public StocProdusService(string connectionString)
    {
        this.connectionString = connectionString;
    }

    
}

public class StocProdus
{
    public int ID { get; set; }
    public int IDProdus { get; set; }
    public int Cantitate { get; set; }
    public string UnitateMasura { get; set; }
    public DateTime DataAprovizionare { get; set; }
    public DateTime DataExpirare { get; set; }
    public decimal PretAchizitie { get; set; }
    public decimal PretVanzare { get; set; }
}
