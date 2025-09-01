class navbar {
    constructor() {
        this.name = "navbar";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch("Components/navbar/navbar.html");
        const html = await response.text();
        componentAdder(html, parentElementName);
    }
}
