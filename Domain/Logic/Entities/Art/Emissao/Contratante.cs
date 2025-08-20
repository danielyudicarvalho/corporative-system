namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Art;
    using ConstantTypes.Cadastro;
    using System.Linq;

    public partial class Art
    {
        public void InformarDadosContratante(ContratanteArt contratanteTela, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissaoDadosContratante(usuarioLogado);
            if (!EhValido) return;

            if (contratanteTela.EnderecoArt != null)
            {
                if (TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                    contratanteTela.EnderecoArt.PaisID = !string.IsNullOrWhiteSpace(contratanteTela.EnderecoArt.Cep.RemoveMascara()) ? (int)EPais.Brasil : contratanteTela.EnderecoArt.PaisID;
                else
                {
                    contratanteTela.EnderecoArt.PaisID = (int)EPais.Brasil;
                    contratanteTela.EnderecoArt.Cidade = null;
                    contratanteTela.EnderecoArt.Estado = null;
                }
            }

            contratanteTela.EstadoValido();
            if (!contratanteTela.EhValido)
            {
                AdicionarQuebrasDeRegra(contratanteTela.ObterMensagens());
                return;
            }

            if (!Contratantes.Any())
                Contratantes.Add(contratanteTela);
            else
            {
                var contratante = Contratantes.First();
                contratante.CopiarDadosContratanteTela(contratanteTela);
            }

            if (TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
                ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao.Passo_1________Dados_do_Contratante);
            else
                ConfigurarPassoObraServico(EPassoArtObraServico.Passo_3________Dados_do_Contratante);

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        private void VerificaSePodeContinuarEmissaoDadosContratante(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeContinuarEmissao(usuarioLogado.PessoaID);
            if (!EhValido) return;

            if (TipoArtValorID != ETipoArt.MULTIPLA_MENSAL) return;

            AdicionarQuebraDeRegra($"Não é permitido informar dados do contratante para ART do tipo {ETipoArt.MULTIPLA_MENSAL.Descricao()}");
        }
    }
}