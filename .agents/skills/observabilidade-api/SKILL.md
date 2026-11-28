---
name: observabilidade-api
description: >-
  Guia passo a passo para implementar, auditar e validar os 6 pontos de observabilidade
  da OficinaMotos.API (Health Checks, autorização do /metrics, correlação Logs-Traces,
  métricas de Runtime e negócio, atualização de segurança dos pacotes OpenTelemetry,
  e integração completa com a stack Docker monitoring em C:\Projetos\Monitoring).
  Use sempre que o usuário pedir para implementar ou verificar pontos de observabilidade na API.
---

# Skill: Implementação de Observabilidade — OficinaMotos.API

Esta skill define o procedimento exato para implementar e validar cada ponto listado em
`oficina-motos-docs/docs/observabilidade/plano-observabilidade.md`, utilizando a stack Docker
documentada em `oficina-motos-docs/docs/observabilidade/stack-docker-monitoring.md` (`C:\Projetos\Monitoring`).

## Regra Geral de Execução

1. Sempre leia `oficina-motos-docs/docs/observabilidade/plano-observabilidade.md` antes de iniciar.
2. Execute **um ponto por vez** (ou os pontos solicitados pelo usuário).
3. Após implementar, execute a **validação obrigatória** de cada ponto (`dotnet build` e verificação no código/stack).
4. Atualize o checkbox correspondente (`- [ ]` → `- [x]`), a tabela de resumo (`Pendente` → `Concluído`) e adicione uma linha na tabela **Histórico de Execução** em `oficina-motos-docs/docs/observabilidade/plano-observabilidade.md`.

---

## Procedimento por Ponto

### OBS-01 — Health Checks (Liveness & Readiness + MySQL)

1. Adicione o pacote de health check do EF Core em `OficinaMotos.API.csproj`:
   ```powershell
   dotnet add oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore --version 8.0.22
   ```
2. Em `oficina-motos-api/src/OficinaMotos.API/Program.cs`:
   - Registre os checks:
     ```csharp
     builder.Services.AddHealthChecks()
         .AddCheck("self", () => HealthCheckResult.Healthy("API online"), tags: new[] { "live" })
         .AddDbContextCheck<OficinaContext>("mysql-db", tags: new[] { "ready" });
     ```
   - Mapeie `/health`, `/health/live` (tag `"live"`) e `/health/ready` (tag `"ready"`) com `.AllowAnonymous()` e resposta JSON estruturada.
3. **Validação**:
   - Verifique `AddHealthChecks`, `MapHealthChecks("/health/live")`, `MapHealthChecks("/health/ready")` e `.AllowAnonymous()` em `Program.cs`.
   - Rode `dotnet build oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj`.

---

### OBS-02 — Autorização do Endpoint `/metrics` (Prometheus)

1. Em `oficina-motos-api/src/OficinaMotos.API/Program.cs`:
   - Atualize o bloco `if (enablePrometheus)`:
     ```csharp
     if (enablePrometheus)
     {
         app.MapPrometheusScrapingEndpoint().AllowAnonymous();
     }
     ```
2. **Validação**:
   - Confirme `.AllowAnonymous()` (ou política dedicada) em `MapPrometheusScrapingEndpoint()`.
   - Rode `dotnet build oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj`.

---

### OBS-03 — Correlação Logs ↔ Traces (`TraceId` e `SpanId` no Serilog)

1. Crie `oficina-motos-api/src/OficinaMotos.API/Observability/ActivityEnricher.cs`:
   ```csharp
   using Serilog.Core;
   using Serilog.Events;
   using System.Diagnostics;

   namespace OficinaMotos.API.Observability;

   public sealed class ActivityEnricher : ILogEventEnricher
   {
       public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
       {
           var activity = Activity.Current;
           if (activity is null) return;

           logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TraceId", activity.TraceId.ToString()));
           logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SpanId", activity.SpanId.ToString()));
       }
   }
   ```
2. Em `Program.cs`:
   - Adicione `.Enrich.With<ActivityEnricher>()` na configuração do `Log.Logger`.
   - Em `app.UseSerilogRequestLogging(options => ...)`, enriqueça o `DiagnosticContext` com `TraceId` e `SpanId`.
3. **Validação**:
   - Confirme `ActivityEnricher` registrado no `LoggerConfiguration`.
   - Rode `dotnet build oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj`.

