# Product Backlog — Oficina MotoPro

**Gerado em:** 2026-07-18 | **Atualizado em:** 2026-11-28
**Versão:** 3.0
**Base:** Auditoria 2026-11-28 · Epics 01–07 concluídos (v1.0 + Migração v2 + Angular Material + Observabilidade 6/6) · Novos Epics 08–09 abertos para estabilização, hardening e evolução
**Estado do projeto:** Build API limpo (`0 erros`/`0 avisos`) · Backend xUnit `65/65` ✅ · Frontend Vitest `265/265` (`52/52` suítes) ✅ · `core/services/` sem `any` ✅ · Hardening + CI/CD + Docker + ACL Financeiro + `ITokenService` + RBAC global + `HttpOnly` cookie prontos ✅ · Backlog: **46/46 US concluídas (100%)** ✅

---

## Legenda

| Símbolo | Significado |
|---------|-------------|
| 🔴 Must | Imprescindível — bloqueia MVP ou viola segurança |
| 🟡 Should | Importante — deve estar no MVP, não bloqueia |
| 🟢 Could | Desejável — agrega valor, pode ficar pós-MVP |
| S | Small ≤ 1 dia |
| M | Medium 2–3 dias |
| L | Large 4–5 dias |

---

## Visão Geral dos Epics

| Epic | Título | Stories | Must | Should | Could | Esforço |
|------|--------|---------|------|--------|-------|---------|
| EPIC-01 | Segurança e RBAC | 7 | 5 | 2 | 0 | ~11d |
| EPIC-02 | Ordens de Serviço | 5 | 5 | 0 | 0 | ~12d |
| EPIC-03 | Cadastros Pendentes | 7 | 1 | 5 | 1 | ~15d |
| EPIC-04 | Financeiro | 5 | 0 | 5 | 0 | ~10d |
| EPIC-05 | Testes e Qualidade | 7 | 0 | 5 | 2 | ~14d |
| EPIC-06 | Dashboard e Avançados | 5 | 0 | 1 | 4 | ~10d |
| **Total** | | **36** | **11** | **18** | **7** | **~72d** |

---

# EPIC-01 — Segurança e RBAC

> 56 de 62 controllers sem `[Authorize]` (OWASP A01+A02). Bloqueante para qualquer deploy.

## FEAT-01.1 — Autorização Global

### US-001 — Aplicar `[Authorize]` globalmente via FallbackPolicy

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 1

**Critério de aceite:**
- `Program.cs` configura `FallbackPolicy = RequireAuthenticatedUser`
- Todos os 56 controllers de negócio retornam 401 sem token JWT válido
- Endpoints públicos (`/auth/login`) decorados com `[AllowAnonymous]`

**Tasks:**
- [x] T-001.1 — Adicionar em `Program.cs`: `options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build()`
- [x] T-001.2 — Adicionar `[AllowAnonymous]` em `AuthController.Login`
- [x] T-001.3 — Testar com curl que 401 é retornado sem token em `ClientesController`

---

### US-002 — Remover chave JWT hardcoded

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 1

**Critério de aceite:**
- Nenhum segredo JWT presente em `appsettings.json` versionado
- Aplicação lança exceção clara em startup se variável não configurada (fail-fast)
- `README.md` atualizado com instruções

**Tasks:**
- [x] T-002.1 — Substituir fallback hardcoded por leitura de configuração sem fallback
- [x] T-002.2 — Adicionar validação: `if (string.IsNullOrEmpty(jwtKey)) throw new InvalidOperationException(...)`
- [x] T-002.3 — `appsettings.json` com placeholder vazio `"SecretKey": ""`
- [x] T-002.4 — Documentar variáveis de ambiente no `README.md`

---

### US-003 — Implementar Refresh Token

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 6

**Critério de aceite:**
- Endpoint `POST /api/v1/Auth/refresh` aceita refresh token e retorna novo access token
- Logout invalida o refresh token
- Frontend: interceptor para auto-refresh em respostas 401

