# Arquitetura — Oficina MotoPro

> **Última atualização:** 2026-11-28 (revisão v2.0 — arquitetura pós-migração Schema v2, Angular Material e Observabilidade)
> **Fonte:** Análise direta do código — `oficina-motos-api/`, `oficina-motos-web/`, `oficina-motos-docs/`

---

## 1. Visão Geral do Stack

| Camada | Tecnologia | Versão | Arquivo de referência |
|---|---|---|---|
| Backend | ASP.NET Core | 8.0.x | `OficinaMotos.API.csproj` |
| ORM | Entity Framework Core + Pomelo (MySQL) + MySqlConnector | 8.0.22 / 8.0.3 / 3.0.0 | `OficinaMotos.Infrastructure.csproj` |
| Banco de dados | MySQL (`oficina_db` — schema v2) | 8.0+ | `oficina-motos-docs/database/oficina_db_new_mysql8.sql` |
| Frontend | Angular (Standalone + Signals + Lazy Routes) | 21.0.0 | `oficina-motos-web/package.json` |
| UI Components | Angular Material (`@angular/material` / `@angular/cdk`) + Shared UI (`<app-datatable>`, `<app-confirm-modal>`) | 21.2.14 | `oficina-motos-web/package.json` |
| CSS utilitário | TailwindCSS | 3.4.14 | `oficina-motos-web/tailwind.config.js` |
| Gráficos / Máscaras | Chart.js · ngx-mask | 4.5.1 · 21.0.1 | `oficina-motos-web/package.json` |
| Reatividade | RxJS | 7.8.0 | `oficina-motos-web/package.json` |
| Autenticação | JWT Bearer HS256 + Refresh Token + BCrypt | 8.0.22 / 4.0.3 | `Program.cs` · `AuthController.cs` |
| Relatórios PDF | QuestPDF | 2026.9.2 | `OficinaMotos.Application.csproj` |
| Mapeamento / Validação | AutoMapper · FluentValidation | 17.0.0 · 12.1.1 | `OficinaMotos.Application.csproj` |
| Logs | Serilog + `ActivityEnricher` + OpenTelemetry OTLP | 8.0.3 | `Program.cs` |
| Observabilidade | OpenTelemetry (Traces, Metrics, Logs, Runtime, EF Core, Prometheus) + Health Checks | 1.16.0 | `OficinaMotos.API.csproj` · `Program.cs` |
| Testes | Backend: xUnit 2.9 + Moq 4.20 + FluentAssertions 6.12 · Frontend: Vitest 4 + jsdom | — | `OficinaMotos.Tests.csproj` · `package.json` |

### Estrutura de pastas de alto nível

```text
c:\Projetos\OficinaMotos\
├── .agents/                           ← regras, agentes e skills locais (ex.: observabilidade-api)
├── .github/                           ← agentes/prompts Spec-Kit e skills de engenharia
├── .specify/                          ← scripts e templates Spec-Kit
├── specs/                             ← 29 especificações técnicas (001 a 029)
├── governance/                        ← fonte única da verdade de governança
├── oficina-motos-api/                 ← solução .NET 8 (Clean Architecture)
│   └── src/
│       ├── OficinaMotos.API/          ← 59 controllers, middlewares, observabilidade, Program.cs
│       ├── OficinaMotos.Application/  ← 60 services, DTOs, mappings, validators, QuestPDF, métricas
│       ├── OficinaMotos.Domain/       ← 60 entidades (11 arquivos), enums, BaseEntity, interfaces
│       ├── OficinaMotos.Infrastructure/ ← 60 repositórios, OficinaContext, configurações, IoC
│       └── OficinaMotos.Tests/        ← 15 suítes xUnit (em adequação para entidades v2)
├── oficina-motos-docs/                ← schema MySQL v2, observabilidade, scripts e docs
└── oficina-motos-web/                 ← SPA Angular 21
    └── src/app/
        ├── core/                      ← auth, guards, interceptors, models, services globais
        ├── features/                  ← 11 módulos de negócio (lazy-loaded)
        ├── layout/                    ← header, sidebar, footer, main-layout
        └── shared/                    ← UI reutilizável (datatable, confirm-modal, toast, file-upload), validators
```

