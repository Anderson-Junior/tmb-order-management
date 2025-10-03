import axios from 'axios';
import type { Order } from '../types/order';

const API_URL = 'https://localhost:7145/api/orders'; // ajuste conforme necessário

export function getOrders() {
  return axios.get<Order[]>(API_URL).then(res => res.data);
}

export function getOrderById(id: string) {
  return axios.get<Order>(`${API_URL}/${id}`).then(res => res.data);
}

export function addOrder(order: Omit<Order, 'id' | 'status' | 'data_Criacao'>) {
  return axios.post<Order>(API_URL, order).then(res => res.data);
}
