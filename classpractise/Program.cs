class Kitab
{
    public string Ad { get; set; }
    private int _sehifesayi;
    public int Sehifesayi
    {
        get { return _sehifesayi; }
        set
        {
            if (value >= 0)
            {
                _sehifesayi = value;
            }
        }
    }
    public void Oxu()
    {
        Console.WriteLine($"kitab={Ad},sehifeninsayi={Sehifesayi}");
    }



}
class Program
{
    static void Main()
    {
        Kitab k = new Kitab();
        k.Ad = "dorian grey";
        k.Sehifesayi = 100;
        k.Oxu();
        Kitab k2 = new Kitab();
        k2.Ad = " qoca dunya";
        k2.Sehifesayi = 278;
        k2.Oxu();

    }

}