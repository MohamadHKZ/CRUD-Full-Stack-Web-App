class updatePersonForm {
    constructor() {
        this.name = "updatePersonForm";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch(`Components/${updatePersonForm.name}/${updatePersonForm.name}.html`);
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        componentAdder(doc.body.innerHTML, parentElementName);    
        Form.BindFormData(params.person);
        button.AddComponent({ name: "Update", id: "updateButton", color: "rgb(0, 128, 0)", onClick: () => { UpdatePerson({ personID: params.person.personID, ...Form.GetFormData() }); RenderHome(); } }, updatePersonForm.name)
    }
}
