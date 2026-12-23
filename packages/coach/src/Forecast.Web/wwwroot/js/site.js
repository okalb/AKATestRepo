document.querySelector(".investigation-form")?.addEventListener("submit", (event) => {
    if (!event.currentTarget.checkValidity()) return;
    const button = event.currentTarget.querySelector("[data-investigate]");
    button.disabled = true;
    button.textContent = "Investigation running...";
    document.getElementById("run-status").textContent =
        "Building progressive findings through four Foundry agents. This can take up to 180 seconds.";
});