---

### OBS-04 — Métricas de Runtime (.NET) e Métricas de Negócio

1. Instale `OpenTelemetry.Instrumentation.Runtime` em `OficinaMotos.API.csproj`:
   ```powershell
   dotnet add oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj package OpenTelemetry.Instrumentation.Runtime
   ```
2. Crie `oficina-motos-api/src/OficinaMotos.Application/Observability/OficinaMetrics.cs` com `Meter("OficinaMotos.Business")` e contadores:
   - `oficina_os_criadas_total` (`Counter<long>`)
   - `oficina_os_concluidas_total` (`Counter<long>`)
   - `oficina_pagamentos_registrados_total` (`Counter<long>`)
   - `oficina_pagamentos_valor_total` (`Counter<double>`)
3. Registre `OficinaMetrics` como Singleton na DI e instrumente `OrdemServicoService.cs`.
4. Em `Program.cs`, no bloco `.WithMetrics(metrics => ...)`, adicione:
   - `metrics.AddRuntimeInstrumentation();`
   - `metrics.AddMeter("OficinaMotos.Business");`
5. **Validação**:
   - Confirme `AddRuntimeInstrumentation()` e `AddMeter("OficinaMotos.Business")` em `Program.cs`.
   - Rode `dotnet build oficina-motos-api/src/OficinaMotos.API/OficinaMotos.API.csproj`.

---

### OBS-05 — Atualização de Segurança dos Pacotes OpenTelemetry (`NU1902`)

1. Verifique vulnerabilidades:
   ```powershell
   dotnet list oficina-motos-api/OficinaMotos.sln package --vulnerable
   ```
2. Atualize `OpenTelemetry.Exporter.OpenTelemetryProtocol` (e pacotes `OpenTelemetry*` compatíveis) em `API`, `Application` e `Infrastructure`.
3. **Validação**:
   - Rode `dotnet restore` e `dotnet build` em `OficinaMotos.API.csproj`.
   - Confirme **0 avisos `NU1902`** e **0 erros**.

---

### OBS-06 — Integração com a Stack Docker `monitoring` (`C:\Projetos\Monitoring`)

1. **API (`appsettings.Development.json` e `Program.cs`)**:
   - Defina `"OtlpEndpoint": "http://localhost:4317"` em `appsettings.Development.json` (apontando para o `otel-collector` local).
   - Habilite o envio de logs via OpenTelemetry OTLP (`builder.Logging.AddOpenTelemetry(...)` com `AddOtlpExporter`, ou sink OTLP do Serilog) para que os logs também cheguem ao `otel-collector` (`:4317`) com `TraceId` e `SpanId`.
   - Remova ou desabilite sinks não utilizados em `appsettings.json` (`Seq` / `Elasticsearch`) caso a stack oficial seja exclusivamente `monitoring` (Loki + Tempo + Prometheus + Grafana).
2. **OpenTelemetry Collector (`C:\Projetos\Monitoring\otel\config.yml`)**:
   - Adicione o exporter `otlphttp/loki`:
     ```yaml
     otlphttp/loki:
       endpoint: http://loki:3100/otlp
       tls:
         insecure: true
     ```
   - Inclua `otlphttp/loki` no pipeline `service.pipelines.logs.exporters`.
3. **Loki (`C:\Projetos\Monitoring\loki\config.yml`)**:
   - Altere `limits_config.allow_structured_metadata: true` para aceitar logs OTLP com metadados estruturados (`TraceId`/`SpanId`).
4. **Grafana (`C:\Projetos\Monitoring\grafana\provisioning\datasources\datasources.yml`)**:
   - Provisione os datasources `Prometheus` (`http://prometheus:9090`), `Tempo` (`http://tempo:3200`) e `Loki` (`http://loki:3100`) com `derivedFields` ligando `TraceId` do Loki ao Tempo.
5. **Reinício e Validação**:
   - Reinicie a stack: `docker compose -f C:\Projetos\Monitoring\docker-compose.yml up -d --force-recreate otel-collector loki grafana`.
   - Verifique:
     - `http://localhost:13133` (Collector healthy)
     - `http://localhost:8889/metrics` (métricas da API expostas pelo Collector)
     - `http://localhost:9090/targets` (job `otel-collector` UP)
     - `http://localhost:3000` (Grafana com datasources Prometheus, Tempo e Loki ativos)
