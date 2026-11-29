# Inventário de Módulos — Oficina MotoPro

**Atualizado em:** 2026-11-28 (revisão v2.0 — pós-migração Schema v2, Angular Material e Observabilidade)  
**Fonte:** Varredura direta de `oficina-motos-api/`, `oficina-motos-web/` e `oficina-motos-docs/database/oficina_db_new_mysql8.sql`

---

## Resumo Quantitativo do Workspace

| Artefato | Quantidade Atual | Observação |
|---|:-:|---|
| Controllers API (.NET 8) | **59** | Distribuídos em 12 pastas; 100% cobertos por `FallbackPolicy` |
| Services Application | **60** | Inclui `PdfService` (QuestPDF) e `DashboardService` |
| Repositórios Infrastructure | **60** | `IRepository<T>` + especializados com soft delete |
| Entidades Domain / Tabelas SQL v2 | **60 / 60** | 11 arquivos de entidades alinhados a `oficina_db_new_mysql8.sql` |
| Suítes de Teste Backend (xUnit) | **15 arquivos** | ⚠️ Em adequação pós-migração v2 (erro de compilação atual) |
| Features Frontend (Angular 21) | **11 módulos** | Todas as rotas lazy-loaded com Angular Material 21 |
| Specs Frontend (Vitest 4) | **55 arquivos (280 testes)** | 54/55 suítes e 279/280 testes passando (1 falha em `clientes.service.spec.ts`) |
| Especificações Spec-Kit (`specs/`) | **29 specs** | `001-global-auth-fallbackpolicy` até `029-os-pdf-seguranca-ui` |

---

## 1. Módulo Pessoas *(Novo no Schema v2)*

| Campo | Detalhe |
|---|---|
| **Descrição** | Núcleo cadastral unificado para PF/PJ, documentos, endereços, contatos e anexos compartilhados entre Clientes, Fornecedores e Prestadores |
| **Backend** | 7 controllers (`Controllers/Pessoas/`), services e repositórios correspondentes |
| **Frontend** | Integrado diretamente aos formulários e detalhes de Clientes, Fornecedores e Prestadores |
| **Testes** | `PessoaServiceTests.cs` (requer ajuste de compilação pós-v2) |

---

## 2. Módulo Clientes

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo (com 1 spec falhando)** — Backend 95%, Frontend 95% |
| **Backend** | 5 controllers (`Controllers/Cliente/`), services e repositórios (subentidades comuns migradas para `Pessoas`) |
| **Frontend** | 4 páginas em `features/clientes/`: `ClienteLista`, `ClienteCadastro`, `ClienteDetalhe`, `ClienteEditar` |
| **Testes** | `ClienteServiceTests.cs`, `ClienteControllerIntegrationTests.cs`, `clientes.service.spec.ts` (1 falha de contrato v2) |

---

## 3. Módulo Veículos (Motos)

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo** — Backend 95%, Frontend 90% |
| **Backend** | 3 controllers (`VeiculosController`, `VeiculoMarcasController`, `VeiculoModelosController`), incluindo `ProximoKmRevisao` |
| **Frontend** | 3 páginas em `features/motos/`: `VeiculoLista`, `VeiculoCadastroComponent`, `VeiculoDetalhe` (`/motos`, `/motos/novo`, `/motos/:id`) |

---

## 4. Módulo Prestadores & Mecânicos *(Consolidado no Schema v2)*

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo (legado `mecanicos/` a remover)** — Backend 95%, Frontend 90% |
| **Backend** | 6 controllers em `Controllers/Prestador/` + 1 controller em `Controllers/Mecanico/` |
| **Frontend** | 3 páginas em `features/prestadores/`: `PrestadorListaComponent`, `PrestadorCadastroComponent`, `PrestadorDetalheComponent` (`/prestadores`, `/prestadores/novo`, `/prestadores/:id`). Rotas `/mecanicos*` redirecionam para `/prestadores*` |
| **Testes** | `PrestadorServiceTests.cs` (requer validação com build do projeto de testes) |
| **Gap** | Remover pasta legada `features/mecanicos/` quando não houver mais referências |

---

## 5. Módulo Fornecedores

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo** — Backend 95%, Frontend 90% |
| **Backend** | 7 controllers em `Controllers/Fornecedor/` (contatos, documentos e endereços migrados para `Pessoas`) |
| **Frontend** | 3 páginas em `features/fornecedores/`: `FornecedorLista`, `FornecedorCadastroComponent`, `FornecedorDetalhe` (`/fornecedores`, `/fornecedores/novo`, `/fornecedores/:id`) |

---