---

## 2. Diagrama C4 — Nível 1: Contexto do Sistema

```mermaid
flowchart TD
    Cliente(["Usuário Externo\nCliente PF/PJ"])
    Prestador(["Prestador / Mecânico\nusuário interno"])
    Recepcionista(["Recepcionista\nusuário interno"])
    Admin(["Administrador\nusuário interno"])
    FinanceiroU(["Financeiro\nusuário interno"])

    subgraph Sistema["Sistema Oficina MotoPro"]
        FE["SPA Angular 21\nFrontend"]
        API["API .NET 8\nBackend"]
        DB[("MySQL 8\noficina_db")]
    end

    ViaCEP["ViaCEP\nAPI pública — CEPs"]
    Monitoring["Stack Monitoring Docker\nOTel Collector · Prometheus\nTempo · Loki · Grafana"]
    Gateway["Gateway de Pagamento\nfuturo"]
    SEFAZ["SEFAZ / NF-e\nfuturo"]

    Cliente -->|"consulta OS, histórico"| FE
    Prestador -->|"registra serviços"| FE
    Recepcionista -->|"abre OS, cadastra"| FE
    Admin -->|"gerencia sistema e RBAC"| FE
    FinanceiroU -->|"lançamentos, contas"| FE

    FE -->|"REST /api/v1/ · JWT Bearer"| API
    API -->|"Entity Framework Core"| DB
    API -->|"OTLP gRPC :4317 · /metrics"| Monitoring
    FE -->|"busca automática de CEP"| ViaCEP

    API -.->|"futuro"| Gateway
    API -.->|"futuro"| SEFAZ
```

---

## 3. Diagrama C4 — Nível 2: Containers

```mermaid
flowchart LR
    subgraph Browser["Navegador Web"]
        FE["Angular 21 SPA\nStandalone + Signals + Lazy Routes\nAngular Material 21 · TailwindCSS 3\nChart.js 4 · ngx-mask 21 · RxJS 7.8\nlocalhost:4200"]
    end

    subgraph APIServer["Servidor .NET 8"]
        API["ASP.NET Core 8 API\n59 Controllers · FallbackPolicy JWT\nGlobalExceptionHandler · QuestPDF\nSerilog · OpenTelemetry 1.16 · HealthChecks\nlocalhost:5287 / 7047"]
    end

    subgraph DBServer["Servidor MySQL 8"]
        DB[("MySQL 8\noficina_db\n60 tabelas / 60 entidades\nModelo unificado Pessoas + Prestadores")]
    end

    subgraph ObsStack["Observabilidade (Docker monitoring)"]
        OTEL["OTel Collector :4317\nPrometheus · Tempo · Loki · Grafana :3000"]
    end

    FE -->|"HTTP REST /api/v1/\nAuthorization: Bearer JWT\nProxy: localhost:5287"| API
    API -->|"Pomelo EF Core\nMySQL protocol"| DB
    API -->|"OTLP Logs/Traces/Metrics\n+ GET /metrics"| OTEL
```

---

## 4. Bounded Contexts e Context Map (Schema v2)

O sistema evoluiu para um modelo modular com **Pessoas** e **Prestadores** unificados sob um único monólito modular (`OficinaContext`):

