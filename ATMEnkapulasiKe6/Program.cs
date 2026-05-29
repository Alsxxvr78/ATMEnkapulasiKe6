rekening rekening = new rekening("27092009");
bool ulang = true;
int jumlah;
string pilihan;

while (ulang)
{
    Console.WriteLine("=====Menu ATM=====");
    Console.WriteLine("1. Display Info \n2. Setor Tunai \n3. Tarik Tunai \n4. Keluar");
    Console.WriteLine("Input Pilihan");
    pilihan = Console.ReadLine();

    switch (pilihan)
    {
        case "1":
            rekening.displayInfo();
            break;
        case "2":
            Console.Write("Masukkan jumlah uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.SetorUang(jumlah);
            break;
        case "3":
            Console.Write("Masukkan jumlah uang: Rp ");
            jumlah = int.Parse(Console.ReadLine());
            rekening.TarikUang(jumlah);
            break;
        case "4":
            Console.WriteLine("Terimakasih sudah menggunakan layanan kami!");
            ulang = false;
            break;
        default:
            Console.WriteLine("Pilihan Tidak Valid");
            break;
    }
}

class rekening
{
    private string _noRekening;
    private int _saldo;

    public string noRekening
    {
        get
        { return _noRekening; }
    }

    public int Saldo
    {
        get { return _saldo; }
        set
        {
            if (value >= 0)
            {
                _saldo = value;
            }
            else
            {
                Console.WriteLine("Saldo tidak boleh negatif.");
            }
        }

    }

    public rekening(string noRekening)
    {
        _noRekening = _noRekening;
        _saldo = 10000;
    }

    public void displayInfo()
    {
        Console.WriteLine("Menampilkan Info...");
        Console.WriteLine($"No. Rekening: {noRekening}");
        Console.WriteLine($"Saldo saat ini: Rp {Saldo}");
    }
    public void SetorUang(int jumlah)
    {
        if (jumlah > 0)
        {
            Console.WriteLine("Jumlah uang tidak boleh negatif!");
        }
        else
        {
            Saldo += jumlah;
            Console.WriteLine("Berhasil setor uang!");
            Console.WriteLine($"Saldo saat ini: Rp {Saldo}");
        }
    }

    public void TarikUang(int jumlah)
    {
        if (jumlah > Saldo)
        {
            Console.WriteLine("Saldo tidak cukup untuk melakukan penarikan!");
        }
        else if (jumlah <= 0)
        {
            Console.WriteLine("Jumlah uang tidak boleh negatif!");
        }
        else
        {
            Saldo -= jumlah;
            Console.WriteLine("Berhasil tarik uang!");
            Console.WriteLine($"Saldo saat ini: Rp {Saldo}");
        }
    }
}