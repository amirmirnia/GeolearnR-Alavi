"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();
var nameuser = "";
var codeid = "";

connection.on('StartConnection', renderConnection);
connection.on('sendmessage', recivemessage);
document.addEventListener('DOMContentLoaded', ready);
connection.onclose(function () {
    Disconnect();
});

connect();

function renderConnection(text) {

    notification(text);
    //onconnect();

}
//function hidenconecttoserver() {
//    document.getElementById("conecttoserver").innerHTML = "";
//    document.getElementById("conecttoserver").style.display = "none"

//}


function connect() {

    connection.start().then(onconnect).catch(Disconnect);
}

function onconnect() {
    /*connection.invoke('Setname', nameuser);*/

}
function Disconnect() {
    document.getElementById("conecttoserver").style.display = "block";
    document.getElementById("conecttoserver").innerHTML = "ارتباط با سرور قطع شد مجدد تلاش فرمایید";
    connect();
}

function sendMessage(text, name, codeid) {
    connection.invoke('sendMessage', text, nameuser, codeid);

}

function recivemessage(text, name, codeid, time) {

    var spanname = document.createElement('span');
    spanname.textContent = name;
    var spantime = document.createElement('span');
    spantime.textContent = time;
    var textelement = document.createElement('p');
    textelement.textContent = text;
    var chattext = document.createElement('div');
    chattext.className = "chattext";
    chattext.appendChild(spanname);
    chattext.appendChild(textelement);
    chattext.appendChild(spantime);
    var divchat = document.createElement('div');
    if (nameuser == name) {
        divchat.className = "youchat";
    } else {
        divchat.className = "adminchat";
        beep();
    }
    divchat.appendChild(chattext);
 
    var chatbody = document.getElementById('chatbody');
    chatbody.appendChild(divchat);
    scrollToBottom();
}

function ready() {
    var chatform = document.getElementById('chatform');
    chatform.addEventListener('submit',
        function (e) {
            e.preventDefault();
            var text = e.target[2].value;
            codeid = e.target[1].value;
            document.getElementById('nameuser').innerHTML = "کاربر عزیز منتظر پاسخ باشید...";
            //notification(" کاربر گرامی " + nameuser + "، به سامانه پاسخگویی آنلاین  خوش آمدید");
            if (nameuser == "") {
                if (e.target[0].value == "") {
                    nameuser = "مهمان";
                } else {
                    nameuser = e.target[0].value;
                }
               
                connection.invoke('Setname', nameuser);
            }
            document.getElementById("nameinput").disabled = true;
            document.getElementById("emailinput").disabled = true;
             document.getElementById("textinput").value = "";

            return sendMessage(text, nameuser, codeid);
        });

    //var chatlogin = document.getElementById('chatlogin');
    //chatlogin.addEventListener('submit',
    //    function (e) {
    //        e.preventDefault();
    //        nameuser = e.target[0].value;
    //        codeid = e.target[1].value;
    //        document.getElementById('nameuser').innerHTML = e.target[0].value + "-" + e.target[1].value;
    //        notification(" کاربر گرامی " + nameuser + "، به سامانه پاسخگویی آنلاین  خوش آمدید");
    //        connection.invoke('Setname', nameuser);
    //        document.getElementById("nameinput").disabled = true;
    //        document.getElementById("emailinput").disabled = true;
    //        //connection.invoke('Requsetuser', nameuser, codeid);


    //    });

    

}

function notification(text) {
    var PWellcom = document.createElement('p');
    PWellcom.textContent = text;
    var chattext = document.createElement('div');
    chattext.className = "notification";
    chattext.appendChild(PWellcom);
    var divchat = document.createElement('div');
    divchat.className = "youchat";
    divchat.appendChild(chattext);
    var chatbody = document.getElementById('chatbody');
    chatbody.appendChild(divchat);
}
function beep() {
    var snd = new Audio('/beep-08b.mp3'); // You can use any audio file URL here
    snd.play(); // Play the sound
}
function scrollToBottom() {
    var chatContainer = document.getElementById('chatbody');
    chatContainer.scrollTop = chatContainer.scrollHeight;
}