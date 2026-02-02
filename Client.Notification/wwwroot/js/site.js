"use strict";
//http://localhost:44393/UpdateFeedsHub
//var connection = new signalR.HubConnectionBuilder().withUrl("/clients-feeds").build();

var connection = new signalR.HubConnectionBuilder().withUrl("https://localhost:44321/clients-feeds", {
    skipNegotiation: true,
    transport: signalR.HttpTransportType.WebSockets
}).build();

$(function () {
    connection.start().then(function () {
        alert('Connected to UpdateFeedsHub');

        InvokeClients();

    }).catch(function (err) {
        return console.error(err.toString());
    });
});

// clients
function InvokeClients() {
    debugger;
    connection.invoke("SendClients").catch(function (err) {
        return console.error(err.toString());
    });
}

connection.on("ReceivedClients", function (clients) {
    BindClientsToGrid(clients);
});

function BindClientsToGrid(clients) {
    $('#tblclient tbody').empty();

    var tr;
    $.each(clients, function (index, client) {
    
        tr = $('<tr/>');
        tr.append(`<td>${(index + 1)}</td>`);
        tr.append(`<td>${client.clientName}</td>`);
        tr.append(`<td>${client.location}</td>`);
        tr.append(`<td>${client.registeredOn}</td>`);
        $('#tblclient').append(tr);
    });
}

//=============================================================


function BindClientAllToGraph(usersGraph) {
    var labels = [];
    var data = [];
    debugger;
    $.each(usersGraph, function (index, item) {
        data.push(item.clients);
    });

    DestroyCanvasIfExists('canvasUsersAll');

    const context = $('#canvasUsersAll');
    const myChart = new Chart(context, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                label: '# of Clients',
                data: data,
                backgroundColor: backgroundColors,
                borderColor: borderColors,
                borderWidth: 1
            }]
        },
        options: {
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
}

//-----------------------------------------------------by location display below
connection.on("ReceivedLocClients", function (usersGraph) {
    BindClientLocToGraph(usersGraph);
    BindClientAllToGraph(usersGraph);

});
function BindClientLocToGraph(usersGraph) {
    var labels = [];
    var data = [];
    debugger;
    $.each(usersGraph, function (index, item) {
        labels.push(item.location);
        data.push(item.clients);
    });

    DestroyCanvasIfExists('canvasUsers');

    const context = $('#canvasUsers');
    const myChart = new Chart(context, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                label: '# of Clients',
                data: data,
                backgroundColor: backgroundColors,
                borderColor: borderColors,
                borderWidth: 1
            }]
        },
        options: {
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
}
//------------------------------------------------------------date display below


connection.on("ReceivedDateClients", function (clientRegistered) {
    BindClientsDateToGraph(clientRegistered);
});


function BindClientsDateToGraph(clientRegistered) {
    var labels = [];
    var data = [];
    debugger;
    $.each(clientRegistered, function (index, item) {
        labels.push(item.registeredOn);
        data.push(item.clients);
    });

    DestroyCanvasIfExists('canvasClientsBar');

    const context = $('#canvasClientsBar');
    const myChart = new Chart(context, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                label: '# of Clients',
                data: data,
                backgroundColor: backgroundColors,
                borderColor: borderColors,
                borderWidth: 1
            }]
        },
        options: {
            scales: {
                y: {
                    beginAtZero: true
                }
            }
        }
    });
}

// supporting functions for Graphs
function DestroyCanvasIfExists(canvasId) {
    let chartStatus = Chart.getChart(canvasId);
    if (chartStatus != undefined) {
        chartStatus.destroy();
    }
}

var backgroundColors = [
    'rgba(255, 99, 132, 0.2)',
    'rgba(54, 162, 235, 0.2)',
    'rgba(255, 206, 86, 0.2)',
    'rgba(75, 192, 192, 0.2)',
    'rgba(153, 102, 255, 0.2)',
    'rgba(255, 159, 64, 0.2)'
];
var borderColors = [
    'rgba(255, 99, 132, 1)',
    'rgba(54, 162, 235, 1)',
    'rgba(255, 206, 86, 1)',
    'rgba(75, 192, 192, 1)',
    'rgba(153, 102, 255, 1)',
    'rgba(255, 159, 64, 1)'
];
