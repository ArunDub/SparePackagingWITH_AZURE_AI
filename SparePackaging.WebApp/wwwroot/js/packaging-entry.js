document.addEventListener("DOMContentLoaded", function () {

    const dropdown = document.getElementById("additionalType");

    if (!dropdown) return;

    const sections = document.querySelectorAll(".additional-section");

    function refreshDropdown() {

        sections.forEach(function (section) {

            const valueId = section.dataset.type;

            const selected = section
                .querySelector(".additional-selected")
                .value.toLowerCase() === "true";

            const option = dropdown.querySelector(
                `option[value="${valueId}"]`
            );

            if (option) {
                option.disabled = selected;
            }

            section.hidden = !selected;

        });
    }

    dropdown.addEventListener("change", function () {

        const valueId = dropdown.value;

        if (!valueId) return;

        const section = document.querySelector(
            `.additional-section[data-type="${valueId}"]`
        );

        if (section) {

            section.querySelector(".additional-selected")
                .value = "true";

            section.hidden = false;
        }

        dropdown.value = "";

        refreshDropdown();
    });

    document.querySelectorAll(".remove-additional")
        .forEach(function (button) {

            button.addEventListener("click", function () {

                const section = this.closest(".additional-section");

                section.querySelector(".additional-selected")
                    .value = "false";

                section.hidden = true;

                refreshDropdown();
            });
        });

    refreshDropdown();

});