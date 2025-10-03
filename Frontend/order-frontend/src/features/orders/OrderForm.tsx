import { useForm } from "react-hook-form";
import { addOrder } from "../../api/orders";
import { useNavigate } from "react-router-dom";

type FormValues = {
  id: string;
  client: string;
  product: string;
  price: number;
  status: number;
  createDate: string;
};

export function OrderForm() {
  const { register, handleSubmit, reset, formState: { errors, isSubmitting } } = useForm<FormValues>();
  const navigate = useNavigate();

  async function onSubmit(data: FormValues) {
    await addOrder(data);
    reset();
    navigate("/");
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="max-w-md p-4 mx-auto bg-white rounded shadow space-y-4">
      <h2 className="text-xl font-bold">Novo Pedido</h2>
      <div>
        <label>Cliente</label>
        <input className="border rounded px-3 py-2 w-full" {...register("client", { required: true })} />
        {errors.client && <p className="text-red-500">Campo obrigatório</p>}
      </div>
      <div>
        <label>Produto</label>
        <input className="border rounded px-3 py-2 w-full" {...register("product", { required: true })} />
        {errors.product && <p className="text-red-500">Campo obrigatório</p>}
      </div>
      <div>
        <label>Valor</label>
        <input className="border rounded px-3 py-2 w-full" type="number" step="0.01" {...register("price", { required: true, min: 0.01 })} />
        {errors.price && <p className="text-red-500">Informe um valor válido</p>}
      </div>
      <button className="bg-green-600 text-white px-4 py-2 rounded" disabled={isSubmitting}>
        Criar Pedido
      </button>
    </form>
  );
}
