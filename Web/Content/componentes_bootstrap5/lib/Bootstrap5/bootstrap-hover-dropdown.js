; (function ($, window, undefined) {
    var $allDropdowns = $();

    $.fn.dropdownHover = function (options) {
        $allDropdowns = $allDropdowns.add(this.parent());

        return this.each(function () {
            var $this = $(this).parent(),
                defaults = { delay: 500, instantlyCloseOthers: true },
                data = { delay: $(this).data("delay"), instantlyCloseOthers: $(this).data("close-others") },
                options = $.extend(true, {}, defaults, options, data),
                timeout;

            try {
                $this.hover(function () {
                    var a = $($(this).children("a"))[0];

                    if ($("[aria-labelledby='" + a.id + "']").hasClass("show"))
                        bootstrap.Dropdown.getOrCreateInstance($("#" + a.id)).toggle();

                    window.clearTimeout(timeout);
                    bootstrap.Dropdown.getOrCreateInstance($("#" + a.id)).toggle();
                }, function () {
                    timeout = window.setTimeout(function () {
                        bootstrap.Dropdown.getOrCreateInstance($("#" + $this.children("a")[0].id)).toggle();
                    }, options.delay);
                });
            } catch (e) {
            }
        });
    };

    $(document).ready(function () {
        $('[data-hover="dropdown"]').dropdownHover();
    });
})(jQuery, this);