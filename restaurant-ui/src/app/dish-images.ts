// dish name (exactly as in the database) -> file in public/images
const IMAGES: Record<string, string> = {
  'Classic Chicken Burger': 'burger.png',
  'Chicken Shawarma': 'shawarma.png',
  'Margherita Pizza': 'pizza.png',
  'Spicy Chicken 65': 'spicyChicken65.png',
  'Fried Chicken': 'friedChicken.png',
  'Chicken Momos': 'chickenMomos.png',
  'Fried Momos': 'friedMomos.png',
  'Tandoori Chicken': 'tandoori.png',
  'Creamy Pasta': 'pasta.png',
  'Cheese Pasta': 'cheesePasta.png',
  'Mint Mojito': 'mojito.png',
  'Chocolate Cake': 'chocolateCake.png',
};

export function imageFor(dishName: string): string | null {
  const file = IMAGES[dishName];
  return file ? `/images/${file}` : null;
}