export function getStatusLabel(status: number) {
  switch (status) {
    case 0: return "Pendente";
    case 1: return "Processando";
    case 2: return "Finalizado";
    default: return "Desconhecido";
  }
}

export function getStatusColor(status: number) {
  switch (status) {
    case 0: return "bg-yellow-500";
    case 1: return "bg-orange-500";
    case 2: return "bg-green-600";
    default: return "bg-gray-400";
  }
}
