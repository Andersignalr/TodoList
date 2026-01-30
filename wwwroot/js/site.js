let draggedTask = null;

document.querySelectorAll(".task").forEach(task => {
    task.addEventListener("dragstart", () => {
        draggedTask = task;
    });
});

document.querySelectorAll(".column").forEach(column => {
    column.addEventListener("dragover", e => e.preventDefault());

    column.addEventListener("drop", () => {
        if (!draggedTask) return;

        column.appendChild(draggedTask);

        const taskId = draggedTask.dataset.id;
        const newStatus = column.dataset.status;

        const tasks = Array.from(column.querySelectorAll(".task"));

        tasks.forEach((task, index) => {
            fetch("/Home/UpdateOrder", {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    id: task.dataset.id,
                    status: column.dataset.status,
                    order: index
                })
            });
        });
    });
});
