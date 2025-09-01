  async function GetAllPeople() {
    const response = await fetch("http://localhost:5000/api/person");
    return await response.json();
}

  async function CreatePerson(person) {
    const response = await fetch("http://localhost:5000/api/person", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(person)
    });
    return await response.json();
}


 async function UpdatePerson(person) {
    const response = await fetch(`http://localhost:5000/api/person`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(person)
    });
    return await response.json();
}

 async function DeletePerson(personID) {
    const response = await fetch(`http://localhost:5000/api/person/${personID}`, {
        method: "DELETE"
    });
    return await response.json();
}
