export async function createService(service, formId)
{
    const form = document.getElementById(formId);

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token)
    {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL("api/services", document.baseURI),
        {
            method: "POST",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            },
            body: JSON.stringify(service)
        });

    return response.status;
}

export async function updateService(id, service, formId)
{
    const form = document.getElementById(formId);

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token)
    {
        throw new Error("The security token is missing");
    }

    const response = await fetch(new URL("api/services/" + id, document.baseURI), {
        method: "PUT",
        credentials: "same-origin",
        redirect: "error",
        headers: {
            "Content-Type": "application/json",
            "RequestVerificationToken": token.value,
            "X-Requested-With": "XMLHttpRequest"
        },
        body: JSON.stringify(service)
    });

    return response.status;
}

export async function deleteService(id, formId)
{
    const form = document.getElementById(formId);

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token)
    {
        throw new Error("The security token is missing");
    }

    const response = await fetch(new URL("api/services/" + id, document.baseURI),
        {
            method: "DELETE",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            }
        }
    );

    return response.status;
}