**Tasks:**
- [x] T-003.1 — Criar entidade `RefreshToken` e migration
- [x] T-003.2 — `AuthService.LoginAsync` gera e persiste refresh token
- [x] T-003.3 — Endpoint `POST /api/v1/Auth/refresh`
- [x] T-003.4 — Endpoint `POST /api/v1/Auth/logout` (revogação)
- [x] T-003.5 — Frontend: atualizar `ErrorInterceptor` para chamar `/auth/refresh` em 401

---

### US-004 — RBAC por permissão nos controllers de negócio

**Prioridade:** 🟡 Should | **Estimativa:** L | **Sprint:** 6

**Critério de aceite:**
- Endpoints destrutivos (DELETE, PUT) restringidos por role
- Usuário com role insuficiente recebe 403
- Frontend: oculta botões de ação para roles sem permissão

**Tasks:**
- [x] T-004.1 — Criar matriz de permissões por role
- [x] T-004.2 — Aplicar `[Authorize(Roles = "...")]` nos endpoints sensíveis
- [x] T-004.3 — Frontend: `RoleGuard` verifica role antes de exibir botões destrutivos

---

## FEAT-01.2 — Integridade de Domínio

### US-005 — Reativar Soft Delete em BaseEntity

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 1

**Critério de aceite:**
- `BaseEntity` possui `bool IsDeleted` e `DateTime? DeletedAt`
- `OficinaContext` configura `HasQueryFilter(e => !e.IsDeleted)` em todas as entidades
- DELETE na API executa soft delete
- Migration criada e reversível

**Tasks:**
- [x] T-005.1 — Adicionar `bool IsDeleted = false` e `DateTime? DeletedAt` em `BaseEntity`
- [x] T-005.2 — Configurar query filter global no `OnModelCreating`
- [x] T-005.3 — Criar método `SoftDelete()` nos repositórios base
- [x] T-005.4 — Criar migration `AddSoftDeleteToBaseEntity`

---

### US-006 — Criar enum OrdemServicoStatus

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 1

**Critério de aceite:**
- Enum `OrdemServicoStatus`: `Aberta=1`, `EmAndamento=2`, `AguardandoPeca=3`, `Concluida=4`, `Cancelada=5`
- Entidade `OrdemServico` usa o enum (substituindo `string Status`)
- DTOs refletem o enum
- Migration criada

**Tasks:**
- [x] T-006.1 — Criar `OrdemServicoStatus.cs` em `OficinaMotos.Domain/Enums/`
- [x] T-006.2 — Atualizar propriedade `Status` em `OrdemServico.cs`
- [x] T-006.3 — Configurar `HasConversion<string>()` no DbContext
- [x] T-006.4 — Criar migration `AddOrdemServicoStatusEnum`
- [x] T-006.5 — Atualizar DTOs de OrdemServico

---

### US-007 — Adicionar VeiculoId à entidade OrdemServico

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 1

**Critério de aceite:**
- `OrdemServico` possui `Guid VeiculoId` (FK para `cad_veiculos`)
- `CreateOrdemServicoDto` exige `VeiculoId`
- Migration criada e reversível

**Tasks:**
- [x] T-007.1 — Adicionar `Guid VeiculoId` e `Veiculo? Veiculo` em `OrdemServico.cs`
- [x] T-007.2 — Configurar FK no `OnModelCreating`
- [x] T-007.3 — Criar migration `AddVeiculoIdToOrdemServico`
- [x] T-007.4 — Atualizar `CreateOrdemServicoDto` com `[Required] Guid VeiculoId`

---

# EPIC-02 — Ordens de Serviço

> Core do negócio. Backend 75%. Frontend 20% — sem formulário de criação nem detalhe real.

## FEAT-02.1 — Listagem de OS

### US-008 — Renomear OsDetalhe → OsLista e corrigir rota

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 2

**Critério de aceite:**
- Componente nomeado `OsListaComponent`
- Rota `/ordens` exibe a lista com paginação
- Botão "Nova OS" → `/ordens/novo`

**Tasks:**
- [x] T-008.1 — Renomear pasta `os-detalhe` → `os-lista` e classe para `OsListaComponent`
- [x] T-008.2 — Atualizar `app.routes.ts`
- [x] T-008.3 — Adicionar coluna de ações com link para `/ordens/:id`
- [x] T-008.4 — Adicionar botão "Nova OS" no header

