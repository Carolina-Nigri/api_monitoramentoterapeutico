using System.Security.Cryptography;
using System.Text;

namespace MonitoramentoTerapeutico.Shared.Utilities
{
    public static class HashUtils
    {
        public static string GerarHashSha256(string texto)
        {
            var bytes = Encoding.UTF8.GetBytes(texto);
            var hash = SHA256.HashData(bytes);
            var sb = new StringBuilder();
            foreach (var b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}