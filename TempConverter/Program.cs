const double FahrenheitOffset = 32.0;
const double KelvinOffset = 273.15;
double celsius = 37.2;

double fahrenheit = celsius * 9 / 5 + FahrenheitOffset;
double kelvin = celsius + KelvinOffset;

Console.WriteLine("Конвертер температур");
Console.WriteLine($"Цельсий:   {celsius} C");
Console.WriteLine($"Фаренгейт: {fahrenheit} F");
Console.WriteLine($"Кельвин:   {kelvin} K");
