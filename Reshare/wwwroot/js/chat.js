
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .build();

connection.on("ReceiveMessage", function (message) {
    const li = document.createElement("li");
    li.textContent = message;
    document.getElementById("messagesList").appendChild(li);
});

connection.start().catch(function (error) {
    console.error(error);
});

document.getElementById("sendButton").addEventListener("click", function () {
    const message = document.getElementById("messageInput").value;

    connection.invoke("SendMessage", message)
        .catch(function (error) {
            console.error(error);
        });
});
