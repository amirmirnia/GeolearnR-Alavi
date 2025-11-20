"use strict";

var ActiveRoomId = '';
var connection = new signalR.HubConnectionBuilder().withUrl("/agentHub").build();
var connectionChat = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();


var name = document.getElementById('Inputname').value;
var codeid = '';

connection.on('Activeroom', loadRooms);
connection.on('Recivemessages', addmessages);
connection.on('ReciveMessage', addmessage);
connection.on('Notification', addNotification);


document.addEventListener('DOMContentLoaded', ready);

connection.onclose(function () {
    handelDisconnected(startAgentConnection);
});
function startAgentConnection() {
    connection.start().then(onconnect).catch(function (err) {
        console.log(err);
        Disconnect();
    });
}
function onconnect() {

    document.getElementById("conecttoserver").style.display = "block";
    document.getElementById("conecttoserver").innerHTML = "برقراری ارتباط با سرور";
    setTimeout(hidenconecttoserver,4000)
}
function Disconnect() {
    document.getElementById("conecttoserver").style.display = "block";
    document.getElementById("conecttoserver").innerHTML = "ارتباط با سرور قطع شد مجدد تلاش فرمایید";
    startAgentConnection();
}
function hidenconecttoserver() {
    document.getElementById("conecttoserver").innerHTML = "";
    document.getElementById("conecttoserver").style.display = "none"

}

function startchatconnection() {
    connectionChat.start();
}

connectionChat.onclose(function () {
    handelDisconnected(startchatconnection);
});


var roomHistory = document.getElementById('chatbodyadmin');
var roomlistEl = document.getElementById('roomlist');
roomlistEl.addEventListener('click', function (e) {
    roomHistory.style.display = 'block';
    setActiveRoomButton(e.target);

    var roomid = e.target.getAttribute('data-id');
    switchActiveRoomto(roomid);
});

function setActiveRoomButton(el) {
    var allButtons = roomlistEl.querySelectorAll('a.listroompanel');
    allButtons.forEach(function (btn) {
        btn.classList.remove('active');

    });
    el.classList.add('active');
}
function loadRooms(rooms) {

   
    if (!rooms) return;
    var roomids = [];
    for (var i = 0; i < rooms.result.length; i++){
        roomids.push(i);

    }
   /* if (!roomids.result.length) return;*/

    switchActiveRoomto(null);
    RemoveAllChildren(roomlistEl);
    roomids.forEach(function (id) {
        var roominfo = rooms.result[id];
        if (!roominfo.name) return;
        var roomButton = CreatroomButton(rooms.result[id].guid, roominfo);
        roomlistEl.appendChild(roomButton);
    });
}
function CreatroomButton(id, roominfo) {
    var anchorEl = document.createElement('a');
    anchorEl.className = "listroompanel";
    anchorEl.setAttribute('data-id', id);
    anchorEl.textContent = roominfo.name;
   /* anchorEl.href = "#";*/
    return anchorEl;

}
function switchActiveRoomto(idroom) {
    if (idroom == ActiveRoomId) return;
    if (ActiveRoomId) {
        connectionChat.invoke("leaveRoom", ActiveRoomId);
    }
    ActiveRoomId = idroom;
    RemoveAllChildren(roomHistory);
    if (!idroom) return;
    connectionChat.invoke("joinRoom", ActiveRoomId);
    connection.invoke('LoadHistory', ActiveRoomId);
}
function RemoveAllChildren(node) {
    if (!node) return;
    while (node.lastChild) {
        node.removeChild(node.lastChild);

    }
}

function addmessages(messages) {
    if (!messages) return;
    var messagesids = [];
    for (var i = 0; i < messages.result.length; i++) {
        messagesids.push(i);

    }
    messagesids.forEach(function (id) {
        addmessage(messages.result[id].name, messages.result[id].time, messages.result[id].text, messages.result[id].codeid, messages.result[id].guid);
    });
}
function addmessage(nameuser, time, text, codeid, guid) {
    if (guid==ActiveRoomId) {
        var spanname = document.createElement('span');
        spanname.textContent = nameuser;
        var spantime = document.createElement('span');
        spantime.textContent = time;
        var spancodeid = document.createElement('span');
        spancodeid.textContent = codeid;
        var textelement = document.createElement('p');
        textelement.textContent = text;
        var chattext = document.createElement('div');
        chattext.className = "chattext";
        chattext.appendChild(spanname);
        chattext.appendChild(spancodeid);
        chattext.appendChild(textelement);
        chattext.appendChild(spantime);

        var divchatuser = document.createElement('div');
        if (nameuser == name) {
            divchatuser.className = "youchat";
        } else {
            divchatuser.className = "adminchat";
        }
        divchatuser.appendChild(chattext);

        var divchat = document.createElement('div');
        divchat.appendChild(divchatuser);
        var chatbody = document.getElementById('chatbodyadmin');
        chatbody.appendChild(divchat);
        scrollToBottom();
    }
    
}
function addNotification(nameuser, time, text, codeid) {
    SendNotification(nameuser, time, text, codeid);
}
function beep() {
 
    var snd = new Audio('/beep-08b.mp3'); // You can use any audio file URL here
    snd.play(); // Play the sound
}
function SendNotification(nameuser, time, text, codeid) {

    Notification.requestPermission().then(function (permission) {
        // If the user accepts, let's create a notification
        if (permission === "granted") {
            var notification = new Notification("سامانه پاسخگویی", {

                body: nameuser + ":" + text,
                icon: "/img/",
                dir: "rtl",
                data: {
                    url: "/panel",
                    sender: nameuser,
                    time: time,
                },
            });
        }
    });
    beep();

}
function handelDisconnected(reryFunc) {
    setTimeout(reryFunc, 5000);
}
function sendmessage(text) {
    if (text && text.length) {
        connection.invoke("SendAgentMessage", ActiveRoomId, text, codeid, name);
    }
}
function Disableroom() {
    connection.invoke("Disableroom", ActiveRoomId);

}
function ready() {
    startAgentConnection();
    startchatconnection();
    var chatfirmEl = document.getElementById('chartformpanel');
    var s = document.getElementById('formdisableroom');
    chatfirmEl.addEventListener('submit',
        function (e) {
            e.preventDefault();
            name = e.target[1].value;
            var text = e.target[0].value;
            e.target[0].value = '';
            return sendmessage(text);
        });
    s.addEventListener('submit',
        function (e) {
            e.preventDefault();
            return Disableroom();
        });
}
function scrollToBottom() {
    var chatContainer = document.getElementById('chatbodyadmin');
    chatContainer.scrollTop = chatContainer.scrollHeight;
}