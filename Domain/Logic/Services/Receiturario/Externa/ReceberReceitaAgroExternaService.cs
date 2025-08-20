namespace Domain.Logic.Services.Receiturario.Externa
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Receituario.Externa;

    public partial class ReceitaAgroExternaService
    {
        public ReceitaAgroExterna Inserir(string chaveAcesso, string url, ReceitaAgroExterna receitaAgroExterna)
        {
            var usuarioWbs = _usuarioWbsService.ValidarChaveAcessoEUrl(chaveAcesso, url);
            if (!usuarioWbs.EhValido)
            {
                receitaAgroExterna.EhValido = false;
                receitaAgroExterna.AdicionarMensagens(usuarioWbs.ObterMensagens());
                return receitaAgroExterna;
            }

            receitaAgroExterna.EstadoValido();
            if (!receitaAgroExterna.EhValido) return receitaAgroExterna;

            var credenciado = usuarioWbs.ObterCredenciadoAtivo();
            if (credenciado == null)
            {
                receitaAgroExterna.AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Credenciado_não_está_ativo);
                return receitaAgroExterna;
            }

            credenciado.VerificaSeProfissionalPodeTransmitirReceita(receitaAgroExterna.CpfProfissional, receitaAgroExterna.NomeProfissional);
            if (!credenciado.EhValido)
            {
                receitaAgroExterna.EhValido = false;
                receitaAgroExterna.AdicionarMensagens(credenciado.ObterMensagens());
                return receitaAgroExterna;
            }

            if (_repository.ReceitaJaFoiRecebidaComSituacaoDiferenteDeErroDeValidacao(receitaAgroExterna.NumeroReceita, credenciado.UsuarioWbs.CpfCnpj, receitaAgroExterna.CpfProfissional))
            {
                receitaAgroExterna.AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_Agronômica_já_existe_na_base_de_dados);
                return receitaAgroExterna;
            }

            receitaAgroExterna.ReceitaAgroCredenciamentoProfissionalID = credenciado.ObterProfissionalAtivoPorCpf(receitaAgroExterna.CpfProfissional).ReceitaAgroCredenciamentoProfissionalID;
            receitaAgroExterna.ConfigurarCamposInsercao(BaseEntity.UsuarioSistemaID);
            receitaAgroExterna.EhValido = _repository.Inserir(receitaAgroExterna);

            if (!receitaAgroExterna.EhValido) receitaAgroExterna.AdicionarQuebraDeRegra(EMensagemValidacao.Não_foi_possível_realizar_a_operação);

            return receitaAgroExterna;
        }
    }
}