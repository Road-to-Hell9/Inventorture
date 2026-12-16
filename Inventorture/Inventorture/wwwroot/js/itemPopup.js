

document.addEventListener("DOMContentLoaded", function () {

    // Popup elements
    const popup = document.getElementById("itemPopup");
    const cancelButton = popup.querySelector(".cancel-button");
    const saveButton = popup.querySelector(".save-button");
    const deleteButton = popup.querySelector(".delete-button");
    const addItemButton = document.getElementById("addItemButton");

    // Input fields
    const popupId = document.getElementById("popupId");
    const popupName = document.getElementById("popupName");
    const popupPosition = document.getElementById("popupPosition");
    const popupQuantity = document.getElementById("popupQuantity");
    const popupTitle = document.getElementById("popupTitle");

    const searchInput = document.getElementById("searchInput");
    const searchResults = document.getElementById("searchResults");
    const searchUrl = document.getElementById("searchUrl").value;

    let currentUser = null;
    let currentRole = null;

    // CSRF token
    const token = () =>
        document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value ?? "";

    // Load current user
    async function loadCurrentUser() {
        try {
            const response = await fetch("/api/auth/me", {
                credentials: "same-origin"
            });

            if (!response.ok) {
                currentUser = null;
                currentRole = null;
                return;
            }

            const data = await response.json();

            currentUser = data.username;
            currentRole = data.role;

        } catch (error) {
            console.error("Authentication check failed:", error);
            currentUser = null;
            currentRole = null;
        }
    }

    // Open popup
    function openPopup() {
        popup.hidden = false;
        popup.style.display = "flex";
    }

    // Close popup
    function closePopup() {
        popup.style.display = "none";
        popup.hidden = true;
    }

    // Configure fields according to role
    function configurePopup(role) {

        const isAdmin = role === "Admin";
        const isUser = role === "User";

        popupName.disabled = !isAdmin;
        popupPosition.disabled = !isAdmin;
        popupQuantity.disabled = !(isAdmin || isUser);

        deleteButton.hidden = !isAdmin;
        saveButton.hidden = !(isAdmin || isUser);

        popupTitle.textContent = isAdmin
            ? "Edit Inventory Item"
            : "Change Quantity";
    }

    // Refresh results
    async function refreshResults() {

        const url = new URL(searchUrl, window.location.origin);
        url.searchParams.set("searchTerm", searchInput.value);

        const response = await fetch(url);

        if (response.ok) {
            searchResults.innerHTML = await response.text();
        }
    }

    // Click on inventory item
    document.addEventListener("click", async function (event) {

        const item = event.target.closest(".result-item");

        if (!item) return;

        await loadCurrentUser();

        if (!currentUser) return;

        const getText = selector =>
            item.querySelector(selector).textContent.trim();

        popupId.value = item.dataset.id;
        popupName.value = getText(".product-name");
        popupPosition.value = getText(".product-position");
        popupQuantity.value = getText(".product-quantity");

        configurePopup(currentRole);
        openPopup();
    });

    // Cancel
    cancelButton.addEventListener("click", closePopup);

    // Escape
    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            closePopup();
        }
    });

    // Save item or quantity
    saveButton.addEventListener("click", async function () {

        await loadCurrentUser();

        if (currentRole !== "Admin" && currentRole !== "User") {
            return;
        }

        const fd = new FormData();

        fd.set("__RequestVerificationToken", token());

        let handler;

        if (currentRole === "Admin") {

            handler = "Save";

            fd.set("Input.Id", popupId.value || "0");
            fd.set("Input.Name", popupName.value);
            fd.set("Input.Position", popupPosition.value);
            fd.set("Input.Quantity", popupQuantity.value);

        } else {

            handler = "Quantity";

            const quantity = Number(popupQuantity.value);

            if (!Number.isInteger(quantity) || quantity < 0) {
                alert("Please enter a valid quantity.");
                return;
            }

            fd.set("id", popupId.value);
            fd.set("quantity", quantity);
        }

        const response = await fetch(`?handler=${handler}`, {
            method: "POST",
            body: fd
        });

        if (!response.ok) {
            alert("Could not save changes.");
            console.error("Save failed:", response.status);
            return;
        }

        closePopup();
        await refreshResults();
    });

    // Delete item
    deleteButton.addEventListener("click", async function () {

        await loadCurrentUser();

        if (currentRole !== "Admin") return;

        if (!confirm("Are you sure you want to delete this item?")) {
            return;
        }

        const fd = new FormData();

        fd.set("id", popupId.value);
        fd.set("__RequestVerificationToken", token());

        const response = await fetch("?handler=Delete", {
            method: "POST",
            body: fd
        });

        if (!response.ok) {
            alert("Could not delete item.");
            return;
        }

        closePopup();
        await refreshResults();
    });

    // Add new item (Admin only)
    addItemButton.addEventListener("click", async function () {

        await loadCurrentUser();

        if (currentRole !== "Admin") return;

        popupId.value = "";
        popupName.value = "";
        popupPosition.value = "";
        popupQuantity.value = 1;

        configurePopup("Admin");
        deleteButton.hidden = true;

        openPopup();
    });

    // Initial authentication check
    loadCurrentUser();

});