---

## FEAT-02.2 — Cadastro de OS

### US-009 — Criar formulário de nova Ordem de Serviço

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 2 | **Depende:** US-007, US-008

**Critério de aceite:**
- Rota `/ordens/novo` exibe formulário de criação
- Campos obrigatórios: cliente (autocomplete), veículo do cliente, descrição, mecânico
- Redirect para `/ordens/:id` após criação

**Tasks:**
- [x] T-009.1 — Criar `OsCadastroComponent`
- [x] T-009.2 — Registrar rota `/ordens/novo` antes de `/ordens/:id`
- [x] T-009.3 — Autocomplete de clientes via `ClientesService.search(term)`
- [x] T-009.4 — Dropdown dinâmico de veículos filtrado pelo cliente
- [x] T-009.5 — Dropdown de mecânicos via `MecanicosService.getAll()`
- [x] T-009.6 — Integrar `OrdensService.create(dto)`

---

## FEAT-02.3 — Detalhe de OS

### US-010 — Criar página de detalhe real da OS

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 2 | **Depende:** US-006, US-009

**Critério de aceite:**
- Rota `/ordens/:id` exibe detalhe completo
- Seções: dados gerais, status atual, itens, observações, pagamentos
- Botão de alterar status com transições válidas

**Tasks:**
- [x] T-010.1 — Criar `OsDetalheComponent`
- [x] T-010.2 — Registrar rota `/ordens/:id`
- [x] T-010.3 — Card "Dados Gerais" com cliente e veículo
- [x] T-010.4 — Seção "Itens da OS"
- [x] T-010.5 — Controle de status (dropdown de transição)
- [x] T-010.6 — Seção "Observações"
- [x] T-010.7 — Seção "Pagamentos"

---

## FEAT-02.4 — Gestão de Itens da OS

### US-011 — Adicionar/remover peças e serviços na OS

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 2 | **Depende:** US-010

**Critério de aceite:**
- Modal "Adicionar Peça": busca no estoque, quantidade, valor unitário
- Modal "Adicionar Serviço": descrição livre, valor de mão de obra
- Total da OS recalculado após cada alteração

**Tasks:**
- [x] T-011.1 — Criar `OsItemPecaModalComponent` com autocomplete de estoque
- [x] T-011.2 — Criar `OsItemServicoModalComponent`
- [x] T-011.3 — Integrar `POST /api/v1/OrdemServicoItens`
- [x] T-011.4 — Integrar `DELETE /api/v1/OrdemServicoItens/{itemId}`
- [x] T-011.5 — Calcular e exibir totais sem reload completo

---

## FEAT-02.5 — Pagamento de OS

### US-012 — Registrar pagamento de Ordem de Serviço

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 2 | **Depende:** US-010

**Critério de aceite:**
- Modal com: valor pago, forma de pagamento, data, observação
- OS atualizada para `Concluida` após pagamento integral
- Lançamento automático em `ContasReceber`

**Tasks:**
- [x] T-012.1 — Criar `OsPagamentoModalComponent`
- [x] T-012.2 — Integrar `POST /api/v1/OrdemServicoPagamentos`
- [x] T-012.3 — Backend: `OrdemServicoService.RegistrarPagamentoAsync` atualiza status
- [x] T-012.4 — Backend: gerar lançamento em `ContasReceber`

---

# EPIC-03 — Cadastros Pendentes

> Veículos, Mecânicos, Fornecedores e Estoque têm apenas listagem no frontend. Backend ~85%.

### US-013 — Criar formulário de cadastro de veículo

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 3 | **Depende:** US-001

**Critério de aceite:**
- Rota `/motos/novo` exibe formulário
- Campos: placa (validação Mercosul), marca, modelo, ano, cor, chassis, KM, proprietário
- Vínculo obrigatório com cliente existente

**Tasks:**
- [x] T-013.1 — Criar `VeiculoCadastroComponent`
- [x] T-013.2 — Registrar rota `/motos/novo`
- [x] T-013.3 — Validator de placa em `shared/validators/`
- [x] T-013.4 — Autocomplete de marcas e modelos em cascata
- [x] T-013.5 — Autocomplete de cliente proprietário

