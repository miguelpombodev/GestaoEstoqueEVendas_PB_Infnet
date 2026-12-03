document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("sale-lines");
    const add = document.getElementById("add-line");
    if (!container || !add) return;
    const products = container.querySelector("select").innerHTML;
    const renumber = () => [...container.querySelectorAll(".sale-line")].forEach((line, i) => {
        line.querySelector("select").name = `Lines[${i}].ProductId`;
        line.querySelector("input").name = `Lines[${i}].Quantity`;
    });
    add.addEventListener("click", () => {
        const line = document.createElement("div");
        line.className = "sale-line";
        line.innerHTML = `<select required>${products}</select><input type="number" min="1" value="1" required aria-label="Quantidade"><button type="button" class="btn btn-danger btn-sm remove-line">Remover</button>`;
        container.appendChild(line); renumber();
    });
    container.addEventListener("click", e => {
        if (e.target.classList.contains("remove-line")) {
            if (container.querySelectorAll(".sale-line").length > 1) e.target.closest(".sale-line").remove();
            renumber();
        }
    });
});