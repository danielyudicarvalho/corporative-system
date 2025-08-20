namespace Application.ViewModel.Financeiro.Boleto.WbsBancos
{
    using Base;
    using Cadastro.Componentes.Endereco;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;
    using System.Security.Cryptography;
    using System.Text;
    using static System.DateTime;

    [Serializable]
    public class BoletoWbsBancoViewModel : BaseViewModel
    {
        public EOperacaoTransmissaoBoletoBanco OperacaoTransmissaoBoleto { get; set; }
        public bool Transmitiu { get; set; }
        public int BoletoID { get; set; }
        public string CodigoCedente { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataDocumento { get; set; }
        public string CpfCnpjPagador { get; set; }
        public string NomePagador { get; set; }
        public string CnpjBeneficiario { get; set; }
        public string NomeBeneficiario { get; set; }
        public EnderecoViewModel EnderecoCorrespondencia { get; set; }
        public string NossoNumeroSemDigitoVerificador => NossoNumero?.RecortarTexto(17) ?? string.Empty;
        public string ObterLogradouroComNumero()
        {
            var numero = EnderecoCorrespondencia.Numero.RemoveCaracteresEspeciais().RemoveMascara() ?? string.Empty;

            if (string.IsNullOrEmpty(EnderecoCorrespondencia.CaixaPostal))
                return $"{EnderecoCorrespondencia.Logradouro.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(40 - numero.Length - 1)} {numero}".ToUpper();

            return $"Caixa Postal {EnderecoCorrespondencia.CaixaPostal.RemoveCaracteresEspeciais().RemoveMascara()}".RecortarTexto(40).ToUpper();
        }

        public string ObterBairro()
        {
            if (string.IsNullOrEmpty(EnderecoCorrespondencia.CaixaPostal))
            {
                var bairro  = (EnderecoCorrespondencia.Bairro.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(15) ??
                               string.Empty).ToUpper();
                if (string.IsNullOrEmpty(bairro))
                    bairro = "SB";

                return bairro;
            }

            return "Caixa Postal".ToUpper();
        }

        public string GerarXmlTransmissaoCancelamento(string usuarioWbsCaixa)
        {
            var dados = $@"<DADOS>
                                <BAIXA_BOLETO>
                                    <CODIGO_BENEFICIARIO>{CodigoCedente}</CODIGO_BENEFICIARIO>
                                    <NOSSO_NUMERO>{NossoNumeroSemDigitoVerificador}</NOSSO_NUMERO>
                                </BAIXA_BOLETO>
                            </DADOS>";

            return GerarCabecalhoXml(dados, "BAIXA_BOLETO", usuarioWbsCaixa);
        }

        public string GerarXmlTransmissao(string usuarioWbsCaixa)
        {
            var cpfCnpjTag = CpfCnpjPagador.ValidarCPF() ? "CPF" : "CNPJ";
            var nomeTag = CpfCnpjPagador.ValidarCPF() ? "NOME" : "RAZAO_SOCIAL";

            var dados = $@"<DADOS>
                            <INCLUI_BOLETO>
                               <CODIGO_BENEFICIARIO>{CodigoCedente}</CODIGO_BENEFICIARIO>
                               <TITULO>
                                  <NOSSO_NUMERO>{NossoNumeroSemDigitoVerificador}</NOSSO_NUMERO>
                                  <NUMERO_DOCUMENTO>{BoletoID}</NUMERO_DOCUMENTO>
                                  <DATA_VENCIMENTO>{DataVencimento:yyyy-MM-dd}</DATA_VENCIMENTO>
                                  <VALOR>{Valor.ToString("F").Replace(",", ".")}</VALOR>
                                  <TIPO_ESPECIE>99</TIPO_ESPECIE>
                                  <FLAG_ACEITE>S</FLAG_ACEITE>
                                  <DATA_EMISSAO>{DataDocumento:yyyy-MM-dd}</DATA_EMISSAO>
                                  <JUROS_MORA>
                                     <TIPO>ISENTO</TIPO>
                                     <DATA>{DataDocumento:yyyy-MM-dd}</DATA>
                                     <VALOR>0</VALOR>
                                  </JUROS_MORA>
                                  <VALOR_ABATIMENTO>0</VALOR_ABATIMENTO>
                                  <POS_VENCIMENTO>
                                     <ACAO>DEVOLVER</ACAO>
                                     <NUMERO_DIAS>0</NUMERO_DIAS>
                                  </POS_VENCIMENTO>
                                  <CODIGO_MOEDA>9</CODIGO_MOEDA>
                                  <PAGADOR>
                                     <{cpfCnpjTag}>{CpfCnpjPagador.RemoveCaracteresEspeciais().RemoveMascara()}</{cpfCnpjTag}>
                                     <{nomeTag}>{(NomePagador.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(40) ?? string.Empty).ToUpper()}</{nomeTag}>
                                     <ENDERECO>
                                        <LOGRADOURO>{ObterLogradouroComNumero()}</LOGRADOURO>
                                        <BAIRRO>{ObterBairro()}</BAIRRO>
                                        <CIDADE>{(EnderecoCorrespondencia.MunicipioNome.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(15) ?? string.Empty).ToUpper()}</CIDADE>
                                        <UF>{EnderecoCorrespondencia.UnidadeFederativaEnderecoID.Descricao()}</UF>
                                        <CEP>{EnderecoCorrespondencia.Cep.RemoveCaracteresEspeciais().RemoveMascara()}</CEP>
                                     </ENDERECO>
                                  </PAGADOR>
                                  <SACADOR_AVALISTA>
                                     <CNPJ>{CnpjBeneficiario.RemoveCaracteresEspeciais().RemoveMascara()}</CNPJ>
                                     <RAZAO_SOCIAL>{NomeBeneficiario.RemoveCaracteresEspeciais().RemoveMascara()}</RAZAO_SOCIAL>
                                  </SACADOR_AVALISTA>
                               </TITULO>
                            </INCLUI_BOLETO>
                         </DADOS>";

            return GerarCabecalhoXml(dados, "INCLUI_BOLETO", usuarioWbsCaixa);
        }

        public string GerarXmlTransmissaoSegundaVia(string usuarioWbsCaixa)
        {
            var nomeTag = CpfCnpjPagador.ValidarCPF() ? "NOME" : "RAZAO_SOCIAL";

            var dados = $@"<DADOS>
                            <ALTERA_BOLETO>
                               <CODIGO_BENEFICIARIO>{CodigoCedente}</CODIGO_BENEFICIARIO>
                               <TITULO>
                                  <NOSSO_NUMERO>{NossoNumeroSemDigitoVerificador}</NOSSO_NUMERO>
                                  <NUMERO_DOCUMENTO>{BoletoID}</NUMERO_DOCUMENTO>
                                  <DATA_VENCIMENTO>{DataVencimento:yyyy-MM-dd}</DATA_VENCIMENTO>
                                  <VALOR>{Valor.ToString("F").Replace(",", ".")}</VALOR>
                                  <TIPO_ESPECIE>99</TIPO_ESPECIE>
                                  <FLAG_ACEITE>S</FLAG_ACEITE>                                  
                                  <JUROS_MORA>
                                     <TIPO>ISENTO</TIPO>
                                     <DATA>{DataDocumento:yyyy-MM-dd}</DATA>
                                     <VALOR>0</VALOR>
                                  </JUROS_MORA>
                                  <VALOR_ABATIMENTO>0</VALOR_ABATIMENTO>
                                  <POS_VENCIMENTO>
                                     <ACAO>DEVOLVER</ACAO>
                                     <NUMERO_DIAS>0</NUMERO_DIAS>
                                  </POS_VENCIMENTO>                                 
                                  <PAGADOR>                                     
                                     <{nomeTag}>{(NomePagador.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(40) ?? string.Empty).ToUpper()}</{nomeTag}>
                                     <ENDERECO>
                                        <LOGRADOURO>{ObterLogradouroComNumero()}</LOGRADOURO>
                                        <BAIRRO>{ObterBairro()}</BAIRRO>
                                        <CIDADE>{(EnderecoCorrespondencia.MunicipioNome.RemoveCaracteresEspeciais().RemoveMascara().RecortarTexto(15) ?? string.Empty).ToUpper()}</CIDADE>
                                        <UF>{EnderecoCorrespondencia.UnidadeFederativaEnderecoID.Descricao()}</UF>
                                        <CEP>{EnderecoCorrespondencia.Cep.RemoveCaracteresEspeciais().RemoveMascara()}</CEP>
                                     </ENDERECO>
                                  </PAGADOR>
                                  <SACADOR_AVALISTA>
                                     <CNPJ>{CnpjBeneficiario.RemoveCaracteresEspeciais().RemoveMascara()}</CNPJ>
                                     <RAZAO_SOCIAL>{NomeBeneficiario.RemoveCaracteresEspeciais().RemoveMascara()}</RAZAO_SOCIAL>
                                  </SACADOR_AVALISTA>
                               </TITULO>
                            </ALTERA_BOLETO>
                         </DADOS>";

            return GerarCabecalhoXml(dados, "ALTERA_BOLETO", usuarioWbsCaixa);
        }

        public string GerarXmlConsultaBoletoCaixa(string usuarioWbsCaixa)
        {
            var dados = $@"<DADOS>            
                                <CONSULTA_BOLETO>
                                   <CODIGO_BENEFICIARIO>{CodigoCedente}</CODIGO_BENEFICIARIO>
                                   <NOSSO_NUMERO>{NossoNumeroSemDigitoVerificador}</NOSSO_NUMERO>
                                </CONSULTA_BOLETO>
                           </DADOS>";

            return GerarCabecalhoXml(dados, "CONSULTA_BOLETO", usuarioWbsCaixa, "http://caixa.gov.br/sibar/consulta_cobranca_bancaria/boleto");
        }

        private string GerarCabecalhoXml(string dados, string operacao, string usuarioWbsCaixa, string urlCabecalho = null)
        {
            urlCabecalho = urlCabecalho ?? "http://caixa.gov.br/sibar/manutencao_cobranca_bancaria/boleto/externo";

            return $@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ext='{urlCabecalho}' xmlns:sib='http://caixa.gov.br/sibar'>
                   <soapenv:Header/>
                   <soapenv:Body>
                      <ext:SERVICO_ENTRADA>
                         <sib:HEADER>
                            <VERSAO>1.2</VERSAO>
                            <AUTENTICACAO>{GerarHash()}</AUTENTICACAO>
                            <USUARIO_SERVICO>{usuarioWbsCaixa}</USUARIO_SERVICO>
                            <OPERACAO>{operacao}</OPERACAO>
                            <SISTEMA_ORIGEM>SIGCB</SISTEMA_ORIGEM>
                            <DATA_HORA>{Now:yyyyMMddHHmmss}</DATA_HORA>
                         </sib:HEADER>     
                            {dados}
                        </ext:SERVICO_ENTRADA>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }

        public string GerarHash()
        {
            var dataVencimento = DataVencimento == MinValue ? "00000000" : DataVencimento.DateToStr().RemoveMascara();
            var valor = Valor.ToString("F").RemoveMascara().Replace(",", string.Empty).PadLeft(15, '0');
            var codigoCedente = CodigoCedente.PadLeft(7, '0');

            var alg = SHA256.Create();
            alg.ComputeHash(Encoding.UTF8.GetBytes(codigoCedente + NossoNumeroSemDigitoVerificador + dataVencimento + valor + CnpjBeneficiario));
            var hash = Convert.ToBase64String(alg.Hash);

            return hash;
        }


        public EOperacao ObterOperacao()
        {
            switch (OperacaoTransmissaoBoleto)
            {
                case EOperacaoTransmissaoBoletoBanco.Incluir:
                    return EOperacao.INCLUIR;
                case EOperacaoTransmissaoBoletoBanco.Alterar:
                    return EOperacao.ALTERAR;
                case EOperacaoTransmissaoBoletoBanco.Cancelar:
                     return EOperacao.CANCELAR;
            }

            return 0;
        }
    }
}