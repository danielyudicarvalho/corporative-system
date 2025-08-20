namespace Commons.Util.PDF
{
    using Commons.Log;
    using ConstantTypes;
    using iText.Barcodes;
    using iText.Html2pdf;
    using iText.IO.Font.Constants;
    using iText.IO.Image;
    using iText.Kernel.Colors;
    using iText.Kernel.Font;
    using iText.Kernel.Geom;
    using iText.Kernel.Pdf;
    using iText.Kernel.Pdf.Canvas;
    using iText.Kernel.Pdf.Extgstate;
    using iText.Kernel.Utils;
    using iText.Layout;
    using iText.Layout.Element;
    using iText.Layout.Properties;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using static System.DateTime;
    public static class PdfHelper
    {
        private static string UrlConsultaDocumento { get; set; }

        private static string UrlImgSelo { get; set; }

        private static int numeroSelo = 0;

        public static byte[] MergePdfs(List<DocumentoPdf> anexos)
        {
            UrlImgSelo = null;
            return MergePdfs(null, anexos, true, 0);
        }

        public static byte[] MergePdfsSemNumeroDePaginas(List<DocumentoPdf> anexos)
        {
            UrlImgSelo = null;
            return MergePdfs(null, anexos, false, 0);
        }

        public static byte[] MergePdfsComSelo(List<DocumentoPdf> anexos, int numeroSeloInicial, string urlImgSelo)
        {
            UrlImgSelo = AppDomain.CurrentDomain.BaseDirectory + urlImgSelo;
            numeroSelo = numeroSeloInicial;
            return MergePdfs(null, anexos, false, numeroSeloInicial);
        }

        public static byte[] MergePdfs(string urlConsultaDocumento, List<DocumentoPdf> anexos)
        {
            UrlImgSelo = null;
            UrlConsultaDocumento += urlConsultaDocumento;
            return MergePdfs(urlConsultaDocumento, anexos, true, 0);
        }

        private static byte[] MergePdfs(string urlConsultaDocumento, List<DocumentoPdf> anexos, bool comNumeroDePaginas, int numeroSeloInicial)
        {
            if (anexos == null || !anexos.Any() || anexos.Any(a => a.Data == MinValue || a.Arquivo == null)) return null;

            try
            {
                UrlConsultaDocumento = urlConsultaDocumento;

                using (var stream = new MemoryStream())
                {
                    var writer = new PdfWriter(stream);
                    var pdfDoc = new PdfDocument(writer);
                    var merger = new PdfMerger(pdfDoc);

                    if (anexos.Any(a => a.EhCapa))
                    {
                        foreach (var anexo in anexos.Where(x => x.EhCapa).OrderBy(c => c.Data).ToList())
                        {
                            var pdfDocMerge = new PdfDocument(new PdfReader(new MemoryStream(anexo.Arquivo)));
                            merger.Merge(pdfDocMerge, 1, pdfDocMerge.GetNumberOfPages());
                            pdfDocMerge.Close();
                        }
                    }

                    using (var streamAnexos = new MemoryStream())
                    {
                        var writerAnexos = new PdfWriter(streamAnexos);
                        var pdfDocAnexos = new PdfDocument(writerAnexos);
                        var mergerAnexos = new PdfMerger(pdfDocAnexos);
                        var extensoesValidas = new[] { ETipoExtensaoDocumentoMergePdf.TEXTO, ETipoExtensaoDocumentoMergePdf.IMAGEM, ETipoExtensaoDocumentoMergePdf.PDF };

                        foreach (var documento in anexos.Where(x => !x.EhCapa && extensoesValidas.Contains(x.TipoExtensaoDocumento)).OrderBy(x => x.Data))
                        {
                            switch (documento.TipoExtensaoDocumento)
                            {
                                case ETipoExtensaoDocumentoMergePdf.IMAGEM:
                                    documento.Arquivo = ImagemParaPdf(documento.Arquivo);
                                    break;
                                case ETipoExtensaoDocumentoMergePdf.TEXTO:
                                    documento.Arquivo = TextoParaPdf(documento.Arquivo);
                                    break;
                            }

                            documento.Arquivo = AdicionarQrCode(documento);
                            documento.Arquivo = AdicionarTextoDocumento(documento);
                            documento.Arquivo = AdicionarSelo(documento);

                            PdfReader pdfReader = new PdfReader(new MemoryStream(documento.Arquivo));
                            pdfReader.SetUnethicalReading(true);

                            var pdfDocMerge = new PdfDocument(pdfReader);
                            mergerAnexos.Merge(pdfDocMerge, 1, pdfDocMerge.GetNumberOfPages());
                            pdfDocMerge.Close();

                            documento.Complementares.ForEach(complemento =>
                            {
                                complemento.CodigoVerificador = documento.CodigoVerificador;
                                complemento.Usuario = documento.Usuario;
                                complemento.Data = documento.Data;
                                complemento.NumeroProtocoloFormatado = documento.NumeroProtocoloFormatado;

                                switch (complemento.TipoExtensaoDocumento)
                                {
                                    case ETipoExtensaoDocumentoMergePdf.IMAGEM:
                                        complemento.Arquivo = ImagemParaPdf(complemento.Arquivo);
                                        break;
                                    case ETipoExtensaoDocumentoMergePdf.TEXTO:
                                        complemento.Arquivo = TextoParaPdf(complemento.Arquivo);
                                        break;
                                }

                                complemento.Arquivo = AdicionarQrCode(complemento);
                                complemento.Arquivo = AdicionarTextoDocumento(complemento);
                                documento.Arquivo = AdicionarSelo(complemento);

                                var pdfDocComplementoMerge = new PdfDocument(new PdfReader(new MemoryStream(complemento.Arquivo)));
                                mergerAnexos.Merge(pdfDocComplementoMerge, 1, pdfDocComplementoMerge.GetNumberOfPages());
                                pdfDocComplementoMerge.Close();
                            });
                        }

                        if (comNumeroDePaginas)
                            AdicionarPaginacao(pdfDocAnexos);

                        pdfDocAnexos.Close();

                        var pdfDocAnexosMerge = new PdfDocument(new PdfReader(new MemoryStream(streamAnexos.ToArray())));
                        merger.Merge(pdfDocAnexosMerge, 1, pdfDocAnexosMerge.GetNumberOfPages());
                        pdfDocAnexosMerge.Close();
                    }

                    pdfDoc.Close();
                    return stream.ToArray();
                }
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return null;
            }
        }

        private static void AdicionarPaginacao(PdfDocument doc)
        {
            for (var numeroPagina = 1; numeroPagina <= doc.GetNumberOfPages(); numeroPagina++)
            {
                var pagina = doc.GetPage(numeroPagina);
                var tamanhoPagina = pagina.GetPageSize();
                var right = tamanhoPagina.GetRight() - 80;
                var bottom = tamanhoPagina.GetBottom() + 3;

                var canvas = new PdfCanvas(pagina);
                canvas.BeginText();
                canvas.SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA), 9);
                canvas.BeginMarkedContent(PdfName.Artifact);
                canvas.MoveText(right, bottom);
                canvas.ShowText($"Pág. {numeroPagina} de {doc.GetNumberOfPages()}");
                canvas.EndText();
                canvas.Stroke();
                canvas.Release();
            }
        }

        public static byte[] TextoParaPdf(this string texto)
        {
            return TextoParaPdf(Encoding.UTF8.GetBytes(texto));
        }

        public static byte[] TextoParaPdf(this byte[] documento)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    var writer = new PdfWriter(stream);
                    var pdf = new PdfDocument(writer);
                    var doc = new Document(pdf, PageSize.A4);

                    var arquivo = new StreamReader(new MemoryStream(documento), Encoding.UTF8, true);
                    doc.Add(new Paragraph(arquivo.ReadToEnd()));
                    doc.Close();

                    return stream.ToArray();
                }
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return null;
            }
        }


        public static int PdfTotalDePaginas(this byte[] documento)
        {
            try
            {
                var pdfDocMerge = new PdfDocument(new PdfReader(new MemoryStream(documento)));
                return pdfDocMerge.GetNumberOfPages();

            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return 0;
            }
        }

        public static byte[] HtmlParaPdf(this string html, string baseUrl)
        {
            try
            {
                var properties = new ConverterProperties();
                properties.SetBaseUri(baseUrl);

                using (var stream = new MemoryStream())
                {
                    HtmlConverter.ConvertToPdf(html, stream, properties);

                    return stream.ToArray();
                }
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return null;
            }
        }

        public static byte[] ImagemParaPdf(this byte[] documento)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    var writer = new PdfWriter(stream);
                    var pdf = new PdfDocument(writer);
                    var doc = new Document(pdf, PageSize.A4);

                    doc.Add(ConverterBytesEmImagem(documento));
                    doc.Close();

                    return stream.ToArray();
                }
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return null;
            }
        }

        public static byte[] AdicionarQrCode(this byte[] pdf, string codigoQrCode)
        {
            if (string.IsNullOrWhiteSpace(codigoQrCode)) return pdf;

            using (var stream = new MemoryStream())
            {
                var reader = new PdfReader(new MemoryStream(pdf));
                var writer = new PdfWriter(stream);
                var doc = new PdfDocument(reader, writer);

                var pagina = doc.GetFirstPage();
                var tamanhoPagina = pagina.GetPageSize();
                var left = tamanhoPagina.GetLeft() + (float)0.5;
                var bottom = tamanhoPagina.GetBottom() + (float)0.5;
                var barcodeQRCode = new BarcodeQRCode(codigoQrCode);
                var codeQrImage = barcodeQRCode.CreateFormXObject(ColorConstants.BLACK, 1, doc);
                var canvas = new PdfCanvas(pagina);
                canvas.AddXObjectAt(codeQrImage, left, bottom);

                doc.Close();

                return stream.ToArray();
            }
        }

        private static Image ConverterBytesEmImagem(byte[] pdf)
        {
            if (pdf.Length > 1024)
                pdf = Imagem.ResizeImageFile(pdf, 1000);

            var imageData = ImageDataFactory.Create(pdf);
            var imagem = new Image(imageData);
            return imagem;
        }
        private static byte[] AdicionarTextoDocumento(DocumentoPdf documento)
        {
            if (string.IsNullOrWhiteSpace(UrlConsultaDocumento)) return documento.Arquivo;

            using (var stream = new MemoryStream())
            {
                var reader = new PdfReader(new MemoryStream(documento.Arquivo));
                var writer = new PdfWriter(stream);
                var doc = new PdfDocument(reader, writer);

                for (var numeroPagina = 1; numeroPagina <= doc.GetNumberOfPages(); numeroPagina++)
                {
                    var pagina = doc.GetPage(numeroPagina);
                    var tamanhoPagina = pagina.GetPageSize();
                    var right = tamanhoPagina.GetRight() - 140;
                    var bottom = tamanhoPagina.GetBottom() + 3;

                    var canvas = new PdfCanvas(pagina)
                        .BeginText()
                        .SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA), 9)
                        .SetLineJoinStyle(PdfCanvasConstants.LineJoinStyle.MITER)
                        .MoveText(right, bottom)
                        .ShowText($"Num. {documento.DocumentoID}")
                        .EndText()
                        .Stroke();
                    canvas.Release();

                    new Canvas(new PdfCanvas(pagina), tamanhoPagina)
                        .SetFontSize(8)
                        .ShowTextAligned($"Este documento é cópia do original. Para conferir o original, acesse o site {documento.MontarUrlConsulta(UrlConsultaDocumento)}", 8, 40, TextAlignment.LEFT, VerticalAlignment.MIDDLE, (float)45.55);

                    new Canvas(new PdfCanvas(pagina), tamanhoPagina)
                        .SetFontSize(9)
                        .ShowTextAligned($"Incluído no processo n. {documento.NumeroProtocoloFormatado} por {documento.Usuario} em {documento.Data:dd/MM/yyy} às {documento.Data:HH:mm:ss}", tamanhoPagina.GetRight() - 8, 300, TextAlignment.LEFT, VerticalAlignment.MIDDLE, (float)45.55);
                }

                doc.Close();

                return stream.ToArray();
            }
        }
        private static byte[] AdicionarQrCode(DocumentoPdf documento)
        {
            if (string.IsNullOrWhiteSpace(UrlConsultaDocumento)) return documento.Arquivo;


            var reader = new PdfReader(new MemoryStream(documento.Arquivo));
            using (var outputStream = new MemoryStream())
            {
                var source = new PdfDocument(reader);
                var target = new PdfDocument(new PdfWriter(outputStream));

                source.CopyPagesTo(1, source.GetNumberOfPages(), target);


                for (var numeroPagina = 1; numeroPagina <= target.GetNumberOfPages(); numeroPagina++)
                {
                    var pagina = target.GetPage(numeroPagina);
                    var tamanhoPagina = pagina.GetPageSize();
                    var left = tamanhoPagina.GetLeft() + (float)0.5;
                    var bottom = tamanhoPagina.GetBottom() + (float)0.5;
                    var barcodeQRCode = new BarcodeQRCode(documento.MontarUrlConsulta(UrlConsultaDocumento));
                    var codeQrImage = barcodeQRCode.CreateFormXObject(ColorConstants.BLACK, (float)0.8, target);
                    var canvas = new PdfCanvas(pagina);
                    canvas.AddXObjectAt(codeQrImage, left, bottom);
                }

                target.Close();
                source.Close();

                return outputStream.ToArray();


                //using (var stream = new MemoryStream())
                //{
                //    var reader = new PdfReader(new MemoryStream(documento.Arquivo));
                //    var writer = new PdfWriter(stream);
                //    var doc = new PdfDocument(reader, writer);

                //    for (var numeroPagina = 1; numeroPagina <= doc.GetNumberOfPages(); numeroPagina++)
                //    {
                //        var pagina = doc.GetPage(numeroPagina);
                //        var tamanhoPagina = pagina.GetPageSize();
                //        var left = tamanhoPagina.GetLeft() + (float)0.5;
                //        var bottom = tamanhoPagina.GetBottom() + (float)0.5;
                //        var barcodeQRCode = new BarcodeQRCode(documento.MontarUrlConsulta(UrlConsultaDocumento));
                //        var codeQrImage = barcodeQRCode.CreateFormXObject(ColorConstants.BLACK, (float)0.8, doc);
                //        var canvas = new PdfCanvas(pagina);
                //        canvas.AddXObjectAt(codeQrImage, left, bottom);
                //    }

                //    doc.Close();

                //    return stream.ToArray();
            }
        }

        private static byte[] AdicionarSelo(DocumentoPdf documento)
        {
            if (string.IsNullOrWhiteSpace(UrlImgSelo))
                return documento.Arquivo;

            const float MarginRight = 20f;
            const float MarginTop = 20f;
            const float SeloWidth = 80f;
            const float SeloHeight = 80f;
            const float FontSize = 12f;

            using (var inputStream = new MemoryStream(documento.Arquivo))
            using (var outputPdfStream = new MemoryStream())
            {
                var reader = new PdfReader(inputStream);
                reader.SetUnethicalReading(true);

                var source = new PdfDocument(reader);
                var writerProps = new WriterProperties().SetPdfVersion(PdfVersion.PDF_1_4);
                var writer = new PdfWriter(outputPdfStream, writerProps);
                var pdfDoc = new PdfDocument(writer);

                source.CopyPagesTo(1, source.GetNumberOfPages(), pdfDoc);

                var imgData = ImageDataFactory.Create(UrlImgSelo);
                var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                int totalPaginas = pdfDoc.GetNumberOfPages();

                for (int i = 1; i <= totalPaginas; i++)
                {
                    var page = pdfDoc.GetPage(i);
                    page.SetIgnorePageRotationForContent(true);
                    var pageSize = page.GetPageSize();

                    float xImg = pageSize.GetWidth() - SeloWidth - MarginRight;
                    float yImg = pageSize.GetHeight() - SeloHeight - MarginTop;

                    var rotation = page.GetRotation();


                    // Usa o stream principal da página
                    var canvas = new PdfCanvas(page, true);
                    canvas.SaveState();


                    if (rotation != 0)
                    {
                        float[] m = GetRotationMatrix(rotation, pageSize);
                        canvas.ConcatMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);
                    }
                    else if (!page.GetCropBox().Equals(page.GetMediaBox()))
                    {
                        // Corrige posicionamento para páginas com transformações incomuns
                        var mediaBox = page.GetMediaBox();
                        var cropBox = page.GetCropBox();

                        float offsetX = cropBox.GetX();
                        float offsetY = cropBox.GetY();

                        // Aplica compensação
                        canvas.ConcatMatrix(1, 0, 0, 1, -offsetX, -offsetY);
                    }


                    // --- (1) Desenha a imagem do selo ---
                    var rect = new Rectangle(xImg, yImg, SeloWidth, SeloHeight);
                    canvas.AddImageFittedIntoRectangle(imgData, rect, false);


                    // --- (3) Texto centralizado ---
                    string texto = $"Nº D{numeroSelo}";
                    float textWidth = font.GetWidth(texto, FontSize);
                    float xText = xImg + (SeloWidth - textWidth) / 2f;
                    float yText = yImg + 5f;

                    canvas.BeginText()
                          .SetFontAndSize(font, FontSize)
                          .BeginMarkedContent(PdfName.Artifact)
                          .MoveText(xText, yText)
                          .ShowText(texto)
                          .EndText()
                          .Stroke();

                    canvas.RestoreState();
                    canvas.Release();

                    numeroSelo++;
                }

                pdfDoc.Close();
                source.Close();
                return outputPdfStream.ToArray();
            }


            //if (string.IsNullOrWhiteSpace(UrlImgSelo))
            //    return documento.Arquivo;



            //            const float seloWidth = 80f;
            //            const float seloHeight = 80f;
            //            const float fontSize = 12f;
            //            const float marginRight = 20f;
            //            const float marginTop = 20f;

            //            var reader = new PdfReader(new MemoryStream(documento.Arquivo));
            //            reader.SetUnethicalReading(true);

            //            using (var outputPdfStream = new MemoryStream())
            //            {
            //                var source = new PdfDocument(reader);
            //                var pdfDoc = new PdfDocument(new PdfWriter(outputPdfStream));
            //                source.CopyPagesTo(1, source.GetNumberOfPages(), pdfDoc);

            //                var imgData = ImageDataFactory.Create(UrlImgSelo);
            //                var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            //                int numPages = pdfDoc.GetNumberOfPages();

            //                for (int i = 1; i <= numPages; i++)
            //                {
            //                    var page = pdfDoc.GetPage(i);

            //                    // Ignora rotação lógica da página
            //                    page.SetIgnorePageRotationForContent(true);

            //                    // Usa coordenadas físicas reais
            //                    var pageSize = page.GetPageSize();

            //                    // Posição do selo: canto superior direito
            //                    float xImg = pageSize.GetWidth() - seloWidth - marginRight;
            //                    float yImg = pageSize.GetHeight() - seloHeight - marginTop;

            ////                    var canvas = new PdfCanvas(page);

            //                    var canvas = new PdfCanvas(page.NewContentStreamAfter(),page.GetResources(),pdfDoc);

            //                    // Define opacidade
            //                    var state = new PdfExtGState().SetFillOpacity(0.6f);
            //                    canvas.SaveState();
            //                    canvas.SetExtGState(state);

            //                    // Desenha imagem
            //                    var rect = new Rectangle(xImg, yImg, seloWidth, seloHeight);
            //                    canvas.AddImageFittedIntoRectangle(imgData, rect, false);

            //                    canvas.RestoreState();

            //                    // Desenha texto centralizado no selo
            //                    string texto = $"Nº D{numeroSelo}";
            //                    float textWidth = font.GetWidth(texto, fontSize);
            //                    float xText = xImg + (seloWidth - textWidth) / 2f;
            //                    float yText = yImg + 5f;

            //                    canvas.BeginText()
            //                          .SetFontAndSize(font, fontSize)
            //                          .BeginMarkedContent(PdfName.Artifact)
            //                          .MoveText(xText, yText)
            //                          .ShowText(texto)
            //                          .EndText()
            //                          .Stroke();

            //                    canvas.Release();

            //                    numeroSelo++;
            //                }

            //                pdfDoc.Close();
            //                return outputPdfStream.ToArray();

            //if (string.IsNullOrWhiteSpace(UrlImgSelo))
            //    return documento.Arquivo;


            //const float marginRight = 20f;   // margem direita
            //const float marginTop = 20f;   // margem superior
            //const float seloWidth = 80f;   // largura do selo
            //const float seloHeight = 80f;   // altura do selo
            //const float fontSize = 12f;   // tamanho da fonte do texto            


            //var reader = new PdfReader(new MemoryStream(documento.Arquivo));
            //reader.SetUnethicalReading(true);// necessário caso o PDF tenha restrições


            //using (MemoryStream outputPdfStream = new MemoryStream())
            //{

            //    var source = new PdfDocument(reader);
            //    var pdfDoc = new PdfDocument(new PdfWriter(outputPdfStream));
            //    source.CopyPagesTo(1, source.GetNumberOfPages(), pdfDoc);

            //    var imgData = ImageDataFactory.Create(UrlImgSelo);

            //    int numPages = pdfDoc.GetNumberOfPages();
            //    var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            //    for (int i = 1; i <= numPages; i++)
            //    {
            //        var page = pdfDoc.GetPage(i);
            //        var pageSize = page.GetPageSizeWithRotation();
            //        int rotation = page.GetRotation();

            //        // Definir posição do selo com base na rotação da página
            //        float x = 0, y = 0;

            //        switch (rotation)
            //        {
            //            case 90:
            //                x = marginTop;
            //                y = pageSize.GetHeight() - seloWidth - marginRight;
            //                break;
            //            case 180:
            //                x = marginRight;
            //                y = marginTop;
            //                break;
            //            case 270:
            //                x = pageSize.GetWidth() - seloHeight - marginTop;
            //                y = marginRight;
            //                break;
            //            default: // 0
            //                x = pageSize.GetWidth() - seloWidth - marginRight;
            //                y = pageSize.GetHeight() - seloHeight - marginTop;
            //                break;
            //        }




            //        //var canvas = new PdfCanvas(page);

            //        var canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdfDoc);

            //        PdfExtGState state = new PdfExtGState().SetFillOpacity(0.6f);
            //        canvas.SetExtGState(state);

            //        canvas.SaveState();

            //        if (rotation != 0)
            //        {
            //            float[] m = GetRotationMatrix(rotation, pageSize);
            //            canvas.ConcatMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);
            //        }


            //        // --- 1) Desenha a imagem do selo ---------------------------------
            //        float xImg = pageSize.GetRight() - seloWidth - marginRight;
            //        float yImg = pageSize.GetTop() - seloHeight - marginTop;
            //        var rect = new Rectangle(xImg, yImg, seloWidth, seloHeight);

            //        canvas.AddImageFittedIntoRectangle(imgData, rect, false);

            //        // --- 2) Prepara o texto ------------------------------------------
            //        string texto = $"Nº D{numeroSelo}";
            //        float textWidth = font.GetWidth(texto, fontSize);
            //        float xText = xImg + (seloWidth - textWidth) / 2f;   // centraliza no selo
            //        float yText = yImg + 5f;

            //        // --- 3) Escreve o texto ------------------------------------------
            //        canvas.BeginText()
            //              .SetFontAndSize(font, fontSize)
            //              .BeginMarkedContent(PdfName.Artifact)
            //              .MoveText(xImg + 20, yImg + 10)
            //              .ShowText(texto)
            //              .EndText()
            //              .Stroke();


            //        canvas.Release();

            //        numeroSelo++;
            //    }

            //    pdfDoc.Close();
            //    return outputPdfStream.ToArray();
            //}

            //if (string.IsNullOrWhiteSpace(UrlImgSelo)) return documento.Arquivo;

            //var reader = new PdfReader(new MemoryStream(documento.Arquivo));
            //reader.SetUnethicalReading(true);

            //using (var outputStream = new MemoryStream())
            //{
            //    var source = new PdfDocument(reader);
            //    var doc = new PdfDocument(new PdfWriter(outputStream));
            //    source.CopyPagesTo(1, source.GetNumberOfPages(), doc);
            //    ImageData image = ImageDataFactory.Create(UrlImgSelo);

            //    for (var numeroPagina = 1; numeroPagina <= doc.GetNumberOfPages(); numeroPagina++)
            //    {
            //        var pagina = doc.GetPage(numeroPagina);
            //        pagina.SetIgnorePageRotationForContent(true);
            //        var rotacao = pagina.GetRotation();
            //        var tamanhoPagina = pagina.GetPageSize();

            //        var horizontal = tamanhoPagina.GetWidth() - 100;
            //        var vertical = tamanhoPagina.GetHeight() - 100;
            //        if (rotacao > 0)
            //        {

            //            if (rotacao == 270 || rotacao == 180)
            //            {
            //                horizontal = (tamanhoPagina.GetWidth() < tamanhoPagina.GetHeight() ? tamanhoPagina.GetWidth() : tamanhoPagina.GetHeight()) - 100;
            //                vertical = (tamanhoPagina.GetWidth() > tamanhoPagina.GetHeight() ? tamanhoPagina.GetWidth() : tamanhoPagina.GetHeight()) - 100;
            //            }
            //            else
            //            {

            //                horizontal = tamanhoPagina.GetHeight() - 100;
            //                vertical = tamanhoPagina.GetWidth() - 100;
            //            }

            //        }

            //        var canvas = new PdfCanvas(pagina);

            //        Rectangle rect = new Rectangle(horizontal, vertical, 80, 80);
            //        PdfExtGState state = new PdfExtGState().SetFillOpacity(0.6f);
            //        canvas.SetExtGState(state);
            //        canvas.AddImageFittedIntoRectangle(image, rect, true);

            //        var canvasTexto = new PdfCanvas(pagina)
            //            .BeginText()
            //            .SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD), 12)
            //            .BeginMarkedContent(PdfName.Artifact)
            //            .MoveText(horizontal + 20, vertical + 10)
            //            .ShowText($"Nº D{numeroSelo}")
            //            .EndText()
            //            .Stroke();
            //        canvasTexto.Release();

            //        numeroSelo++;
            //    }

            //    doc.Close();
            //    source.Close();

            //    return outputStream.ToArray();

            //}
        }

        private static void CorrigirTransformacoesDePagina(PdfPage page, PdfCanvas canvas)
        {
            var rotation = page.GetRotation();
            var pageSize = page.GetPageSize();

            if (rotation != 0)
            {
                var m = GetRotationMatrix(rotation, pageSize);
                canvas.ConcatMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);
            }

            var mediaBox = page.GetMediaBox();
            var cropBox = page.GetCropBox();

            if (!cropBox.Equals(mediaBox))
            {
                float offsetX = cropBox.GetX();
                float offsetY = cropBox.GetY();
                canvas.ConcatMatrix(1, 0, 0, 1, -offsetX, -offsetY);
            }
        }

        private static void CorrigirTransformacaoPorXObjectForm(PdfPage page, PdfCanvas canvas)
        {
            var xObjects = page.GetResources()?.GetResource(PdfName.XObject) as PdfDictionary;
            if (xObjects == null) return;

            foreach (var entry in xObjects.EntrySet())
            {
                if (entry.Value is PdfStream stream &&
                    stream.GetAsName(PdfName.Subtype)?.Equals(PdfName.Form) == true)
                {
                    var matrixArray = stream.GetAsArray(PdfName.Matrix);
                    if (matrixArray != null && matrixArray.Size() == 6)
                    {
                        var m = matrixArray.ToFloatArray();
                        canvas.ConcatMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);
                        break; // Aplica somente a primeira ocorrência
                    }
                }
            }
        }
        private static void CorrigirPaginaComImagemUnica(PdfPage page, PdfCanvas canvas)
        {
            var xObjects = page.GetResources()?.GetResource(PdfName.XObject) as PdfDictionary;
            if (xObjects == null || xObjects.Size() != 1) return;

            foreach (var entry in xObjects.EntrySet())
            {
                if (entry.Value is PdfStream stream &&
                    stream.GetAsName(PdfName.Subtype)?.Equals(PdfName.Form) == true)
                {
                    var matrixArray = stream.GetAsArray(PdfName.Matrix);
                    if (matrixArray != null && matrixArray.Size() == 6)
                    {
                        var m = matrixArray.ToFloatArray();
                        canvas.ConcatMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);
                    }
                }
            }
        }

        private static float[] GetRotationMatrix(int rotation, Rectangle pageSize)
        {
            switch (rotation)
            {
                case 90:
                    return new float[] { 0, 1, -1, 0, pageSize.GetHeight(), 0 };
                case 180:
                    return new float[] { -1, 0, 0, -1, pageSize.GetWidth(), pageSize.GetHeight() };
                case 270:
                    return new float[] { 0, -1, 1, 0, 0, pageSize.GetWidth() };
                default: // 0
                    return new float[] { 1, 0, 0, 1, 0, 0 };
            }
        }

    }
}