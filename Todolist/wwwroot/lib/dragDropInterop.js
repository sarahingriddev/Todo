window.dragDropInterop = {
    init: function (dotnetHelper) {

        document.querySelectorAll(".card").forEach(card => {
            card.setAttribute("draggable", "true");

            card.addEventListener("dragstart", e => {
                e.dataTransfer.setData("text/plain", card.dataset.id);
            });
        });

        document.querySelectorAll(".column").forEach(column => {
            column.addEventListener("dragover", e => e.preventDefault());

            column.addEventListener("drop", e => {
                e.preventDefault();
                const id = e.dataTransfer.getData("text/plain");
                const status = column.dataset.status;

                if (id && status) {
                    dotnetHelper.invokeMethodAsync("OnItemDropped", id, status);
                }
            });
        });
    }
};
