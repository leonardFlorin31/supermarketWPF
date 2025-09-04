using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class UtilizatorService
{
    private string connectionString;

    public UtilizatorService(string connectionString)
    {
        this.connectionString = connectionString;
    }

    
}

public class Utilizator
{
    public int ID { get; set; }
    public string NumeUtilizator { get; set; }
    public string Parola { get; set; }
    public string TipUtilizator { get; set; }
}
