# Oficina MotoPro — Workspace

Sistema de gestão para oficinas de motocicletas. Workspace composto por API REST .NET 8, SPA Angular 21, documentação técnica, governança e especificações Spec-Kit.

---

## Repositórios

| Pasta | Repositório | Descrição |
|-------|------------|-----------|
| `oficina-motos-api/` | [cleversantoro/oficina-motos-api](https://github.com/cleversantoro/oficina-motos-api) | API REST .NET 8 — Clean Architecture + xUnit |
| `oficina-motos-web/` | [cleversantoro/oficina-motos-web](https://github.com/cleversantoro/oficina-motos-web) | SPA Angular 21 — Angular Material + TailwindCSS |
| `oficina-motos-docs/` | [cleversantoro/oficina-motos-docs](https://github.com/cleversantoro/oficina-motos-docs) | Scripts SQL (MySQL 8), observabilidade e documentação técnica |

---

## Stack

| Camada | Tecnologia |
|--------|-----------|
| Backend | ASP.NET Core 8, Entity Framework Core 8 + Pomelo (MySQL 8), JWT Bearer, BCrypt, FluentValidation 12, AutoMapper 17, QuestPDF, Swagger |
| Frontend | Angular 21, Angular Material 21 (`@angular/material` / `@angular/cdk`), TailwindCSS 3, Chart.js 4, ngx-mask 21, ESLint 10 |
| Banco de Dados | MySQL 8 (`oficina_db` — schema v2 com 60 tabelas) |
| Observabilidade | Serilog (correlação `TraceId`/`SpanId`), OpenTelemetry 1.16 (OTLP, Prometheus, Runtime, EF Core, métricas de negócio) e Health Checks |
| Testes | Backend: xUnit 2.9, Moq, FluentAssertions, `WebApplicationFactory` / EF InMemory · Frontend: Vitest 4 + jsdom |

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) (npm 10+)
- [MySQL 8+](https://dev.mysql.com/downloads/)
- *(Opcional)* Docker — para a stack de observabilidade (`otel-collector`, Prometheus, Tempo, Loki e Grafana)

---

## Início Rápido

### 1. Banco de dados (MySQL 8)

Execute o script DDL principal da versão atual (`oficina_db`) e, se desejar dados iniciais, os scripts de seed:

```bash
# Schema principal v2 (60 tabelas)
mysql -u root -p < oficina-motos-docs/database/oficina_db_new_mysql8.sql

# Ajuste de BaseEntity (se aplicável)
mysql -u root -p oficina_db < oficina-motos-docs/database/oficina_db_new_base_entity_ajuste.sql
```

> Os scripts SQL legados por tabela permanecem em `oficina-motos-docs/oficina_db_sql/` e os scripts incrementais em `oficina-motos-docs/scripts/`.

### 2. API (.NET 8)

```bash
cd oficina-motos-api

# Configure a string de conexão e a chave JWT (recomendado via user-secrets ou variáveis de ambiente)
dotnet user-secrets --project src/OficinaMotos.API set "ConnectionStrings:OficinaDb" "server=localhost;port=3306;database=oficina_db;user=root;password=SUA_SENHA"
dotnet user-secrets --project src/OficinaMotos.API set "Jwt:Key" "sua-chave-secreta-forte-minimo-32-caracteres"

# Restore e execução
dotnet restore
dotnet run --project src/OficinaMotos.API/OficinaMotos.API.csproj
```

Endpoints locais (perfil `http` / `https`):

- **API HTTP:** `http://localhost:5287` (HTTPS: `https://localhost:7047`)
- **Swagger:** `http://localhost:5287/swagger`
- **Health Checks:** `http://localhost:5287/health`, `/health/live`, `/health/ready`
- **Métricas Prometheus:** `http://localhost:5287/metrics`

### 3. Frontend (Angular 21)

```bash
cd oficina-motos-web

npm install
npm run start:proxy
```

Aplicação disponível em: `http://localhost:4200`

> O proxy em `oficina-motos-web/proxy.conf.json` encaminha `/api/**` para `http://localhost:5287`.

### 4. Testes

```bash
# Backend (xUnit — 15 suítes de testes)
cd oficina-motos-api
dotnet test

# Frontend (Vitest — 55 arquivos *.spec.ts)
cd oficina-motos-web
npm test
```

---

## Estrutura do Workspace

```text
OficinaMotos/
├── .agents/                         # Regras, agentes e skills locais (ex.: observabilidade-api)
├── .github/                         # Agentes, prompts Spec-Kit e skills de engenharia
├── .specify/                        # Scripts e templates do fluxo Spec-Kit
├── specs/                           # 29 especificações técnicas (001 a 029)
│
├── governance/                      # Fonte única da verdade de governança do projeto
│   ├── arquitetura.md               # Arquitetura C4, bounded contexts e padrões técnicos
│   ├── auditoria.md                 # Auditoria técnica e débitos
│   ├── backlog.md                   # Product backlog (User Stories e critérios de aceite)
│   ├── cobertura.md                 # Matriz de cobertura por requisito
│   ├── decisoes.md                  # ADRs — Architecture Decision Records
│   ├── inventario.md                # Inventário de módulos e artefatos
│   └── roadmap.md                   # Roadmap e cronograma de sprints
│
├── oficina-motos-api/               # Backend .NET 8 (Clean Architecture)
│   └── src/
│       ├── OficinaMotos.API/            # 59 controllers, middlewares, observabilidade, Program.cs
│       ├── OficinaMotos.Application/    # Services, DTOs, AutoMapper, FluentValidation, QuestPDF, métricas
│       ├── OficinaMotos.Domain/         # Entidades, enums, interfaces de repositório
│       ├── OficinaMotos.Infrastructure/ # EF Core Context, repositórios, IoC
│       └── OficinaMotos.Tests/          # Testes unitários e de integração (xUnit + Moq)
│
├── oficina-motos-web/               # Frontend Angular 21 (Angular Material + TailwindCSS)
│   └── src/app/
│       ├── core/                    # Auth, guards (auth, role, ordensPermission), interceptors, api-paths
│       ├── features/                # 11 módulos de domínio (lazy-loaded)
│       ├── layout/                  # MainLayout, header, sidebar, footer
│       └── shared/                  # UI reutilizável (datatable, confirm-modal, toast, file-upload), validators
│
└── oficina-motos-docs/              # Documentação técnica e banco de dados
    ├── database/                    # Schema v2 MySQL 8 (oficina_db_new_mysql8.sql) e seeds
    ├── docs/observabilidade/        # Plano de observabilidade e guia da stack Docker monitoring
    ├── oficina_db_sql/              # Scripts DDL por tabela (modelo v1)
    ├── scripts/                     # Migrações incrementais e dumps auxiliares
    ├── markdown/                    # Análises e documentos técnicos
    └── pages/                       # Protótipos HTML de referência
```

---

## Módulos do Sistema

| Módulo | Controllers API | Rotas / Features Frontend | Destaques |
|--------|:-:|---|---|
| Autenticação & Segurança | 6 (`Auth` + `Seguranca`) | `/login`, `/seguranca/usuarios`, `/seguranca/perfis` | JWT Bearer, `FallbackPolicy` global, RBAC (`roleGuard`, `ordensPermissionGuard`), refresh token |
| Dashboard | 1 | `/dashboard` | KPIs, gráficos (Chart.js) e alertas operacionais |
| Pessoas | 7 | Integrado a Clientes, Fornecedores e Prestadores | Modelo unificado de pessoas (PF/PJ), documentos, endereços e contatos |
| Clientes | 5 | `/clientes`, `/clientes/novo`, `/clientes/:id`, `/clientes/:id/editar` | Cadastro completo, listagem com `<app-datatable>` e detalhe |
| Veículos (Motos) | 3 | `/motos`, `/motos/novo`, `/motos/:id` | Cadastro, detalhe, marcas/modelos e controle de revisão (`proximo_km_revisao`) |
| Prestadores & Mecânicos | 7 (`Prestador` + `Mecanico`) | `/prestadores`, `/prestadores/novo`, `/prestadores/:id` | Gestão de prestadores e atividades (`/mecanicos` redireciona para `/prestadores`) |
| Fornecedores | 7 | `/fornecedores`, `/fornecedores/novo`, `/fornecedores/:id` | Cadastro, detalhe e vínculo com pessoas/estoque |
| Ordens de Serviço | 8 | `/ordens`, `/ordens/novo`, `/ordens/:id` | Fluxo completo de OS, status, itens, pagamentos e geração de PDF (QuestPDF) |
| Estoque | 8 | `/estoque`, `/estoque/novo`, `/estoque/:id` | Peças, categorias, fabricantes e movimentações de estoque |
| Financeiro | 7 | `/financeiro`, `/financeiro/contas-pagar`, `/financeiro/contas-receber` | Dashboard financeiro, contas a pagar/receber e baixa de pagamentos |
| **Total** | **59** | **11 módulos** | **API + SPA + 29 specs implementadas** |

---

## Observabilidade

Os 6 pontos do [plano de observabilidade](oficina-motos-docs/docs/observabilidade/plano-observabilidade.md) estão implementados na `OficinaMotos.API`:

1. **Health Checks**: `/health`, `/health/live` (`self`) e `/health/ready` (`OficinaContext` / MySQL) com resposta JSON estruturada.
2. **Scraping Prometheus**: endpoint `/metrics` com controle via `OpenTelemetry:EnablePrometheus` e `OpenTelemetry:PrometheusRequireAuth`.
3. **Correlação Logs ↔ Traces**: `ActivityEnricher` no Serilog + enriquecimento no `UseSerilogRequestLogging` com `TraceId`, `SpanId` e `RequestId`.
4. **Métricas de Runtime e Negócio**: instrumentação de CLR/GC (`OpenTelemetry.Instrumentation.Runtime`) e `Meter` `OficinaMotos.Business` (`oficina_os_criadas_total`, `oficina_os_concluidas_total`, `oficina_pagamentos_registrados_total`, `oficina_pagamentos_valor_total`).
5. **Pacotes OpenTelemetry 1.16.0**: atualizados sem avisos de vulnerabilidade (`NU1902`).
6. **Integração OTLP (`http://localhost:4317`)**: logs, métricas e traces integrados à stack Docker `monitoring` (OpenTelemetry Collector → Prometheus, Tempo, Loki e Grafana em `http://localhost:3000`). Veja [stack-docker-monitoring.md](oficina-motos-docs/docs/observabilidade/stack-docker-monitoring.md).

---

## Segurança

- **Autorização global**: `FallbackPolicy` exige usuário autenticado por padrão em todos os endpoints (apenas rotas explicitamente marcadas com `[AllowAnonymous]` ou `.AllowAnonymous()`, como login e health checks, são públicas).
- **Validação de chave JWT**: a API valida a presença de `Jwt:Key` na inicialização. Em produção, substitua o valor de desenvolvimento de `appsettings.json` via variáveis de ambiente ou secret manager e habilite `RequireHttpsMetadata = true`.

---

## Documentação de Governança e Referência

| Documento | Descrição |
|-----------|-----------|
| [governance/arquitetura.md](governance/arquitetura.md) | Arquitetura C4, bounded contexts, ADRs e padrões técnicos |
| [governance/auditoria.md](governance/auditoria.md) | Auditoria técnica do projeto |
| [governance/inventario.md](governance/inventario.md) | Inventário de artefatos por módulo |
| [governance/cobertura.md](governance/cobertura.md) | Matriz de cobertura de requisitos por camada |
| [governance/backlog.md](governance/backlog.md) | Product backlog com user stories e critérios de aceite |
| [governance/roadmap.md](governance/roadmap.md) | Cronograma de sprints e milestones |
| [governance/decisoes.md](governance/decisoes.md) | Architecture Decision Records (ADRs) |
| [plano-observabilidade.md](oficina-motos-docs/docs/observabilidade/plano-observabilidade.md) | Checklist e status completo da observabilidade da API |

---

## Licença

MIT — consulte o arquivo `LICENSE.txt` no repositório da API.
