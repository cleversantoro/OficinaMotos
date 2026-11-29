# Decisões Arquiteturais — Oficina MotoPro

**Última atualização:** 2026-11-28 (revisão v2.0)

Este arquivo registra as decisões arquiteturais e técnicas do projeto no formato ADR (Architecture Decision Record).
Para diagramas C4 e detalhamento de bounded contexts, consulte [arquitetura.md](arquitetura.md).

---

## ADR-001 — Clean Architecture com 4 projetos + projeto de testes

**Data:** Dezembro/2025 (atualizado Novembro/2026) | **Status:** Implementado

**Decisão:** Separar a solução em `API → Application → Domain ← Infrastructure`, acompanhada pelo projeto `OficinaMotos.Tests` (xUnit).

**Benefícios:** Isolamento de frameworks; testabilidade sem dependência de ASP.NET ou EF Core.

---

## ADR-002 — Único DbContext para todos os Bounded Contexts

**Data:** Dezembro/2025 | **Status:** Implementado (débito arquitetural DA-002)

**Decisão:** Um único `OficinaContext` com 60 `DbSet<T>` e filtro global de soft delete (`DeletedAt == null`).

**Custo:** Viola o isolamento estrito de BCs (`Financeiro.cs` ainda referencia `OrdemServico`, `Cliente` e `Fornecedor`).

**Resolução planejada:** Introduzir Anti-Corruption Layer (ACL) entre BC Financeiro e BC OS/Cadastro.

---

## ADR-003 — `ITokenService` na camada Application para geração e hash de tokens

**Data:** Dezembro/2025 (refatorado em 2026-11-29 — `US-042`) | **Status:** Implementado

**Decisão:** `AuthService` valida credenciais e delega geração de JWT (`iss`, `aud`, claims, HS256), geração de refresh token e hash SHA-256 para `ITokenService` (`TokenService`) na camada `Application`.

---

## ADR-004 — Repositório Genérico `IRepository<T>` + Repositórios Especializados

**Data:** Dezembro/2025 | **Status:** Implementado

**Decisão:** `IRepository<T>` fornece CRUD básico (com soft delete); repositórios especializados adicionam queries específicas e projeções.

**Custo:** Evitar uso irrestrito de `GetAllAsync()` sem paginação em tabelas volumosas.

---

## ADR-005 — Angular Signals para estado de autenticação

**Data:** 2025 | **Status:** Implementado

**Decisão:** `AuthService` usa `signal<CurrentUser | null>` + `computed(() => isAuthenticated)` com suporte a refresh token e guards funcionais (`authGuard`, `roleGuard`, `ordensPermissionGuard`).

---

## ADR-006 — `api-paths.ts` como registro centralizado de endpoints

**Data:** 2025 | **Status:** Implementado e respeitado

**Decisão:** Todos os endpoints declarados em `core/services/api-paths.ts`; services não hardcodam URLs.

---

## ADR-007 — Observabilidade com OpenTelemetry + Serilog + Stack Docker `monitoring`

**Data:** 2025 (atualizado 2026-11-28) | **Status:** Implementado (6/6 pontos concluídos)

**Decisão:** Adotar OpenTelemetry 1.16.0 (OTLP gRPC `:4317` + Prometheus `/metrics` + Runtime + EF Core + métricas de negócio `OficinaMotos.Business`), Serilog com `ActivityEnricher` (`TraceId`/`SpanId`) e Health Checks (`/health`, `/health/live`, `/health/ready`), integrados à stack Docker `monitoring` (OTel Collector → Prometheus, Tempo, Loki e Grafana). Sinks Seq e Elasticsearch foram descontinuados em `appsettings.json`.

---

## ADR-008 — Migração de PrimeNG para Angular Material 21 + Componentes Compartilhados

**Data:** Novembro/2026 | **Status:** Implementado (regra `.agents/rules/frontend-angular-material.md`)

**Decisão:** Remover completamente o PrimeNG e padronizar a UI sobre **Angular Material 21** (`@angular/material`, `@angular/cdk`) + TailwindCSS 3, preservando componentes compartilhados próprios (`<app-datatable>`, `<app-confirm-modal>`, `<app-toast>`, `<app-file-upload>`).

**Benefícios:** Menor acoplamento a temas proprietários, melhor integração com Angular 21 e controle total do tema escuro/laranja da oficina.

---

## ADR-009 — Unificação Cadastral v2: `Pessoas` e `Prestadores` (`oficina_db`)

**Data:** Novembro/2026 | **Status:** Implementado

**Decisão:** Evoluir o schema MySQL para a versão v2 (`oficina_db`, 60 tabelas), centralizando dados cadastrais comuns (PF/PJ, documentos, endereços, contatos, anexos) no módulo **Pessoas** e consolidando **Mecânicos** sob o módulo **Prestadores** (com rotas `/mecanicos*` redirecionando para `/prestadores*`).

**Custo imediato:** Quebrou a compilação de testes unitários legados em `OficinaMotos.Tests` (DA-008) e 1 spec em `clientes.service.spec.ts`, exigindo adequação imediata.

---

## ADR-010 — Vitest como Test Runner do Frontend Angular 21

**Data:** Novembro/2026 | **Status:** Implementado

**Decisão:** Adotar **Vitest 4** + `jsdom` (via `@angular/build` / `ng test`) no lugar de Karma/Jasmine.

**Benefícios:** Execução rápida (~11s para 55 suítes / 280 testes) sem dependência de browser headless pesado em desenvolvimento.

---

## Quadro de Débitos de Decisão

| ID | Decisão / Débito | Prioridade | Status |
|---|---|---|---|
| DA-001 | Aplicar `[Authorize]` globalmente via `FallbackPolicy` | — | ✅ **Resolvido** |
| DA-002 | Refatorar `Financeiro.cs` para ACL (remover navegações cross-BC) | — | ✅ **Resolvido** (`US-042`) |
| DA-003 | Remover chave JWT e senha de BD do `appsettings.json` versionado | — | ✅ **Resolvido** (`US-038`) |
| DA-004 | Ativar `ValidateIssuer`, `ValidateAudience` e `RequireHttpsMetadata` por ambiente | — | ✅ **Resolvido** (`US-038`) |
| DA-005 | Migrar token JWT de `localStorage` para `HttpOnly` cookie | — | ✅ **Resolvido** (`US-043` — modo dual `HttpOnly` cookie + Bearer) |
| DA-006 | Lazy loading nas rotas Angular | — | ✅ **Resolvido** |
| DA-007 | Ler origens CORS de `appsettings.json` em vez de hardcoded | — | ✅ **Resolvido** (`US-038`) |
| DA-008 | Corrigir compilação de `OficinaMotos.Tests` pós-migração v2 | — | ✅ **Resolvido** (`61/61` BE · `280/280` FE) |
| DA-009 | Criar CI/CD (GitHub Actions) + Dockerfiles de produção | — | ✅ **Resolvido** (`US-039`) |
| DA-010 | Limpar legado (`features/mecanicos/`, `<Compile Remove>`, NuGets Seq/Elasticsearch) | — | ✅ **Resolvido** (`US-040`) |
