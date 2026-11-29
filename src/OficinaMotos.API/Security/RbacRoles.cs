namespace OficinaMotos.API.Security
{
    public static class RbacRoles
    {
        public const string AccessTokenCookieName = "oficina_access_token";

        public const string AdminOnly = "Administrador";
        public const string Gestao = "Administrador,Gerente";
        public const string Cadastros = "Administrador,Gerente,Recepcionista";
        public const string Financeiro = "Administrador,Gerente,Financeiro";
        public const string Estoque = "Administrador,Gerente,Mecânico";
        public const string OrdemServico = "Administrador,Gerente,Recepcionista,Mecânico";
    }
}
