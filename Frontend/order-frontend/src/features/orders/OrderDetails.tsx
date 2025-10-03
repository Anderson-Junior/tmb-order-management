import { useParams, Link } from "react-router-dom";
import { useEffect, useState } from "react";
import { getOrderById } from "../../api/orders";
import type { Order } from "../../types/order";
import { getStatusColor, getStatusLabel } from "../../helpers/order-status.helper";

export function OrderDetails() {
  const { id } = useParams<{ id: string }>();
  const [order, setOrder] = useState<Order | null>(null);

  useEffect(() => {
    if (id) getOrderById(id).then(setOrder);
  }, [id]);

  if (!order) return <div className="p-4">Carregando...</div>;

  return (
    <div className="max-w-lg mx-auto bg-white p-6 rounded shadow">
      <h2 className="text-2xl font-bold mb-2">Detalhes do Pedido</h2>
      <p><strong>Cliente:</strong> {order.client}</p>
      <p><strong>Produto:</strong> {order.product}</p>
      <p><strong>Valor:</strong> {order.price}</p>
      <p><strong>Status:</strong> 
        <span
            className={
                `px-2 py-1 rounded text-white ${getStatusColor(order.status)}`
            }
            >
            {getStatusLabel(order.status)}
        </span>
      </p>
      <p><strong>Data:</strong> {new Date(order.createDate).toLocaleString()}</p>
      <Link to="/" className="block mt-6 flex justify-center bg-blue-700 text-white px-4 py-2 rounded">Voltar à listagem</Link>
    </div>
  );
}
