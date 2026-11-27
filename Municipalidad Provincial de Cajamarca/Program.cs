using System;
using System.IO;
using System.Text;
using System.Globalization;

namespace MesaDePartes
{
    public class Program
    {
        public const int MAX_EXPEDIENTES = 100;
        public static readonly string CARPETA_DATOS = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MesaDePartesDigital");
        public static readonly string ARCHIVO_DATOS = Path.Combine(CARPETA_DATOS, "expedientes.csv");
        public const char SEPARADOR = '|';
    }
}
