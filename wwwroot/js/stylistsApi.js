export async function createStylist(input, formId) {
    const form = document.getElementById(formId);

    if (!form) {
        throw new Error("The stylist form could not be found.");
    }

    const token = form.querySelector(
        'input[name="__RequestVerificationToken"]');

    if (!token) {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL("api/stylists", document.baseURI),
        {
            method: "POST",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            },
            body: JSON.stringify(input)
        }
    );

    return response.status;
}

export async function getAdminStylists() {
    const response = await fetch(
        new URL("api/stylists/admin", document.baseURI),
        {
            method: "GET",
            credentials: "same-origin",
            redirect: "error",
            cache: "no-store",
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        }
    );

    let stylists = [];

    if (response.ok) {
        stylists = await response.json();
    }

    return {
        statusCode: response.status,
        stylists: stylists
    };
}

export async function getAdminStylist(id) {
    const response = await fetch(
        new URL(`api/stylists/admin/${id}`, document.baseURI),
        {
            method: "GET",
            credentials: "same-origin",
            redirect: "error",
            cache: "no-store",
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        }
    );

    let stylist = null;

    if (response.ok) {
        stylist = await response.json();
    }

    return {
        statusCode: response.status,
        stylist: stylist
    };
}

export async function updateStylist(id, input, formId) {
    const form = document.getElementById(formId);

    if (!form) {
        throw new Error("The stylist form could not be found.");
    }

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token) {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL(`api/stylists/${id}`, document.baseURI),
        {
            method: "PUT",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            },
            body: JSON.stringify(input)
        }
    );

    return response.status;
}