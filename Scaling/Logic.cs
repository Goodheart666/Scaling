using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.PixelFormats;

namespace Scaling
{
    public class Logic
    {
        public static bool ScaleImage(string inputPath, string outputPath, int scaleRatio)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Fehler: Eingabedatei nicht gefunden unter: {inputPath}");
                return false;
            }

            try
            {
                using Image image = Image.Load<Rgba32>(inputPath);
                {
                    int originalWidth = image.Width;
                    int originalHeight = image.Height;

                    float scaleRatioFraction = scaleRatio / 100.0f;

                    int newWidth = (int)(originalWidth * scaleRatioFraction);
                    int newHeight = (int)(originalHeight * scaleRatioFraction);

                    image.Mutate(x => x.Resize(newWidth, newHeight));

                    image.Save(outputPath);

                    Console.WriteLine($"Erfolg: Bild erfolgreich auf {newWidth}x{newHeight} skaliert und nach '{outputPath}' gespeichert.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ein Fehler ist beim Skalieren aufgetreten: {ex.Message}");
                return false;
            }
        }
    }
}