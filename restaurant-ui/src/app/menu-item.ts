export interface MenuItem {
  id: number;
  name: string;
  description: string | null;
  price: number;
  isAvailable: boolean;
  categoryId: number;
  categoryName: string;
  rowVersion: string;
}