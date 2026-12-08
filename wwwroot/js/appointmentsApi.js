export async function createAppointment(appointment, formId) {
    const form = document.getElementById(formId);

    if (!form) {
        throw new Error("The booking form could not be found.");
    }

    const token = form.querySelector(
        'input[name="__RequestVerificationToken"]');

    if (!token) {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL("api/appointments", document.baseURI),
        {
            method: "POST",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            },
            body: JSON.stringify(appointment)
        });

    let data = {};
    const contentType = response.headers.get("Content-Type");

    if (contentType && contentType.includes("json")) {
        data = await response.json();
    }

    return {
        statusCode: response.status,
        appointmentId: data.appointmentId ?? null,
        errors: data.errors ?? {}
    };
}

export async function getMyAppointments() {
    const response = await fetch(
        new URL("api/appointments/mine", document.baseURI),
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

    let appointments = [];

    if (response.ok)
    {
        appointments = await response.json();
    }

    return{
        statusCode: response.status,
        appointments: appointments
    };
}

export async function cancelAppointment(appointmentId, formId) {
    const form = document.getElementById(formId);

    if (!form) {
        throw new Error("The cancellation form could not be found.");
    }

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token) {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL(`api/appointments/${appointmentId}/cancel`, document.baseURI),
        {
            method: "PUT",
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "RequestVerificationToken": token.value,
                "X-Requested-With": "XMLHttpRequest"
            }
        }
    );

    let data = {};
    const contentType = response.headers.get("Content-Type");

    if (contentType && contentType.includes("json")) {
        data = await response.json();
    }

    return {
        statusCode: response.status,
        errors: data.errors ?? {}
    };
}

export async function getAdminAppointments() {
    const response = await fetch(
        new URL("api/appointments/admin", document.baseURI),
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

    let appointments = [];

    if (response.ok) {
        appointments = await response.json();
    }

    return {
        statusCode: response.status,
        appointments: appointments
    };
}

export async function updateAppointmentStatus(appointmentId, input, formId) {
    const form = document.getElementById(formId);

    if (!form) {
        throw new Error("The status form could not be found.");
    }

    const token = form.querySelector('input[name="__RequestVerificationToken"]');

    if (!token) {
        throw new Error("The security token is missing.");
    }

    const response = await fetch(
        new URL(`api/appointments/${appointmentId}/status`, document.baseURI),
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

    let data = {};
    const contentType = response.headers.get("Content-Type");

    if (contentType && contentType.includes("json")) {
        data = await response.json();
    }

    return {
        statusCode: response.status,
        errors: data.errors ?? {}
    };
}

export async function getAdminDashboard() {
    const response = await fetch(
        new URL("api/appointments/admin/dashboard", document.baseURI),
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

    let dashboard = null;

    if (response.ok) {
        dashboard = await response.json();
    }

    return {
        statusCode: response.status,
        dashboard: dashboard
    };
}