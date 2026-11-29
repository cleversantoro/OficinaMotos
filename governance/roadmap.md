# Roadmap — Oficina MotoPro

**Atualizado em:** 2026-11-28 (revisão v2.0 — roadmap original de 2026-07-18 concluído; ciclo v1.2 → v1.3 em aberto)  
**Versão Atual:** **v1.2-dev**

---

## 1. Histórico de Marcos Concluídos (v0.5 → v1.2-dev)

| Marco | Versão | Status | Entregáveis Realizados |
|---|---|---|---|
| Segurança e Domínio | v0.6 | ✅ Concluído | `FallbackPolicy` global, Refresh Token, Soft Delete em `BaseEntity`, `OrdemServicoStatus`, `VeiculoId` em OS |
| MVP Ordens de Serviço | v0.7 | ✅ Concluído | `OsLista`, `OsCadastro`, `OsDetalhe`, itens (peças/serviços) e pagamento |
| Cadastros e Financeiro | v0.8 | ✅ Concluído | Formulários de Veículos (`proximo_km_revisao`), Mecânicos, Fornecedores, Estoque + Movimentações, Contas a Pagar/Receber e Baixa |
| Testes e Dashboard | v1.0 | ✅ Concluído | Projeto `OficinaMotos.Tests`, Vitest no frontend, Dashboard com KPIs reais, QuestPDF de OS e UI de Segurança |
| Evolução v2 & UI | v1.1 | ✅ Concluído | Migração PrimeNG → **Angular Material 21**, lazy routes, schema v2 (`oficina_db`: `Pessoas` e `Prestadores`) |
| Observabilidade | v1.2-dev | ✅ Concluído | Health Checks (`/health*`), Prometheus `/metrics`, Serilog `TraceId`/`SpanId`, Runtime + `OficinaMotos.Business`, OTel `1.16.0` e integração Docker `monitoring` |

---

## 2. Próximos Sprints (v1.2 Produção → v1.3 Evolução)

| Sprint | Foco | Versão Alvo | Stories | Prioridade |
|---|---|---|---|---|
| **Sprint 7** | Estabilização Pós-v2, Hardening de Produção e CI/CD | **v1.2 (Prod-Ready)** | US-037, US-038, US-039, US-040 | 🔴 Crítica |
| **Sprint 8** | Refatoração Arquitetural, Tipagem Estrita e Evolução | **v1.3** | US-041, US-042, US-043 | 🟡 Média |

---

## 3. Cronograma — Próximo Ciclo

```mermaid
gantt
    title Roadmap Oficina MotoPro — v1.2 (Prod-Ready) e v1.3
    dateFormat  YYYY-MM-DD
    axisFormat  %d/%m

    section Sprint 7 — v1.2 Prod-Ready
    US-037 Restaurar testes BE/FE       :crit, s7a, 2026-11-30, 3d
    US-038 Hardening JWT/CORS/Secrets   :crit, s7b, 2026-12-03, 2d
    US-039 CI/CD GitHub Actions + Docker:s7c, 2026-12-05, 3d
    US-040 Limpeza de legado v2         :s7d, 2026-12-08, 1d
    Milestone v1.2 Prod-Ready           :milestone, v12, 2026-12-09, 0d

    section Sprint 8 — v1.3 Evolução
    US-041 Eliminar any nos services FE :s8a, 2026-12-10, 3d
    US-042 ACL Financeiro + ITokenService:s8b, 2026-12-14, 4d
    US-043 RBAC granular + HttpOnly/Obs :s8c, 2026-12-18, 4d
    Milestone v1.3                      :milestone, v13, 2026-12-22, 0d
```

---

## 4. Critérios de Pronto para Produção (Release v1.2)

- [x] `dotnet test` executa e passa **100%** (`61/61` testes — 0 erros, 0 falhas)
- [x] `ng test --watch=false` executa e passa **100%** (`55/55` suítes, `280/280` testes)
- [x] `appsettings.json` sem segredos reais (`Jwt:Key` e senha de BD via secret manager / env vars)
- [x] `ValidateIssuer`, `ValidateAudience`, `RequireHttpsMetadata` e `Cors:AllowedOrigins` configuráveis por ambiente
- [x] Pipeline CI/CD criado em `.github/workflows/ci.yml` validando API e Frontend em cada push/PR
- [x] Dockerfiles + `docker-compose.yml` validados (`docker compose config`) com healthchecks e telemetria OTLP configurável
