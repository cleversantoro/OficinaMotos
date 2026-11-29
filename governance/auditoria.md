# Auditoria Técnica — Oficina MotoPro

**Data da Auditoria:** 2026-11-28 (revisão v2.0 — auditoria anterior: 2026-07-18)  
**Escopo:** Análise direta de `oficina-motos-api/`, `oficina-motos-web/`, `oficina-motos-docs/`, `specs/` e `governance/`  
**Versão Atual Estimada:** **v1.2-dev** (MVP v1.0 concluído + Migração Schema v2 `Pessoas`/`Prestadores` + Migração Angular Material + Observabilidade completa)

---

# 1. Estado Geral

**Projeto: ~88% concluído** *(evolução de ~53% em 2026-07-18 → v1.0 concluído em 2026-11-17 → refatorações v2 e observabilidade em 2026-11-28)*

| Camada | Completude | Observação Real (2026-11-28) |
|--------|-----------|------------------------------|
| Backend API (.NET 8) | **~92%** | Build limpo (`0 erros`, `0 avisos`). 59 controllers, 60 services, 60 repositórios, `FallbackPolicy` global, Refresh Token, Soft Delete, QuestPDF e Observabilidade (6/6). Pendências: segredo dev em `appsettings.json`, `ValidateIssuer/Audience`, CORS hardcoded e ACL Financeiro. |
| Frontend Angular 21 | **~90%** | Migração concluída de PrimeNG → **Angular Material 21** + `<app-datatable>` + `<app-confirm-modal>`. Todas as 11 features com rotas lazy-loaded, formulários, detalhes, modais, RBAC guards e PDF. Pendência: 114 ocorrências de `any` em `core/services/` e remoção do legado `features/mecanicos/`. |
| Banco de Dados MySQL 8 | **~95%** | Schema v2 (`oficina_db_new_mysql8.sql`) com **60 tabelas** e modelo unificado de `Pessoas` e `Prestadores`, alinhado às 60 entidades .NET e campo `proximo_km_revisao`. |
| Observabilidade | **100%** | 6/6 pontos concluídos: Health Checks (`/health`, `/health/live`, `/health/ready`), `/metrics` Prometheus, Serilog + `ActivityEnricher` (`TraceId`/`SpanId`), Runtime + `OficinaMotos.Business`, OpenTelemetry 1.16.0 e integração OTLP (`otel-collector` → Prometheus/Tempo/Loki/Grafana). |
| Testes Automatizados | **~55%** 🔴 | **Regressão pós-migração v2:** Frontend tem **279/280 testes passando** (54/55 arquivos Vitest; 1 falha em `clientes.service.spec.ts`). Backend tem 15 arquivos xUnit, mas **`OficinaMotos.Tests` não compila** após a refatoração das entidades v2 (`Cliente`→`Pessoa`, `Mecanico`→`Prestador`). |
| DevOps / CI-CD | **0%** 🔴 | Nenhum pipeline CI/CD em `.github/workflows/` e sem Dockerfile/Compose de produção para API + Web. |
| **Geral** | **~88%** | **Funcionalidades de negócio completas; bloqueadores atuais são testes backend quebrados, hardening de produção e CI/CD.** |

---

# 2. Evoluções Concluídas Desde a Auditoria Anterior (2026-07-18 → 2026-11-28)

