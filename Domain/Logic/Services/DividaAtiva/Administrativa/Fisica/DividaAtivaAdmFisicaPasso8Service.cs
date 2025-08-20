namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Cadastro.Postagem;
    using Entities.DividaAtiva;
    using Entities.Postagem;
    using Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva SalvarPasso8(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva = VerificaSePodeConcluir(dividaAtiva, usuarioLogado);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva = RealizarOperacoesParaConcluir(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva.Concluir(usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
                if (dividaAtiva.EhValido) transacao.Complete();
            }

            if (dividaAtiva.EhValido)
                dividaAtiva.AdicionarMensagem("Conclusão realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                dividaAtiva.AdicionarQuebraDeRegra("Não foi possível concluir o processo!");
                dividaAtiva.LimparMensagem(ETipoMensagem.SUCESSO);
            }

            return dividaAtiva;
        }

        private DividaAtiva VerificaSePodeConcluir(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            ValidarInteressadoComTipoDoProcessoEUsuarioComAreaDividaAtiva(dividaAtiva.ObterInteressado()?.Pessoa, usuarioLogado, ref dividaAtiva);
            dividaAtiva.VerificaSePodeConcluir();

            if (dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
            {
                var cda = dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA);
                dividaAtiva = VerificaSeNumeroCDAJaFoiUtilizado(dividaAtiva, cda.CertidaoDividaAtiva?.Numero);
            }

            dividaAtiva.VerificaSePodeConcluirInformacaoProtesto();
            dividaAtiva.VerificaSePodeConcluirInformacaoPagamento();
            return dividaAtiva;
        }
        private DividaAtiva RealizarOperacoesParaConcluir(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            if (dividaAtiva.ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA)
            {
                dividaAtiva = RealizarOperacoesParaConcluirProfissionalSistema(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;
            }
            else
            {
                dividaAtiva = RealizarOperacoesParaConcluirEmpresaSistema(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;
            }

            if (dividaAtiva.PossuiCobrancaAtivaPorTipoComInformacoesDeAR(ETipoCobrancaDividaAtiva.Carta_de_Cobrança))
            {
                dividaAtiva = ConfigurarProcessoAdmPostagemCartaCobranca(dividaAtiva, usuarioLogado);
                if (!dividaAtiva.EhValido) return dividaAtiva;
            }

            if (!dividaAtiva.PossuiCobrancaAtivaPorTipoComInformacoesDeAR(ETipoCobrancaDividaAtiva.CADIN)) return dividaAtiva;

            dividaAtiva = ConfigurarProcessoAdmPostagemCADIN(dividaAtiva, usuarioLogado);
            return dividaAtiva;
        }
        private DividaAtiva ConfigurarProcessoAdmPostagemCartaCobranca(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var cartaCobranca = dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca;

            cartaCobranca.ProcessoAdmPostagem = ConfigurarProcessoAdmPostagem(dividaAtiva, usuarioLogado, cartaCobranca.NumeroAR, cartaCobranca.DataPostagemAR, cartaCobranca.DataRecebimentoAR);
            if (cartaCobranca.ProcessoAdmPostagem.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(cartaCobranca.ProcessoAdmPostagem.ObterMensagens());
            return dividaAtiva;
        }
        private DividaAtiva ConfigurarProcessoAdmPostagemCADIN(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var cadin = dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CADIN).CADIN;

            cadin.ProcessoAdmPostagem = ConfigurarProcessoAdmPostagem(dividaAtiva, usuarioLogado, cadin.NumeroAR, cadin.DataPostagemAR, cadin.DataRecebimentoAR);
            if (cadin.ProcessoAdmPostagem.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarQuebrasDeRegra(cadin.ProcessoAdmPostagem.ObterMensagens());
            return dividaAtiva;
        }
        private ProcessoAdmPostagem ConfigurarProcessoAdmPostagem(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado, string numeroAR, DateTime? dataPostagemAR, DateTime? dataRecebimentoAR)
        {
            var processoAdmPostagem = _processoAdmPostagemService.VincularControlePostagem(dividaAtiva.ObterInteressado().ProcessoAdmInteressadoID, dividaAtiva.DataRecebimento, usuarioLogado);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            var controlePostagem = new ControlePostagem(numeroAR, false, dividaAtiva.ObterEnderecoParaVincularPostagem(), processoAdmPostagem.ProcessoAdmPostagemID, usuarioLogado.UsuarioID);
            var dataCadastroAR = dataPostagemAR ?? Today;
            processoAdmPostagem = _processoAdmPostagemService.InformarNumeroAR(controlePostagem, dataCadastroAR, usuarioLogado);
            if (!processoAdmPostagem.EhValido) return processoAdmPostagem;

            if (dataPostagemAR.HasValue)
            {
                processoAdmPostagem = _processoAdmPostagemService.InformarPostagemSemRelatorio(processoAdmPostagem.ProcessoAdmPostagemID, dataPostagemAR.Value, usuarioLogado);
                if (!processoAdmPostagem.EhValido) return processoAdmPostagem;
            }

            if (!dataRecebimentoAR.HasValue) return processoAdmPostagem;

            var receberAR = new ReceberAR { DataRecebimento = dataRecebimentoAR.Value, RecebeuAR = true };
            processoAdmPostagem = _processoAdmPostagemService.ReceberARFisico(processoAdmPostagem.ProcessoAdmPostagemID, receberAR, usuarioLogado);
            return processoAdmPostagem;
        }
        private DividaAtiva RealizarOperacoesParaConcluirProfissionalSistema(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = _profissionalSistemaRepository.ObterPorCpf(dividaAtiva.ObterInteressado().CpfCnpj);
            dividaAtiva.RealizarOperacoesParaConcluir(usuarioLogado.UsuarioID, profissionalSistema);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (dividaAtiva.TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) return dividaAtiva;

            dividaAtiva = GerarDividaAnuidadeProfissionalSistema(dividaAtiva, profissionalSistema, usuarioLogado);
            return dividaAtiva;
        }
        private DividaAtiva RealizarOperacoesParaConcluirEmpresaSistema(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = _empresaSistemaRepository.ObterPorCnpj(dividaAtiva.ObterInteressado().CpfCnpj);
            dividaAtiva.RealizarOperacoesParaConcluir(usuarioLogado.UsuarioID, empresaSistema);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (dividaAtiva.TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) return dividaAtiva;

            dividaAtiva = GerarDividaAnuidadeEmpresaSistema(dividaAtiva, empresaSistema, usuarioLogado);
            return dividaAtiva;
        }
        private DividaAtiva GerarDividaAnuidadeProfissionalSistema(DividaAtiva dividaAtiva, ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado)
        {
            foreach (var anuidade in dividaAtiva.AnuidadesAtivas.Where(anuidade => profissionalSistema.ObterAnuidadeAtivaPorExercicio(anuidade.Exercicio) == null))
            {
                var divida = _geraAnuidadeProfissionalService.GerarDividaAnuidade(profissionalSistema, anuidade.Exercicio, usuarioLogado);
                if (divida.EhValido)
                {
                    anuidade.AnuidadeProfissional = divida.AnuidadesProfissionalAtivas.FirstOrDefault();
                    continue;
                }

                dividaAtiva.AdicionarQuebrasDeRegra(divida.ObterMensagens());
                return dividaAtiva;
            }

            dividaAtiva.RealizarOperacoesParaConcluir(usuarioLogado.UsuarioID, profissionalSistema);
            return dividaAtiva;
        }
        private DividaAtiva GerarDividaAnuidadeEmpresaSistema(DividaAtiva dividaAtiva, EmpresaSistema empresaSistema, UsuarioLogado usuarioLogado)
        {
            foreach (var anuidade in dividaAtiva.AnuidadesAtivas.Where(anuidade => empresaSistema.ObterAnuidadeAtivaPorExercicio(anuidade.Exercicio) == null))
            {
                var divida = _geraAnuidadeEmpresaService.GerarDividaAnuidade(empresaSistema, anuidade.Exercicio, usuarioLogado);
                if (divida.EhValido)
                {
                    anuidade.AnuidadeEmpresa = divida.AnuidadesEmpresaAtivas.FirstOrDefault();
                    continue;
                }

                dividaAtiva.AdicionarQuebrasDeRegra(divida.ObterMensagens());
            }

            dividaAtiva.RealizarOperacoesParaConcluir(usuarioLogado.UsuarioID, empresaSistema);
            return dividaAtiva;
        }
    }
}