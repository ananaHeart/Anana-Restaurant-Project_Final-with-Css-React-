document.addEventListener('DOMContentLoaded', function () {
    const sidebar = document.querySelector('.app-sidebar');
    const toggleButton = document.querySelector('#sidebar-toggle-button');

    if (sidebar && toggleButton) {
        toggleButton.addEventListener('click', function () {
            sidebar.classList.toggle('collapsed');
        });
    }
});