---

### US-014 — Adicionar campo `proximo_km_revisao` ao veículo

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 3 | **Depende:** US-013

**Tasks:**
- [x] T-014.1 — Adicionar `int? ProximoKmRevisao` em `Veiculo.cs`
- [x] T-014.2 — Criar migration `AddProximoKmRevisaoToVeiculo`
- [x] T-014.3 — Incluir campo no formulário

---

### US-015 — Criar formulário de cadastro de mecânico

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 3 | **Depende:** US-001

**Tasks:**
- [x] T-015.1 — Criar `MecanicoCadastroComponent`
- [x] T-015.2 — Registrar rota `/mecanicos/novo`
- [x] T-015.3 — Validator de CPF único
- [x] T-015.4 — Multi-select de especialidades

---

### US-016 — Registrar rota `/mecanicos/:id`

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 3 | **Depende:** US-001

**Tasks:**
- [x] T-016.1 — Adicionar `{ path: 'mecanicos/:id', component: MecanicoDetalheComponent }` em `app.routes.ts`
- [x] T-016.2 — Adicionar coluna de link em `MecanicoListaComponent`

---

### US-017 — Criar formulário de cadastro de fornecedor

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 3 | **Depende:** US-001

**Tasks:**
- [x] T-017.1 — Criar `FornecedorCadastroComponent`
- [x] T-017.2 — Registrar rota `/fornecedores/novo`
- [x] T-017.3 — Validator de CNPJ e integração `CepService`
- [x] T-017.4 — Dropdown de segmentos

---

### US-018 — Criar formulário de cadastro de peça no estoque

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 3 | **Depende:** US-001

**Tasks:**
- [x] T-018.1 — Criar `EstoquePecaCadastroComponent`
- [x] T-018.2 — Registrar rota `/estoque/novo`
- [x] T-018.3 — Dropdowns de fabricante, categoria, fornecedor
- [x] T-018.4 — Badge de estoque crítico na lista quando `qtd < qtd_minima`

---

### US-019 — Registrar movimentações de entrada e saída de estoque

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 3 | **Depende:** US-018

**Tasks:**
- [x] T-019.1 — Criar `EstoqueEntradaModalComponent`
- [x] T-019.2 — Criar `EstoqueSaidaModalComponent`
- [x] T-019.3 — Integrar `POST /api/v1/EstoqueMovimentacoes`
- [x] T-019.4 — Criar `EstoquePecaDetalheComponent` com histórico
- [x] T-019.5 — Registrar rota `/estoque/:id`

---

# EPIC-04 — Financeiro

> Backend 80% completo. Frontend 20% — apenas dashboard com dados mockados.

### US-020 — Listar contas a pagar

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 4 | **Depende:** US-001

**Tasks:**
- [x] T-020.1 — Criar `ContasPagarListaComponent`
- [x] T-020.2 — Registrar rota `/financeiro/contas-pagar`
- [x] T-020.3 — Filtros por status e período
- [x] T-020.4 — Destaque visual para contas vencidas

---

### US-021 — Criar e editar conta a pagar

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 4 | **Depende:** US-020

**Tasks:**
- [x] T-021.1 — Criar `ContasPagarFormComponent`
- [x] T-021.2 — Registrar rotas de criação e edição
- [x] T-021.3 — Integrar endpoints `ContasPagar`

---

### US-022 — Listar contas a receber

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 4 | **Depende:** US-001

**Tasks:**
- [x] T-022.1 — Criar `ContasReceberListaComponent`
- [x] T-022.2 — Registrar rota `/financeiro/contas-receber`
- [x] T-022.3 — Coluna "OS Origem" com link para `/ordens/:id`

---

### US-023 — Criar e editar conta a receber manual

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 4 | **Depende:** US-022

**Tasks:**
- [x] T-023.1 — Criar `ContasReceberFormComponent`
- [x] T-023.2 — Registrar rotas de criação e edição

---

### US-024 — Registrar baixa de conta

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 4 | **Depende:** US-020, US-022