### Segurança e Domínio
- ✅ **OWASP A01 corrigido:** `FallbackPolicy = RequireAuthenticatedUser()` configurada em `Program.cs`; apenas `/api/v1/Auth/login`, `/api/v1/Auth/refresh`, `/health*` e `/metrics` (configurável) permitem acesso anônimo.
- ✅ **Refresh Token e Logout:** Endpoints `POST /api/v1/Auth/refresh` e `POST /api/v1/Auth/logout` implementados.
- ✅ **RBAC inicial:** 16 atributos `[Authorize(Roles = "...")]` nos controllers sensíveis + `roleGuard` e `ordensPermissionGuard` no frontend.
- ✅ **Soft Delete reativado:** `BaseEntity` com `DeletedAt` e `Delete()`, e `HasQueryFilter` global configurado em `OficinaContext`.
- ✅ **Domínio OS e Veículos:** Enum `OrdemServicoStatus`, `VeiculoId` em `OrdemServico`, `ProximoKmRevisao` em `Veiculo`, e geração de PDF de OS com **QuestPDF**.
- ✅ **Modelo v2 (`oficina_db`):** Unificação de **Pessoas** (7 controllers) e **Prestadores** (6 controllers, absorvendo Mecânicos), totalizando 60 entidades / 60 tabelas.

### Frontend Angular 21
- ✅ **Remoção total do PrimeNG** e adoção do **Angular Material 21** (`@angular/material`, `@angular/cdk`) + TailwindCSS 3 + componentes compartilhados (`<app-datatable>`, `<app-confirm-modal>`, `<app-toast>`, `<app-file-upload>`, `<app-loading-spinner>`).
- ✅ **Lazy loading (`loadComponent`)** aplicado em todas as rotas protegidas de `app.routes.ts`.
- ✅ **Todos os formulários e fluxos implementados:** OS (lista, cadastro, detalhe, itens, pagamentos, PDF), Veículos, Prestadores, Fornecedores, Estoque (peças + movimentações), Financeiro (dashboard, contas a pagar/receber + baixa), Segurança (usuários e perfis) e Dashboard com KPIs reais.

### Observabilidade (6/6 Concluídos)
- ✅ Health Checks (`/health`, `/health/live`, `/health/ready` + `OficinaContext` MySQL).
- ✅ Endpoint `/metrics` (Prometheus) compatível com `FallbackPolicy` via `OpenTelemetry:PrometheusRequireAuth`.
- ✅ Correlação Logs ↔ Traces (`ActivityEnricher` + `UseSerilogRequestLogging` com `TraceId`, `SpanId`, `RequestId`).
- ✅ Métricas de Runtime (.NET CLR/GC) e de Negócio (`OficinaMotos.Business`).
- ✅ Pacotes OpenTelemetry atualizados para `1.16.0` (0 avisos `NU1902`).
- ✅ Integração OTLP ponta a ponta com a stack Docker `monitoring` (`C:\Projetos\Monitoring`).

---

# 3. Dívida Técnica e Regressões Atuais (2026-11-28)

### 3.1 🔴 CRÍTICO — Suíte de Testes Backend Quebrada (`OficinaMotos.Tests`)
- **Evidência:** `dotnet test oficina-motos-api/src/OficinaMotos.Tests/OficinaMotos.Tests.csproj` falha na compilação (`CS0117`, `CS0246`, `CS1061`).
- **Causa:** Após a migração v2 (`Cliente`→`Pessoa`, `Mecanico`→`Prestador`, remoção de `OrdemServico.MecanicoId` e renomeação de propriedades em DTOs), os testes antigos (`OrdemServicoServiceTests`, `OrdemServicoPagamentoServiceTests`, `PdfServiceTests`, `PessoaServiceTests`, etc.) não foram atualizados.
- **Impacto:** Impossibilidade de validar regressões no backend automaticamente.

### 3.2 🔴 CRÍTICO — Falha de 1 Teste no Frontend (`clientes.service.spec.ts`)
- **Evidência:** `ng test --watch=false` resulta em **54/55 suítes aprovadas (279/280 testes)**. Falha em `src/app/core/services/clientes.service.spec.ts:43` (divergência de formato do payload normalizado de cliente v2).

