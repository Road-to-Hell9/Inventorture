
const searchResults = document.getElementById("searchResults");
const modalContainer = document.getElementById("modalContainer");
const searchInput = document.getElementById("searchInput");
const addItemButton = document.getElementById("addItemButton");

let debounceTimer;

// Load popup
async function openModal(id = null) {
    const url = new URL(
        "?handler=Modal",
        window.location.href
    );

    if (id !== null) {
        url.searchParams.set("id", id);
    }

    const response = await fetch(url);

    if (!response.ok) {
        alert("Could not load item.");
        return;
    }

    const html = await response.text();

    modalContainer.innerHTML =
        `<div class="modal-overlay">${html}</div>`;

    initializeModal();
}

// Close popup
function closeModal() {
    modalContainer.innerHTML = "";
}

// Initialize popup functionality
function initializeModal() {
    const modal = document.getElementById("inventoryModal");
    const header = document.getElementById("modalHeader");
    const form = document.getElementById("itemForm");

    document.getElementById("closeModal")
        .addEventListener("click", closeModal);

    document.getElementById("cancelModal")
        .addEventListener("click", closeModal);

    // Save / Update
    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const response = await fetch(form.action, {
            method: "POST",
            body: new FormData(form)
        });

        if (!response.ok) {
            alert("Could not save item.");
            return;
        }

        closeModal();
        await refreshResults();
    });

    // Delete
    const deleteButton = document.getElementById("deleteItem");

    if (deleteButton) {
        deleteButton.addEventListener("click", async () => {
            if (!confirm("Are you sure you want to delete this item?")) {
                return;
            }

            const formData = new FormData(form);
            formData.set("id", formData.get("Input.Id"));
            const url = new URL(
                "?handler=Delete",
                window.location.href
            );

            const response = await fetch(url, {
                method: "POST",
                body: formData
            });

            if (!response.ok) {
                alert("Could not delete item.");
                return;
            }

            closeModal();
            await refreshResults();
        });
    }

    // Make popup movable
    let offsetX = 0;
    let offsetY = 0;
    let dragging = false;

    header.addEventListener("pointerdown", (event) => {
        if (event.target.closest("button")) return;

        const rect = modal.getBoundingClientRect();

        modal.style.transform = "none";
        modal.style.left = rect.left + "px";
        modal.style.top = rect.top + "px";

        offsetX = event.clientX - rect.left;
        offsetY = event.clientY - rect.top;

        dragging = true;
        header.setPointerCapture(event.pointerId);
    });

    header.addEventListener("pointermove", (event) => {
        if (!dragging) return;

        const maxX = window.innerWidth - modal.offsetWidth;
        const maxY = window.innerHeight - modal.offsetHeight;

        modal.style.left = Math.max(
            0, Math.min(event.clientX - offsetX, maxX)
        ) + "px";

        modal.style.top = Math.max(
            0, Math.min(event.clientY - offsetY, maxY)
        ) + "px";
    });

    header.addEventListener("pointerup", () => {
        dragging = false;
    });

    header.addEventListener("pointercancel", () => {
        dragging = false;
    });
}

// Refresh results without reloading page
async function refreshResults() {
    const url = new URL(
        "?handler=Results",
        window.location.href
    );

    url.searchParams.set(
        "searchTerm",
        searchInput.value
    );

    const response = await fetch(url);

    if (response.ok) {
        searchResults.innerHTML = await response.text();
    }
}

// Click on inventory entry
searchResults.addEventListener("click", (event) => {
    const item = event.target.closest(".result-item");

    if (!item) return;

    openModal(item.dataset.id);
});

// Live search
searchInput.addEventListener("input", () => {
    clearTimeout(debounceTimer);

    debounceTimer = setTimeout(refreshResults, 250);
});

// Add new item
document.getElementById("addItemButton")
    .addEventListener("click", () => openModal());

// Close popup with Escape
document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") closeModal();
});
