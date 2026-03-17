

using samochod1._1;

Samochod samochod1 = new Samochod("BMW", "e36", 2010, 400000, "3L", "110km");
samochod1.WypiszInformacje();
samochod1.Jedz(50);
samochod1.UstawPrzebieg(400050);
samochod1.Zaparkuj();
samochod1.WypiszInformacje();