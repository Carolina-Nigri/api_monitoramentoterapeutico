using System;

namespace MonitoramentoTerapeutico.Shared.Utilities
{
    public static class DateUtils
    {
        public static string FormatarDataNascimento(string dataString)
        {
            if ( string.IsNullOrEmpty(dataString) )
                return dataString;

            if ( DateTime.TryParse(dataString, out DateTime data) )
            {
                return data.ToString("dd/MM/yyyy");
            }

            string[] formatosPossiveis = {
                "yyyy-MM-dd", // ISO 8601
                "MM/dd/yyyy", // EUA
                "dd-MM-yyyy", // Europeu com hífen
                "yyyy/MM/dd", // ISO com barra
                "dd.MM.yyyy"  // Europeu com ponto
            };

            if ( DateTime.TryParseExact(dataString, formatosPossiveis,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dataExata) )
            {
                return dataExata.ToString("dd/MM/yyyy");
            }

            return dataString;
        }
    }
}
