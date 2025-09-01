class link {
    constructor() {
        this.name = "link";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch("Components/link/link.html");
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        const linkElement = doc.getElementById("link");
        linkElement.innerText = params.name;
        linkElement.href = params.link;
        componentAdder(doc.body.innerHTML, parentElementName);
    }
}