**Critério de aceite:**
- Modal com: data pagamento, valor pago, forma de pagamento
- Suporte a pagamento parcial (saldo residual)

**Tasks:**
- [x] T-024.1 — Criar `BaixaPagamentoModalComponent`
- [x] T-024.2 — Integrar `POST /api/v1/ContasPagarPagamentos`
- [x] T-024.3 — Integrar `POST /api/v1/ContasReceberPagamentos`

---

# EPIC-05 — Testes e Qualidade

> Backend: 0 projetos de teste. Frontend: 2 specs triviais (~1%).

### US-025 — Criar projeto xUnit OficinaMotos.Tests

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 5

**Tasks:**
- [x] T-025.1 — `dotnet new xunit -n OficinaMotos.Tests` em `src/`
- [x] T-025.2 — Adicionar ao `OficinaMotos.slnx`
- [x] T-025.3 — Instalar: Moq, FluentAssertions, InMemory, Mvc.Testing
- [x] T-025.4 — Criar `Helpers/TestDbContextFactory.cs`

---

### US-026 — Testes unitários de AuthService

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 5 | **Depende:** US-025

**Tasks:**
- [x] T-026.1 — `Login_ValidCredentials_ReturnsJwtToken`
- [x] T-026.2 — `Login_InvalidPassword_ReturnsNull`
- [x] T-026.3 — `Login_BlockedAccount_ThrowsException`
- [x] T-026.4 — `GenerateToken_ContainsExpectedClaims`

---

### US-027 — Testes unitários de ClienteService

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 5 | **Depende:** US-025, US-005

**Tasks:**
- [x] T-027.1 — `Create_PF_WithValidCpf_Succeeds`
- [x] T-027.2 — `Create_DuplicateCpf_ThrowsDomainException`
- [x] T-027.3 — `Delete_SetsIsDeletedTrue_NotPhysicalDelete`
- [x] T-027.4 — `GetById_DeletedClient_ReturnsNull`

---

### US-028 — Testes unitários de OrdemServicoService

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 5 | **Depende:** US-025, US-006, US-007

**Tasks:**
- [x] T-028.1 — `Create_WithoutVeiculoId_ThrowsValidationException`
- [x] T-028.2 — `ChangeStatus_ValidTransition_Succeeds`
- [x] T-028.3 — `ChangeStatus_InvalidTransition_ThrowsException`
- [x] T-028.4 — `CalculateTotal_WithPecasAndServicos_IsCorrect`

---

### US-029 — Testes de integração para controllers críticos

**Prioridade:** 🟢 Could | **Estimativa:** L | **Sprint:** 5 | **Depende:** US-025, US-001

**Tasks:**
- [x] T-029.1 — Criar `OficinaMotosWebApplicationFactory`
- [x] T-029.2 — `AuthControllerIntegrationTests`: login válido, login inválido
- [x] T-029.3 — `ClienteControllerIntegrationTests`: 401 sem token, CRUD autenticado

---

### US-030 — Specs para services Angular críticos

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 5

**Tasks:**
- [x] T-030.1 — `auth.service.spec.ts`: login(), logout(), isAuthenticated(), signal
- [x] T-030.2 — `clientes.service.spec.ts`: CRUD completo
- [x] T-030.3 — `ordens.service.spec.ts`: getAll(), create(), changeStatus()

---

### US-031 — Specs para guards e interceptors Angular

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 5 | **Depende:** US-030

**Tasks:**
- [x] T-031.1 — `auth.guard.spec.ts`: usuário não autenticado é redirecionado
- [x] T-031.2 — `auth.interceptor.spec.ts`: token injetado no header correto
- [x] T-031.3 — `error.interceptor.spec.ts`: 401 chama logout()

---

# EPIC-06 — Dashboard Real e Funcionalidades Avançadas

### US-032 — Criar endpoint agregador de KPIs

**Prioridade:** 🟢 Could | **Estimativa:** M | **Sprint:** 6 | **Depende:** US-001, US-006

