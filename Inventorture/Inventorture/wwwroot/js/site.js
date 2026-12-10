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
