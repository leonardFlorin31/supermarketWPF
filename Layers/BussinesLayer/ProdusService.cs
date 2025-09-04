using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

public class ProdusService
{
    private string connectionString;

    public ProdusService(string connectionString)
    {
        this.connectionString = connectionString;
    }

    
}


public class Produs
{
    public int ID { get; set; }
    public string NumeProdus { get; set; }
    public string CodDeBare { get; set; }
    public string Categorie { get; set; }
    public string Producator { get; set; }
    public DateTime DataIntrarii { get; set; }
    public float Pret { get; set; }
    public Produs(int iD, string numeProdus, string codDeBare, string categorie, string producator, DateTime dataIntrarii, float pret)
    {
        ID = iD;
        NumeProdus = numeProdus;
        CodDeBare = codDeBare;
        Categorie = categorie;
        Producator = producator;
        DataIntrarii = dataIntrarii;
        Pret = pret;
    }
    public Produs()
    {
    }
}

