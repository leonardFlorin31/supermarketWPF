using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

public class ProducatorService
{
    private string connectionString;

    public ProducatorService(string connectionString)
    {
        this.connectionString = connectionString;
    }

    
}

public class Producator
{
    public int ID { get; set; }
    public string NumeProducator { get; set; }
    public string TaraOrigine { get; set; }
}
