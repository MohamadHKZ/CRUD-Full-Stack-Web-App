class table {
    constructor() {
        this.name = "table";
    }

    static async AddComponent(params, parentElementName) {
        await this.AddData(params.data);
    }
    
    static async AddData(data) {
        const container = document.createElement("div");
        container.classList.add("table-container");
        container.id = "table-container";
        const table = document.createElement("table");
        const thead = document.createElement("thead");
        const tbody = document.createElement("tbody");
        const optionsColumn = document.createElement("th");
        optionsColumn.textContent = "Options";
         table.id = "peopleTable";
         if(data!=null)
            for(let header in data[0])
            {
                const th = document.createElement("th");
                th.innerText = header;
                thead.appendChild(th);
            }
        thead.appendChild(optionsColumn);
        table.appendChild(thead);
        if(data!=null)
            for(let entry of data)
            {
                const tr = document.createElement("tr");                
                 for(let cellData in entry)
                {
                    const td = document.createElement("td");
                    td.innerText = entry[cellData];
                    tr.appendChild(td);
                }
                const optionField = document.createElement("td");
                const container = document.createElement("div");;
                container.id = entry.personID;
                optionField.appendChild(container);
                tr.appendChild(optionField);
                tbody.appendChild(tr);
            }
        table.appendChild(tbody);
        container.appendChild(table);
        document.getElementById("content").appendChild(container);
        if(data!=null)
            for(let entry of data)
            {
                await button.AddComponent({id: entry.personID + "-edit", name:"edit", color:"blue",onClick:() => { EmptyTheBody(); RenderEditPerson(entry); }}, entry.personID);
                await button.AddComponent({id: entry.personID + "-delete", name:"delete", color:"red",onClick:() => { EmptyTheBody(); RenderDeletePerson(entry); }}, entry.personID);
            }
    }
}
