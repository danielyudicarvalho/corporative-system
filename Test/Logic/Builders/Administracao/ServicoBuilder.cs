namespace Test.Logic.Builders.Administracao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Ouvidoria;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;
    internal class ServicoBuilder
    {
        private int _servicoID;
        private int _areaID;
        private int _horaPrevistaAtendimento;
        private ESituacao _situacaoValorID;
        private bool _anexoObrigatorio;
        private bool _ehServicoInterno;
        private bool _ehServicoExterno;
        private bool _ehProfissionalEmpresa;
        private bool _ehAutomatico;
        private bool _ehProcessoAdministrativo;
        private bool _temMotivo;
        private bool _ehTarefa;
        private string _descricao;
        private ETipoPessoa? _tipoPessoaValorID;
        private Area _area;
        private readonly List<Area> _areasPermitidas = new List<Area>();
        private readonly List<Usuario> _usuariosPermitidos = new List<Usuario>();
        private readonly List<ServicoAnexo> _servicoAnexos = new List<ServicoAnexo>();
        private readonly List<ManifestoTipo> _manifestoTipos = new List<ManifestoTipo>();
        private readonly List<ServicoCriterioCobranca> _servicosCriterioCobranca = new List<ServicoCriterioCobranca>();
        private readonly List<ProcessoAdministrativo> _processoAdministrativosServicos = new List<ProcessoAdministrativo>();
        private readonly IList<ServicoAprovador> aprovadores =  new List<ServicoAprovador>();

        private readonly List<Solicitacao> _solicitacoes = new List<Solicitacao>();
        internal static ServicoBuilder CriarUmNovoServico()
        {
            return new ServicoBuilder();
        }

        internal ServicoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal ServicoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal ServicoBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal ServicoBuilder ComHoraPrevistaAtendimento(int horaPrevistaAtendimento)
        {
            _horaPrevistaAtendimento = horaPrevistaAtendimento;
            return this;
        }

        internal ServicoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ServicoBuilder ComAprovacaoGerente()
        {
            aprovadores.Add(new ServicoAprovador(_areaID, ECargo.GERENTE.ToInt32(), 1, 1));
            return this;
        }

        internal ServicoBuilder ComAprovacaoSuperitendente()
        {
            aprovadores.Add(new ServicoAprovador(EArea.SUPERINTENDÊNCIA.ToInt32(), ECargo.SUPERINTENDENTE.ToInt32(), 2, 1));
            return this;
        }

        internal ServicoBuilder ComAprovacaoPresidente()
        {
            aprovadores.Add(new ServicoAprovador(EArea.PRESIDÊNCIA.ToInt32(), ECargo.PRESIDENTE.ToInt32(), 3, 1));
            return this;
        }

        internal ServicoBuilder ComAnexoObrigatorio()
        {
            _anexoObrigatorio = true;
            return this;
        }

        internal ServicoBuilder SendoServicoInterno()
        {
            _ehServicoInterno = true;
            return this;
        }

        internal ServicoBuilder SendoServicoExterno()
        {
            _ehServicoExterno = true;
            return this;
        }

        internal ServicoBuilder SendoProfissionalEmpresa()
        {
            _ehProfissionalEmpresa = true;
            return this;
        }

        internal ServicoBuilder SendoAutomatico()
        {
            _ehAutomatico = true;
            return this;
        }

        internal ServicoBuilder SendoProcessoAdministrativo()
        {
            _ehProcessoAdministrativo = true;
            return this;
        }

        internal ServicoBuilder ComMotivo()
        {
            _temMotivo = true;
            return this;
        }

        internal ServicoBuilder SendoTarefa()
        {
            _ehTarefa = true;
            return this;
        }

        internal ServicoBuilder ComArprovador(int areaID,int cargoID, int ordem)
        {
            aprovadores.Add(new ServicoAprovador(areaID,cargoID,ordem,1));
            return this;
        }

        internal ServicoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ServicoBuilder ComTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            _tipoPessoaValorID = tipoPessoaValorID;
            return this;
        }

        internal ServicoBuilder AdicionarAreaPermitida(Area areaPermitida)
        {
            _areasPermitidas.Add(areaPermitida);
            return this;
        }

        internal ServicoBuilder AdicionarUsuarioPermitido(Usuario usuarioPermitido)
        {
            _usuariosPermitidos.Add(usuarioPermitido);
            return this;
        }

        internal ServicoBuilder AdicionarServicoAnexo(ServicoAnexo servicoAnexo)
        {
            _servicoAnexos.Add(servicoAnexo);
            return this;
        }

        internal ServicoBuilder AdicionarManifestoTipo(ManifestoTipo manifestoTipo)
        {
            _manifestoTipos.Add(manifestoTipo);
            return this;
        }

        internal ServicoBuilder AdicionarServicoCriterioCobranca(ServicoCriterioCobranca servicoCriterioCobranca)
        {
            _servicosCriterioCobranca.Add(servicoCriterioCobranca);
            return this;
        }

        internal ServicoBuilder AdicionarProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativosServicos.Add(processoAdministrativo);
            return this;
        }

        internal ServicoBuilder AdicionarSolicitacoes()
        {
            return this;
        }

        internal Servico Criar()
        {
            return new Servico
            {
                AnexoObrigatorio = _anexoObrigatorio,
                Area = _area,
                AreaID = _areaID,
                AreasPermitidas = _areasPermitidas,
                Descricao = _descricao,
                EhAutomatico = _ehAutomatico,
                EhProcessoAdministrativo = _ehProcessoAdministrativo,
                EhProfissionalEmpresa = _ehProfissionalEmpresa,
                EhServicoExterno = _ehServicoExterno,
                EhServicoInterno = _ehServicoInterno,
                EhTarefa = _ehTarefa,
                HoraPrevistaAtendimento = _horaPrevistaAtendimento,
                ManifestoTipos = _manifestoTipos,
                ProcessoAdministrativosServicos = _processoAdministrativosServicos,
                ServicoAnexos = _servicoAnexos,
                ServicoID = _servicoID,
                ServicosCriterioCobranca = _servicosCriterioCobranca,
                SituacaoValorID = _situacaoValorID,
                Solicitacoes = _solicitacoes,
                TemMotivo = _temMotivo,
                TipoPessoaValorID = _tipoPessoaValorID,
                UsuariosPermitidos = _usuariosPermitidos,
                Aprovadores =  aprovadores
            };
        }
    }
}