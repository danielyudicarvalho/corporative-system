namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using ConstantTypes;
    using ConstantTypes.GestaoPessoal;
    using System.Linq;
    using static System.DateTime;
    public partial class Colaborador
    {
        public bool PodeEditar()
        {
            if (!EhValido) return false;

            VerificaSePodeEditar();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            return false;
        }

        internal void VerificaSePodeEditar()
        {
            VerificaSeEstaComSituacao(ESituacaoColaborador.ATIVO);
        }

        public void Editar(Colaborador colaboradorTela, int usuarioID)
        {
            VerificaSePodeEditar();
            if (!EhValido) return;

            AdicionarHistorico(EAcaoColaborador.Alterado, this, colaboradorTela, usuarioID);
            if (!EhValido) return;

            Matricula = colaboradorTela.Matricula;
            Efetivo = colaboradorTela.Efetivo;
            DataValidade = colaboradorTela.DataValidade;
            TipoConselhoValorID = colaboradorTela.TipoConselhoValorID;
            NumeroConselho = colaboradorTela.NumeroConselho;

            if (!colaboradorTela.ColaboradorEnquadramentoFuncionalID.HasValue)
            {
                CancelaEnquadramentoAnteriorAdicionandoUmNovo(colaboradorTela, usuarioID);
                if (!EhValido) return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void AdicionarRamal(ColaboradorAreaLotacaoRamal ramal, int usuarioID)
        {
            var pessoaArea = PessoaFisica?.ObterPessoaArea(ramal.PessoaAreaID ?? 0);

            if (pessoaArea == null)
            {
                AdicionarQuebraDeRegra("Lotação não encontrada!");
                return;
            }

            pessoaArea.AdicionarRamal(ramal,usuarioID);

            if(pessoaArea.EhValido) return;

            AdicionarQuebrasDeRegra(pessoaArea.ObterMensagens());            
        }

        internal void CancelarRamal(int pessoaAreaID,int ramalID, int usuarioID)
        {
            var pessoaArea = PessoaFisica?.ObterPessoaArea(pessoaAreaID);

            if (pessoaArea == null)
            {
                AdicionarQuebraDeRegra("Lotação não encontrada!");
                return;
            }

            var ramalBD = pessoaArea.RamaisAtivos.FirstOrDefault(x=>x.ColaboradorAreaLotacaoRamalID == ramalID);

            if (ramalBD == null)
            {
                AdicionarQuebraDeRegra("Ramal não encontrado!");
                return;
            }

            ramalBD.Cancelar(usuarioID);


            if (ramalBD.EhValido) return;

            AdicionarQuebrasDeRegra(ramalBD.ObterMensagens());
            
        }
        
        private void CancelaEnquadramentoAnteriorAdicionandoUmNovo(Colaborador colaboradorTela, int usuarioID)
        {
            if (EnquadramentoFuncional?.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
            {
                EnquadramentoFuncional.Cancelar(usuarioID);
                if (!EnquadramentoFuncional.EhValido)
                {                    
                    AdicionarQuebrasDeRegra(EnquadramentoFuncional.ObterMensagens());
                    return;
                }
            }

            AdicionarEnquadramentoFuncional(colaboradorTela.Enquadramentos.Last(), usuarioID);
        }
    }
}