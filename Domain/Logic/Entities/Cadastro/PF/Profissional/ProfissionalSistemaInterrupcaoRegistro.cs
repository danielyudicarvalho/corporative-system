namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes.Cadastro.PF;
    public partial class ProfissionalSistema
    {
        public void InterromperRegistro(EMotivoSituacaoProfissionalSistema motivoSituacaoProfissionalSistema, int processoID, int usuarioID)
        {
            if (EhProvisorio)
                InterromperTitulo(processoID, usuarioID);
            else
                InterromperRegistro(motivoSituacaoProfissionalSistema, usuarioID);

            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        private void InterromperRegistro(EMotivoSituacaoProfissionalSistema motivoSituacaoProfissionalSistema, int usuarioID)
        {
            if (EhProvisorio)
                AdicionarQuebraDeRegra("Não é permitido inativar profissional com registro provisório!");

            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            if (!EhValido) return;

            SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            MotivoSituacaoValorID = motivoSituacaoProfissionalSistema;

            if (MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.FALECIMENTO)
            {
                var u = Usuarios.FirstOrDefault();
                u?.Cancelar(usuarioID);
            }

            AdicionarMovimento(EAcaoProfissionalSistema.Atualiza_Situação, usuarioID);
        }

        private void InterromperTitulo(int processoID, int usuarioID)
        {
            if (!EhProvisorio) return;

            var dataInterrupcao = Solicitacoes.LastOrDefault(x => x.SolicitacaoID == processoID)?.Situacoes.Last(x =>
                                      x.SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO ||
                                      x.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)?.DataCadastro ?? Today;

            foreach (var profissionalTitulo in TitulosValidos.ToList())
            {
                profissionalTitulo.AtribuirSituacao(ESituacaoProfissionalTitulo.INATIVO, usuarioID);
                var novoProfissionalTitulo = profissionalTitulo.Clonar();

                if (novoProfissionalTitulo.DataFim.HasValue && novoProfissionalTitulo.DataFim.Value.Date > dataInterrupcao.Date)
                    novoProfissionalTitulo.DataFim = dataInterrupcao.Date.AddDays(-1);

                novoProfissionalTitulo.ProcessoID = processoID;
                novoProfissionalTitulo.ProfissionalTituloPaiID = profissionalTitulo.ProfissionalTituloID;
                novoProfissionalTitulo.DataCadastro = Now;
                novoProfissionalTitulo.UsuarioCadastroID = usuarioID;
                novoProfissionalTitulo.SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO;

                Titulos.Add(novoProfissionalTitulo);
            }
        }
    }
}