function previewImage(input) {
    const preview = document.getElementById("imagePreview");
    const wrapper = document.getElementById("imagePreviewWrapper");

    if (!preview || !wrapper) return;

    if (input.files && input.files[0]) {
        const reader = new FileReader();

        reader.onload = e => {
            preview.src = e.target.result;
            wrapper.style.display = "block";
        };

        reader.readAsDataURL(input.files[0]);
    }
}

function removePreview() {
    const input = document.querySelector('input[type="file"][name="ImageFile"]');
    const wrapper = document.getElementById("imagePreviewWrapper");
    const removeInput = document.getElementById("removeImageInput");
    const imageUrlInput = document.querySelector('input[name="ImageUrl"]');

    if (input) input.value = "";
    if (wrapper) wrapper.style.display = "none";

    // këto ekzistojnë vetëm në Edit
    if (removeInput) removeInput.value = "true";
    if (imageUrlInput) imageUrlInput.value = "";
}
