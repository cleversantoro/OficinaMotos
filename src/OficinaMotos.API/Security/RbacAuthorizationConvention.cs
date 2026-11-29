using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using System;
using System.Linq;

namespace OficinaMotos.API.Security
{
    /// <summary>
    /// Convenção global de RBAC (US-043 / T-043.1): aplica restrições de Role por módulo
    /// em todas as operações de escrita (POST, PUT, PATCH, DELETE) dos controllers de negócio
    /// que não possuem atributo explícito [AllowAnonymous] ou [Authorize(Roles = ...)].
    /// Operações de leitura (GET) permanecem protegidas pela FallbackPolicy (usuário autenticado).
    /// </summary>
    public class RbacAuthorizationConvention : IApplicationModelConvention
    {
        public void Apply(ApplicationModel application)
        {
            foreach (var controller in application.Controllers)
            {
                var ns = controller.ControllerType.Namespace ?? string.Empty;
                if (ns.EndsWith(".Auth", StringComparison.OrdinalIgnoreCase) ||
                    ns.EndsWith(".Dashboard", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                foreach (var action in controller.Actions)
                {
                    if (HasAllowAnonymous(controller, action) || HasExplicitRoleAuthorization(controller, action))
                    {
                        continue;
                    }

                    var httpMethods = action.Attributes
                        .OfType<HttpMethodAttribute>()
                        .SelectMany(a => a.HttpMethods)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var isDelete = httpMethods.Contains("DELETE");
                    var isWrite = isDelete ||
                                  httpMethods.Contains("POST") ||
                                  httpMethods.Contains("PUT") ||
                                  httpMethods.Contains("PATCH");

                    if (!isWrite)
                    {
                        continue;
                    }

                    var roles = ResolveRolesForModule(ns, isDelete);
                    if (!string.IsNullOrWhiteSpace(roles))
                    {
                        var policy = new AuthorizationPolicyBuilder()
                            .RequireAuthenticatedUser()
                            .RequireRole(roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                            .Build();

                        action.Filters.Add(new AuthorizeFilter(policy));
                    }
                }
            }
        }

        private static bool HasAllowAnonymous(ControllerModel controller, ActionModel action)
        {
            return controller.Attributes.OfType<IAllowAnonymous>().Any() ||
                   action.Attributes.OfType<IAllowAnonymous>().Any();
        }

        private static bool HasExplicitRoleAuthorization(ControllerModel controller, ActionModel action)
        {
            return controller.Attributes.OfType<IAuthorizeData>().Any(a => !string.IsNullOrWhiteSpace(a.Roles) || !string.IsNullOrWhiteSpace(a.Policy)) ||
                   action.Attributes.OfType<IAuthorizeData>().Any(a => !string.IsNullOrWhiteSpace(a.Roles) || !string.IsNullOrWhiteSpace(a.Policy));
        }

        private static string ResolveRolesForModule(string controllerNamespace, bool isDelete)
        {
            if (controllerNamespace.Contains(".Seguranca", StringComparison.OrdinalIgnoreCase))
            {
                return isDelete ? RbacRoles.AdminOnly : RbacRoles.Gestao;
            }

            if (controllerNamespace.Contains(".Financeiro", StringComparison.OrdinalIgnoreCase))
            {
                return RbacRoles.Financeiro;
            }

            if (controllerNamespace.Contains(".Estoque", StringComparison.OrdinalIgnoreCase))
            {
                return isDelete ? RbacRoles.Gestao : RbacRoles.Estoque;
            }

            if (controllerNamespace.Contains(".OrdemServico", StringComparison.OrdinalIgnoreCase))
            {
                return isDelete ? RbacRoles.Gestao : RbacRoles.OrdemServico;
            }

            if (controllerNamespace.Contains(".Cliente", StringComparison.OrdinalIgnoreCase) ||
                controllerNamespace.Contains(".Pessoas", StringComparison.OrdinalIgnoreCase) ||
                controllerNamespace.Contains(".Veiculo", StringComparison.OrdinalIgnoreCase))
            {
                return isDelete ? RbacRoles.Gestao : RbacRoles.Cadastros;
            }

            // Fornecedor, Prestador, Mecanico e demais cadastros administrativos
            return RbacRoles.Gestao;
        }
    }
}
