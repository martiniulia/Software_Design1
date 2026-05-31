const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/chat")
    .withAutomaticReconnect()
    .build();

const messagesList = document.getElementById("messagesList");
const messageInput = document.getElementById("messageInput");
const sendBtn = document.getElementById("sendBtn");
const statusBadge = document.getElementById("chat-status");

connection.on("ReceiveMessage", (sender, message, timestamp) => {
    if (!messagesList) return;

    const isOwnMessage = sender === currentUserEmail;
    
    // Parse timestamp
    const date = new Date(timestamp);
    const timeStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    // Create wrapper div
    const msgDiv = document.createElement("div");
    msgDiv.style.display = "flex";
    msgDiv.style.flexDirection = "column";
    msgDiv.style.alignItems = isOwnMessage ? "flex-end" : "flex-start";
    msgDiv.style.width = "100%";

    // Bubble container
    const bubble = document.createElement("div");
    bubble.style.maxWidth = "70%";
    bubble.style.padding = "10px 14px";
    bubble.style.borderRadius = "12px";
    bubble.style.boxShadow = "0 2px 8px rgba(0,0,0,0.03)";
    
    if (isOwnMessage) {
        bubble.style.background = "#e8f5e9";
        bubble.style.color = "#1b5e20";
        bubble.style.border = "1px solid #c8e6c9";
    } else {
        bubble.style.background = "#ffffff";
        bubble.style.color = "#2c3e2c";
        bubble.style.border = "1px solid #f0f0f0";
    }

    // Sender & Time Header
    const header = document.createElement("div");
    header.style.display = "flex";
    header.style.justifyContent = "space-between";
    header.style.alignItems = "center";
    header.style.gap = "15px";
    header.style.fontSize = "0.78rem";
    header.style.marginBottom = "4px";
    header.style.opacity = "0.8";

    const senderSpan = document.createElement("strong");
    senderSpan.innerText = isOwnMessage ? "You" : sender;

    const timeSpan = document.createElement("span");
    timeSpan.innerText = timeStr;
    timeSpan.style.color = "#888";

    header.appendChild(senderSpan);
    header.appendChild(timeSpan);

    // Text Content
    const content = document.createElement("div");
    content.innerText = message;
    content.style.fontSize = "0.92rem";
    content.style.lineHeight = "1.4";
    content.style.wordBreak = "break-word";

    bubble.appendChild(header);
    bubble.appendChild(content);
    msgDiv.appendChild(bubble);
    
    messagesList.appendChild(msgDiv);

    // Auto-scroll
    messagesList.scrollTop = messagesList.scrollHeight;
});

function updateStatus(connected) {
    if (statusBadge) {
        if (connected) {
            statusBadge.className = "badge bg-success";
            statusBadge.innerText = typeof labelConnected !== 'undefined' ? labelConnected : "Connected";
            statusBadge.style.backgroundColor = "#2e7d32";
        } else {
            statusBadge.className = "badge bg-danger";
            statusBadge.innerText = typeof labelDisconnected !== 'undefined' ? labelDisconnected : "Disconnected";
            statusBadge.style.backgroundColor = "#c62828";
        }
    }
}

// Start connection
connection.start()
    .then(() => {
        updateStatus(true);
    })
    .catch((err) => {
        console.error("SignalR Connection Error: ", err);
        updateStatus(false);
    });

// Monitor reconnect events
connection.onreconnecting(() => updateStatus(false));
connection.onreconnected(() => updateStatus(true));

// Handle sending message
if (sendBtn && messageInput) {
    const sendMessage = () => {
        const msg = messageInput.value.trim();
        if (msg) {
            connection.invoke("SendMessage", msg)
                .then(() => {
                    messageInput.value = "";
                })
                .catch((err) => {
                    console.error("Send Message Error: ", err);
                });
        }
    };

    sendBtn.addEventListener("click", sendMessage);
    messageInput.addEventListener("keypress", (e) => {
        if (e.key === "Enter") {
            sendMessage();
        }
    });
}
