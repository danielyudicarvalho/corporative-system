namespace Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema
{
    using System.Linq;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Endereco;
    using Financeiro.Anuidade.Empresa;
    using System;
    using System.Collections.Generic;

    internal class EmpresaSistemaBuilder
    {
        private int? _pessoaPaiID;
        private string _razaoSocial;
        private string _inscricaoEstadual;
        private string _inscricaoMunicipal;
        private int? _naturezaJuridicaID;
        private bool _ehMatriz;
        private EUF? _unidadeFederativaCartorioJuntaID;
        private string _objetoSocial;
        private bool _capitalSocialInformadoNaMatriz;
        private decimal? _capitalSocial;
        private bool _possuiEngenhariaOuAgronomiaNaRazaoSocial;
        private long? _quantidadeCotas;
        private int _tipoEmpresaValorID;
        private DateTime? _dataAbertura;
        private DateTime? _dataFechamento;
        private string _numeroRegistro;
        private string _numeroVisto;
        private string _numeroRegistroOrigem;
        private EUFForaMS? _ufRegistroOrigemID;
        private int? _pontuacao;
        private string _restricao;
        private DateTime? _dataEmissaoVisto;
        private DateTime? _dataValidadeVisto;
        private EMotivoSituacaoEmpresaSistema? _motivoSituacaoValorID;
        private ETipoEmpresaSistema _tipoEmpresaSistemaValorID;
        private DateTime? _dataRegistro;
        private ESituacaoEmpresaSistema _situacaoEmpresaSistemaValorID;
        private string _nome;
        private string _cpfCnpj;
        private string _email;
        private int _pessoaID;
        private PessoaJuridica _matriz;
        private NaturezaJuridica _naturezaJuridica;
        private readonly List<Restricao> _restricoes = new List<Restricao>();
        private readonly List<AnuidadeEmpresa> _anuidades = new List<AnuidadeEmpresa>();
        private readonly List<Endereco> _enderecos = new List<Endereco>();
        private readonly List<Telefone> _telefones = new List<Telefone>();
        private readonly List<AnuidadeCobranca> _anuidadeCobrancas = new List<AnuidadeCobranca>();
        private readonly List<ComponenteEmpresa> _componentes = new List<ComponenteEmpresa>();
        private readonly List<AtividadeEconomicaPessoaJuridica> _atividadesEconomicas = new List<AtividadeEconomicaPessoaJuridica>();
        private readonly List<QuadroTecnico> _quadrosTecnicos = new List<QuadroTecnico>();

        internal static EmpresaSistemaBuilder CriarUmaNovaEmpresa()
        {
            return new EmpresaSistemaBuilder();
        }

        internal EmpresaSistemaBuilder ComMatriz(EmpresaSistema matriz)
        {
            _matriz = matriz;
            return this;
        }

        internal EmpresaSistemaBuilder ComNaturezaJuridica(NaturezaJuridica naturezaJuridica)
        {
            _naturezaJuridica = naturezaJuridica;
            return this;
        }

        internal EmpresaSistemaBuilder ComPessoaPaiID(int pessoaPaiID)
        {
            _pessoaPaiID = pessoaPaiID;
            return this;
        }

        internal EmpresaSistemaBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal EmpresaSistemaBuilder ComInscricaoEstadual(string inscricaoEstadual)
        {
            _inscricaoEstadual = inscricaoEstadual;
            return this;
        }

        internal EmpresaSistemaBuilder ComInscricaoMunicipal(string inscricaoMunicipal)
        {
            _inscricaoMunicipal = inscricaoMunicipal;
            return this;
        }

        internal EmpresaSistemaBuilder ComNaturezaJuridicaID(int naturezaJuridicaID)
        {
            _naturezaJuridicaID = naturezaJuridicaID;
            return this;
        }

        internal EmpresaSistemaBuilder ÉMatriz()
        {
            _ehMatriz = true;
            return this;
        }

        internal EmpresaSistemaBuilder ComUnidadeFederativaCartorioJunta(EUF unidadeFederativaCartorioJuntaID)
        {
            _unidadeFederativaCartorioJuntaID = unidadeFederativaCartorioJuntaID;
            return this;
        }

        internal EmpresaSistemaBuilder ComObjetoSocial(string objetoSocial)
        {
            _objetoSocial = objetoSocial;
            return this;
        }

        internal EmpresaSistemaBuilder ComCapitalSocialInformadoNaMatriz()
        {
            _capitalSocialInformadoNaMatriz = true;
            return this;
        }

        internal EmpresaSistemaBuilder ComCapitalSocial(decimal capitalSocial)
        {
            _capitalSocial = capitalSocial;
            return this;
        }

        internal EmpresaSistemaBuilder ComEngenhariaOuAgronomiaNaRazaoSocial()
        {
            _possuiEngenhariaOuAgronomiaNaRazaoSocial = true;
            return this;
        }

        internal EmpresaSistemaBuilder ComQuantidadeCotas(long quantidadeCotas)
        {
            _quantidadeCotas = quantidadeCotas;
            return this;
        }

        internal EmpresaSistemaBuilder ComTipoEmpresa(ETipoEmpresa tipoEmpresaValorID)
        {
            _tipoEmpresaValorID = (int)tipoEmpresaValorID;
            return this;
        }

        internal EmpresaSistemaBuilder ComDataAbertura(DateTime dataAbertura)
        {
            _dataAbertura = dataAbertura;
            return this;
        }

        internal EmpresaSistemaBuilder ComDataFechamento(DateTime dataFechamento)
        {
            _dataFechamento = dataFechamento;
            return this;
        }

        internal EmpresaSistemaBuilder ComDataRegistro(DateTime dataRegistro)
        {
            _dataRegistro = dataRegistro;
            return this;
        }

        internal EmpresaSistemaBuilder ComTipoEmpresaSistema(ETipoEmpresaSistema tipoEmpresaSistemaValorID)
        {
            _tipoEmpresaSistemaValorID = tipoEmpresaSistemaValorID;
            return this;
        }

        internal EmpresaSistemaBuilder ComMotivoSituacao(EMotivoSituacaoEmpresaSistema motivoSituacaoValorID)
        {
            _motivoSituacaoValorID = motivoSituacaoValorID;
            return this;
        }

        internal EmpresaSistemaBuilder ComDataValidadeVisto(DateTime dataValidadeVisto)
        {
            _dataValidadeVisto = dataValidadeVisto;
            return this;
        }

        internal EmpresaSistemaBuilder ComDataEmissaoVisto(DateTime dataEmissaoVisto)
        {
            _dataEmissaoVisto = dataEmissaoVisto;
            return this;
        }

        internal EmpresaSistemaBuilder ComRestricao(string restricao)
        {
            _restricao = restricao;
            return this;
        }

        internal EmpresaSistemaBuilder ComPontuacao(int pontuacao)
        {
            _pontuacao = pontuacao;
            return this;
        }

        internal EmpresaSistemaBuilder ComNumeroRegistroOrigem(EUFForaMS ufRegistroOrigemID)
        {
            _ufRegistroOrigemID = ufRegistroOrigemID;
            return this;
        }

        internal EmpresaSistemaBuilder ComNumeroRegistroOrigem(string numeroRegistroOrigem)
        {
            _numeroRegistroOrigem = numeroRegistroOrigem;
            return this;
        }

        internal EmpresaSistemaBuilder ComNumeroVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal EmpresaSistemaBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal EmpresaSistemaBuilder ComSituacao(ESituacaoEmpresaSistema situacaoEmpresaSistema)
        {
            _situacaoEmpresaSistemaValorID = situacaoEmpresaSistema;
            return this;
        }

        internal EmpresaSistemaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal EmpresaSistemaBuilder ComCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal EmpresaSistemaBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal EmpresaSistemaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarAnuidade(AnuidadeEmpresa anuidadeEmpresa)
        {
            _anuidades.Add(anuidadeEmpresa);
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarQuadroTecnico(QuadroTecnico quadroTecnico)
        {
            _quadrosTecnicos.Add(quadroTecnico);
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarTelefone(Telefone telefone)
        {
            _telefones.Add(telefone);
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarAtividadeEconomica(AtividadeEconomicaPessoaJuridica atividadeEconomica)
        {
            _atividadesEconomicas.Add(atividadeEconomica);
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarComponenteEmpresa(ComponenteEmpresa componenteEmpresa)
        {
            _componentes.Add(componenteEmpresa);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadePrimeiraAnuidadeEmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var primeiraAnuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            primeiraAnuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(primeiraAnuidadeEmAberto);
            _anuidades.Add(primeiraAnuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadeRenegociacaoEmAberto(int exercicioAnuidade, decimal valorAnuidade)
        {
            var anuidadeDeRenegociacaoEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .DeRenegociacaoComDuasAnuidadesRenegociadas(exercicioAnuidade, valorAnuidade)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeDeRenegociacaoEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeDeRenegociacaoEmAberto);
            _anuidades.Add(anuidadeDeRenegociacaoEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComQuatroAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 3)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComTrêsAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComDuasAnuidadesEmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);

            anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComPagamentoIniciadoEmAberto(int exercicioAnuidade)
        {
            var data = new DateTime(exercicioAnuidade, 1, 1);
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComPagamentoIniciadoEmAberto(data)
                .SendoDeParcelamento()
                .ComDataDePagamento(data)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            anuidadeEmAberto.Titulo.Saldo = 10;
            anuidadeEmAberto.Titulo.SituacaoValorID = ESituacaoTitulo.ATIVO;
            anuidadeEmAberto.Titulo.Guias.Clear();
            anuidadeEmAberto.ParcelasAtivas.ToList().ForEach(p => p.Guias.ToList().ForEach(g => anuidadeEmAberto.Titulo.Guias.Add(g)));
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadeDoExercicioEmAberto(decimal valorAnuidade, int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(valorAnuidade, exercicioAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder ComTelefoneCelular()
        {
            var telefoneCelular = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("99999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                .ComOperadora(EOperadora.CLARO)
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .ComSituacao(ESituacaoTelefone.ATIVO)
                .Criar();

            _telefones.Add(telefoneCelular);
            return this;
        }

        internal EmpresaSistemaBuilder ComEnderecoDeCorrespondencia()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUnidadeFederativaID((int)EUF.MS)
                .ComUf(EUF.MS.Descricao())
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Município")
                .ComMunicipioID(1)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var enderecoDeCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Bairro")
                .ComLogradouro("Logradouro")
                .ComCep("99999999")
                .ComComplemento("Complemento")
                .ComNumero("123456")
                .ComMunicipio(municipio)
                .Criar();

            _enderecos.Add(enderecoDeCorrespondencia);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadeDoExercicioQuitada(int exercicioAnuidade, decimal valorAnuidade)
        {
            var anuidadeQuitada = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Quite(valorAnuidade)
                .Criar();
            anuidadeQuitada.Titulo.AnuidadesEmpresa.Add(anuidadeQuitada);
            _anuidades.Add(anuidadeQuitada);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadeDoExercicioQuitadaManualmente(int exercicioAnuidade, decimal valorAnuidade, DateTime dataBaixa)
        {
            var anuidadeQuitada = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .QuiteManualmente(valorAnuidade, dataBaixa)
                .Criar();
            anuidadeQuitada.Titulo.AnuidadesEmpresa.Add(anuidadeQuitada);
            _anuidades.Add(anuidadeQuitada);
            return this;
        }

        internal EmpresaSistemaBuilder ComAnuidadeDoExercicioSemBoleto(int exercicioAnuidade)
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAnuidadeEmpresaID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(exercicioAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(0)
                .EmAbertoSemBoleto()
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            _anuidades.Add(anuidadeEmAberto);
            return this;
        }

        internal EmpresaSistemaBuilder AdicionarAnuidadeCobranca(AnuidadeCobranca anuidadeCobranca)
        {
            _anuidadeCobrancas.Add(anuidadeCobranca);
            return this;
        }

        internal EmpresaSistemaBuilder ComRestricaoValida(ETipoRestricao tipoRestricao)
        {
            _restricoes.Add(new Restricao {  Tipos  = new List<Valor> {new Valor {ValorID = tipoRestricao.ToInt32()}}, SituacaoValorID = ESituacaoRestricao.ATIVO });
            return this;
        }

        internal EmpresaSistema Criar()
        {
            var empresa = new EmpresaSistema
            {
                Nome = _nome,
                CpfCnpj = _cpfCnpj,
                Email = _email,
                PessoaID = _pessoaID,
                SituacaoEmpresaSistemaValorID = _situacaoEmpresaSistemaValorID,
                NumeroRegistro = _numeroRegistro,
                NumeroRegistroOrigem = _numeroRegistroOrigem,
                NumeroVisto = _numeroVisto,
                DataValidadeVisto = _dataValidadeVisto,
                UFRegistroOrigemID = _ufRegistroOrigemID,
                Pontuacao = _pontuacao,
                Restricao = _restricao,
                DataEmissaoVisto = _dataEmissaoVisto,
                MotivoSituacaoValorID = _motivoSituacaoValorID,
                TipoEmpresaSistemaValorID = _tipoEmpresaSistemaValorID,
                DataRegistro = _dataRegistro,
                PessoaPaiID = _pessoaPaiID,
                RazaoSocial = _razaoSocial,
                InscricaoEstadual = _inscricaoEstadual,
                InscricaoMunicipal = _inscricaoMunicipal,
                NaturezaJuridicaID = _naturezaJuridicaID,
                EhMatriz = _ehMatriz,
                UnidadeFederativaCartorioJuntaID = _unidadeFederativaCartorioJuntaID,
                ObjetoSocial = _objetoSocial,
                CapitalSocialInformadoNaMatriz = _capitalSocialInformadoNaMatriz,
                CapitalSocial = _capitalSocial,
                PossuiEngenhariaOuAgronomiaNaRazaoSocial = _possuiEngenhariaOuAgronomiaNaRazaoSocial,
                QuantidadeCotas = _quantidadeCotas,
                TipoEmpresaValorID = (ETipoEmpresa)_tipoEmpresaValorID,
                DataAbertura = _dataAbertura,
                DataFechamento = _dataFechamento,
                NaturezaJuridica = _naturezaJuridica ?? new NaturezaJuridica { NaturezaJuridicaID = 1 },
                Matriz = _matriz,
                AnuidadesEmpresa = _anuidades,
                Enderecos = _enderecos,
                Telefones = _telefones,
                AtividadesEconomicas = _atividadesEconomicas,
                ProfissionaisQuadroTecnico = _quadrosTecnicos,
                Componentes = _componentes,
                AnuidadeCobrancas = _anuidadeCobrancas,
                Restricoes = _restricoes
            };

            foreach (var anuidadeEmpresa in empresa.AnuidadesEmpresa) anuidadeEmpresa.EmpresaSistema = empresa;
            foreach (var cobrancaAnuidade in empresa.AnuidadeCobrancas) cobrancaAnuidade.EmpresaSistema = empresa;

            return empresa;
        }
    }
}