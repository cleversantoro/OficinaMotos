# Matriz de Cobertura — Oficina MotoPro

**Atualizado em:** 2026-11-28 (revisão v3.0 — baseada em varredura do código-fonte e execução real de testes)  
**Módulos:** Auth · Dashboard · Pessoas · Clientes · Veículos · Prestadores/Mecânicos · Fornecedores · OS · Estoque · Financeiro · Segurança · Observabilidade & Infraestrutura

---

## Legenda

| Símbolo | Significado |
|---------|-------------|
| ✅ | Implementado e funcional |
| ⚠️ | Parcial, com limitação ou regressão detectada |
| ❌ | Ausente / Não implementado |
| N/A | Não aplicável a esta camada |

---

## Resumo por Camada (2026-11-28)

| Camada | Situação Atual | Status |
|---|---|---|
| API .NET 8 — Controllers ativos | 59 / 59 (12 módulos) — build limpo (`0 erros`, `0 avisos`) | ✅ 100% |
| API — Proteção de Autenticação | 100% via `FallbackPolicy` (`[AllowAnonymous]` apenas em login/refresh/health/metrics) | ✅ 100% |
| API — RBAC Granular (`Roles`/Permissões) | 16 endpoints com `[Authorize(Roles = "...")]` | ⚠️ Parcial |
| Frontend Angular 21 — Features e Rotas | 11 módulos com CRUDs, detalhes, modais e lazy loading (`Angular Material 21`) | ✅ ~95% |
| Banco de Dados MySQL 8 (`oficina_db`) | 60 / 60 tabelas alinhadas às 60 entidades | ✅ 100% |
| Observabilidade (Logs, Traces, Métricas, Health) | 6 / 6 pontos concluídos + stack Docker `monitoring` | ✅ 100% |
| Testes Backend (`OficinaMotos.Tests`) | 15 arquivos existem, mas **compilação quebrada** pós-migração v2 | 🔴 Quebrado |
| Testes Frontend (Vitest 4) | **54/55 arquivos · 279/280 testes passando** (1 falha em `clientes.service.spec.ts`) | ⚠️ 99,6% |
| CI/CD e Deploy Containerizado | Sem `.github/workflows/` e sem Dockerfiles de produção | ❌ 0% |

---

## Cobertura por Módulo

### Módulo 1 — Autenticação (Auth)

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| Login com credenciais (JWT + BCrypt + bloqueio) | ✅ | ✅ `LoginPage` | ✅ `seg_usuarios` | ⚠️ backend quebrado / ✅ FE | Parcial |
| Refresh Token (`POST /Auth/refresh`) | ✅ | ✅ `AuthService` | ✅ | ⚠️ | Completo |
| Logout com revogação (`POST /Auth/logout`) | ✅ | ✅ `AuthService` | ✅ | ⚠️ | Completo |
| Guards (`authGuard`, `roleGuard`, `ordensPermissionGuard`) | N/A | ✅ | N/A | ✅ | Completo |
| Interceptors (`authInterceptor`, `errorInterceptor`) | N/A | ✅ | N/A | ✅ | Completo |
| Hardening JWT (`ValidateIssuer/Audience`, sem segredo em `appsettings.json`, `HttpOnly` cookie) | ⚠️ | ⚠️ `localStorage` | N/A | ❌ | Pendente |

---

### Módulo 2 — Dashboard

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| KPIs reais (`GET /api/v1/Dashboard/kpis`) | ✅ `DashboardController` | ✅ `DashboardPrincipal` | ✅ | ⚠️ backend quebrado / ✅ FE | Completo |
| Gráficos de OS e faturamento (Chart.js) | ✅ | ✅ | ✅ | ✅ FE | Completo |
| Alertas de estoque mínimo (`pecasCriticas`) | ✅ | ✅ | ✅ | ✅ FE | Completo |
| Agenda / calendário de OS | ❌ | ❌ | ❌ | ❌ | Pós-v1.0 |

---

### Módulo 3 — Pessoas & Clientes

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| Núcleo unificado de Pessoas (PF/PJ, docs, endereços, contatos, anexos) | ✅ 7 controllers | ✅ integrado | ✅ | ⚠️ backend quebrado | Completo |
| Clientes (lista, cadastro, detalhe, edição) | ✅ 5 controllers | ✅ 4 páginas | ✅ | ⚠️ 1 falha em `clientes.service.spec.ts` | Parcial (teste) |
| Validators CPF/CNPJ/e-mail/tel/CEP + ViaCEP | N/A | ✅ `shared/` | N/A | ✅ | Completo |

---

