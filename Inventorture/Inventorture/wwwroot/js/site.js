// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function openLogin() {
    document.getElementById("loginPopup")
        .style.display = "flex"
}

function closeLogin(){
    document.getElementById("loginPopup")
        .style.display = "none"
}

document.addEventListener("keydown",
    function(event){
    if (event.key === "Escape"){
        closeLogin();
    }
});



const darkModeButton = document.getElementById("darkModeToggle");

darkModeButton.addEventListener("click", function(){
    document.body.classList.toggle("dark-mode");
})



document.addEventListener("DOMContentLoaded", function(){
    
    const popup = document.getElementById("itemPopup");
    
    const popupName = document.getElementById("itemPopupName");
    const popupPosition = document.getElementById("itemPopupPosition");
    const popupQuantity = document.getElementById("itemPopupQuantity");
    
    const closeButton = document.getElementById("closePopup");
    
    document.addEventListener("click", function(event){
        
        const item = event.target.closest(".result-item");
        
        if (item) {
            popupName.textContent = item.dataset.name;
            popupPosition.textContent = item.dataset.position;
            popupQuantity.textContent = item.dataset.quantity;

            popup.style.display = "flex";
        }
    });
    closeButton.addEventListener("click", function () {
        popup.style.display = "none";
    });
})


/*ITEM POPUP*/

