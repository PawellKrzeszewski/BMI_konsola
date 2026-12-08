namespace BMI_konsola;
/********************************************************
* nazwa klasy: Pacjent
* opis klasy: Tworzy obiekt pacjenta i oblicza jego wskaźniki zdrowotne.
* pola: Weight - przechowuje masę ciała w kilogramach, typ double
*       Height - przechowuje wzrost w centymetrach, typ double
*       Age - przechowuje wiek w latach, typ int
*       Sex - przechowuje płeć użytkownika, typ string
*       BMI - właściwość obliczająca wskaźnik masy ciała, typ double
*       BMICategory - właściwość zwracająca słowną kategorię BMI, typ string
*       BMR - właściwość obliczająca podstawową przemianę materii, typ double
* autor: 00000000000 (wpisz swój numer PESEL)
********************************************************/

/// <summary>
/// Tworzy obiekt pacjenta i oblicza jego wskaźniki zdrowotne.
/// </summary>
/// <param name="sex">Płeć: 1 => mężczyzna, 0 => kobieta</param>
/// <param name="weight">Waga w kg (1 - 300)</param>
/// <param name="height">Wzrost w cm (50 - 250)</param>
/// <param name="age">Wiek w latach (1 - 120)</param>
/// <param name="PAL">Aktywność fizyczna: 1.2 => tryb siedzący, 1.4 => lekka, 1.6 => umiarkowana, 1.8 => duża</param>
public class Pacjent(bool sex, double weight, double height, int age, double PAL)
{
    public double Weight
    {
        get;
        set => field = value is < 1 or > 300 ? throw new ArgumentException("Waga musi byc w przedziale 1-300kg", nameof(Weight)) : value;
    } = weight;
    public double Height
    {
        get;
        set => field = value is < 50 or > 250 ? throw new ArgumentException( "Wzrost musi byc w przedziale 50-250cm", nameof(Height)) : value;
    } = height;
    public int Age
    {
        get;
        set => field = value is < 1 or > 120 ? throw new ArgumentException("Wiek musi byc w przedziale  1-120 lat", nameof(Age)) : value;
    } = age;

    public bool Sex { get; set; } = sex;
    public double PAL { get; set; } = PAL;
    public double BMI => Weight / Math.Pow(Height/100, 2);
    public string BMICategory => BMI < 18.5 ? "Niedowaga" : BMI < 25.0 ? "Waga prawidłowa" : BMI < 30.0 ? "Nadwaga" : "Otyłość";
    public double BMR => (10 * Weight) + (6.25 * Height) - (5 * Age) + (Sex ? 5 : -161);
    public double CPM => BMR * PAL;

    public void ShowData() => Console.WriteLine($"BMI: {BMI:f2};\nKategoria: {BMICategory};\nCPM: {CPM:f2} kcal");
}