### 3.3 🔴 ALTO — Hardening de Produção (Segurança OWASP A02 / A05)
- **Segredos versionados em `appsettings.json`:** `"Jwt:Key": "C8D8AE04-9CD7-4DE6-B4C2-5BAD3BC5C928"` e `"ConnectionStrings:OficinaDb"` com `password=root` continuam presentes no arquivo versionado (apesar do fail-fast em `Program.cs` quando vazio).
- **Validação JWT incompleta em `Program.cs`:** `ValidateIssuer = false`, `ValidateAudience = false`, `RequireHttpsMetadata = false`.
- **CORS hardcoded em `Program.cs`:** `WithOrigins("http://localhost:4200")` não lê origens de `appsettings.json`.
- **Token JWT em `localStorage`:** Risco de exfiltração via XSS (DA-005 — candidato a migração para `HttpOnly` cookie).

### 3.4 🟡 ALTO — Ausência de Pipeline CI/CD
- **Evidência:** Pasta `.github/workflows/` não existe.
- **Impacto:** Regressões como a quebra de compilação do `OficinaMotos.Tests` e a falha do spec Angular passam despercebidas nos commits.

### 3.5 🟡 MÉDIO — Acoplamento Cross-BC no Financeiro (DA-002)
- **Evidência:** `OficinaMotos.Domain/Entities/Financeiro.cs` (linhas 20–40) mantém navigation properties diretas para `Fornecedor`, `Cliente` e `OrdemServico`.
- **Impacto:** Viola isolamento de Bounded Contexts; impede evolução independente.

### 3.6 🟡 MÉDIO — Tipagem `any` no Frontend e Código Legado
- **Tipagem:** **114 ocorrências de `any`** nos services em `oficina-motos-web/src/app/core/services/*.ts`.
- **Legado Frontend:** Pasta `features/mecanicos/` mantida com redirecionamento para `/prestadores`.
- **Legado Backend (`OficinaMotos.API.csproj`):** 10 diretivas `<Compile Remove="Controllers\..." />` para arquivos que já não existem em disco, e pacotes NuGet `Serilog.Sinks.Elasticsearch` e `Serilog.Sinks.Seq` ainda referenciados apesar de removidos do `appsettings.json`.
- **Geração de JWT no Controller (ADR-003):** Lógica de emissão de token ainda reside em `AuthController` em vez de um `ITokenService` na camada `Application`.

### 3.7 🟢 BAIXO — RBAC Granular e Funcionalidades Pós-v1.0
- RBAC aplicado em 16 endpoints via `[Authorize(Roles = "...")]`, ainda sem cobertura uniforme da matriz de 46 permissões em todos os 59 controllers.
- Funcionalidades pós-v1.0 ainda não iniciadas: exportação Excel, notificações por e-mail/WhatsApp, PWA/offline, agenda/calendário de OS e pedidos de compra.

---

# 4. Resumo de Riscos Atuais

| Risco | Severidade | Mitigação Recomendada |
|-------|-----------|------------------------|
| `OficinaMotos.Tests` não compila pós-migração v2 | 🔴 CRÍTICO | Refatorar mocks/entidades nos 15 arquivos de teste (US-037) |
| Segredo `Jwt:Key` e senha de BD em `appsettings.json` | 🔴 ALTO | Limpar valores de `appsettings.json`, usar `user-secrets` / env vars (US-038) |
| Ausência de CI/CD | 🟡 ALTO | Criar GitHub Actions para `dotnet test`, `ng test` e `ng build` (US-039) |
| `ValidateIssuer/Audience = false` e CORS hardcoded | 🟡 MÉDIO | Parametrizar JWT e CORS por ambiente em `Program.cs` (US-038) |
| Spec `clientes.service.spec.ts` falhando | 🟡 MÉDIO | Alinhar fixture do spec ao contrato v2 de `ClientesService` (US-037) |
| Violação de BC em `Financeiro.cs` (DA-002) | 🟡 MÉDIO | Substituir navegações por IDs + ACL/eventos de domínio (US-042) |
| 114 ocorrências de `any` em `core/services/` | 🟢 BAIXO | Substituir por interfaces de `core/models/` (US-041) |
