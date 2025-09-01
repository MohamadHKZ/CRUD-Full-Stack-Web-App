 class deletePersonForm {
    constructor() {
        this.name = "deletePersonForm";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch(`Components/${deletePersonForm.name}/${deletePersonForm.name}.html`);
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        componentAdder(doc.body.innerHTML, parentElementName);
        this.BindFormData(params.person);
        button.AddComponent({ name: "Delete", id: "deleteButton", color: "rgb(255, 0, 0)",onClick:() => { DeletePerson(params.person.personID);RenderHome(); } }, deletePersonForm.name)
    }

    static BindFormData(person) {
        document.getElementById("personName").value = person.personName;
    }
}
