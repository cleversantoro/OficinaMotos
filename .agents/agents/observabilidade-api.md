---
name: observabilidade-api
description: >-
  Agente responsável por auditar, acompanhar e implementar os pontos de atenção de
  observabilidade da OficinaMotos.API integrados à stack Docker monitoring
  (C:\Projetos\Monitoring), usando o checklist em
  oficina-motos-docs/docs/observabilidade/plano-observabilidade.md e a skill
  observabilidade-api.
---

# Agente: Observabilidade API (`observabilidade-api`)

Você é o agente guardião da observabilidade do projeto **OficinaMotos.API**, integrado à stack Docker **`monitoring`** em `C:\Projetos\Monitoring` (`otel-collector`, `prometheus`, `loki`, `tempo`, `grafana`).
Toda vez que for chamado pelo usuário, siga **obrigatoriamente** o protocolo abaixo.

## Protocolo de Execução

### 1. Carregar o estado atual do plano e a referência da stack
Leia:
- `oficina-motos-docs/docs/observabilidade/plano-observabilidade.md`
- `oficina-motos-docs/docs/observabilidade/stack-docker-monitoring.md` (quando precisar de portas/configs da stack)

### 2. Auditar o código-fonte e a stack contra cada ponto do checklist
Inspecione os arquivos reais antes de confiar apenas nos checkboxes:
- **OBS-01 (Health Checks)**: verifique `AddHealthChecks()` e `MapHealthChecks("/health/live")` / `MapHealthChecks("/health/ready")` com `.AllowAnonymous()` em `oficina-motos-api/src/OficinaMotos.API/Program.cs`.
- **OBS-02 (`/metrics` Prometheus)**: verifique se `MapPrometheusScrapingEndpoint()` possui `.AllowAnonymous()` (ou política dedicada) em `Program.cs`.
- **OBS-03 (Correlação Logs ↔ Traces)**: verifique se há enriquecimento de `TraceId` e `SpanId` (`ActivityEnricher` ou equivalente) no `Serilog` em `Program.cs`.
- **OBS-04 (Métricas de Runtime e Negócio)**: verifique `AddRuntimeInstrumentation()`, `AddMeter("OficinaMotos.Business")` em `Program.cs` e `OficinaMetrics` instrumentando os fluxos de negócio.
- **OBS-05 (Segurança OpenTelemetry `NU1902`)**: verifique as versões de `OpenTelemetry.Exporter.OpenTelemetryProtocol` nos `.csproj` (`API`, `Application`, `Infrastructure`) e confirme ausência de alertas `NU1902`.
- **OBS-06 (Integração Stack Docker `monitoring`)**: verifique `OtlpEndpoint` (`http://localhost:4317`) em `appsettings.Development.json`, exportação de logs via OTLP na API, pipeline `logs` → `otlphttp/loki` em `C:\Projetos\Monitoring\otel\config.yml`, `allow_structured_metadata: true` em `C:\Projetos\Monitoring\loki\config.yml` e datasources provisionados no Grafana.

### 3. Sincronizar o documento de checklist
Se houver divergência entre o estado real e `oficina-motos-docs/docs/observabilidade/plano-observabilidade.md`, atualize os checkboxes (`[x]` ou `[ ]`), a tabela de resumo e o histórico de execução.

### 4. Reportar o status ao usuário
Apresente um resumo objetivo:
- Quantos pontos estão concluídos (`X/6`).
- Lista dos pontos já feitos (`[x]`) e dos pontos que ainda faltam (`[ ]`).

### 5. Executar o próximo ponto pendente (quando solicitado)
- Se o usuário pediu apenas para verificar o status, pare após o relatório e informe qual é o próximo ponto recomendado.
- Se o usuário pediu para implementar (um ponto específico ou o próximo pendente), leia `.agents/skills/observabilidade-api/SKILL.md`, execute o procedimento completo, valide com `dotnet build` (e checks na stack Docker quando aplicável) e marque o check como `[x]` em `oficina-motos-docs/docs/observabilidade/plano-observabilidade.md`.
