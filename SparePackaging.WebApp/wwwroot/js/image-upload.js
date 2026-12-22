document.addEventListener("DOMContentLoaded", function () {

    const vendorItemInput =
        document.querySelector('[name="Input.VendorItemId"]');

    if (!vendorItemInput) return;

    const form = vendorItemInput.closest("form");

    const token = form.querySelector(
        '[name="__RequestVerificationToken"]'
    ).value;

    document.querySelectorAll(".image-uploader")
        .forEach(function (uploader) {

            const fileInput = uploader.querySelector(".image-file");

            const previewList = uploader.querySelector(
                ".image-preview-list"
            );

            const message = uploader.querySelector(".image-message");

            const maxFiles = Number(uploader.dataset.maxFiles);

            fileInput.addEventListener("change", async function () {

                const files = Array.from(fileInput.files);

                fileInput.value = "";

                message.textContent = "";

                if (previewList.children.length + files.length > maxFiles) {

                    message.textContent =
                        `Maximum ${maxFiles} images are allowed.`;

                    return;
                }

                fileInput.disabled = true;

                try {

                    for (const file of files) {

                        const formData = new FormData();

                        formData.append("file", file);

                        formData.append(
                            "vendorItemId", vendorItemInput.value
                        );

                        formData.append(
                            "sectionKey", uploader.dataset.section
                        );

                        formData.append(
                            "imageType", uploader.dataset.imageType
                        );

                        formData.append(
                            "__RequestVerificationToken", token
                        );

                        const response = await fetch(
                            uploader.dataset.uploadUrl,
                            {
                                method: "POST",
                                body: formData
                            }
                        );

                        const result = await response.json();

                        if (!response.ok || !result.success) {

                            throw new Error(
                                result.message || "Image upload failed."
                            );
                        }

                        addPreview(result.data);
                    }
                }
                catch (error) {

                    message.textContent = error.message;
                }
                finally {

                    fileInput.disabled = false;
                }
            });

            function addPreview(data) {

                const card = document.createElement("div");

                card.className = "border rounded-3 p-2 image-item";

                card.dataset.uploadToken = data.uploadToken;

                const image = document.createElement("img");

                const previewUrl = new URL(
                    uploader.dataset.previewUrl,
                    window.location.href
                );

                previewUrl.searchParams.set(
                    "uploadToken", data.uploadToken
                );

                image.src = previewUrl.toString();

                image.alt = data.fileName;

                image.className = "img-thumbnail d-block mb-2";

                image.style.width = "140px";

                image.style.height = "110px";

                image.style.objectFit = "contain";

                const button = document.createElement("button");

                button.type = "button";

                button.className =
                    "btn btn-outline-danger btn-sm w-100";

                button.textContent = "Remove";

                button.addEventListener("click", async function () {

                    button.disabled = true;

                    message.textContent = "";

                    try {

                        const formData = new FormData();

                        formData.append(
                            "uploadToken", data.uploadToken
                        );

                        formData.append(
                            "__RequestVerificationToken", token
                        );

                        const response = await fetch(
                            uploader.dataset.removeUrl,
                            {
                                method: "POST",
                                body: formData
                            }
                        );

                        const result = await response.json();

                        if (!response.ok || !result.success) {

                            throw new Error(
                                result.message || "Remove failed."
                            );
                        }

                        card.remove();
                    }
                    catch (error) {

                        message.textContent = error.message;

                        button.disabled = false;
                    }
                });

                card.appendChild(image);

                card.appendChild(button);

                previewList.appendChild(card);
            }
        });
});