```mermaid
flowchart LR
    Pessoas["Pessoas (Core Compartilhado)\nPessoa · PF/PJ · Documentos\nEndereços · Contatos · Anexos"]

    Cadastro["Cadastros\nCliente · Fornecedor\nPrestador (absorve Mecânico)\nVeiculo · Marca · Modelo"]

    OS["Ordem de Serviço\nOrdemServico · OS_Item\nOS_Checklist · OS_Historico\nOS_Avaliacao · OS_Pagamento\nPDF (QuestPDF)"]

    Estoque["Estoque\nEstoquePeca · Categoria\nFabricante · Localizacao\nMovimentacao · Fornecedor"]

    Financeiro["Financeiro\nContaPagar · ContaReceber\nPagamento · Lancamento\nMetodoPagamento"]

    Seguranca["Segurança & Auth\nSegUsuario · SegPerfil\nSegPermissao · SegModulo\nSegAuditLog · RefreshToken"]

    Dashboard["Dashboard\nKPIs cross-BC\nAlertas de Estoque"]

    Pessoas -->|"base cadastral"| Cadastro
    Cadastro -->|"Conformist — IDs de Cliente, Veículo, Prestador"| OS
    Estoque -->|"consumo de peças na OS"| OS
    OS -->|"DA-002: FK direta (planejar ACL)"| Financeiro
    Seguranca -.->|"transversal (FallbackPolicy + RBAC)"| OS
    Seguranca -.->|"transversal"| Cadastro
    Seguranca -.->|"transversal"| Financeiro
```

### Distribuição de Controllers por Módulo (59 ativos)

| Módulo / Pasta | Controllers API | Proteção | Observação |
|---|:---:|:---:|---|
| Auth | 1 | `[AllowAnonymous]` em `login`/`refresh`; autenticado em `logout` | JWT + Refresh Token + Logout |
| Pessoas | 7 | `FallbackPolicy` ✅ | Novo módulo unificado v2 |
| Clientes | 5 | `FallbackPolicy` + RBAC ✅ | Usa `Pessoas` para endereços/contatos/docs |
| Veículos | 3 | `FallbackPolicy` ✅ | Inclui `proximo_km_revisao` |
| Prestadores | 6 | `FallbackPolicy` ✅ | Novo módulo v2 (substitui subentidades de Mecânicos) |
| Mecânicos | 1 | `FallbackPolicy` ✅ | Mantido para compatibilidade; frontend redireciona para `/prestadores` |
| Fornecedores | 7 | `FallbackPolicy` ✅ | Integrado a `Pessoas` |
| Ordens de Serviço | 8 | `FallbackPolicy` + RBAC ✅ | Inclui `VeiculoId`, `OrdemServicoStatus` e `/pdf` |
| Estoque | 8 | `FallbackPolicy` ✅ | Peças, movimentações e estoque mínimo |
| Financeiro | 7 | `FallbackPolicy` + RBAC ✅ | Contas a pagar/receber, baixas e lançamentos |
| Segurança | 5 | `[Authorize]` + RBAC ✅ | Usuários, perfis, permissões, módulos e audit log |
| Dashboard | 1 | `FallbackPolicy` ✅ | `GET /api/v1/Dashboard/kpis` |
| **Total** | **59** | **100% protegidos via `FallbackPolicy`** | 16 endpoints com `[Authorize(Roles = "...")]` |

---

## 5. Clean Architecture — Fluxo entre Camadas

**Regra de dependência:** `API → Application → Domain ← Infrastructure`

- **Domain:** 60 entidades (11 arquivos), `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`, `DeletedAt` + `Delete()`), enums (`OrdemServicoStatus`), interfaces de repositório (`IRepository<T>` + especializadas).
- **Application:** 60 services, DTOs de request/response, AutoMapper 17, FluentValidation 12, `PdfService` (QuestPDF), `OficinaMetrics` (`Meter` `OficinaMotos.Business`).
- **Infrastructure:** `OficinaContext` (60 `DbSet<T>` + `HasQueryFilter` global de soft delete), 60 repositórios, configurações Fluent API, IoC (`AddInfrastructure`).
- **API:** 59 controllers, `GlobalExceptionHandler`, `ActivityEnricher`, `Program.cs` (JWT, `FallbackPolicy`, CORS, Swagger, Serilog, OpenTelemetry, Health Checks).

---

## 6. Estrutura do Frontend — Angular 21

