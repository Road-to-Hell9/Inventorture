document.addEventListener("DOMContentLoaded", function () {

    const popup = document.getElementById("itemPopup");
    const cancelButton = document.querySelector(".cancel-button");

    const popupId = document.getElementById("popupId");
    const popupName = document.getElementById("popupName");
    const popupPosition = document.getElementById("popupPosition");
    const popupQuantity = document.getElementById("popupQuantity");

    // Check whether all required elements exist
    if (!popup || !cancelButton || !popupId ||
        !popupName || !popupPosition || !popupQuantity) {
        console.error("One or more popup elements were not found.");
        return;
    }

    // Open popup when an inventory item is clicked
    document.addEventListener("click", function (event) {

        const item = event.target.closest(".result-item");

        if (!item) return;

        popupId.value = item.dataset.id;
        popupName.value = item.dataset.name;
        popupPosition.value = item.dataset.position;
        popupQuantity.value = item.dataset.quantity;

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
});