async function componentAdder(Component, parentElementName) {
    let temp = document.createElement("div");
    temp.innerHTML = Component;
    document.getElementById(parentElementName).appendChild(temp.firstChild);
}