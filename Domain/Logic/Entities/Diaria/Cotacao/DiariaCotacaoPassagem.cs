namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Solicitacao;
    using System;
    using static System.DateTime;

    public class DiariaCotacaoPassagem : BaseEntity
    {
        public DiariaCotacaoPassagem() { }

        public DiariaCotacaoPassagem(DiariaSolicitacaoRoteiro roteiro, DateTime dataPassagem, decimal valorPassagem, int usuarioID)
        {
            Roteiro = roteiro;
            DiariaSolicitacaoRoteiroID = roteiro.DiariaSolicitacaoRoteiroID;
            DataPassagem = dataPassagem;
            ValorPassagem = valorPassagem;
            SituacaoValorID = ESituacaoDiariaCotacaoPassagem.ATIVA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DiariaCotacaoPassagemID { get; set; }
        public int DiariaCotacaoID { get; set; }
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public DateTime DataPassagem { get; set; }
        public decimal ValorPassagem { get; set; }
        public string CodigoReserva { get; set; }
        public string Eticket { get; set; }
        public int? SumarioAnexoID { get; set; }
        public ESituacaoDiariaCotacaoPassagem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaCotacao Cotacao { get; set; }
        public virtual DiariaSolicitacaoRoteiro Roteiro { get; set; }
        public virtual SumarioAnexo Passagem { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public Anexo AnexoPassagem { get; set; }

        internal void InformarEticketEPassagem(DiariaCotacaoPassagem passagem, int usuarioID)
        {
            if (SituacaoValorID != ESituacaoDiariaCotacaoPassagem.ATIVA) return;

            if (Roteiro.MeioTransporteValorID == EMeioTransporte.Aéreo)
            {
                Eticket = passagem?.Eticket;
                CodigoReserva = passagem?.CodigoReserva;
            }

            SumarioAnexoID = passagem?.SumarioAnexoID;
            AtribuirUsuarioDataAtualizacao(usuarioID);
            ValidarInformarEticketEPassagem();
        }

        public override bool EstadoValido()
        {
            if (ValorPassagem <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o valor da passagem para o roteiro {Roteiro}!");

            if (DataPassagem == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a data da passagem para o roteiro {Roteiro}!");
            else
            {
                if (Roteiro.DataPrevisaoVoo.HasValue)
                {
                    if (DataPassagem.Date < Roteiro.DataHoraInicio.Date)
                        AdicionarQuebraDeRegra($"A data da passagem não pode ser menor que a data de início do roteiro {Roteiro}!");
                    else if (DataPassagem.Date > Roteiro.DataPrevisaoVoo.Value.Date)
                        AdicionarQuebraDeRegra($"A data da passagem não pode ser maior que a data de previsão de voo do roteiro {Roteiro}!");
                }
                else if (DataPassagem.Date != Roteiro.DataHoraInicio.Date)
                    AdicionarQuebraDeRegra($"A data da passagem não pode ser diferente da data de início do roteiro {Roteiro}!");
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        private void ValidarInformarEticketEPassagem()
        {
            if (Roteiro.MeioTransporteValorID == EMeioTransporte.Aéreo)
            {
                //if (string.IsNullOrEmpty(Eticket))
                //    AdicionarQuebraDeRegra("Informe o E-ticket!");

                if (string.IsNullOrEmpty(CodigoReserva))
                    AdicionarQuebraDeRegra("Informe o Código da reserva!");
            }

            if (!SumarioAnexoID.HasValue || SumarioAnexoID <= 0)
                AdicionarQuebraDeRegra("Informe o Anexo da passagem!");

            ValidarUsuarioDataAtualizacao();
        }
        private void ValidarUsuarioDataAtualizacao()
        {
            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de atualização!");

            if (!DataAtualizacao.HasValue || DataAtualizacao == MinValue)
                AdicionarQuebraDeRegra("Informe a data de atualização!");
        }
        private void AtribuirUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}