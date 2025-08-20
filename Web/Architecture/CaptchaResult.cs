using System.Drawing.Imaging;
using System.Web;
using System.Web.Mvc;
using Commons.Util;

namespace MVC.Architecture
{
    public class CaptchaResult : ActionResult
    {
        public string CaptchaText;
        public CaptchaResult(string captchaText)
        {
            CaptchaText = captchaText;
        }
        public override void ExecuteResult(ControllerContext context)
        {
            Captcha c = new Captcha {Text = CaptchaText, Width = 200, Height = 50, FamilyName = ""};

            HttpContextBase cb = context.HttpContext;

            cb.Response.Clear();
            cb.Response.ContentType = "image/jpeg";
            c.Image.Save(cb.Response.OutputStream, ImageFormat.Jpeg);
            c.Dispose();
        }
    }
}