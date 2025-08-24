namespace MonitoramentoTerapeutico.Shared
{
    public class AppConstants
    {
        public static class TipoUsuario {             
            public const string Administrador = "ADMIN";
            public const string Cuidador = "CUIDADOR";
            public const string Terapeuta = "TERAPEUTA";
            public const string Assistente = "ASSISTENTE";
        }

        public static class GruposToken
        {
            public const string GrupoClaimName = "group";
            public const string Cliente = "CLIENTE"; // Acessam via API
            public const string Usuario = "USUARIO"; // Acessam o site
        }

        public static class Policies
        {
            public const string UsuarioSitePolicy = "usuario-site-policy";
            public const string AdministradorPolicy = "administrador-policy";
            public const string TerapeutaPolicy = "terapeuta-policy";
            public const string ProfissionalTerapeuticoPolicy = "profissional-terapeutico-policy";
            public const string ClienteApiPolicy = "cliente-api-policy";
        }

        public static class AudienceToken
        {
            public const string GenericAudience = "monitoramento-terapeutico-audience";
        }
    }
}
