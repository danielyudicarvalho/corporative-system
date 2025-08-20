(function (h, i, b, o, t) {
    h.onload = function () {
        if (window.HiBot !== undefined) return true;
        var s = i.createElement('script');
        s.src = b + o;
        s.async = true;
        s.id = t;
        i.body.appendChild(s);
    }
})(window, document, 'https://cdn-bot.hiplatform.com/dtbot.js?token=adb54ad9-31b0-47c0-8356-7a72c50a0d4e', '&widget=true&tab=true&from=bottomright&widgetType=custom&iconId=c31efd9b-0c09-4d0a-a609-19a98e647e76&iconMobileId=c31efd9b-0c09-4d0a-a609-19a98e647e76', 'dtbot-script');