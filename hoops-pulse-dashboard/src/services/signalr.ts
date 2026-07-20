import { useMomentsStore } from "@/stores/moments";
import * as signalR from '@microsoft/signalr';

let connection: signalR.HubConnection | null = null;

export function startSignalRConnection(){
    const store = useMomentsStore();
    connection = new signalR.HubConnectionBuilder()
        .withUrl('http://localhost:5001/moments')
        .build();
    
    connection.on('ReceiveMoment', (moment) => {
        store.addMoment(moment);
    });

    connection.onreconnected(() => {
        store.setConnectionStatus(true);
    });

    connection.onclose(() => {
        store.setConnectionStatus(false);
    });
    
    connection.start().then(() => {
        store.setConnectionStatus(true);
    }).catch((err) => console.error('SignalR Connection Error: ', err));
}