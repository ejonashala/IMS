const DEFAULT_PROFILE_PHOTO = "/images/users/user.png";

let photoMode = null;

let isRemovingPhoto = false;

let currentProfilePhoto = null;


function openPhotoModal() {
    const sidebarImg = document.querySelector(".sidebar-profile-img");

    currentProfilePhoto = sidebarImg
        ? sidebarImg.src
        : DEFAULT_PROFILE_PHOTO;

    resetPhotoModal(false);

    document.getElementById("profilePhotoPreview").src = currentProfilePhoto;

    document.getElementById("photoModal").style.display = "flex";
    document.body.classList.add("modal-open"); 
}




/* ===== STEP 1 ===== */

function triggerFileUpload() {
    document.getElementById("profilePhotoInput").click();
}

function showUrlInput() {
    photoMode = "url";
    document.getElementById("photoActionInitial").style.display = "none";
    document.getElementById("photoUrlBox").style.display = "block";
    document.getElementById("photoActionConfirm").style.display = "flex";
}

/* ===== FILE SELECTED ===== */

function onFileSelected(input) {
    if (!input.files || !input.files[0]) return;

    const reader = new FileReader();
    reader.onload = e => {
        document.getElementById("profilePhotoPreview").src = e.target.result;
    };
    reader.readAsDataURL(input.files[0]);

    photoMode = "file";
    document.getElementById("photoActionInitial").style.display = "none";
    document.getElementById("photoActionConfirm").style.display = "flex";
}

/* ===== URL TYPED ===== */

function onUrlTyped() {
    // OK shfaqet sepse jemi tashmë në confirm state
}

/* ===== CONFIRM ===== */

function confirmPhoto() {
    const formData = new FormData();

    /* ===== REMOVE FOTO ===== */
    if (photoMode === "remove") {
        formData.append("RemovePhoto", "true");

        fetch("/SettingsMvc/SaveProfilePhoto", {
            method: "POST",
            body: formData
        })
            .then(r => r.json())
            .then(data => {
                if (data.success) {
                    document.querySelectorAll(".sidebar-profile-img")
                        .forEach(img => img.src = data.photoUrl);

                    document.getElementById("profilePhotoPreview").src = data.photoUrl;
                    closePhotoModal();
                }

            })
            .catch(console.error);

        return;
    }

    /* ===== FILE ===== */
    if (photoMode === "file") {
        const file = document.getElementById("profilePhotoInput").files[0];
        if (!file) return;
        formData.append("PhotoFile", file);
    }

    /* ===== URL ===== */
    if (photoMode === "url") {
        const url = document.getElementById("photoUrlInput").value.trim();

        if (!url) {
            showUrlWarning("Ju lutem vendosni URL të fotos.");
            return;
        }

        if (!isValidImageUrl(url)) {
            showUrlWarning("URL nuk është valide ose nuk është foto.");
            return;
        }

        formData.append("PhotoUrl", url);
    }

    fetch("/SettingsMvc/SaveProfilePhoto", {
        method: "POST",
        body: formData
    })
        .then(r => r.json())
        .then(data => {
            if (data.success) {
                document.querySelectorAll(".sidebar-profile-img")
                    .forEach(img => img.src = data.photoUrl);

                document.getElementById("profilePhotoPreview").src = data.photoUrl;
                closePhotoModal();
            }
        })
        .catch(console.error);

}



function showUrlWarning(message) {
    const warning = document.getElementById("urlWarning");
    warning.textContent = message;
    warning.style.display = "block";
}

function closePhotoModal() {
    document.getElementById("photoModal").style.display = "none";
    document.body.classList.remove("modal-open");
    resetPhotoModal();
}



function cancelPhotoChange() {
    photoMode = null;

    // kthe preview-n në foton origjinale
    document.getElementById("profilePhotoPreview").src =
        currentProfilePhoto || DEFAULT_PROFILE_PHOTO;

    // reset UI, por MOS prek preview-n
    document.getElementById("profilePhotoInput").value = "";
    document.getElementById("photoUrlInput").value = "";

    document.getElementById("photoActionInitial").style.display = "flex";
    document.getElementById("photoUrlBox").style.display = "none";
    document.getElementById("photoActionConfirm").style.display = "none";

    document.getElementById("urlWarning").style.display = "none";
}

function removePhotoUI() {
    // Preview → default
    document.getElementById("profilePhotoPreview").src = DEFAULT_PROFILE_PHOTO;

    // Pastro input-et
    document.getElementById("profilePhotoInput").value = "";
    document.getElementById("photoUrlInput").value = "";

    // Vendos remove mode
    photoMode = "remove";

    // UI state
    document.getElementById("photoActionInitial").style.display = "none";
    document.getElementById("photoUrlBox").style.display = "none";
    document.getElementById("photoActionConfirm").style.display = "flex";
}


/* ===== RESET ===== */

function resetPhotoModal(resetPreview = true) {
    photoMode = null;

    if (resetPreview) {
        document.getElementById("profilePhotoPreview").src = DEFAULT_PROFILE_PHOTO;
    }

    document.getElementById("profilePhotoPreview").src = DEFAULT_PROFILE_PHOTO;

    document.getElementById("profilePhotoInput").value = "";
    document.getElementById("photoUrlInput").value = "";

    document.getElementById("photoActionInitial").style.display = "flex";
    document.getElementById("photoUrlBox").style.display = "none";
    document.getElementById("photoActionConfirm").style.display = "none";

    document.getElementById("urlWarning").style.display = "none";
}


document.addEventListener("DOMContentLoaded", () => {
    const urlInput = document.getElementById("photoUrlInput");
    if (urlInput) {
        urlInput.addEventListener("input", () => {
            document.getElementById("urlWarning").style.display = "none";
        });
    }
});


function isValidImageUrl(url) {
    try {
        new URL(url);
        return /\.(jpg|jpeg|png|webp|gif)$/i.test(url);
    } catch {
        return false;
    }
}
