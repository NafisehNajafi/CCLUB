using Abp.Dependency;
using DinkToPdf;
using DinkToPdf.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CCLUB.API.Logic
{
    public class PDFService 
    {
        // service class
        private readonly IConverter _converter;

        public PDFService(IConverter converter)
        {
            _converter = converter;
        }


        public  byte[] Html2Pdf(string htmlContent)
        {

            //        var doc = new HtmlToPdfDocument()
            //        {
            //            GlobalSettings = {
            //    ColorMode = ColorMode.Color,
            //    Orientation = Orientation.Landscape,
            //    PaperSize = PaperKind.A4Plus,
            //    Out = @"D:\Employee_Report.pdf"
            //},
            //            Objects = {
            //    new ObjectSettings() {
            //        PagesCount = true,
            //        HtmlContent = @"Lorem ipsum dolor sit amet, consectetur adipiscing elit. In consectetur mauris eget ultrices  iaculis. Ut",                              odio viverra, molestie lectus nec, venenatis turpis.",
            //        WebSettings = { DefaultEncoding = "utf-8" },
            //        HeaderSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Line = true, Spacing = 2.812 }
            //    }
            //}
            //;

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings() { Top = 10 },
                   // Out = @"d:\test.pdf"
                },
                Objects = {
                    new ObjectSettings()
                    {

                        HtmlContent=htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8" }
                    },
                }
            };
            //  var converter = new SynchronizedConverter(new PdfTools());
            // var converter = new BasicConverter(new PdfTools());




              var file = _converter.Convert(doc);

            return file;

        }


    }
}
