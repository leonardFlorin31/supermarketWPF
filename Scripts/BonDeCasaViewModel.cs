using supermarketWPF.Layers.DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace supermarketWPF.ViewModels
{
    public class BonDeCasaViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<BonComplet> bonuri;
        private ProdusDAL produsDAL;
        private BonCasaDAL bonCasaDAL;
        private BonComplet newBon;
        private Produs selectedProdus;
        private ObservableCollection<Produs> produse;

        public ObservableCollection<BonComplet> Bonuri
        {
            get { return bonuri; }
            set
            {
                bonuri = value;
                OnPropertyChanged(nameof(Bonuri));
            }
        }

        public BonComplet NewBon
        {
            get { return newBon; }
            set
            {
                newBon = value;
                OnPropertyChanged(nameof(NewBon));
            }
        }

        public Produs SelectedProdus
        {
            get { return selectedProdus; }
            set
            {
                selectedProdus = value;
                OnPropertyChanged(nameof(SelectedProdus));
            }
        }

        public ObservableCollection<Produs> Produse
        {
            get { return produse; }
            set
            {
                produse = value;
                OnPropertyChanged(nameof(Produse));
            }
        }

        public ICommand AddBonCommand { get; }
        public ICommand AddProdusCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public BonDeCasaViewModel()
        {
            produsDAL = new ProdusDAL(@"Data Source=DESKTOP-I0292P0\SQLEXPRESS;Initial Catalog=Supermarket;Integrated Security=false");
            bonCasaDAL = new BonCasaDAL(@"Data Source=DESKTOP-I0292P0\SQLEXPRESS;Initial Catalog=Supermarket;Integrated Security=false");
            Bonuri = new ObservableCollection<BonComplet>(bonCasaDAL.GetBonComplet());
            Produse = new ObservableCollection<Produs>(produsDAL.GetProduse()); // Assumes there's a method to get products
            NewBon = new BonComplet();
            NewBon.IdProdus = new List<int>();
            AddBonCommand = new RelayCommand(o => AddBon());
            AddProdusCommand = new RelayCommand(o => AddProdus());
        }

        private void AddBon()
        {
            bonCasaDAL.AdaugaBonDeCasa(NewBon);
            Bonuri.Add(NewBon);
            NewBon = new BonComplet();
            OnPropertyChanged(nameof(NewBon));
        }

        private void AddProdus()
        {
            if (SelectedProdus != null)
            {
                NewBon.IdProdus.Add(SelectedProdus.ID);
                NewBon.Subtotal += (decimal)SelectedProdus.Pret;
                NewBon.SumaIncasata = NewBon.Subtotal; // Assuming SumaIncasata is the same as Subtotal
                OnPropertyChanged(nameof(NewBon));
            }
        }
    }
}