### `core/`
- `auth/`: `auth.service.ts` (Signals + refresh), `auth.guard.ts`, `role.guard.ts`, `ordens-permission.guard.ts`, `auth.interceptor.ts`, `rbac-access.helper.ts`.
- `interceptors/`: `error-interceptor.ts` (tratamento global + fluxo de erro 401/403/500).
- `services/`: `api-paths.ts`, `api-client.service.ts` e 10 services de domínio (`clientes`, `dashboard`, `estoque`, `financeiro`, `fornecedores`, `mecanicos`, `ordens`, `prestadores`, `seguranca`, `veiculos`).

### `features/` (todas com `loadComponent` lazy-loaded em `app.routes.ts`)
- `auth/`, `dashboard/`, `clientes/`, `motos/`, `prestadores/` (com redirect de `/mecanicos`), `fornecedores/`, `ordens-servico/`, `estoque/`, `financeiro/`, `seguranca/`.

### `shared/`
- UI reutilizável: `datatable` (`<app-datatable>`), `confirm-modal` (`<app-confirm-modal>`), `toast`, `loading-spinner`, `file-upload`, `placeholder-page`, `simple-primitives`.
- Serviços e utilitários: `cep`, `validators` (CPF, CNPJ, placa Mercosul, e-mail, telefone, CEP), `constants/masks.ts`.

---

## 7. Observabilidade (3 Pilares + Health Checks)

- **Logs:** Serilog (Console) enriquecido com `ActivityEnricher` (`TraceId`/`SpanId`) + `UseSerilogRequestLogging` + exportação OTLP (`builder.Logging.AddOpenTelemetry` com `writeToProviders: true`) → **Loki**.
- **Traces:** OpenTelemetry (`AspNetCore`, `HttpClient`, `EntityFrameworkCore`) via OTLP (`http://localhost:4317`) → **Tempo**.
- **Métricas:** OpenTelemetry (`AspNetCore`, `HttpClient`, `Runtime` CLR/GC e `OficinaMotos.Business`) exportadas via OTLP e scraping Prometheus em `/metrics` → **Prometheus**.
- **Health Checks:** `/health` (geral), `/health/live` (`self`) e `/health/ready` (`mysql-db` via `OficinaContext`) em JSON estruturado.

---

## 8. Débitos Arquiteturais Ativos

| ID | Severidade | Débito | Status Atual |
|---|---|---|---|
| DA-001 | — | Controllers sem `[Authorize]` | ✅ **Resolvido** (`FallbackPolicy` global em `Program.cs`) |
| DA-002 | 🟡 Médio | `Financeiro.cs` referencia `OrdemServico`, `Cliente` e `Fornecedor` diretamente | **Aberto** — planejar ACL / eventos de domínio |
| DA-003 | 🔴 Alto | `Jwt:Key` e senha de BD de dev ainda versionados em `appsettings.json` | **Parcial** — fail-fast implementado, mas `appsettings.json` ainda contém chave |
| DA-004 | 🟡 Médio | JWT sem `ValidateIssuer`/`ValidateAudience` e `RequireHttpsMetadata = false` | **Aberto** — parametrizar por ambiente |
| DA-005 | 🟡 Médio | Token JWT armazenado em `localStorage` | **Aberto** — migrar para `HttpOnly` cookie |
| DA-006 | — | Rotas Angular sem lazy loading | ✅ **Resolvido** (`loadComponent` em todas as rotas) |
| DA-007 | 🟢 Baixo | CORS hardcoded para `http://localhost:4200` em `Program.cs` | **Aberto** — ler `Cors:AllowedOrigins[]` de `appsettings.json` |
| DA-008 | 🔴 Crítico | `OficinaMotos.Tests` quebrado após migração de entidades v2 | **Novo (Aberto)** — atualizar mocks/DTOs nos testes |
| DA-009 | 🟡 Alto | Ausência de pipeline CI/CD e containerização de deploy | **Novo (Aberto)** — criar GitHub Actions + Dockerfiles |
| DA-010 | 🟢 Baixo | Limpeza de legado (`features/mecanicos/`, `<Compile Remove>` mortos e pacotes Seq/Elasticsearch não usados) | **Novo (Aberto)** |

---

*Documento atualizado pela análise direta do código-fonte em 2026-11-28.*
