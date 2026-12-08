using System;
using System.IO;
using System.Text;

namespace Bodoni
{
    public sealed class CompanyConfiguration
    {
        public string Code { get; private set; }
        public string DisplayName { get; private set; }
        public string DataFolder { get; private set; }
        public string PracticeDataFolder { get; private set; }
        public int InitialLast { get; private set; }
        public int PracticePort { get; private set; }
        public DocumentFormat Format { get; private set; }
        public PrintAuthorization InitialAuthorization { get; private set; }
        public int MaxNumber { get { int limit = 1; for (int i = 0; i < Format.NumberDigits; i++) limit *= 10; return limit - 1; } }

        public string FormatNumber(int number) { return Format.FormatNumber(number); }

        public static CompanyConfiguration Bodoni()
        {
            return new CompanyConfiguration
            {
                Code = "BODONI", DisplayName = "Bodoni", DataFolder = "datos_bodoni", PracticeDataFolder = "datos_practica",
                InitialLast = 4121, PracticePort = 47832, Format = new DocumentFormat(), InitialAuthorization = PrintAuthorization.OriginalTemplate()
            };
        }

        public static CompanyConfiguration Taitan()
        {
            return new CompanyConfiguration
            {
                Code = "TAITAN", DisplayName = "Taitan", DataFolder = "datos_taitan", PracticeDataFolder = "datos_practica_taitan",
                InitialLast = 325, PracticePort = 47833, Format = DocumentFormat.HugoAlejandroA5(), InitialAuthorization = PrintAuthorization.TaitanTemplate()
            };
        }

        public static CompanyConfiguration FromCode(string value)
        {
            string code = (value ?? "").Trim().ToUpperInvariant();
            if (code == "BODONI") return Bodoni();
            if (code == "TAITAN") return Taitan();
            throw new InvalidDataException("empresa-activa.txt debe contener únicamente BODONI o TAITAN.");
        }

        public static CompanyConfiguration Load(string baseDirectory)
        {
            string path = Path.Combine(baseDirectory, "empresa-activa.txt");
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "BODONI\r\n", new UTF8Encoding(false));
                return Bodoni();
            }
            FileInfo info = new FileInfo(path);
            if (info.Length > 100) throw new InvalidDataException("empresa-activa.txt es demasiado grande.");
            return FromCode(File.ReadAllText(path, Encoding.UTF8));
        }
    }
}