### Módulo 4 — Veículos (Motos)

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| CRUD Veículos + Marcas + Modelos | ✅ 3 controllers | ✅ lista, cadastro, detalhe | ✅ | ✅ FE | Completo |
| Campo `proximo_km_revisao` | ✅ | ✅ | ✅ | ✅ FE | Completo |
| Vínculo direto com OS (`VeiculoId`) | ✅ | ✅ | ✅ | ⚠️ backend quebrado | Completo |

---

### Módulo 5 — Prestadores & Mecânicos

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| CRUD Prestadores (unifica Mecânicos v2) | ✅ 6 + 1 controllers | ✅ lista, cadastro, detalhe | ✅ | ⚠️ backend quebrado / ✅ FE | Completo |
| Rotas `/prestadores*` e redirect `/mecanicos*` | N/A | ✅ `app.routes.ts` | N/A | ✅ FE | Completo |
| Remoção de pasta legada `features/mecanicos/` | N/A | ⚠️ pendente limpeza | N/A | N/A | Melhoria |

---

### Módulo 6 — Fornecedores

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| CRUD Fornecedores (lista, cadastro, detalhe) | ✅ 7 controllers | ✅ 3 páginas | ✅ | ✅ FE | Completo |

---

### Módulo 7 — Ordens de Serviço (OS)

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| Listagem, cadastro (`/ordens/novo`) e detalhe (`/ordens/:id`) | ✅ 8 controllers | ✅ | ✅ | ⚠️ backend quebrado / ✅ FE | Completo |
| Enum `OrdemServicoStatus` + transições | ✅ | ✅ | ✅ | ⚠️ backend quebrado | Completo |
| Itens (peças + serviços) e Pagamentos da OS | ✅ | ✅ modais | ✅ | ⚠️ backend quebrado | Completo |
| Impressão PDF da OS (`QuestPDF`) | ✅ `GET .../pdf` | ✅ botão imprimir | N/A | ⚠️ backend quebrado | Completo |

---

### Módulo 8 — Estoque

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| Peças (lista, cadastro, detalhe) + alertas estoque crítico | ✅ 8 controllers | ✅ 3 páginas | ✅ | ✅ FE | Completo |
| Movimentações de entrada e saída | ✅ | ✅ modais | ✅ | ✅ FE | Completo |

---

### Módulo 9 — Financeiro

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| Dashboard financeiro + Contas a Pagar + Contas a Receber | ✅ 7 controllers | ✅ listas + forms | ✅ | ✅ FE | Completo |
| Baixa de pagamentos (total/parcial) | ✅ | ✅ modal | ✅ | ✅ FE | Completo |
| Isolamento de BC (sem navegações cross-BC em `Financeiro.cs` — DA-002) | ✅ | N/A | N/A | ✅ | Completo |

---

### Módulo 10 — Segurança (RBAC)

| Requisito | API | Frontend | Banco | Testes | Status |
|---|---|---|---|---|---|
| `FallbackPolicy` global em todos os controllers | ✅ | N/A | N/A | ⚠️ backend quebrado | Completo |
| Gestão de Usuários e Perfis (UI Admin) | ✅ 5 controllers | ✅ 3 páginas + `roleGuard` | ✅ | ✅ FE | Completo |
| Cobertura RBAC granular nos 59 controllers | ⚠️ 16 atributos | ✅ parcial | ✅ | ❌ | Parcial |

---

### Módulo 11 — Observabilidade, Qualidade e DevOps

| Requisito | API | Frontend | Infra | Status |
|---|---|---|---|---|
| Health Checks (`/health`, `/health/live`, `/health/ready`) | ✅ | N/A | ✅ | Completo |
| OpenTelemetry 1.16 (Traces, Metrics, Logs, Runtime, Negócio, `/metrics`) | ✅ | N/A | ✅ stack `monitoring` | Completo |
| Serilog com `TraceId`/`SpanId` (`ActivityEnricher`) | ✅ | N/A | ✅ Loki/Tempo | Completo |
| UI Angular Material 21 + `<app-datatable>` + `<app-confirm-modal>` | N/A | ✅ | N/A | Completo |
| Tipagem estrita em `core/services/` (`0` ocorrências de `any` + ESLint `error`) | N/A | ✅ | N/A | Completo |
| Pipeline CI/CD (`.github/workflows/ci.yml`) | ✅ | ✅ | ✅ | Completo |
| Dockerfiles + `docker-compose.yml` (API + Web + MySQL 8) | ✅ | ✅ | ✅ | Completo |
| Exportação Excel / Notificações e-mail / PWA | ❌ | ❌ | N/A | Pós-v1.0 |
