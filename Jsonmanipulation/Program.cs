using System.Text.Json;

var Weather = new Weather(DateTime.Now, 22, "warm");
var jsonstring = JsonSerializer.Serialize(Weather);
Console.WriteLine(jsonstring);
string basepath = @"C:\Users\rian\Desktop\exercicios-basicos C#\";
Console.WriteLine("digite o nome do arquivo onde sera salvo os dados json:");
string nome = Console.ReadLine();

using (StreamWriter sw = new StreamWriter(Path.Combine(basepath, nome)))
{

    await sw.WriteAsync(jsonstring);
    await sw.DisposeAsync();
}
public class Weather {
    public DateTimeOffset Date { get; set; }
    public int Temperature {  get; set; }
    public string? Sumary {  get; set; }
    
    public Weather(DateTimeOffset date, int temperature, string? sumary)
    {
        Date = date;
        Temperature = temperature;
        Sumary = sumary;
    }
}
