class filter {
    constructor() {
        this.name = "filter";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch("Components/filter/filter.html");
        const html = await response.text();
        componentAdder(html, parentElementName);

        await button.AddComponent({ name: "Search", id: "searchButton" }, filter.name);

        await button.AddComponent({
            name: "Clear", id: "clearButton", color: "rgb(255, 0, 0)", onClick: () => {
                document.getElementById("filterInput").value = "";
                document.getElementById("filterBy").value = "";
            }
        }, filter.name);

    }
}
