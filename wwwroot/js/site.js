// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Function to sync sidebar height with page height
function syncSidebarHeight() {
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.querySelector('.main-content');
    
    if (sidebar && mainContent && window.innerWidth > 768) {
        const contentHeight = mainContent.offsetHeight;
        const viewportHeight = window.innerHeight;
        const maxHeight = Math.max(contentHeight, viewportHeight);
        sidebar.style.height = maxHeight + 'px';
    } else if (sidebar) {
        sidebar.style.height = ''; // Reset on mobile
    }
}

// Toggle sidebar smoothly
document.addEventListener('DOMContentLoaded', function() {
    const menuToggle = document.getElementById('menuToggle');
    const sidebar = document.getElementById('sidebar');
    const sidebarOverlay = document.getElementById('sidebarOverlay');
    const isMobile = window.innerWidth <= 768;
    
    // Initial sync
    syncSidebarHeight();
    
    function toggleSidebar() {
        if (isMobile) {
            // Mobile: slide in/out
            sidebar.classList.toggle('open');
            if (sidebar.classList.contains('open')) {
                sidebarOverlay.classList.add('show');
                document.body.style.overflow = 'hidden'; // Prevent body scroll
            } else {
                sidebarOverlay.classList.remove('show');
                document.body.style.overflow = ''; // Restore body scroll
            }
        } else {
            // Desktop: collapse/expand
            sidebar.classList.toggle('collapsed');
            menuToggle.classList.toggle('active');
            // Update app container class for CSS compatibility
            document.querySelector('.app-container').classList.toggle('sidebar-collapsed');
        }
    }
    
    function closeSidebar() {
        if (isMobile && sidebar.classList.contains('open')) {
            sidebar.classList.remove('open');
            sidebarOverlay.classList.remove('show');
            document.body.style.overflow = '';
        }
    }
    
    if (menuToggle && sidebar) {
        menuToggle.addEventListener('click', function(e) {
            e.stopPropagation();
            toggleSidebar();
        });
    }
    
    // Close sidebar when clicking overlay
    if (sidebarOverlay) {
        sidebarOverlay.addEventListener('click', closeSidebar);
    }
    
    // Close sidebar when clicking outside on mobile
    document.addEventListener('click', function(event) {
        if (isMobile) {
            if (sidebar && sidebar.classList.contains('open')) {
                if (!sidebar.contains(event.target) && !menuToggle.contains(event.target)) {
                    closeSidebar();
                }
            }
        }
    });
    
    // Handle window resize
    let resizeTimer;
    const appContainer = document.querySelector('.app-container');
    window.addEventListener('resize', function() {
        clearTimeout(resizeTimer);
        resizeTimer = setTimeout(function() {
            const newIsMobile = window.innerWidth <= 768;
            if (newIsMobile !== isMobile) {
                // Reset sidebar state on breakpoint change
                if (newIsMobile) {
                    sidebar.classList.remove('collapsed');
                    sidebar.classList.remove('open');
                    sidebarOverlay.classList.remove('show');
                    menuToggle.classList.remove('active');
                    if (appContainer) appContainer.classList.remove('sidebar-collapsed');
                } else {
                    sidebar.classList.remove('open');
                    sidebarOverlay.classList.remove('show');
                }
                document.body.style.overflow = '';
            }
            // Sync sidebar height on resize
            syncSidebarHeight();
        }, 250);
    });
    
    // Watch for content changes to update sidebar height
    const mainContent = document.querySelector('.main-content');
    if (mainContent) {
        const observer = new MutationObserver(function() {
            syncSidebarHeight();
        });
        
        observer.observe(mainContent, {
            childList: true,
            subtree: true,
            attributes: false
        });
    }
    
    // Sync sidebar height after images load
    window.addEventListener('load', function() {
        syncSidebarHeight();
    });
    
    // Sync sidebar height periodically (fallback)
    setInterval(syncSidebarHeight, 2000);
    
    // Close sidebar on ESC key
    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape' && isMobile && sidebar.classList.contains('open')) {
            closeSidebar();
        }
    });
});