**Tasks:**
- [x] T-032.1 — Criar `DashboardController` com `[Authorize]`
- [x] T-032.2 — Criar `DashboardService.GetKpisAsync(periodo)`
- [x] T-032.3 — Query OS abertas e do dia
- [x] T-032.4 — Query faturamento mensal
- [x] T-032.5 — Query peças com `qtd_atual < qtd_minima`

---

### US-033 — Substituir dados mockados do dashboard por dados reais

**Prioridade:** 🟢 Could | **Estimativa:** M | **Sprint:** 6 | **Depende:** US-032

**Tasks:**
- [x] T-033.1 — `DashboardPrincipalComponent` consome `GET /api/v1/Dashboard/kpis`
- [x] T-033.2 — Gráfico de OS por status
- [x] T-033.3 — Gráfico de faturamento mensal (6 meses)
- [x] T-033.4 — Skeleton loading nos cards de KPI

---

### US-034 — Alerta de estoque mínimo no dashboard

**Prioridade:** 🟢 Could | **Estimativa:** S | **Sprint:** 6 | **Depende:** US-032

**Tasks:**
- [x] T-034.1 — Incluir `pecasCriticas` no response de `/Dashboard/kpis`
- [x] T-034.2 — Card "Alertas de Estoque" com link para `/estoque/:id`

---

### US-035 — Gerar relatório PDF de Ordem de Serviço

**Prioridade:** 🟢 Could | **Estimativa:** L | **Sprint:** 6 | **Depende:** US-010

**Tasks:**
- [x] T-035.1 — Instalar `QuestPDF` no projeto API
- [x] T-035.2 — Criar `PdfService.GerarOrdemServicoPdf(Guid id)`
- [x] T-035.3 — Endpoint `GET /api/v1/OrdemServicos/{id}/pdf`
- [x] T-035.4 — Botão "Imprimir OS" no `OsDetalheComponent`

---

### US-036 — Interface de gerenciamento de usuários e perfis

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 6 | **Depende:** US-001, US-004

**Tasks:**
- [x] T-036.1 — Criar `UsuarioListaComponent` e `UsuarioFormComponent`
- [x] T-036.2 — Criar `PerfilListaComponent`
- [x] T-036.3 — Registrar rotas `/seguranca/usuarios` e `/seguranca/perfis`
- [x] T-036.4 — `RoleGuard` restringindo acesso a role `Admin`

---

# EPIC-07 — Evolução v2: Angular Material, Pessoas/Prestadores e Observabilidade ✅

> Concluído entre 2026-11-17 e 2026-11-28.

### US-037-HIST (Concluída) — Migração Frontend PrimeNG → Angular Material 21 ✅
- [x] Remoção total de PrimeNG e adoção de `@angular/material` + `@angular/cdk` 21.2.14
- [x] Criação e adoção dos componentes compartilhados `<app-datatable>` e `<app-confirm-modal>`
- [x] Lazy loading (`loadComponent`) em todas as rotas protegidas

### US-038-HIST (Concluída) — Migração Schema v2 (`oficina_db`: Pessoas e Prestadores) ✅
- [x] Schema MySQL 8 v2 com 60 tabelas (`oficina-motos-docs/database/oficina_db_new_mysql8.sql`)
- [x] Novos módulos `Pessoas` (7 controllers) e `Prestadores` (6 controllers)
- [x] Redirecionamento de rotas `/mecanicos*` → `/prestadores*` no frontend

### US-039-HIST (Concluída) — Observabilidade Completa da API (OBS-01 a OBS-06) ✅
- [x] Health Checks (`/health`, `/health/live`, `/health/ready` + `OficinaContext` MySQL)
- [x] Scraping Prometheus (`/metrics`) compatível com `FallbackPolicy`
- [x] Correlação Logs ↔ Traces (`ActivityEnricher` + `TraceId`/`SpanId` no Serilog)
- [x] Métricas de Runtime (.NET CLR/GC) e Negócio (`OficinaMotos.Business`)
- [x] Atualização OpenTelemetry para `1.16.0` (0 avisos `NU1902`)
- [x] Integração OTLP ponta a ponta com stack Docker `monitoring` (`C:\Projetos\Monitoring`)

---

# EPIC-08 — Estabilização Pós-v2, Hardening de Produção e CI/CD 🔴 (PRIORIDADE ATUAL)

