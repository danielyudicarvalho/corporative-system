namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using static System.DateTime;

    public class DiariaSolicitacaoDisponibilidadeOrcamentaria : BaseEntity
    {
        public const int OrdemAnexo = 2;

        public int DiariaSolicitacaoDisponibilidadeOrcamentariaID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public bool PossuiDisponibilidade { get; set; }
        public int? DiariaMotivoRejeicaoID { get; set; }
        public string Observacao { get; set; }
        public int DiariaSolicitacaoAnexoID { get; set; }
        public ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual DiariaMotivo DiariaMotivoRejeicao { get; set; }
        public virtual DiariaSolicitacaoAnexo SolicitacaoAnexo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (SolicitacaoAnexo == null)
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um anexo!");
            else
            {
                SolicitacaoAnexo.EstadoValido();
                if (!SolicitacaoAnexo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(SolicitacaoAnexo.ObterMensagens());
                }
            }

            if (!PossuiDisponibilidade)
            {
                if (!DiariaMotivoRejeicaoID.HasValue || DiariaMotivoRejeicao == null)
                    AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                else
                {
                    DiariaMotivoRejeicao.VerificaSePodeSerUtilizado(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária);
                    if (!DiariaMotivoRejeicao.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(DiariaMotivoRejeicao.ObterMensagens());
                    }
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SolicitacaoAnexo?.ConfigurarCamposInsercao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO, usuarioID);
            SituacaoValorID = ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}