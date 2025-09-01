class Form {
    static BindFormData(person) {
        document.getElementById("personName").value = person.personName;
        document.getElementById("email").value = person.email;
        document.getElementById("dob").value = person.dateOfBirth.split("T")[0];
        document.getElementById("address").value = person.address;
        document.getElementById("genderMale").checked = person.gender === "Male";
        document.getElementById("genderFemale").checked = person.gender === "Female";
        document.getElementById("country").value = person.countryID;
        document.getElementById("newsletter").checked =  person.receiveNewsLetters;
    }

    static GetFormData() {
        return {
            personName: document.getElementById("personName").value,
            email: document.getElementById("email").value,
            dateOfBirth: document.getElementById("dob").value,
            address: document.getElementById("address").value,
            gender: document.getElementById("genderMale").checked ? "Male" : "Female",
            countryID: document.getElementById("country").value,
            receiveNewsLetters: document.getElementById("newsletter").checked
        };
    }
}
