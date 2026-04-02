function submitCrudForm(form) {
    const formData = new FormData(form);

    fetch(form.action, {
        method: "POST",
        body: formData
    })
        .then(r => {
            const contentType = r.headers.get("content-type");

            if (contentType && contentType.includes("application/json")) {
                return r.json();
            }

            // nëse serveri kthen HTML (validime)
            return r.text();
        })
        .then(data => {

            // 🟥 VALIDIME (HTML i kthyer)
            if (typeof data === "string") {
                document.getElementById("crudModalContent").innerHTML = data;
                return;
            }

            // 🔁 Redirect (p.sh. self-delete user)
            if (data.redirect) {
                window.location.href = data.redirect;
                return;
            }

            // ❌ Gabim logjik (p.sh. kategori ka produkte)
            if (data.success === false && data.message) {
                closeCrudModal();
                showErrorDialog(data.message);
                return;
            }

            // ✅ Sukses
            if (data.success) {
                closeCrudModal();
                location.reload();
            }
        })
        .catch(console.error);
}
function openCrudModal(url) {
    fetch(url)
        .then(r => r.text())
        .then(html => {
            const container = document.getElementById("crudModalContent");
            container.innerHTML = html;

            // ⬇️ tani elementi ekziston në DOM
            const selfDeleteWarning = container.querySelector("#selfDeleteWarning");

            if (selfDeleteWarning) {
                // pastro modal content
                document.getElementById("crudModalContent").innerHTML = "";

                document.getElementById("crudModal").style.display = "none";
                document.body.classList.remove("modal-open");

                showErrorDialog(selfDeleteWarning.dataset.message);
                return;
            }


            document.getElementById("crudModal").style.display = "flex";
            document.body.classList.add("modal-open");
        })
        .catch(console.error);
}



function closeCrudModal() {
    document.getElementById("crudModal").style.display = "none";
    document.getElementById("crudModalContent").innerHTML = "";
    document.body.classList.remove("modal-open");
}

function showErrorDialog(message) {
    document.getElementById("errorDialogMessage").textContent = message;
    document.getElementById("errorDialogOverlay").style.display = "flex";
}

function closeErrorDialog() {
    document.getElementById("errorDialogOverlay").style.display = "none";
}

document.getElementById("errorDialogOverlay")
    .addEventListener("click", e => {
        if (e.target.id === "errorDialogOverlay") {
            closeErrorDialog();
        }
    });

document.addEventListener("keydown", e => {
    if (e.key === "Escape") {
        closeErrorDialog();
    }
});