> Bloqueadores reais identificados na auditoria de 2026-11-28 para liberação segura em produção.

### US-037 — Restaurar suíte de testes Backend (`OficinaMotos.Tests`) e specs no Frontend ✅

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 7 | **Status:** ✅ Concluída em 2026-11-28

**Critério de aceite:**
- `dotnet test oficina-motos-api/src/OficinaMotos.Tests/OficinaMotos.Tests.csproj` compila e passa 100% (`61/61` testes)
- `ng test --watch=false` passa 100% (`55/55` suítes, `280/280` testes)

**Tasks:**
- [x] T-037.1 — Atualizar entidades/DTOs v2 (`Pessoa`, `Prestador`, `Veiculo`, `EstoquePeca`, `BaseEntity`) nas 9 suítes afetadas de `OficinaMotos.Tests`
- [x] T-037.2 — Corrigir referência de `PessoaRepository` (`PessoaRepo`) em `PessoaServiceTests.cs` e contratos de `DashboardServiceTests` / `SoftDeleteAndOrdemServicoContractTests`
- [x] T-037.3 — Alinhar `clientes.service.spec.ts` (contrato normalizado v2) e `mecanico-detalhe.spec.ts` (redirect `/mecanicos/:id` → `prestadores/:id`)

---

### US-038 — Hardening de Segurança para Produção (OWASP A02 / A05) ✅

**Prioridade:** 🔴 Must | **Estimativa:** S | **Sprint:** 7 | **Status:** ✅ Concluída em 2026-11-29

**Critério de aceite:**
- `appsettings.json` sem chave JWT real e sem senha de banco versionadas (usar `dotnet user-secrets` / env vars)
- `Program.cs` valida `Issuer` e `Audience` via configuração e ativa `RequireHttpsMetadata = !IsDevelopment() && !IsEnvironment("Testing")`
- Origens CORS lidas de `appsettings.json` (`Cors:AllowedOrigins[]`)
- `OpenTelemetry:PrometheusRequireAuth` configurado como `true` em `appsettings.json` (produção) e `false` em `appsettings.Development.json`

**Tasks:**
- [x] T-038.1 — Remover `Jwt:Key` e senha `root` de `appsettings.json` (manter placeholders vazios + valores locais em `appsettings.Development.json`)
- [x] T-038.2 — Configurar `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime` e `RequireHttpsMetadata` por ambiente em `Program.cs` + emissão de `iss`/`aud` em `AuthService.GenerateToken`
- [x] T-038.3 — Ler `Cors:AllowedOrigins` de `IConfiguration` em `Program.cs`

---

### US-039 — Pipeline CI/CD e Containerização (GitHub Actions + Docker) ✅

**Prioridade:** 🔴 Must | **Estimativa:** M | **Sprint:** 7 | **Status:** ✅ Concluída em 2026-11-29

**Critério de aceite:**
- Workflow `.github/workflows/ci.yml` executa `dotnet build`, `dotnet test`, `npm run lint`, `npx ng test --watch=false` e `npm run build` em cada push/PR
- `Dockerfile` multi-stage para API (.NET 8) e Frontend (Nginx + Angular) + `docker-compose.yml` validado (`docker compose config`)

**Tasks:**
- [x] T-039.1 — Criar `.github/workflows/ci.yml` para validação automática de API e Frontend
- [x] T-039.2 — Criar `Dockerfile` e `.dockerignore` para `oficina-motos-api` e `oficina-motos-web` (com `nginx.conf` e proxy `/api/`)
- [x] T-039.3 — Criar `docker-compose.yml` e `.env.example` integrando API, Web, MySQL 8 e configuração OTLP opcional

---

### US-040 — Limpeza de Legado Pós-Migração v2 e Observabilidade ✅

**Prioridade:** 🟡 Should | **Estimativa:** S | **Sprint:** 7 | **Status:** ✅ Concluída em 2026-11-29

