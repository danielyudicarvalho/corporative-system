namespace Wcf.Confea
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Confea;
    using Architecture;
    using Commons.Util;
    using DataContract.Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Interface;
    using System;
    using System.Threading.Tasks;

    public class EnviarProfissionalVistoAoConfea : ServicoBase, IEnviarProfissionalVistoAoConfea
    {
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;

        public EnviarProfissionalVistoAoConfea(IProfissionalSistemaApplication profissionalSistemaApp, IUsuarioWbsApplication usuarioWbsApp)
        {
            _profissionalSistemaApp = profissionalSistemaApp;
            _usuarioWbsApp = usuarioWbsApp;
        }

        public async Task<RetornoBase> Transmitir(string chaveAcesso)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "InserirVistoProfissionalNoConfea");
            if (!retorno.EhValido) return retorno;

            var consultaVisto = new ConsultaVistoConfea.consultaVistoSoapClient();
            var inserirVisto = new InserirVistoConfea.insereVistoSoapClient();
            var ufVisto = EUF.MS.Descricao();
            const string mensagemRetornoSucesso = "Dados de visto incluídos com sucesso.";

            var profissionais = _profissionalSistemaApp.ObterVistosParaTransmitirParaAoConfea();
            foreach (var profissional in profissionais)
            {
                try
                {
                    await consultaVisto.consultaVistoPorUFAsync(profissional.RegistroNacionalProfissional, ufVisto);
                    AtualizarVistoTransmitidoAoConfea(profissional);
                    continue;
                }
                catch
                {
                    //ignored
                }

                try
                {
                    var retornoInsercao = await inserirVisto.inserirNovoVistoAsync(profissional.RegistroNacionalProfissional, ufVisto, profissional.DataVisto.DateToStr(),
                        profissional.Endereco?.Cep ?? string.Empty, profissional.Endereco?.Bairro ?? string.Empty, string.Empty,
                        profissional.Endereco?.Logradouro ?? string.Empty, profissional.Endereco?.Complemento ?? string.Empty, profissional.Endereco?.Numero ?? string.Empty,
                        profissional.Telefone?.DDD ?? string.Empty, profissional.Telefone?.Numero ?? string.Empty, profissional.NumeroVisto);

                    if (retornoInsercao.Body.inserirNovoVistoResult == mensagemRetornoSucesso)
                    {
                        AtualizarVistoTransmitidoAoConfea(profissional);
                        continue;
                    }

                    _profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, retornoInsercao.Body.inserirNovoVistoResult, _usuarioLogado);
                }
                catch (Exception e)
                {
                    _profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, e.ToString(), _usuarioLogado);
                }
            }

            return retorno;
        }

        private void AtualizarVistoTransmitidoAoConfea(ProfissionalSistemaVistoTransmissaoConfeaViewModel profissional)
        {
            _profissionalSistemaApp.AtualizarVistoTransmitidoAoConfea(profissional.ProfissionalSistemaID, _usuarioLogado);
            if (_profissionalSistemaApp.Entidade.EhValido) return;

            _profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, _profissionalSistemaApp.Entidade.ObterMensagensPorExtenso(), _usuarioLogado);
        }
        private RetornoBase ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = new RetornoBase();

            var usuarioWbs = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);
            if (usuarioWbs.EhValido) return retorno;

            retorno.EhValido = false;
            retorno.Mensagem = usuarioWbs.ObterMensagensPorExtenso();
            return retorno;
        }
    }
}