namespace Domain.Logic.Services.Reuniao.Pauta
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;
    using Interfaces.Repository.Modules.Reuniao.Pauta;
    using Interfaces.Service.Modules.Reuniao.Pauta;

    public class ReuniaoConfiguradorPautaService : BaseService<ReuniaoConfiguradorPauta>, IReuniaoConfiguradorPautaService
    {
        private new readonly IReuniaoConfiguradorPautaRepository _repository;

        public ReuniaoConfiguradorPautaService(IReuniaoConfiguradorPautaRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public ReuniaoConfiguradorPauta Inserir(EFinalidadeReuniao finalidadeValorID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int? reuniaoConfiguradorPautaPaiID, UsuarioLogado usuarioLogado)
        {
            var configuradorPauta = reuniaoConfiguradorPautaPaiID.HasValue ? new ReuniaoConfiguradorPauta(_repository.ObterPorID(reuniaoConfiguradorPautaPaiID.Value), finalidadeValorID, descricao, sequencia, deveHaverVotacao, tipoVotacaoValorID, usuarioLogado.UsuarioID) : new ReuniaoConfiguradorPauta(finalidadeValorID, descricao, sequencia, deveHaverVotacao, tipoVotacaoValorID, usuarioLogado.UsuarioID);
            if (!configuradorPauta.EstadoValido()) return configuradorPauta;

            configuradorPauta = VerificaSeSequenciaJaEstaSendoUtilizada(configuradorPauta);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            if (_repository.Inserir(configuradorPauta))
                configuradorPauta.AdicionarMensagemDeSucesso($"Configurador de pauta {configuradorPauta.Descricao} cadastrado com sucesso!");
            else
                configuradorPauta.AdicionarQuebraDeRegra("Não foi possível cadastrar o configurador de pauta!");

            return configuradorPauta;
        }

        public ReuniaoConfiguradorPauta ObterParaEditar(int reuniaoConfiguradorPautaID)
        {
            var configuradorPauta = ObterPorID(reuniaoConfiguradorPautaID);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            configuradorPauta.VerificaSePodeSerEditado();
            return configuradorPauta;
        }

        public ReuniaoConfiguradorPauta Editar(int reuniaoConfiguradorPautaID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, UsuarioLogado usuarioLogado)
        {
            var configuradorPauta = ObterPorID(reuniaoConfiguradorPautaID);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            configuradorPauta.Editar(descricao, sequencia, deveHaverVotacao, tipoVotacaoValorID, usuarioLogado.UsuarioID);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            configuradorPauta = VerificaSeSequenciaJaEstaSendoUtilizada(configuradorPauta);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            if (_repository.Atualizar(configuradorPauta))
                configuradorPauta.AdicionarMensagemDeSucesso($"Configurador de pauta {configuradorPauta.Descricao} editado com sucesso!");
            else
                configuradorPauta.AdicionarQuebraDeRegra("Não foi possível editar o configurador de pauta!");

            return configuradorPauta;
        }

        public ReuniaoConfiguradorPauta Cancelar(int reuniaoConfiguradorPautaID, UsuarioLogado usuarioLogado)
        {
            var configuradorPauta = ObterPorID(reuniaoConfiguradorPautaID);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            configuradorPauta.Cancelar(usuarioLogado.UsuarioID);
            if (!configuradorPauta.EhValido) return configuradorPauta;

            if (_repository.Atualizar(configuradorPauta))
                configuradorPauta.AdicionarMensagemDeSucesso($"Configurador de pauta {configuradorPauta.Descricao} cancelado com sucesso!");
            else
                configuradorPauta.AdicionarQuebraDeRegra("Não foi possível cancelar o configurador de pauta!");

            return configuradorPauta;
        }

        private ReuniaoConfiguradorPauta ObterPorID(int reuniaoConfiguradorPautaID)
        {
            var configuradorPauta = _repository.ObterPorID(reuniaoConfiguradorPautaID);
            if (configuradorPauta != null) return configuradorPauta;

            configuradorPauta = new ReuniaoConfiguradorPauta();
            configuradorPauta.AdicionarQuebraDeRegra("Não foi possível localizar o configurador de pauta!");
            return configuradorPauta;
        }
        private ReuniaoConfiguradorPauta VerificaSeSequenciaJaEstaSendoUtilizada(ReuniaoConfiguradorPauta configurador)
        {
            if (configurador.ReuniaoConfiguradorPautaPaiID.HasValue)
            {
                if (!_repository.ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(configurador.ReuniaoConfiguradorPautaID, configurador.ReuniaoConfiguradorPautaPaiID ?? 0, configurador.FinalidadeValorID, configurador.Sequencia)) return configurador;

                configurador.AdicionarQuebraDeRegra($"A sequência {configurador.Sequencia} para a finalidade {configurador.FinalidadeValorID.Descricao()} do configurador pai {configurador.ConfiguradorPai?.Descricao} já está sendo utilizada por outro configurador de pauta!");
                return configurador;
            }

            if (!_repository.ExisteSequenciaParaConfiguradorDePautaAtivo(configurador.ReuniaoConfiguradorPautaID, configurador.FinalidadeValorID, configurador.Sequencia)) return configurador;

            configurador.AdicionarQuebraDeRegra($"A sequência {configurador.Sequencia} para a finalidade {configurador.FinalidadeValorID.Descricao()} já está sendo utilizada por outro configurador de pauta!");
            return configurador;
        }
    }
}