
const searchInput = document.getElementById("searchInput");
const searchResults = document.getElementById("searchResults");

const searchUrl = document.getElementById("searchUrl").value;

let debounceTimer;

searchInput.addEventListener("input", () => {
    clearTimeout(debounceTimer);

    debounceTimer = setTimeout(async () => {
        const url = new URL(searchUrl, window.location.origin);

        url.searchParams.set("searchTerm", searchInput.value);

        try {
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error("Search request failed");
            }

            const html = await response.text();

            searchResults.innerHTML = html;
        }
        catch (error) {
            console.error(error);
        }

    }, 250);
});
