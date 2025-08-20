namespace Domain.Logic.Entities.Administracao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF;
    using ConstantTypes;
    using DepartamentoAssessoriaTecnica;
    using GestaoPessoal.Colaborador;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class PessoaArea : Auditor
    {
        public PessoaArea() { }

        internal PessoaArea(int areaID, int cargoID, DateTime dataInicio, DateTime? dataPrevisaoTermino)
        {
            AreaID = areaID;
            CargoID = cargoID;
            DataInicio = dataInicio;
            DataPrevisaoTermino = dataPrevisaoTermino;
        }

        public PessoaArea(PessoaArea pessoaArea, int usuarioID)
        {
            AreaID = pessoaArea.AreaID;
            CargoID = pessoaArea.CargoID;
            DataInicio = pessoaArea.DataInicio;
            DataPrevisaoTermino = pessoaArea.DataPrevisaoTermino;
            ConfigurarUsuarioDataCadastro(usuarioID);

            foreach (var ramal in pessoaArea.Ramais)
                AdicionarRamal(ramal, usuarioID);
        }

        public int PessoaAreaID { get; set; }
        public int PessoaID { get; set; }
        public int AreaID { get; set; }
        public int? CargoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public DateTime? DataPrevisaoTermino { get; set; }

        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Area Area { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual PessoaFisica Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ColaboradorAreaLotacaoRamal> Ramais { get; set; } = new List<ColaboradorAreaLotacaoRamal>();
        public virtual ICollection<Relato> Relatos { get; set; } = new List<Relato>();

        public IEnumerable<ColaboradorAreaLotacaoRamal> RamaisAtivos => Ramais.Where(r => r.SituacaoValorID == ESituacaoColaboradorAreaLotacaoRamal.ATIVO);
        public string PessoaNome => Pessoa?.Nome;


        public bool CargoPermiteInformarSuplente()
        {
            return Cargo?.PossuiSuplente(AreaID) ?? false;
        }

        public bool EstaFinalizada()
        {
            return DataFinal.HasValue;
        }

        public string ObterCargoComNome()
        {
            return $"{Cargo?.Nome} - {Pessoa?.Nome}";
        }

        public int ObterCargoIdDoSuplente()
        {
            return Cargo?.AreasAtivas(AreaID).LastOrDefault()?.Filhos
                       ?.LastOrDefault(x => x.SituacaoValorID == ESituacaoCargo.ATIVO)?.CargoID ?? 0;
        }

        public void Editar(PessoaArea pessoaArea, int usuarioID)
        {
            if (EstaFinalizada()) return;

            AreaID = pessoaArea.AreaID;
            CargoID = pessoaArea.CargoID;
            DataInicio = pessoaArea.DataInicio;
            DataFinal = pessoaArea.DataFinal;
            DataPrevisaoTermino = pessoaArea.DataPrevisaoTermino;
            AtualizarRamais(pessoaArea.Ramais.ToList(), usuarioID);

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void AdicionarRamal(ColaboradorAreaLotacaoRamal ramal, int usuarioID)
        {
            if (VerificaSeJaPossuiRamalAtivo(ramal.Ramal)) return;

            ramal.ConfigurarCamposInsercao(usuarioID);

            if (ramal.EstadoValido())
                Ramais.Add(ramal);
            else
            {
                AdicionarMensagens(ramal.ObterMensagens());
                EhValido = false;
            }
        }

        internal void Finalizar(DateTime dataFinal, int usuarioID)
        {
            if (EstaFinalizada()) return;

            foreach (var ramal in RamaisAtivos)
            {
                ramal.Cancelar(usuarioID);
                if (ramal.EhValido) continue;

                AdicionarMensagens(ramal.ObterMensagens());
                EhValido = false;
                break;
            }

            DataFinal = dataFinal;
            InformarUsuarioDataAtualizacao(usuarioID);

            ValidarFinalizar();
        }

        public override bool EstadoValido()
        {

            if (AreaID == 0)
                AdicionarQuebraDeRegra("Informe a área!");

            if (CargoID == 0)
                AdicionarQuebraDeRegra("Informe o cargo!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a data de inicio!");

            if (DataInicio > Today)
                AdicionarQuebraDeRegra("A data de inicio não pode ser maior que a data atual!");

            if (DataInicio > DataFinal)
                AdicionarQuebraDeRegra("A data de final não pode ser menor que a data de início!");

            VerificaSeDataFinalEhMenorQueDataInicio();

            ValidarDataPrevisaoDeTermino();

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");


            return EhValido;
        }

        private bool VerificaSeJaPossuiRamalAtivo(int ramal)
        {
            if (RamaisAtivos.Any(x => x.Ramal == ramal))
                AdicionarQuebraDeRegra($"Ramal {ramal} já foi informado!");

            return !EhValido;
        }
        private void AtualizarRamais(List<ColaboradorAreaLotacaoRamal> ramais, int usuarioID)
        {
            foreach (var ramal in ramais)
                AdicionarRamal(ramal, usuarioID);

            foreach (var ramal in RamaisAtivos.Where(x => ramais.All(t => t.Ramal != x.Ramal)))
            {
                ramal.Cancelar(usuarioID);
                if (ramal.EhValido) continue;

                AdicionarMensagens(ramal.ObterMensagens());
                EhValido = false;
                break;
            }
        }
        private void ValidarFinalizar()
        {
            if (DataFinal == null || DataFinal == MinValue)
                AdicionarQuebraDeRegra("A Data Final não foi informada!");

            VerificaSeDataFinalEhMenorQueDataInicio();

            VerificaSeDataAtualizacaoEUsuarioAtualizacaoForamInformados();

        }
        private void VerificaSeDataAtualizacaoEUsuarioAtualizacaoForamInformados()
        {
            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
                AdicionarQuebraDeRegra("Usuário de Atualização não foi informado!");

            if (DataAtualizacao == null || DataAtualizacao == MinValue)
                AdicionarQuebraDeRegra("Data de atualização não foi informado!");
        }
        private void VerificaSeDataFinalEhMenorQueDataInicio()
        {
            if (DataInicio > DataFinal)
                AdicionarQuebraDeRegra("A data de final não pode ser menor que a data de início!");
        }
        private void ValidarDataPrevisaoDeTermino()
        {
            if (DataPrevisaoTermino == MinValue)
                AdicionarQuebraDeRegra("Informe uma data de previsão de término válida!");

            if (DataPrevisaoTermino.HasValue && DataPrevisaoTermino < DataInicio)
                AdicionarQuebraDeRegra("A data de previsão de término não pode ser menor que a data de início!");
        }        
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void ConfigurarUsuarioDataCadastro(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}