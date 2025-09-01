document.addEventListener("DOMContentLoaded", async () => {
    await RenderHome();
});

async function RenderHome() {
    EmptyTheBody();
    await pageHeader.AddComponent({ name: "People" }, "content");

    await filter.AddComponent(null, "content");

    await button.AddComponent({ name: "Add Person", id: "addPersonButton", onClick: () => { EmptyTheBody(); RenderCreatePerson(); } }, "content");

    await table.AddComponent({ data: await GetAllPeople() }, "content");
}

async function EmptyTheBody() {
    const content = document.getElementById("content");
    const loader = document.querySelector(".loader");    
    content.classList.add("display-none");
    loader.style.display = "block";
    content.innerHTML = "";   
    setTimeout(() => {
        loader.style.display = "none";
        content.classList.remove("display-none");
    }, 1000);
}

async function RenderCreatePerson() {
    EmptyTheBody();
    await pageHeader.AddComponent({ name: "Create Person" }, "content");

    await createPersonForm.AddComponent(null, "content");
}

async function RenderEditPerson(person) {
    EmptyTheBody();
    await pageHeader.AddComponent({ name: "Edit Person" }, "content");

    await updatePersonForm.AddComponent({ person }, "content");
}


async function RenderDeletePerson(person) {
    EmptyTheBody();
    await pageHeader.AddComponent({ name: "Delete Person" }, "content");

    await componentAdder("<div>Are you sure you want to delete this person ?</div>", "page-header");

    await deletePersonForm.AddComponent({ person }, "content");
}