using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class OfertaService
{
    private string connectionString;

    public OfertaService(string connectionString)
    {
        this.connectionString = connectionString;
    }

   
}

public class Oferta
{
    public int ID { get; set; }
    public string MotivOferta { get; set; }
    public int IDProdus { get; set; }
    public decimal ProcentReducere { get; set; }
    public DateTime DataInceput { get; set; }
    public DateTime DataSfarsit { get; set; }
}
