namespace Wcf.Financeiro
{
    using System.Linq;

    public partial class AnuidadeEmpresaProfissionalService
    {
        public string AtualizarAnuidadesBaixadasPorRetornoOnline(string chaveAcesso)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "AtualizarAnuidadesBaixadasPorRetornoOnline");
            return !retorno.EhValido ? retorno.ObterMensagensPorExtenso() : string.Join("|", _atualizarAnuidadeBaixadaPorRetornoOnlineApp.Atualizar(_usuarioLogado).Select(m => m.Texto));
        }
    }
}