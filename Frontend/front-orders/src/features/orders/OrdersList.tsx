import { useEffect, useState } from "react";
import { getOrders } from "../../api/orders";
import type { Order } from "../../types/order";
import { Link } from "react-router-dom";
import { getStatusColor, getStatusLabel } from "../../helpers/order-status.helper";
import * as signalR from "@microsoft/signalr";

export function OrdersList() {
  const [orders, setOrders] = useState<Order[]>([]);

  useEffect(() => {
    getOrders().then(setOrders);
  }, []);

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl("https://localhost:7145/orderHub")
      .withAutomaticReconnect()
      .build();

    connection.start()
      .then(() => console.log("SignalR conectado"))
      .catch(e => console.error("Erro SignalR:", e));

    connection.on("OrderStatusUpdated", (data: { orderId: string, status: number }) => {
      console.log("Evento OrderStatusUpdated recebido", data);
      setOrders(prevOrders => {
        return prevOrders.map(order =>
          order.id === data.orderId
            ? { ...order, status: data.status }
            : order
        );
      });
    });

    return () => {
      connection.stop();
    };
  }, []);

  return (
    <div className="relative overflow-x-auto shadow-md sm:rounded-lg max-w-4xl mx-auto p-4">
      <h1 className="text-2xl font-bold mb-4">Pedidos</h1>
      <Link to="/novo" className="mb-4 inline-block bg-blue-600 text-white px-4 py-2 rounded">
        Novo Pedido
      </Link>
      <table className="w-full text-sm text-left text-gray-500 dark:text-gray-400">
        <thead className="text-xs text-gray-700 uppercase bg-gray-50 dark:bg-gray-700 dark:text-gray-400">
          <tr>
            <th scope="col" className="px-6 py-3">Cliente</th>
            <th scope="col" className="px-6 py-3">Produto</th>
            <th scope="col" className="px-6 py-3">Valor</th>
            <th scope="col" className="px-6 py-3">Status</th>
            <th scope="col" className="px-6 py-3">Data</th>
            <th scope="col" className="px-6 py-3"></th>
          </tr>
        </thead>
        <tbody>
          {orders.map(order => (
            <tr
              key={order.id}
              className="odd:bg-white odd:dark:bg-gray-900 even:bg-gray-50 even:dark:bg-gray-800 border-b dark:border-gray-700 border-gray-200"
            >
              <th scope="row" className="px-6 py-4 font-medium text-gray-900 whitespace-nowrap dark:text-white">
                {order.client}
              </th>
              <td className="px-6 py-4">{order.product}</td>
              <td className="px-6 py-4">{order.price}</td>
              <td className="px-6 py-4">
                <span className={`px-2 py-1 rounded text-white ${getStatusColor(order.status)}`}>
                  {getStatusLabel(order.status)}
                </span>
              </td>
              <td className="px-6 py-4">{new Date(order.createDate).toLocaleString()}</td>
              <td className="px-6 py-4">
                <Link to={`/pedidos/${order.id}`} className="font-medium text-blue-600 dark:text-blue-500 hover:underline">
                  Detalhes
                </Link>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
