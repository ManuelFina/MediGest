
document.addEventListener("DOMContentLoaded", function () {

    document.addEventListener("submit", function (event) {

        const form = event.target;

        const isDeactivation =
            form.matches("form[data-confirm-deactivation]");

        const isActivation =
            form.matches("form[data-confirm-activation]");

        if (!isDeactivation && !isActivation) {
            return;
        }

        if (form.dataset.confirmed === "true") {
            return;
        }

        event.preventDefault();

        const isDeactivating = isDeactivation;

        const title = form.dataset.confirmTitle ||
            (isDeactivating
                ? "¿Desactivar este elemento?"
                : "¿Activar este elemento?");

        const message = form.dataset.confirmMessage ||
            (isDeactivating
                ? "El elemento dejará de estar disponible en el sistema."
                : "El elemento volverá a estar disponible en el sistema.");

        Swal.fire({
            title: title,
            text: message,
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: isDeactivating
                ? "Sí, desactivar"
                : "Sí, activar",
            cancelButtonText: "Cancelar",
            reverseButtons: true,
            focusCancel: true,
            customClass: {
                confirmButton: isDeactivating
                    ? "btn btn-danger"
                    : "btn btn-success",
                cancelButton: "btn btn-light"
            },
            buttonsStyling: false
        }).then(function (result) {

            if (result.isConfirmed) {
                form.dataset.confirmed = "true";
                form.requestSubmit();
            }

        });

    });

});
