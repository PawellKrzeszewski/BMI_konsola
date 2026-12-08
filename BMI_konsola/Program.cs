namespace BMI_konsola;
public class Program
{
    static void Main(string[] args)
    {
        Pacjent pacjentA = new(true, 75, 178, 25, 1.4);
        Pacjent pacjentB = new(false, 60, 165, 30, 1.2);

        pacjentA.ShowData();
        Console.WriteLine();
        pacjentB.ShowData();
    }
}
