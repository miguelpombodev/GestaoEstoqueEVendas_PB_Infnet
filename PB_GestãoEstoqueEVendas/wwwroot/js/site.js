document.addEventListener("DOMContentLoaded", () => {
    const input = document.querySelector("[data-table-search]");
    const table = document.querySelector("[data-search-table] tbody");
    if (input && table) input.addEventListener("input", () => {
        const term = input.value.toLocaleLowerCase("pt-BR");
        [...table.rows].forEach(row => row.hidden = !row.innerText.toLocaleLowerCase("pt-BR").includes(term));
    });
});