## 6. Módulo Ordens de Serviço (OS)

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo (testes backend a adequar para v2)** — Backend 95%, Frontend 95% |
| **Backend** | 8 controllers em `Controllers/OrdemServico/`, `OrdemServicoStatus` (enum), `VeiculoId`, `PdfService` (QuestPDF — `GET /api/v1/OrdemServicos/{id}/pdf`) e métricas de negócio (`OficinaMetrics`) |
| **Frontend** | 6 artefatos em `features/ordens-servico/`: `OsLista`, `OsCadastroComponent` (`/ordens/novo`), `OsDetalheComponent` (`/ordens/:id`), modais de itens (peças/serviços) e pagamento, e botão de impressão PDF |
| **Testes** | `OrdemServicoServiceTests.cs`, `OrdemServicoItemServiceTests.cs`, `OrdemServicoPagamentoServiceTests.cs`, `PdfServiceTests.cs` (quebrados pela remoção de `MecanicoId` → `Prestador`) |

---

## 7. Módulo Estoque

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo** — Backend 95%, Frontend 90% |
| **Backend** | 8 controllers em `Controllers/Estoque/` (peças, categorias, fabricantes, localizações, movimentações, anexos, fornecedores, histórico) |
| **Frontend** | 5 artefatos em `features/estoque/`: `EstoqueLista`, `EstoquePecaCadastroComponent`, `EstoquePecaDetalheComponent`, modais de entrada/saída (`/estoque`, `/estoque/novo`, `/estoque/:id`) |

---

## 8. Módulo Financeiro

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Funcional (com débito DA-002)** — Backend 90%, Frontend 90% |
| **Backend** | 7 controllers em `Controllers/Financeiro/` (contas a pagar, contas a receber, pagamentos, lançamentos, históricos, anexos, métodos de pagamento) |
| **Frontend** | 6 páginas/componentes em `features/financeiro/`: `FinanceiroDashboard`, `ContasPagarListaComponent`, `ContasPagarFormComponent`, `ContasReceberListaComponent`, `ContasReceberFormComponent` e modal de baixa |
| **Gap** | Refatorar navegações diretas de `Financeiro.cs` para `OrdemServico`, `Cliente` e `Fornecedor` (DA-002) |

---

## 9. Módulo Segurança & Autenticação

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Funcional (hardening pendente)** — Backend 90%, Frontend 90% |
| **Backend** | `AuthController` (`login`, `refresh`, `logout`) + 5 controllers em `Controllers/Seguranca/` (`Usuarios`, `Perfis`, `Permissoes`, `Modulos`, `AuditLog`) + `FallbackPolicy` global + 16 atributos `[Authorize(Roles = "...")]` |
| **Frontend** | `LoginPage`, `UsuarioListaComponent`, `UsuarioFormComponent`, `PerfilListaComponent` + guards (`authGuard`, `roleGuard`, `ordensPermissionGuard`) + `authInterceptor` + `errorInterceptor` |
| **Gaps** | Limpar segredo dev de `appsettings.json`, ativar `ValidateIssuer/Audience`, migrar token de `localStorage` para `HttpOnly` cookie e expandir RBAC granular |

---

## 10. Módulo Dashboard

| Campo | Detalhe |
|---|---|
| **Status Geral** | **Completo** — Backend 95%, Frontend 95% |
| **Backend** | `DashboardController` (`GET /api/v1/Dashboard/kpis`) e `DashboardService` com KPIs reais, faturamento e alertas de estoque mínimo |
| **Frontend** | `DashboardPrincipal` com gráficos Chart.js e alertas de estoque crítico |
| **Testes** | `DashboardServiceTests.cs`, `DashboardControllerIntegrationTests.cs` |

---

## 11. Infraestrutura, Shared UI e Observabilidade

- **Shared Frontend (`src/app/shared/`):** `datatable` (`<app-datatable>`), `confirm-modal` (`<app-confirm-modal>`), `toast`, `loading-spinner`, `file-upload`, `cep`, `validators` (CPF, CNPJ, placa Mercosul, e-mail, telefone, CEP), `constants/masks.ts`.
- **Observabilidade API:** `ActivityEnricher`, `OficinaMetrics`, Health Checks (`/health`, `/health/live`, `/health/ready`), Prometheus `/metrics`, OTLP gRPC (`http://localhost:4317`) integrado à stack Docker `monitoring` (`C:\Projetos\Monitoring`).
- **Pendências transversais:** Pipeline CI/CD (`.github/workflows/`), containerização (Dockerfiles API/Web) e redução das 114 ocorrências de `any` em `core/services/*.ts`.
