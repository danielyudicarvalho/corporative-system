namespace Domain.Logic.Services.Reuniao.Convocacao
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Reuniao.Convocacao;
    using Entities.Reuniao.Pauta;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Reuniao.Convocacao;
    using Interfaces.Repository.Modules.Reuniao.Pauta;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Reuniao.Convocacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ReuniaoConvocacaoService : BaseService<ReuniaoConvocacao>, IReuniaoConvocacaoService
    {
        private readonly IReuniaoPautaRepository _pautaRepository;
        private readonly IConselheiroRepository _conselheiroRepository;
        private readonly IPessoaFisicaRepository _pessoaFisicaRepository;
        private readonly IPessoaAreaRepository _pessoaAreaRepository;
        private readonly IEnviarEmail _enviarEmail;
        private readonly INotificacaoService _notificacaoService;

        public ReuniaoConvocacaoService(IReuniaoConvocacaoRepository repository, IReuniaoPautaRepository pautaRepository, IConselheiroRepository conselheiroRepository, IPessoaFisicaRepository pessoaFisicaRepository,
            IEnviarEmail enviarEmail, INotificacaoService notificacaoService, IPessoaAreaRepository pessoaAreaRepository) : base(repository)
        {
            _pautaRepository = pautaRepository;
            _conselheiroRepository = conselheiroRepository;
            _pessoaFisicaRepository = pessoaFisicaRepository;
            _enviarEmail = enviarEmail;
            _notificacaoService = notificacaoService;
            _pessoaAreaRepository = pessoaAreaRepository;
        }

        public ReuniaoPauta ObterPautaParaGerarConvocacao(int reuniaoPautaID)
        {
            var pauta = ObterPautaPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.VerificaSePodeGerarConvocacao();
            return pauta;
        }

        public ReuniaoConvocacao Gerar(int reuniaoPautaID, string texto, List<ReuniaoConvocado> convocados, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado)
        {
            ReuniaoConvocacao convocacao;

            var pauta = ObterPautaParaGerarConvocacao(reuniaoPautaID);
            if (!pauta.EhValido)
            {
                convocacao = new ReuniaoConvocacao();
                convocacao.AdicionarQuebrasDeRegra(pauta.ObterMensagens());
                return convocacao;
            }

            convocacao = new ReuniaoConvocacao(texto, MontarListaConvocados(pauta.Agenda.FinalidadeValorID, convocados, conselheirosOuIntegrantes, pessoaAreaPresidenteID, usuarioLogado.UsuarioID), usuarioLogado.UsuarioID) { Pauta = pauta };
            if (!convocacao.EstadoValido()) return convocacao;

            pauta.ConvocacaoValida = convocacao;
            if (_repository.Inserir(convocacao))
                convocacao.AdicionarMensagemDeSucesso("Convocação gerada com sucesso!");
            else
                convocacao.AdicionarQuebraDeRegra("Não foi possível gerar a convocação!");

            return convocacao;
        }

        public ReuniaoConvocacao ObterParaAlterar(int reuniaoConvocacaoID)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.VerificaSePodeSerAlterada();
            return convocacao;
        }

        public ReuniaoConvocacao Alterar(int reuniaoConvocacaoID, string texto, List<ReuniaoConvocado> convocados, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.Alterar(texto, MontarListaConvocados(convocacao.Pauta.Agenda.FinalidadeValorID, convocados, conselheirosOuIntegrantes, pessoaAreaPresidenteID, usuarioLogado.UsuarioID), usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            if (_repository.Atualizar(convocacao))
            {
                convocacao = convocacao.Pauta.ConvocacaoValida;
                convocacao.AdicionarMensagemDeSucesso("Convocação alterada com sucesso!");
            }
            else
                convocacao.AdicionarQuebraDeRegra("Não foi possível alterar a convocação!");

            return convocacao;
        }

        public ReuniaoConvocacao AdicionarConvocados(int reuniaoConvocacaoID, ReuniaoConvocado convocado, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            if (convocado == null && !conselheirosOuIntegrantes.Any() && !pessoaAreaPresidenteID.HasValue)
            {
                convocacao.AdicionarQuebraDeRegra("Obrigatório informar ao menos um convocado!");
                return convocacao;
            }

            var convocados = MontarListaConvocados(convocacao.Pauta.Agenda.FinalidadeValorID, convocado != null ? new List<ReuniaoConvocado> { convocado } : new List<ReuniaoConvocado>(), conselheirosOuIntegrantes, pessoaAreaPresidenteID, usuarioLogado.UsuarioID);

            convocados.ForEach(c => convocacao.AdicionarConvocado(c));
            if (!convocacao.EhValido) return convocacao;

            var msgPlural = convocados.Count > 1 ? "s" : string.Empty;
            if (_repository.Atualizar(convocacao))
                convocacao.AdicionarMensagemDeSucesso($"Convocado{msgPlural} {string.Join(", ", convocados.Select(c => c.Usuario?.Nome ?? c.PessoaFisica?.Nome))} adicionado{msgPlural} com sucesso!");
            else
                convocacao.AdicionarQuebraDeRegra($"Não foi possível adicionar o{msgPlural} convocado{msgPlural} {string.Join(", ", convocados.Select(c => c.Usuario?.Nome ?? c.PessoaFisica?.Nome))}!");

            return convocacao;
        }

        public ReuniaoConvocacao CancelarConvocado(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.CancelarConvocado(id, usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            var convocadoCancelado = convocacao.Convocados.FirstOrDefault(c => c.Id == id);
            if (_repository.Atualizar(convocacao))
                convocacao.AdicionarMensagemDeSucesso($"Convocado {convocadoCancelado?.Nome} cancelado com sucesso!");
            else
                convocacao.AdicionarQuebraDeRegra($"Não foi possível cancelar o convocado {convocadoCancelado?.Nome}!");

            return convocacao;
        }

        public ReuniaoConvocacao SolicitarConvocacaoSuplente(int reuniaoConvocacaoID, Guid id, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.AdicionarConvocadoSuplente(id, usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            var convocadoSuplente = convocacao.ConvocadosAtivos.FirstOrDefault(c => c.ReuniaoConvocadoEfetivoID == convocacao.ConvocadosAtivos.FirstOrDefault(x => x.Id == id).ReuniaoConvocadoID);
            if (_repository.Atualizar(convocacao))
                convocacao.AdicionarMensagemDeSucesso($"Suplente {convocadoSuplente?.Nome} convocado com sucesso!");
            else
                convocacao.AdicionarQuebraDeRegra($"Não foi possível convocado o suplente {convocadoSuplente?.Nome}!");

            return convocacao;
        }

        public ReuniaoConvocacao ObterPorID(int reuniaoPautaID)
        {
            var pauta = _repository.ObterPorID(reuniaoPautaID);
            if (pauta != null) return pauta;

            pauta = new ReuniaoConvocacao();
            pauta.AdicionarQuebraDeRegra("Não foi possível localizar a convocação!");
            return pauta;
        }

        private List<ReuniaoConvocado> MontarListaConvocados(EFinalidadeReuniao finalidadeValorID, List<ReuniaoConvocado> convocados, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, int usuarioID)
        {
            var listaConvocados = new List<ReuniaoConvocado>();
            convocados.ForEach(convocado => listaConvocados.Add(convocado.PessoaFisicaID.HasValue ? new ReuniaoConvocado(convocado.PessoaFisicaID.Value, _pessoaFisicaRepository.ObterPorID(convocado.PessoaFisicaID.Value), convocado.Descricao, usuarioID) : new ReuniaoConvocado(convocado.Nome, convocado.Email, convocado.Descricao, usuarioID)));

            if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(finalidadeValorID))
                conselheirosOuIntegrantes.ForEach(profissionalSistemaConselheiroID => listaConvocados.Add(new ReuniaoConvocado(profissionalSistemaConselheiroID, _conselheiroRepository.ObterPorID(profissionalSistemaConselheiroID), usuarioID)));
            else if (new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Comissão }.Contains(finalidadeValorID))
                conselheirosOuIntegrantes.ForEach(pessoaAreaID => listaConvocados.Add(new ReuniaoConvocado(_pessoaAreaRepository.ObterPorID(pessoaAreaID), usuarioID)));

            if (pessoaAreaPresidenteID.HasValue) listaConvocados.Add(new ReuniaoConvocado(_pessoaAreaRepository.ObterPorID(pessoaAreaPresidenteID.Value), usuarioID));

            return listaConvocados;
        }
        private ReuniaoPauta ObterPautaPorID(int reuniaoPautaID)
        {
            var pauta = _pautaRepository.ObterPorID(reuniaoPautaID);
            if (pauta != null) return pauta;

            pauta = new ReuniaoPauta();
            pauta.AdicionarQuebraDeRegra("Não foi possível localizar a pauta!");
            return pauta;
        }
    }
}