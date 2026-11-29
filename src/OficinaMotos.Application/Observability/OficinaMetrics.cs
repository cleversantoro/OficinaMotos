using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace OficinaMotos.Application.Observability
{
    public sealed class OficinaMetrics
    {
        public const string MeterName = "OficinaMotos.Business";

        private readonly Counter<long> _osCriadas;
        private readonly Counter<long> _osConcluidas;
        private readonly Counter<long> _pagamentosRegistrados;
        private readonly Counter<double> _pagamentosValorTotal;

        public OficinaMetrics()
        {
            var meter = new Meter(MeterName, "1.0.0");

            _osCriadas = meter.CreateCounter<long>(
                name: "oficina_os_criadas_total",
                unit: "{os}",
                description: "Total de Ordens de Serviço criadas");

            _osConcluidas = meter.CreateCounter<long>(
                name: "oficina_os_concluidas_total",
                unit: "{os}",
                description: "Total de Ordens de Serviço concluídas");

            _pagamentosRegistrados = meter.CreateCounter<long>(
                name: "oficina_pagamentos_registrados_total",
                unit: "{pagamento}",
                description: "Total de pagamentos registrados em Ordens de Serviço");

            _pagamentosValorTotal = meter.CreateCounter<double>(
                name: "oficina_pagamentos_valor_total",
                unit: "BRL",
                description: "Valor acumulado de pagamentos registrados em Ordens de Serviço");
        }

        public void RegistrarOsCriada(string prioridade)
        {
            _osCriadas.Add(1, new KeyValuePair<string, object?>("prioridade", prioridade));
        }

        public void RegistrarOsConcluida(string origem)
        {
            _osConcluidas.Add(1, new KeyValuePair<string, object?>("origem", origem));
        }

        public void RegistrarPagamento(string metodo, decimal valor)
        {
            var tag = new KeyValuePair<string, object?>("metodo", string.IsNullOrWhiteSpace(metodo) ? "NaoInformado" : metodo);
            _pagamentosRegistrados.Add(1, tag);
            _pagamentosValorTotal.Add((double)valor, tag);
        }
    }
}
