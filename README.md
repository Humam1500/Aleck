# ALECK - E-Commerce Store

A modern e-commerce platform built with ASP.NET Core Razor Pages, featuring a responsive design with Arabic language support (RTL).

## 🎯 Features

### Core Functionality
- **Product Catalog** - Browse products with category filtering and pagination
- **Shopping Cart** - Add/remove products with quantity management
- **Favorites** - Save favorite products for quick access
- **Product Details** - View detailed information about products
- **Real-time Notifications** - Toast notifications for user actions

### User Features
- **Product Search** - Search products by category
- **Category Filtering** - Filter products by Electronics, Clothes, or Accessories
- **Responsive Design** - Mobile-friendly interface
- **RTL Support** - Full Arabic language support with right-to-left layout

### Technical Features
- **AJAX Add to Cart** - Add products to cart without page refresh
- **Dynamic Cart Badge** - Real-time cart item counter
- **Image Error Handling** - Automatic fallback for missing product images
- **Lazy Loading** - Optimized image loading with lazy loading support

## 🛠️ Tech Stack

- **Backend**: ASP.NET Core 10 (.NET 10)
- **Frontend**: Razor Pages with HTML5, CSS3, JavaScript
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core 10
- **Language**: C# 14.0
- **UI Framework**: Bootstrap 5

## 📦 Project Structure

```
Aleck/
├── Controllers/
│   ├── HomeScreenController.cs       # Main shopping controller
│   ├── AccountController.cs           # User authentication
│   └── ProductsController.cs          # Product operations
├── Views/
│   └── HomeScreen/
│       ├── homescreen.cshtml         # Main product listing page
│       ├── to_market.cshtml          # Marketplace with filters
│       ├── product_detials.cshtml    # Product detail page
│       ├── cart_page.cshtml          # Shopping cart view
│       ├── fav_page.cshtml           # Favorites page
│       ├── Register.cshtml           # User registration
│       └── Login.cshtml              # User login
├── Models/
│   ├── Product.cs
│   ├── Category.cs
│   ├── Cart.cs
│   ├── CartItem.cs
│   ├── Favorites.cs
│   ├── Order.cs
│   └── User.cs
├── Data/
│   └── AppDbContext.cs               # Database context with seed data
├── wwwroot/
│   ├── css/
│   │   └── site.css                  # Global styles
│   ├── js/
│   │   └── site.js                   # Global JavaScript
│   └── Assets/
│       ├── electronic products/      # Electronics images
│       ├── clothes/                  # Clothing images
│       └── accessories/              # Accessories images
└── Migrations/                        # Database migrations
```

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK or later
- Visual Studio Community 2026
- SQL Server LocalDB (included with Visual Studio)

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/YOUR_USERNAME/Aleck.git
cd Aleck
```

2. **Restore NuGet packages**
```bash
dotnet restore
```

3. **Update the database**
```bash
dotnet ef database update
```

4. **Run the application**
```bash
dotnet run
```

5. **Access the application**
   - Open browser and navigate to `https://localhost:7090`

## 📊 Database Seed Data

The application comes with pre-populated data:
- **3 Categories**: Electronics, Clothes, Accessories
- **35 Products** (20 Electronics, 10 Clothes, 5 Accessories)
- **Unique Images** for each product from the Assets folder
- **Cart & Order History** structure ready for use

## 🎨 Key Pages

| Page | URL | Description |
|------|-----|-------------|
| Home | `/HomeScreen/homescreen` | Main product listing with featured carousel |
| Marketplace | `/HomeScreen/to_market` | Full product catalog with filters |
| Product Details | `/HomeScreen/product_detials?id={id}` | Detailed product information |
| Shopping Cart | `/HomeScreen/cart_page` | View and manage cart items |
| Favorites | `/HomeScreen/fav_page` | View saved favorite products |
| Register | `/HomeScreen/Register` | Create new user account |
| Login | `/HomeScreen/Login` | User login page |

## 💻 API Endpoints

### Products
- `POST /HomeScreen/AddToCart` - Add product to cart (JSON response)
- `POST /HomeScreen/AddToFavorites` - Add to favorites
- `POST /HomeScreen/RemoveFavorite` - Remove from favorites
- `GET /HomeScreen/homescreen` - Get products with category filter & pagination
- `GET /HomeScreen/to_market` - Get marketplace products

### Cart
- `GET /HomeScreen/cart_page` - View shopping cart
- `POST /HomeScreen/RemoveFromCart` - Remove item from cart
- `POST /HomeScreen/UpdateCartQuantity` - Update item quantity

## 🌐 Frontend Features

### AJAX Functionality
- Add to cart without page refresh
- Real-time cart badge updates
- Toast notifications for user feedback
- Smooth animations and transitions

### Image Handling
- Automatic error handling for missing images
- Lazy loading for performance
- Fallback SVG placeholder images
- URL encoding for folder names with spaces

## 📱 Responsive Design

- **Desktop**: 3-column product grid
- **Tablet**: 2-column product grid
- **Mobile**: 1-column product grid
- RTL layout support for Arabic language

## 🔐 Security Features

- Anti-forgery tokens on all POST requests
- Input validation
- SQL injection prevention via Entity Framework
- Password hashing ready (in User model)

## 📈 Font Family

All pages use modern system fonts for optimal performance:
- Primary: "Segoe UI Variable"
- Fallback: "Segoe UI", -apple-system, BlinkMacSystemFont, "Helvetica Neue"

## 🐛 Known Issues

- User authentication is hardcoded to userId = 1 (TODO: Replace with actual authentication)
- Some placeholder values in the UI (TODO: Complete integration)

## 🔄 Future Enhancements

- [ ] Real user authentication with ASP.NET Identity
- [ ] Payment gateway integration
- [ ] Order management system
- [ ] Admin dashboard
- [ ] Product reviews and ratings
- [ ] Inventory management
- [ ] Email notifications
- [ ] Wishlist functionality
- [ ] Product recommendations

## 📝 License

This project is open source and available under the MIT License.

## 👨‍💻 Author

Created with .NET 10 and Razor Pages

## 📧 Support

For issues and questions, please create an issue in the repository.

---

**Last Updated**: April 2026  
**Version**: 1.0.0
