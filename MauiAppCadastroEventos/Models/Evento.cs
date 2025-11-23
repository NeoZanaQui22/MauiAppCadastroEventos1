using System;

namespace MauiAppCadastroEventos.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public decimal CustoPorParticipante { get; set; }

        // Propriedade Calculada: Duração
        public TimeSpan Duracao
        {
            get
            {
                // Retorna a diferença entre as datas
                return DataTermino - DataInicio;
            }
        }

        // Propriedade Calculada: Custo Total
        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}
