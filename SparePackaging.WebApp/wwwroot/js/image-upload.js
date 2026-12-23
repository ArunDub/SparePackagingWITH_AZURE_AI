document.addEventListener("DOMContentLoaded", function () {

    const vendorItemInput =
        document.querySelector('[name="Input.VendorItemId"]');

    if (!vendorItemInput) return;

    const form = vendorItemInput.closest("form");

    if (!form) return;

    const tokenInput = form.querySelector(
        '[name="__RequestVerificationToken"]'
    );

    if (!tokenInput) return;

    const token = tokenInput.value;


    // ==========================================
    // RESTORE TEMPORARY IMAGES
    // ==========================================

    let restoredImages = [];

    const previewData = document.getElementById(
        "temporary-image-preview-data"
    );

    if (previewData) {
        try {
            const data = JSON.parse(previewData.textContent);

            restoredImages = Array.isArray(data)
                ? data
                : [];
        }
        catch (error) {
            console.error(
                "Unable to restore temporary images.",
                error
            );
        }
    }


    // ==========================================
    // RESTORE SAVED DRAFT IMAGES
    // ==========================================

    let savedImageGroups = {};
    let documentId = "";
    let restoreError = false;

    const savedPreviewData = document.getElementById(
        "saved-image-preview-data"
    );

    if (savedPreviewData) {
        try {
            const data = JSON.parse(
                savedPreviewData.textContent
            );

            savedImageGroups = data?.groups ?? {};

            documentId = String(
                data?.documentId ?? ""
            );
        }
        catch (error) {
            restoreError = true;

            console.error(
                "Unable to restore saved images.",
                error
            );
        }
    }

    if (!documentId) {
        documentId = form.querySelector(
            '[name="Input.Id"]'
        )?.value ?? "";
    }

    if (documentId && !savedPreviewData) {
        restoreError = true;
    }


    // ==========================================
    // IMAGE UPLOADERS
    // ==========================================

    form.querySelectorAll(".image-uploader")
        .forEach(function (uploader) {

            const fileInput =
                uploader.querySelector(".image-file");

            const previewList =
                uploader.querySelector(".image-preview-list");

            const message =
                uploader.querySelector(".image-message");

            const imageSequence =
                uploader.dataset.imageSequence;

            const maxFiles = imageSequence
                ? 1
                : Number(uploader.dataset.maxFiles);


            // ==================================
            // UPLOAD IMAGE
            // ==================================

            fileInput.addEventListener(
                "change",
                async function () {

                    const files = Array.from(fileInput.files);

                    fileInput.value = "";
                    message.textContent = "";

                    if (files.length === 0) return;

                    if (previewList.children.length +
                        files.length > maxFiles) {

                        message.textContent =
                            `Maximum ${maxFiles} images are allowed.`;

                        return;
                    }

                    fileInput.dataset.uploading = "true";
                    fileInput.disabled = true;

                    try {
                        for (const file of files) {

                            const formData = new FormData();

                            formData.append("file", file);

                            formData.append(
                                "vendorItemId",
                                vendorItemInput.value
                            );

                            formData.append(
                                "sectionKey",
                                uploader.dataset.section
                            );

                            formData.append(
                                "imageType",
                                uploader.dataset.imageType
                            );

                            if (imageSequence) {
                                formData.append(
                                    "imageSequence",
                                    imageSequence
                                );
                            }

                            formData.append(
                                "__RequestVerificationToken",
                                token
                            );

                            const response = await fetch(
                                uploader.dataset.uploadUrl,
                                {
                                    method: "POST",
                                    body: formData
                                }
                            );

                            const result = await response.json()
                                .catch(() => null);

                            if (!response.ok || !result?.success) {
                                throw new Error(
                                    result?.message ||
                                    "Image upload failed."
                                );
                            }

                            addPreview(result.data);
                        }
                    }
                    catch (error) {
                        message.textContent = error.message;
                    }
                    finally {

                        delete fileInput.dataset.uploading;

                        const eprContainer = uploader.closest(
                            ".epr-upload-container"
                        );

                        fileInput.disabled =
                            eprContainer?.hidden === true;
                    }
                }
            );


            // ==================================
            // ADD IMAGE PREVIEW
            // ==================================

            function addPreview(data) {

                const existingImageId =
                    Number(data?.existingImageId);

                const isSaved =
                    Number.isInteger(existingImageId) &&
                    existingImageId > 0;

                const uploadToken = data?.uploadToken;

                const sequence = Number(
                    data?.imageSequence ?? imageSequence
                );

                if ((!isSaved && !uploadToken) ||
                    (isSaved && (!documentId || uploadToken))) {

                    message.textContent =
                        "Invalid image reference.";

                    return;
                }

                if (!Number.isInteger(sequence) ||
                    sequence < 1 ||
                    sequence > 3) {

                    message.textContent =
                        "Invalid image sequence.";

                    return;
                }

                const alreadyDisplayed = Array.from(
                    previewList.querySelectorAll(".image-item")
                ).some(item => isSaved
                    ? item.dataset.existingImageId ===
                    String(existingImageId)

                    : item.dataset.uploadToken === uploadToken);

                if (alreadyDisplayed) return;

                const card = document.createElement("div");

                card.className =
                    "border rounded-3 p-2 image-item";

                card.dataset.imageSequence = String(sequence);

                if (isSaved) {
                    card.dataset.existingImageId =
                        String(existingImageId);
                }
                else {
                    card.dataset.uploadToken = uploadToken;
                }

                const previewUrl = new URL(
                    uploader.dataset.previewUrl,
                    window.location.href
                );

                // Saved Draft Image

                if (isSaved) {

                    previewUrl.searchParams.delete(
                        "uploadToken"
                    );

                    previewUrl.searchParams.set(
                        "documentId",
                        documentId
                    );

                    previewUrl.searchParams.set(
                        "existingImageId",
                        String(existingImageId)
                    );
                }

                // Temporary Image

                else {

                    previewUrl.searchParams.delete(
                        "documentId"
                    );

                    previewUrl.searchParams.delete(
                        "existingImageId"
                    );

                    previewUrl.searchParams.set(
                        "uploadToken",
                        uploadToken
                    );
                }

                const image = document.createElement("img");

                image.alt =
                    data.fileName || "Packaging image";

                image.className =
                    "img-thumbnail d-block mb-2";

                image.style.width = "140px";
                image.style.height = "110px";
                image.style.objectFit = "contain";


                // ==================================
                // REMOVE BUTTON
                // ==================================

                const button =
                    document.createElement("button");

                button.type = "button";

                button.className =
                    "btn btn-outline-danger btn-sm w-100";

                button.textContent = "Remove";

                button.addEventListener(
                    "click",
                    async function () {

                        message.textContent = "";

                        // Saved image is deleted only on Draft Save.

                        if (isSaved) {
                            card.remove();
                            return;
                        }

                        button.disabled = true;
                        card.dataset.removing = "true";

                        try {
                            const formData = new FormData();

                            formData.append(
                                "uploadToken",
                                uploadToken
                            );

                            formData.append(
                                "__RequestVerificationToken",
                                token
                            );

                            const response = await fetch(
                                uploader.dataset.removeUrl,
                                {
                                    method: "POST",
                                    body: formData
                                }
                            );

                            const result =
                                await response.json()
                                    .catch(() => null);

                            if (!response.ok ||
                                !result?.success) {

                                throw new Error(
                                    result?.message ||
                                    "Remove failed."
                                );
                            }

                            card.remove();
                        }
                        catch (error) {

                            message.textContent =
                                error.message;

                            button.disabled = false;

                            delete card.dataset.removing;
                        }
                    }
                );

                card.appendChild(image);
                card.appendChild(button);

                card.dataset.previewLoading = "true";

                image.addEventListener(
                    "load",
                    function () {
                        delete card.dataset.previewLoading;
                    },
                    { once: true }
                );

                image.addEventListener(
                    "error",
                    function () {

                        if (!card.isConnected) return;

                        delete card.dataset.previewLoading;

                        if (isSaved) {

                            message.textContent =
                                "Saved image preview unavailable. " +
                                "The image remains selected.";
                        }
                        else {

                            card.remove();

                            message.textContent =
                                "Image preview is unavailable. " +
                                "Please upload again.";
                        }
                    },
                    { once: true }
                );

                previewList.appendChild(card);

                image.src = previewUrl.toString();
            }


            // ==================================
            // RESTORE SAVED IMAGES
            // ==================================

            const savedGroup =
                savedImageGroups[uploader.dataset.fieldPrefix];

            if (Array.isArray(savedGroup)) {

                for (const data of savedGroup) {

                    if (!data ||
                        !data.existingImageId ||
                        data.imageType !== uploader.dataset.imageType ||
                        Number(data.imageSequence) !==
                        Number(imageSequence)) {

                        continue;
                    }

                    if (previewList.querySelectorAll(
                        ".image-item"
                    ).length >= maxFiles) {

                        break;
                    }

                    addPreview(data);
                }
            }


            // ==================================
            // RESTORE TEMPORARY IMAGES
            // ==================================

            const matchingImages =
                restoredImages.filter(function (data) {

                    return data &&
                        data.uploadToken &&
                        data.sectionKey ===
                        uploader.dataset.section &&
                        data.imageType ===
                        uploader.dataset.imageType &&
                        Number(data.imageSequence) ===
                        Number(imageSequence);
                });

            for (const data of matchingImages) {

                if (previewList.querySelectorAll(
                    ".image-item"
                ).length >= maxFiles) {

                    break;
                }

                addPreview(data);
            }
        });


    // ==========================================
    // EPR COMPLIANCE YES / NO
    // ==========================================

    form.querySelectorAll("select[data-epr-section]")
        .forEach(function (dropdown) {

            const section = dropdown.dataset.eprSection;

            const container = form.querySelector(
                `.epr-upload-container[data-section="${section}"]`
            );

            if (!container) return;

            function toggleEprImages() {

                const isYes =
                    dropdown.value.toLowerCase() === "yes";

                container.hidden = !isYes;

                const fileInput =
                    container.querySelector(".image-file");

                if (fileInput) {

                    fileInput.disabled =
                        !isYes ||
                        fileInput.dataset.uploading === "true";
                }
            }

            dropdown.addEventListener(
                "change",
                toggleEprImages
            );

            toggleEprImages();
        });


    // ==========================================
    // BIND IMAGES BEFORE SUBMIT
    // ==========================================

    form.addEventListener("submit", function (event) {

        if (restoreError) {

            event.preventDefault();

            alert(
                "Saved images could not be restored. " +
                "Please reload the page."
            );

            return;
        }

        if (form.querySelector(
            '.image-file[data-uploading="true"], ' +
            '.image-item[data-removing="true"], ' +
            '.image-item[data-preview-loading="true"]'
        )) {

            event.preventDefault();

            alert(
                "Please wait until image processing is completed."
            );

            return;
        }

        form.querySelectorAll(".generated-image-input")
            .forEach(input => input.remove());

        const collectionIndexes = new Map();

        const uploaders =
            form.querySelectorAll(".image-uploader");

        for (const uploader of uploaders) {

            const fieldPrefix =
                uploader.dataset.fieldPrefix;

            const imageType =
                uploader.dataset.imageType;

            const imageSequence =
                uploader.dataset.imageSequence;

            if (!fieldPrefix) continue;


            // Skip EPR images when No.

            const eprContainer = uploader.closest(
                ".epr-upload-container"
            );

            if (eprContainer?.hidden === true)
                continue;


            // Skip unselected Additional Packaging.

            const additionalSection = uploader.closest(
                ".additional-section"
            );

            if (additionalSection) {

                const selectedInput =
                    additionalSection.querySelector(
                        ".additional-selected"
                    );

                if (additionalSection.hidden ||
                    selectedInput?.value.toLowerCase() === "false") {

                    continue;
                }
            }


            // Skip unselected Tertiary Packaging.

            if (uploader.dataset.section === "Tertiary") {

                const tertiaryCheckbox = form.querySelector(
                    'input[type="checkbox"][name="Input.IsTertiary"]'
                );

                const tertiaryInput = form.querySelector(
                    'input[type="radio"][name="Input.IsTertiary"]:checked'
                ) || form.querySelector(
                    '[name="Input.IsTertiary"]'
                );

                if (tertiaryCheckbox &&
                    !tertiaryCheckbox.checked) {

                    continue;
                }

                if (!tertiaryCheckbox &&
                    ["false", "no", "0"].includes(
                        tertiaryInput?.value.toLowerCase()
                    )) {

                    continue;
                }
            }


            // Read all selected image cards.

            const imageCards =
                uploader.querySelectorAll(".image-item");

            for (const card of imageCards) {

                const uploadToken =
                    card.dataset.uploadToken;

                const existingImageId =
                    card.dataset.existingImageId;

                if (!uploadToken && !existingImageId)
                    continue;

                const sequence = Number(
                    card.dataset.imageSequence ||
                    imageSequence
                );

                if (!Number.isInteger(sequence) ||
                    sequence < 1 ||
                    sequence > 3) {

                    event.preventDefault();

                    alert("Invalid image sequence.");

                    return;
                }

                const index =
                    collectionIndexes.get(fieldPrefix) ?? 0;

                const prefix =
                    `${fieldPrefix}[${index}]`;

                addHiddenInput(
                    `${prefix}.ImageSequence`,
                    sequence
                );

                addHiddenInput(
                    `${prefix}.ImageType`,
                    imageType
                );

                if (uploadToken) {

                    addHiddenInput(
                        `${prefix}.UploadToken`,
                        uploadToken
                    );
                }
                else if (existingImageId) {

                    addHiddenInput(
                        `${prefix}.ExistingImageId`,
                        existingImageId
                    );
                }

                collectionIndexes.set(
                    fieldPrefix,
                    index + 1
                );
            }
        }
    });


    // ==========================================
    // CREATE HIDDEN INPUT
    // ==========================================

    function addHiddenInput(name, value) {

        const input =
            document.createElement("input");

        input.type = "hidden";
        input.name = name;
        input.value = value;
        input.className = "generated-image-input";

        form.appendChild(input);
    }

});