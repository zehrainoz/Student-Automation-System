const BASE_URL = "http://localhost:5085";

async function register() {
    const data = {
        userName: document.getElementById("regUserName").value,
        password: document.getElementById("regPassword").value,
        fullName: document.getElementById("regFullName").value,
        email: document.getElementById("regEmail").value,
        role: document.getElementById("regRole").value,
    };

    const extra = document.getElementById("regBranchOrNumber").value;
    if (data.role === "Teacher") data.branch = extra;
    if (data.role === "Student") data.studentNumber = extra;

    try {
        const res = await fetch(`${BASE_URL}/register`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });
        const text = await res.text();
        document.getElementById("regResult").innerText = text;
    } catch (err) {
        document.getElementById("regResult").innerText = "Error: " + err;
    }
}

async function login() {
    const data = {
        userName: document.getElementById("loginUserName").value,
        password: document.getElementById("loginPassword").value
    };

    try {
        const res = await fetch(`${BASE_URL}/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });
        const text = await res.text();
        document.getElementById("loginResult").innerText = text;
    } catch (err) {
        document.getElementById("loginResult").innerText = "Error: " + err;
    }
}
