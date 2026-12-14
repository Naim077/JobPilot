document.addEventListener("DOMContentLoaded", () => {
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll(".jp-sidebar .nav-link").forEach(link => {
        const href = (link.getAttribute("href") || "").toLowerCase();
        if (href && href !== "/" && currentPath.startsWith(href)) {
            link.classList.add("active", "bg-primary");
        }
    });
});
