class createPersonForm {
    constructor() {
        this.name = "createPersonForm";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch(`Components/${createPersonForm.name}/${createPersonForm.name}.html`);
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        componentAdder(doc.body.innerHTML, parentElementName);
        button.AddComponent({ name: "Create", id: "createButton", color: "rgb(0, 128, 0)", onClick: () => { CreatePerson(Form.GetFormData()); RenderHome(); } }, createPersonForm.name)
    }
}
