using supermarketWPF.Layers.DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

public class BonCasaDAL
{
    private string connectionString;
    List<BonComplet> bonuriComplet;

    public BonCasaDAL(string connectionString)
    {
        this.connectionString = connectionString;
        bonuriComplet = new List<BonComplet>();
    }

    public void AdaugaBonDeCasa(BonComplet bon)
    {
        using (SqlConnection connection = DALHelper.Connection)
        {
            string query = "INSERT INTO BonuriDeCasa (DataEliberare, Casier, SumaIncasata) OUTPUT INSERTED.ID VALUES (@DataEliberare, @Casier, @SumaIncasata)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DataEliberare", bon.DataEliberare);
            command.Parameters.AddWithValue("@Casier", bon.Casier);
            command.Parameters.AddWithValue("@SumaIncasata", bon.SumaIncasata);

            connection.Open();
            int newBonId = (int)command.ExecuteScalar();

            foreach (var produsId in bon.IdProdus)
            {
                string queryDetalii = "INSERT INTO DetaliiBonuriDeCasa (IDBon, IDProdus, Subtotal) VALUES (@IDBon, @IDProdus, @Subtotal)";
                SqlCommand commandDetalii = new SqlCommand(queryDetalii, connection);
                commandDetalii.Parameters.AddWithValue("@IDBon", newBonId);
                commandDetalii.Parameters.AddWithValue("@IDProdus", produsId);
                commandDetalii.Parameters.AddWithValue("@Subtotal", bon.Subtotal);
                commandDetalii.ExecuteNonQuery();
            }
        }
    }

    public List<BonCasa> GetBonuriDeCasa()
    {
        List<BonCasa> bonuriDeCasa = new List<BonCasa>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM BonuriDeCasa";
            SqlCommand command = new SqlCommand(query, connection);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                BonCasa BonCasa = new BonCasa();
                BonCasa.IDBon = Convert.ToInt32(reader["ID"]);
                BonCasa.DataEliberare = Convert.ToDateTime(reader["DataEliberare"]);
                BonCasa.Casier = reader["Casier"].ToString();
                BonCasa.SumaIncasata = Convert.ToDecimal(reader["SumaIncasata"]);

                bonuriDeCasa.Add(BonCasa);
            }
        }

        return bonuriDeCasa;
    }

    public List<BonComplet> GetBonComplet()
    {
        bonuriComplet = new List<BonComplet>();

        using (SqlConnection connection = DALHelper.Connection)
        {
            string query = "SELECT B.ID, B.DataEliberare, B.Casier, B.SumaIncasata, D.IDBon AS DetaliiID, D.Subtotal, D.IDProdus FROM BonuriDeCasa AS B JOIN DetaliiBonuriDeCasa AS D ON B.ID = D.IDBon";
            SqlCommand command = new SqlCommand(query, connection);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            while(reader.Read())
            {
                BonComplet bonComplet = new BonComplet();
                bonComplet.Id = Convert.ToInt32(reader["ID"]);
                bonComplet.DataEliberare = Convert.ToDateTime(reader["DataEliberare"]);
                bonComplet.Casier = reader["Casier"].ToString();
                bonComplet.SumaIncasata = Convert.ToDecimal(reader["SumaIncasata"]);
                bonComplet.Subtotal = Convert.ToDecimal(reader["Subtotal"]);
                bonComplet.IdProdus = new List<int>();
                bonComplet.IdProdus.Add(Convert.ToInt32(reader["IDProdus"]));

                bonuriComplet.Add(bonComplet);
            }
        }

        return bonuriComplet;
    }

    public void ActualizeazaBonDeCasa(BonCasa BonCasa)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "UPDATE BonuriDeCasa SET DataEliberare = @DataEliberare, Casier = @Casier, SumaIncasata = @SumaIncasata WHERE ID = @ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DataEliberare", BonCasa.DataEliberare);
            command.Parameters.AddWithValue("@Casier", BonCasa.Casier);
            command.Parameters.AddWithValue("@SumaIncasata", BonCasa.SumaIncasata);
            command.Parameters.AddWithValue("@ID", BonCasa.IDBon);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    public void StergeBonDeCasa(int idBonDeCasa)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "DELETE FROM BonuriDeCasa WHERE ID = @ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", idBonDeCasa);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    
}
public class BonComplet
{
    public int Id { get; set; }
    public DateTime DataEliberare { get; set; }
    public string Casier { get; set; }
    public decimal SumaIncasata { get; set; }
    public List<int> IdProdus { get; set; }
    public decimal Subtotal { get; set; }
}
