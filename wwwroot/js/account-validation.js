(function ($) {
    "use strict";

    function updateValidationState(input) {
        var field = $(input);
        field.toggleClass("is-invalid", field.hasClass("input-validation-error"));
    }

    $(function () {
        $("form").each(function () {
            var form = $(this);

            form.on("blur change keyup", "input", function () {
                if (form.validate().settings.onkeyup !== false) {
                    $(this).valid();
                    updateValidationState(this);
                }
            });

            form.on("submit", function () {
                form.find("input").each(function () {
                    updateValidationState(this);
                });
            });
        });
    });
})(jQuery);