using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace samochod1._1
{
    internal class Samochod
    {
        public string Marka;
        public string Model;
        public int Rok_produkcji;
        public int Przebieg;
        public string Pojemnosc;
        public string Moc;

        public Samochod(string Marka, string Model, int Rok_produkcji, int Przebieg, string Pojemnosc, string Moc)
        {
            this.Marka = Marka;
            this.Model = Model;
            this.Rok_produkcji = Rok_produkcji;
            this.Przebieg = Przebieg;
            this.Pojemnosc = Pojemnosc;
            this.Moc = Moc;
        }
        public void WypiszInformacje()
        {
            Console.WriteLine($"Marka: {this.Marka}\nModel:{this.Model}\nRok Produkcji: {this.Rok_produkcji}\nPrzebieg: {this.Przebieg}\nPojemnosc: {this.Pojemnosc}\nMoc Silnika: {this.Moc} ");
        }
        public void UstawPrzebieg(int nowyPrzebieg)
        {
                this.Przebieg = nowyPrzebieg;
                Console.WriteLine("Przebieg został ustawiony");
        }

        public void Jedz(int ileKm)
        {

                this.Przebieg += ileKm;
            Console.WriteLine($"Samochód przejechał {ileKm} km");

        }

        public void Zaparkuj()
        {
            Console.WriteLine("Samochód nie ma wlaczonego silnika");
        }
    }
}
