class button {
    constructor() {
        this.name = "button";
    }

    static async AddComponent(params, parentElementName) {
        const response = await fetch("Components/button/button.html");
        const html = await response.text();
        const domParser = new DOMParser();
        const doc = domParser.parseFromString(html, "text/html");
        const buttonElement = doc.getElementById("defaultButton");
        if(params.name)
        buttonElement.innerText = params.name;
        if(params.id)
        buttonElement.id = params.id;
         if(params.color)
        buttonElement.style.backgroundColor = params.color;        
        componentAdder(doc.body.innerHTML, parentElementName);
        if (params.onClick)
            {
                let btn = document.getElementById(buttonElement.id);                
                btn.addEventListener("click", params.onClick);
            }
    }
}
