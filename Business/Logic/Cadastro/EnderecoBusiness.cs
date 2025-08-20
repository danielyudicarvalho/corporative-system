namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EnderecoBusiness : BaseBusiness<Endereco>
    {
        private readonly IEnderecoRepository repository;

        public EnderecoBusiness()
        {
            repository = new EnderecoRepository();
        }

        public bool Validar()
        {
            return EstadoValido();
        }

        public Endereco Obter(int id)
        {
            return repository.Obter(x => x.EnderecoID == id);
        }

        public void RemoverEndereco(ref List<Endereco> enderecos, int indice)
        {
            var remover = enderecos[indice];
            enderecos.Remove(remover);
            PreencherMunicipio(ref enderecos);
        }

        public void AdicionarEndereco(ref List<Endereco> enderecos)
        {
            if (!EstadoValido()) return;

            if (enderecos.Any(x => x.Cep == Entidade.Cep.RemoveMascara() && x.Numero == Entidade.Numero && x.TipoEnderecoValorID == Entidade.TipoEnderecoValorID))
            {
                AdicionarMensagem("Já existe um endereço com esse mesmo CEP, Número e Tipo de Endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.Cep = Entidade.Cep.RemoveMascara();
            Entidade.SituacaoValorID = ESituacaoEndereco.ATIVO;
            enderecos.Add(Entidade);
            PreencherMunicipio(ref enderecos);
        }

        public void PreencherMunicipio(ref List<Endereco> enderecos)
        {
            if (!enderecos.Any()) return;

            var municipioBusiness = new MunicipioBusiness();

            foreach (var item in enderecos)
                item.Municipio = municipioBusiness.Obter(item.MunicipioID);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o Endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return false;
            }

            if (Entidade.EstadoValido()) return EhValido;

            AdicionarMensagens(Entidade.ObterMensagens());
            EhValido = false;
            return EhValido;
        }

        public bool Pertence(int enderecoID, int pessoaID)
        {
            var endereco = Obter(enderecoID);
            if (endereco == null)
            {
                AdicionarMensagem("Endereço não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (endereco.PessoaID == pessoaID) return EhValido;

            AdicionarMensagem("Endereço não pertence a pessoa informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            return EhValido = false;
        }

        public bool EhdoMS(int enderecoID)
        {
            var endereco = Obter(enderecoID);
            if (endereco == null)
            {
                AdicionarMensagem("Endereço não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (endereco.Municipio.UnidadeFederativaID == (int) EUF.MS) return EhValido;

            AdicionarMensagem("Endereço não pertence ao estado de MS!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            return EhValido = false;
        }
    }
}