**Tasks:**
- [x] T-040.1 — Remover as 10 diretivas `<Compile Remove="Controllers\..." />` obsoletas de `OficinaMotos.API.csproj`
- [x] T-040.2 — Remover pacotes NuGet não usados `Serilog.Sinks.Elasticsearch` e `Serilog.Sinks.Seq` de `OficinaMotos.API.csproj`
- [x] T-040.3 — Remover pasta legada `oficina-motos-web/src/app/features/mecanicos/` após validar que não há referências restantes

---

# EPIC-09 — Refatoração Arquitetural, Tipagem e Evolução Pós-v1.0 🟡

### US-041 — Eliminar uso de `any` em `core/services/*.ts` do Frontend ✅

**Prioridade:** 🟡 Should | **Estimativa:** M | **Sprint:** 8 | **Status:** ✅ Concluída em 2026-11-29

**Tasks:**
- [x] T-041.1 — Substituir todas as ocorrências de `any` em `oficina-motos-web/src/app/core/services/*.ts` por `ApiQueryParams`, interfaces de `core/models/` e tipos explícitos
- [x] T-041.2 — Habilitar regra ESLint `@typescript-eslint/no-explicit-any: "error"` em `eslint.config.js` para `src/app/core/services/**/*.ts` (0 erros)

---

### US-042 — Isolamento de Bounded Context no Financeiro (DA-002) e `ITokenService` (ADR-003) ✅

**Prioridade:** 🟡 Should | **Estimativa:** L | **Sprint:** 8 | **Status:** ✅ Concluída em 2026-11-29

**Tasks:**
- [x] T-042.1 — Remover navigation properties cross-BC (`OrdemServico`, `Cliente`, `Fornecedor`) de `Financeiro.cs` (e reversas `OrdemServico.ContasReceber`, `Fornecedor.ContasAPagar`), mantendo apenas IDs externos
- [x] T-042.2 — Extrair geração e hash de tokens JWT para `ITokenService` / `TokenService` na camada `Application` e registrar em `DependencyInjection.cs`

---

### US-043 — RBAC Granular, `HttpOnly` Cookie e Evolução Funcional ✅

**Prioridade:** 🟢 Could | **Estimativa:** L | **Sprint:** 8+ | **Status:** ✅ Concluída em 2026-11-29

**Tasks:**
- [x] T-043.1 — Expandir RBAC granular para todos os 59 controllers de negócio via `RbacAuthorizationConvention` (escrita/exclusão por perfil)
- [x] T-043.2 — Implementar suporte a `HttpOnly` cookie (`oficina_access_token`) no login/refresh/logout, `JwtBearerEvents.OnMessageReceived`, CORS `AllowCredentials()` e `withCredentials: true` no `authInterceptor` (`DA-005`)
- [x] T-043.3 — Implementar exportação CSV/Excel (`GET /api/v1/OrdemServicos/exportar-csv`), agenda de OS (`GET /api/v1/OrdemServicos/agenda`), abstração `INotificationService` e métodos em `OrdensService` / `api-paths.ts`

---

# Resumo Executivo do Backlog

| Epic | Stories | Status |
|------|---------|--------|
| EPIC-01 — Segurança e RBAC | 7 (US-001..007) | ✅ Concluído |
| EPIC-02 — Ordens de Serviço | 5 (US-008..012) | ✅ Concluído |
| EPIC-03 — Cadastros Pendentes | 7 (US-013..019) | ✅ Concluído |
| EPIC-04 — Financeiro | 5 (US-020..024) | ✅ Concluído |
| EPIC-05 — Testes e Qualidade | 7 (US-025..031) | ✅ Concluído *(regressão v2 em US-037)* |
| EPIC-06 — Dashboard e Avançados | 5 (US-032..036) | ✅ Concluído |
| EPIC-07 — Evolução v2 (Material, Pessoas/Prestadores, Observabilidade) | 3 | ✅ Concluído |
| **EPIC-08 — Estabilização Pós-v2, Hardening e CI/CD** | **4 (US-037..040)** | ✅ **Concluído (4/4)** |
| **EPIC-09 — Refatoração Arquitetural e Evolução** | **3 (US-041..043)** | ✅ **Concluído (3/3)** |
| **Total** | **46** | **46 Concluídas · 0 Abertas (100%)** |
