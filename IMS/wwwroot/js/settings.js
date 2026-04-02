function openDeleteAccountModal() {
    document.getElementById("deleteAccountModal").classList.add("active");
    document.body.classList.add("modal-open");
}

function closeDeleteAccountModal() {
    document.getElementById("deleteAccountModal").classList.remove("active");
    document.body.classList.remove("modal-open");
}

//toggle sidebar per mobile

function toggleSidebar() {
    const sidebar = document.querySelector('.dashboard_sidebar');
    if (!sidebar) return;

    sidebar.classList.toggle('active');

    const isOpen = sidebar.classList.contains('active');
    document.body.classList.toggle('sidebar-open', isOpen);

    let overlay = document.querySelector('.sidebar-overlay');

    if (isOpen) {
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.className = 'sidebar-overlay';
            overlay.onclick = toggleSidebar;
            document.body.appendChild(overlay);
        }
    } else {
        if (overlay) overlay.remove();
    }
}

