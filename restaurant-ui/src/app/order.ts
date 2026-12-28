export interface OrderItem {
  menuItemId: number;
  menuItemName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface Order {
  id: number;
  orderNumber: string;
  orderDate: string;
  status: string;
  customerId: number;
  customerName: string;
  totalAmount: number;
  tableNumber: number | null;
  items: OrderItem[];
}