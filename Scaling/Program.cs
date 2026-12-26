using System.CommandLine;

namespace Scaling
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var rootCommand = new RootCommand();

            var inputOption = new Option<string>(
                name: "--input",
                "input");

            var outputOption = new Option<string>(
                name: "--output",
                "output");

            var ratioOption = new Option<int>(
                name: "--ratio",
                "ratio");

            rootCommand.Add(inputOption);
            rootCommand.Add(outputOption);
            rootCommand.Add(ratioOption);

            static void handler(string inputPath, string outputPath, int scaleRatio)
            {
                if (scaleRatio >= 100 || scaleRatio <= 0)
                {
                    Console.WriteLine("Fehler: Das Skalierungsverhältnis muss zwischen 1 und 99 sein.");
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(inputPath) || string.IsNullOrWhiteSpace(outputPath))
                {
                    Console.WriteLine("Fehler: Eingabe- und Ausgabepfade dürfen nicht leer sein.");
                    return;
                }

                Console.WriteLine("--- Bildskalierer gestartet ---");
                Console.WriteLine($"Quelle: {inputPath}, Ziel: {outputPath}, Ratio: {scaleRatio}");

                bool success = Logic.ScaleImage(inputPath, outputPath, scaleRatio);

                if (success)
                {
                    Console.WriteLine("--- Operation erfolgreich beendet. ---");
                }
                else
                {
                    Console.WriteLine("--- Operation fehlgeschlagen. ---");
                }
            }

            rootCommand.SetAction(parseResult =>
            {
                var inputPath = parseResult.GetValue(inputOption);
                var outputPath = parseResult.GetValue(outputOption);
                var scaleRatio = parseResult.GetValue(ratioOption);

                handler(inputPath, outputPath, scaleRatio);
            });

            rootCommand.Parse(args).Invoke();
        }
    }
}