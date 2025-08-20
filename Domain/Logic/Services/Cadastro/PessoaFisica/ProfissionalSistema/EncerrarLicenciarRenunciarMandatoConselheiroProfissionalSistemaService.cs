namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using System;
    using System.Linq;
    using System.Transactions;

    public partial class ConselheiroProfissionalSistemaService
    {
        public ProfissionalSistemaConselheiro ObterParaEncerrarLicenciarRenunciarMandato(int profissionalSistemaConselheiroID)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.VerificaSePodeEncerrarLicenciarRenunciarMandato();
            return conselheiro;
        }

        public ProfissionalSistemaConselheiro EncerrarMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, int? motivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            if(conselheiro.PeriodoDoMandatoEstaValido())
                conselheiro.EncerrarMandato(dataFinal,_motivoRepository.ObterPorID(motivoID),justificativa,usuarioLogado.UsuarioID);
            else
                conselheiro.EncerrarMandato(dataFinal, usuarioLogado.UsuarioID);

            if (!conselheiro.EhValido) return conselheiro;

            var str = conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O";

            if (_conselheiroRepository.Atualizar(conselheiro))
                conselheiro.AdicionarMensagemDeSucesso($"{str} conselheir{str.ToLower()} {conselheiro.Profissional?.Nome} teve seu mandato encerrado com sucesso!");
            else
                conselheiro.AdicionarQuebraDeRegra($"Não foi possível encerrar o mandato d{str.ToLower()} conselheir{str.ToLower()} {conselheiro.Profissional?.Nome}!");

            return conselheiro;
        }

        public ProfissionalSistemaConselheiro LicenciarMandato(int profissionalSistemaConselheiroID, DateTime dataInicio, DateTime dataFinal, int motivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.LicenciarMandato(dataInicio, dataFinal, motivoID > 0 ? _motivoRepository.ObterPorID(motivoID) : null, justificativa, usuarioLogado.UsuarioID);
            if (!conselheiro.EhValido) return conselheiro;

            if (_conselheiroRepository.Atualizar(conselheiro))
                conselheiro.AdicionarMensagemDeSucesso($"{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} teve seu mandato licenciado com sucesso!");
            else
                conselheiro.AdicionarQuebraDeRegra($"Não foi possível licenciar o mandato d{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome}!");

            return conselheiro;
        }

        public ProfissionalSistemaConselheiro RenunciarMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, bool promoverSuplenteConselheiroTitular, int motivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            var suplentePromoverConselheiro = promoverSuplenteConselheiroTitular ? conselheiro.SuplentesAtivos.LastOrDefault() : null;

            conselheiro.RenunciarMandato(dataFinal, motivoID > 0 ? _motivoRepository.ObterPorID(motivoID) : null, justificativa, usuarioLogado.UsuarioID);
            if (!conselheiro.EhValido) return conselheiro;

            ProfissionalSistemaConselheiro suplentePromovidoConselheiro = null;

            if (promoverSuplenteConselheiroTitular && suplentePromoverConselheiro != null)
            {
                using (var transacao = new TransactionScope())
                {
                    conselheiro.EhValido = _conselheiroRepository.Atualizar(conselheiro);

                    if (conselheiro.EhValido)
                    {
                        suplentePromovidoConselheiro = new ProfissionalSistemaConselheiro(conselheiro, suplentePromoverConselheiro.Profissional, dataFinal, usuarioLogado.UsuarioID);
                        suplentePromovidoConselheiro.EstadoValidoPromoverSuplenteConselheiro();
                        if (!suplentePromovidoConselheiro.EhValido)
                            conselheiro.AdicionarQuebrasDeRegra(suplentePromovidoConselheiro.ObterMensagens());
                        else
                        {
                            suplentePromovidoConselheiro.AdicionarConselheiroNaCamaraEPlenario(ECargo.CONSELHEIRO, usuarioLogado.UsuarioID);
                            if (!suplentePromovidoConselheiro.EhValido)
                                conselheiro.AdicionarQuebrasDeRegra(suplentePromovidoConselheiro.ObterMensagens());
                            else
                            {
                                conselheiro.EhValido = _conselheiroRepository.Inserir(suplentePromovidoConselheiro);
                                if (conselheiro.EhValido)
                                {
                                    InserirOuEditarColaborador(suplentePromovidoConselheiro.Profissional, ECargo.CONSELHEIRO, suplentePromovidoConselheiro.DataInicioMandato, usuarioLogado);
                                    if (!suplentePromovidoConselheiro.Profissional.EhValido) conselheiro.AdicionarQuebrasDeRegra(suplentePromovidoConselheiro.Profissional.ObterMensagens());

                                    if (conselheiro.EhValido && !suplentePromovidoConselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)))
                                    {
                                        InserirUsuarioConselheiro(suplentePromovidoConselheiro.Profissional, usuarioLogado);
                                        if (!suplentePromovidoConselheiro.Profissional.EhValido) conselheiro.AdicionarQuebrasDeRegra(suplentePromovidoConselheiro.Profissional.ObterMensagens());
                                    }
                                }
                            }

                            if (conselheiro.EhValido)
                                conselheiro.EhValido = _conselheiroRepository.Atualizar(suplentePromovidoConselheiro);
                        }
                    }

                    if (conselheiro.EhValido) transacao.Complete();
                }
            }
            else
                conselheiro.EhValido = _conselheiroRepository.Atualizar(conselheiro);

            if (conselheiro.EhValido)
            {
                var mensagem = $"{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} teve seu mandato renunciado com sucesso!";
                if (suplentePromovidoConselheiro != null)
                {
                    suplentePromovidoConselheiro.AdicionarMensagemDeSucesso(mensagem);
                    suplentePromovidoConselheiro.AdicionarMensagemDeSucesso($"{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} suplente {suplentePromovidoConselheiro.Profissional?.Nome} foi promovid{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} a conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")}!");
                    return suplentePromovidoConselheiro;
                }

                conselheiro.AdicionarMensagemDeSucesso(mensagem);
                return conselheiro;
            }

            conselheiro.AdicionarQuebraDeRegra($"Não foi possível renunciar o mandato d{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome}!");
            return conselheiro;
        }

        public ProfissionalSistemaConselheiro ObterParaProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.VerificaSePodeProrrogarLicenciamentoMandato();
            return conselheiro;
        }

        public ProfissionalSistemaConselheiro ProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, int motivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.ProrrogarLicenciamentoMandato(dataFinal, motivoID > 0 ? _motivoRepository.ObterPorID(motivoID) : null, justificativa, usuarioLogado.UsuarioID);
            if (!conselheiro.EhValido) return conselheiro;

            if (_conselheiroRepository.Atualizar(conselheiro))
                conselheiro.AdicionarMensagemDeSucesso($"{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} teve seu licenciamento de mandato prorrogado com sucesso!");
            else
                conselheiro.AdicionarQuebraDeRegra($"Não foi possível prorrogar o licenciamento do mandato d{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome}!");

            return conselheiro;
        }

        public ProfissionalSistemaConselheiro RetornarLicenciamento(int profissionalSistemaConselheiroID, DateTime dataRetorno, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.RetornarLicenciamento(dataRetorno, usuarioLogado.UsuarioID);
            if (!conselheiro.EhValido) return conselheiro;

            using (var transacao = new TransactionScope())
            {
                if (!conselheiro.Profissional.Usuarios.Any(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO)))
                {
                    InserirUsuarioConselheiro(conselheiro.Profissional, usuarioLogado);
                    if (!conselheiro.Profissional.EhValido) conselheiro.AdicionarQuebrasDeRegra(conselheiro.Profissional.ObterMensagens());
                }

                if (conselheiro.EhValido)
                    conselheiro.EhValido = _conselheiroRepository.Atualizar(conselheiro);

                if (conselheiro.EhValido) transacao.Complete();
            }

            if (conselheiro.EhValido)
                conselheiro.AdicionarMensagemDeSucesso($"{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} teve seu retorno do licenciamento realizado com sucesso!");
            else
                conselheiro.AdicionarQuebraDeRegra($"Não foi possível retornar {(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} do licenciamento!");

            return conselheiro;
        }
    }
}