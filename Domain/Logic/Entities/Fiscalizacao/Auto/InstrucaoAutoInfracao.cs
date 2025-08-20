namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using ConstantTypes;
    public partial class AutoInfracao
    {
        private ESituacaoAutoInfracao[] SituacoesQuePermitemInstruir => new[]
        {
            ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA,
            ESituacaoAutoInfracao.DEFESA_APRESENTADA,
            ESituacaoAutoInfracao.GERADO,
            ESituacaoAutoInfracao.GERAR_PROCESSO
        };

        public bool PodeInstruir()
        {
            return SituacoesQuePermitemInstruir.Contains(SituacaoValorID);
        }

        internal void Instruir(string descricao, int usuarioID)
        {
            VerificaSeEstaComSituacao(SituacoesQuePermitemInstruir);

            if (!EhValido) return;

            AdicionarIstrucao(new AutoInfracaoInstrucao(descricao, usuarioID));
            AtribuirDataUsuarioAtualizacao(usuarioID);

        }

        internal void CancelarInstrucao(int autoInfracaoInstrucaoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(SituacoesQuePermitemInstruir);

            if (!EhValido) return;

            var instrucao = Instrucoes.FirstOrDefault(x => x.AutoInfracaoInstrucaoID == autoInfracaoInstrucaoID);

            if (instrucao == null)
            {
                AdicionarQuebraDeRegra("Não foi localizada a instrução!");
                return;
            }

            instrucao.Cancelar(usuarioID);

            if (instrucao.EhValido) return;

            AdicionarQuebrasDeRegra(instrucao.ObterMensagens());

        }

        internal void InformarAnexoInstrucao(List<SumarioAnexo> anexos)
        {
            anexos.ForEach(a => Instrucoes.Last().Anexos.Add(a));
        }

        private void AdicionarIstrucao(AutoInfracaoInstrucao instrucao)
        {
            if (instrucao.EstadoValido())
                Instrucoes.Add(instrucao);
            else
                AdicionarQuebrasDeRegra(instrucao.ObterMensagens());
        }
    }
}
