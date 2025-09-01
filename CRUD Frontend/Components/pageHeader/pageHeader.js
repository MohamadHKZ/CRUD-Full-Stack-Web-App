class pageHeader {
    constructor() {
        this.name = "pageHeader";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch(`Components/${pageHeader.name}/${pageHeader.name}.html`);
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        const header = doc.getElementById("page-header");
        header.innerText = params.name;
        componentAdder(doc.body.innerHTML, parentElementName);
    }
}
