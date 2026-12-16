document.addEventListener("DOMContentLoaded", function () {

    const popup = document.getElementById("itemPopup");
    const cancelButton = popup?.querySelector(".cancel-button");
    const saveButton = popup?.querySelector(".save-button");
    const deleteButton = popup?.querySelector(".delete-button");

    const popupId = document.getElementById("popupId");
    const popupName = document.getElementById("popupName");
    const popupPosition = document.getElementById("popupPosition");
    const popupQuantity = document.getElementById("popupQuantity");

    const addItemButton = document.getElementById("addItemButton");
    const searchInput = document.getElementById("searchInput");
    const searchResults = document.getElementById("searchResults");
    const searchUrl = document.getElementById("searchUrl")?.value;

    // Check whether all required elements exist
    if (!popup || !cancelButton || !saveButton || !deleteButton ||
        !popupId || !popupName || !popupPosition || !popupQuantity ||
        !addItemButton || !searchInput || !searchResults || !searchUrl) {
        console.error("One or more popup elements were not found.");
        return;
    }

    // Open popup when an inventory item is clicked
    document.addEventListener("click", function (event) {

        const item = event.target.closest(".result-item");

        if (!item) return;

        const text = sel => item.querySelector(sel).textContent.trim();

        popupId.value = item.dataset.id;
        popupName.value = text(".product-name");
        popupPosition.value = text(".product-position");
        popupQuantity.value = text(".product-quantity");
        deleteButton.style.display = "";
        popup.style.display = "flex";
    });

    // Close popup
    cancelButton.addEventListener("click", function () {
        popup.style.display = "none";
    });

    // Close popup with Escape
    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            popup.style.display = "none";
        }
    });

    const token = () =>
        document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    async function refreshResults() {
        const url = new URL(searchUrl, window.location.origin);
        url.searchParams.set("searchTerm", searchInput.value);
        const res = await fetch(url);
        if (res.ok) searchResults.innerHTML = await res.text();
    }

    // Save / update
    saveButton.addEventListener("click", async function () {
        const fd = new FormData();
        fd.set("Input.Id", popupId.value || "0");
        fd.set("Input.Name", popupName.value);
        fd.set("Input.Position", popupPosition.value);
        fd.set("Input.Quantity", popupQuantity.value);
        fd.set("__RequestVerificationToken", token());

        const res = await fetch("?handler=Save", { method: "POST", body: fd });
        if (!res.ok) { alert("Could not save item."); return; }

        popup.style.display = "none";
        await refreshResults();
    });

    // Delete
    deleteButton.addEventListener("click", async function () {
        if (!confirm("Are you sure you want to delete this item?")) return;

        const fd = new FormData();
        fd.set("id", popupId.value);
        fd.set("__RequestVerificationToken", token());

        const res = await fetch("?handler=Delete", { method: "POST", body: fd });
        if (!res.ok) { alert("Could not delete item."); return; }

        popup.style.display = "none";
        await refreshResults();
    });

    // Add new item
    addItemButton.addEventListener("click", function () {
        popupId.value = "";
        popupName.value = "";
        popupPosition.value = "";
        popupQuantity.value = 1;
        deleteButton.style.display = "none";
        popup.style.display = "flex";
    });
});