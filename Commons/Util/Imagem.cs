// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */	

using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;

namespace Commons.Util
{
    public static class Imagem
    {
        public static byte[] ResizeImageFile(byte[] imageFile, int targetSize)
        {
            byte[] buffer;
            using (var image = Image.FromStream(new MemoryStream(imageFile)))
            {
                var size = CalculateDimensions(image.Size, targetSize);
                using (var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format24bppRgb))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(image, new Rectangle(new Point(0, 0), size));
                        var stream = new MemoryStream();
                        bitmap.Save(stream, ImageFormat.Jpeg);
                        buffer = stream.GetBuffer();
                    }
                }
            }
            return buffer;
        }

        private static Size CalculateDimensions(Size oldSize, int targetSize)
        {
            var newSize = new Size();
            if (oldSize.Width > oldSize.Height)
            {
                newSize.Width = targetSize;
                newSize.Height = (int)(oldSize.Height * (float)targetSize / (float)oldSize.Width);
            }
            else
            {
                newSize.Width = (int)(oldSize.Width * (float)targetSize / (float)oldSize.Height);
                newSize.Height = targetSize;
            }
            return newSize;
        }
    }
}