using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class CategorieProdusService
{
    private string connectionString;

    public CategorieProdusService(string connectionString)
    {
        this.connectionString = connectionString;
    }

}

public class CategorieProdus
{
    public int ID { get; set; }
    public string NumeCategorie { get; set; }
}
