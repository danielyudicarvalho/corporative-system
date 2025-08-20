namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using System.Linq;
    using Administracao;
    using System.Collections.Generic;
    using ConstantTypes;
    using static System.DateTime;
    public partial class Colaborador
    {
        internal void ConfigurarCamposInsercao(int usuarioID, List<PessoaArea> pessoaAreas)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoColaborador.ATIVO;

            foreach (var enquadramento in Enquadramentos)
                enquadramento.ConfigurarCamposInsercao(usuarioID);

            AtualizaPessoaArea(pessoaAreas,usuarioID);

            if(PessoaFisica.SituacaoValorID != ESituacaoPessoa.ATIVO)
                PessoaFisica.Ativar(usuarioID);

        }
        private void AtualizaPessoaArea(List<PessoaArea> pessoaAreas, int usuarioID)
        {
            if (pessoaAreas == null) return;

            foreach (var pessoaArea in pessoaAreas)
                AtualizarInserirLotacao(pessoaArea,usuarioID);

            foreach (var pessoaArea in PessoaFisica.PessoasAreasValidas.Where(x => pessoaAreas.All(a=>a.AreaID != x.AreaID)))
                FinalizarLotacao(pessoaArea,usuarioID);
        }

        internal void AtualizarInserirLotacao(PessoaArea pessoaArea, int usuarioID)
        {
            if (pessoaArea.PessoaAreaID > 0)
                PessoaFisica.EditarPessoaArea(pessoaArea, usuarioID);
            else
                PessoaFisica.AdicionarPessoaArea(pessoaArea, usuarioID);

            if (PessoaFisica.EhValido) return;

            AdicionarQuebrasDeRegra(PessoaFisica.ObterMensagens());            
        }

        internal void FinalizarLotacao(int pessoaAreaID, int usuarioID)
        {
            var pessoaArea = PessoaFisica.ObterPessoaArea(pessoaAreaID);

            if (pessoaArea == null)
            {
                AdicionarQuebraDeRegra("Lotação não encontrada!");
                return;
            }

            FinalizarLotacao(pessoaArea,usuarioID);
        }

        private void FinalizarLotacao(PessoaArea pessoaArea, int usuarioID)
        {
            pessoaArea.Finalizar(Now, usuarioID);

            if (pessoaArea.EhValido) return;

            AdicionarQuebrasDeRegra(pessoaArea.ObterMensagens());            
        }
    }
}