import { BrowserRouter, Routes, Route } from "react-router-dom";
import { OrdersList } from "./features/orders/OrdersList";
import { OrderForm } from "./features/orders/OrderForm";
import { OrderDetails } from "./features/orders/OrderDetails";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<OrdersList />} />
        <Route path="/novo" element={<OrderForm />} />
        <Route path="/pedidos/:id" element={<OrderDetails />} />
      </Routes>
    </BrowserRouter>
  );
}
export default App;
