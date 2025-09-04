using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class BonCasaService
{
    private string connectionString;

    public BonCasaService(string connectionString)
    {
        this.connectionString = connectionString;
    }

}

public class BonCasa
{
    public int IDBon { get; set; }
    public DateTime DataEliberare { get; set; }
    public string Casier { get; set; }
    public decimal SumaIncasata { get; set; }
    public List<ProdusVandut> ProduseVandute { get; set; }
}

public class ProdusVandut
{
    public string NumeProdus { get; set; }
    public int Cantitate { get; set; }
    public decimal PretUnitar { get; set; }
    public decimal Subtotal { get; set; }
}
