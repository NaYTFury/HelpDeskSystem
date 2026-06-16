const apiUrl = "/api/requests";
const statuses = ["New", "InProgress", "Completed", "Rejected"];
const statusLabels = {
    New: "Новая",
    InProgress: "В работе",
    Completed: "Завершена",
    Rejected: "Отклонена"
};

const form = document.getElementById("request-form");
const message = document.getElementById("message");
const requestsList = document.getElementById("requests-list");
const requestCount = document.getElementById("request-count");
const refreshButton = document.getElementById("refresh-button");

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const request = {
        title: document.getElementById("title").value,
        description: document.getElementById("description").value,
        authorName: document.getElementById("authorName").value,
        priority: document.getElementById("priority").value
    };

    try {
        const response = await fetch(apiUrl, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(request)
        });

        if (!response.ok) {
            throw new Error("Не удалось создать заявку.");
        }

        form.reset();
        showMessage("Заявка создана.");
        await loadRequests();
    } catch (error) {
        showMessage(error.message, true);
    }
});

refreshButton.addEventListener("click", loadRequests);

async function loadRequests() {
    try {
        const response = await fetch(apiUrl);

        if (!response.ok) {
            throw new Error("Не удалось загрузить заявки.");
        }

        const requests = await response.json();
        renderRequests(requests);
    } catch (error) {
        showMessage(error.message, true);
    }
}

function renderRequests(requests) {
    requestsList.innerHTML = "";
    requestCount.textContent = `${requests.length} ${getRecordWord(requests.length)}`;

    if (requests.length === 0) {
        requestsList.innerHTML = "<div class=\"empty-state\">Заявок пока нет.</div>";
        return;
    }

    requests
        .sort((left, right) => new Date(right.createdAt) - new Date(left.createdAt))
        .forEach((request) => {
            const card = document.createElement("article");
            card.className = "request-card";

            card.innerHTML = `
                <div class="request-top">
                    <div>
                        <h3 class="request-title">${escapeHtml(request.title)}</h3>
                        <div class="request-meta">
                            <span>${escapeHtml(request.authorName)}</span>
                            <span>${formatDate(request.createdAt)}</span>
                            <span>Приоритет: ${escapeHtml(request.priority)}</span>
                        </div>
                    </div>
                    <span class="badge ${request.status}">${statusLabels[request.status] ?? request.status}</span>
                </div>
                <p class="request-description">${escapeHtml(request.description)}</p>
                <div class="request-actions">
                    <select aria-label="Статус заявки">
                        ${statuses.map((status) => `
                            <option value="${status}" ${status === request.status ? "selected" : ""}>
                                ${statusLabels[status]}
                            </option>
                        `).join("")}
                    </select>
                    <button type="button" class="danger">Удалить</button>
                </div>
            `;

            const statusSelect = card.querySelector("select");
            const deleteButton = card.querySelector(".danger");

            statusSelect.addEventListener("change", () => updateStatus(request.id, statusSelect.value));
            deleteButton.addEventListener("click", () => deleteRequest(request.id));

            requestsList.appendChild(card);
        });
}

async function updateStatus(id, status) {
    try {
        const response = await fetch(`${apiUrl}/${id}/status`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ status })
        });

        if (!response.ok) {
            throw new Error("Не удалось изменить статус.");
        }

        showMessage("Статус обновлен.");
        await loadRequests();
    } catch (error) {
        showMessage(error.message, true);
    }
}

async function deleteRequest(id) {
    try {
        const response = await fetch(`${apiUrl}/${id}`, {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Не удалось удалить заявку.");
        }

        showMessage("Заявка удалена.");
        await loadRequests();
    } catch (error) {
        showMessage(error.message, true);
    }
}

function showMessage(text, isError = false) {
    message.textContent = text;
    message.classList.toggle("error", isError);
}

function formatDate(value) {
    return new Intl.DateTimeFormat("ru-RU", {
        dateStyle: "short",
        timeStyle: "short"
    }).format(new Date(value));
}

function getRecordWord(count) {
    const lastDigit = count % 10;
    const lastTwoDigits = count % 100;

    if (lastTwoDigits >= 11 && lastTwoDigits <= 14) {
        return "записей";
    }

    if (lastDigit === 1) {
        return "запись";
    }

    if (lastDigit >= 2 && lastDigit <= 4) {
        return "записи";
    }

    return "записей";
}

function escapeHtml(value) {
    const div = document.createElement("div");
    div.textContent = value ?? "";
    return div.innerHTML;
}

loadRequests();
