using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class DetaliiBonCasaService
{
    private string connectionString;

    public DetaliiBonCasaService(string connectionString)
    {
        this.connectionString = connectionString;
    }

    
}

public class DetaliiBonCasa
{
    public int IDBon { get; set; }
    public DateTime DataEliberare { get; set; }
    public string Casier { get; set; }
    public decimal SumaIncasata { get; set; }
    public List<ProdusVandut> ProduseVandute { get; set; }
}
