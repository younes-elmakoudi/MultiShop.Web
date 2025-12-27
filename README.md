# 🛍️ MultiShop.Web - Plateforme E-Commerce Moderne

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-purple?style=for-the-badge&logo=.net)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-blue?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-red?style=for-the-badge&logo=microsoft-sql-server)
![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-3.0-38B2AC?style=for-the-badge&logo=tailwind-css)
![Identity](https://img.shields.io/badge/ASP.NET-Identity-green?style=for-the-badge)

> Une plateforme e-commerce complète et moderne développée avec ASP.NET Core 8.0, Entity Framework Core et Tailwind CSS. Conçue pour offrir une expérience utilisateur exceptionnelle avec un design responsive et élégant.

---

## 📋 Table des Matières

- [✨ Fonctionnalités](#-fonctionnalités)
- [🛠️ Technologies Utilisées](#️-technologies-utilisées)
- [📦 Prérequis](#-prérequis)
- [🚀 Installation](#-installation)
- [⚙️ Configuration](#️-configuration)
- [🗄️ Base de Données](#️-base-de-données)
- [👥 Comptes par Défaut](#-comptes-par-défaut)
- [📱 Fonctionnalités Détaillées](#-fonctionnalités-détaillées)
- [🎨 Design & UI/UX](#-design--uiux)
- [🔒 Sécurité](#-sécurité)
- [📸 Captures d'Écran](#-captures-décran)
- [🤝 Contribution](#-contribution)
- [📄 Licence](#-licence)

---

## ✨ Fonctionnalités

### 🛒 **Fonctionnalités E-Commerce**
- ✅ Catalogue de produits avec filtres avancés (catégorie, prix, recherche)
- ✅ Gestion du panier d'achat (ajout, suppression, modification)
- ✅ Système de commandes complet
- ✅ Historique des commandes pour les clients
- ✅ Gestion des stocks en temps réel
- ✅ Images haute qualité pour les produits

### 👤 **Gestion des Utilisateurs**
- ✅ Inscription et connexion sécurisées (ASP.NET Identity)
- ✅ Authentification à deux facteurs (2FA)
- ✅ Gestion des rôles (Admin, User)
- ✅ Profil utilisateur personnalisable
- ✅ Récupération de mot de passe

### 🎛️ **Dashboard Administrateur**
- ✅ Tableau de bord avec statistiques en temps réel
- ✅ Gestion complète des produits (CRUD)
- ✅ Gestion des catégories avec images
- ✅ Gestion des commandes et statuts
- ✅ Gestion des utilisateurs (promotion Admin)
- ✅ Interface moderne et intuitive

### 🎨 **Design & Expérience Utilisateur**
- ✅ Design moderne avec Tailwind CSS
- ✅ Interface responsive (mobile, tablette, desktop)
- ✅ Animations et transitions fluides
- ✅ Dark mode pour l'admin
- ✅ Icônes Font Awesome
- ✅ Messages de succès/erreur élégants

---

## 🛠️ Technologies Utilisées

### **Backend**
- **ASP.NET Core 8.0** - Framework web moderne et performant
- **Entity Framework Core 8.0** - ORM pour la gestion de la base de données
- **ASP.NET Core Identity** - Système d'authentification et d'autorisation
- **SQL Server** - Base de données relationnelle

### **Frontend**
- **Razor Pages/MVC** - Moteur de templates
- **Tailwind CSS 3.0** - Framework CSS utility-first
- **Font Awesome 6.4** - Bibliothèque d'icônes
- **JavaScript (Vanilla)** - Interactivité côté client

### **Sécurité**
- **BCrypt.Net** - Hachage sécurisé des mots de passe
- **Anti-Forgery Tokens** - Protection CSRF
- **Cookie Authentication** - Gestion des sessions
- **HTTPS** - Communication sécurisée

---

## 📦 Prérequis

Avant de commencer, assurez-vous d'avoir installé :

- ✅ [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) ou supérieur
- ✅ [SQL Server 2019+](https://www.microsoft.com/sql-server/sql-server-downloads) (Express ou Developer Edition)
- ✅ [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- ✅ [Git](https://git-scm.com/downloads)

---

## 🚀 Installation

### **1. Cloner le Projet**

```bash
git clone https://github.com/votre-username/multishop-web.git
cd multishop-web
```

### **2. Restaurer les Packages NuGet**

```bash
dotnet restore
```

### **3. Configurer la Base de Données**

Modifiez la chaîne de connexion dans `appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MultiShopDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### **4. Appliquer les Migrations**

```bash
dotnet ef database update
```

### **5. Lancer l'Application**

```bash
dotnet run
```

L'application sera accessible sur : [**https://localhost:7158**](https://localhost:7158)

---

## ⚙️ Configuration

### **appsettings.json**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MultiShopDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AllowedHosts": "*"
}
```

### **Configuration Identity**

```csharp
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();
```

---

## 🗄️ Base de Données

### **Schéma de la Base de Données**

```
📦 MultiShopDb
 ┣ 📂 Tables
 ┃ ┣ 📄 AspNetUsers (Utilisateurs)
 ┃ ┣ 📄 AspNetRoles (Rôles)
 ┃ ┣ 📄 Categories (Catégories)
 ┃ ┣ 📄 Products (Produits)
 ┃ ┣ 📄 Orders (Commandes)
 ┃ ┣ 📄 OrderItems (Articles de commande)
 ┃ ┣ 📄 CartItems (Panier)
 ┃ ┗ 📄 ShippingAddresses (Adresses de livraison)
```

### **Modèles Principaux**

#### **Product**

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrls { get; set; }
    public bool IsActive { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}
```

#### **Order**

```csharp
public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public DateTime OrderDate { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
```

---

## 👥 Comptes par Défaut

### **Administrateur**

```
📧 Email: admin@multishop.com
🔑 Mot de passe: Admin@123
🎭 Rôle: Admin
```

### **Utilisateur Test**

```
📧 Email: user@multishop.com
🔑 Mot de passe: User@123
🎭 Rôle: User
```

---

## 📱 Fonctionnalités Détaillées

### **🏠 Page d'Accueil**
- Hero section avec animation
- Statistiques en temps réel (produits, clients, notes)
- Catégories populaires
- Section promotions

### **🛒 Catalogue Produits**
- Grille responsive de produits
- Filtres par catégorie et prix
- Barre de recherche
- Tri par pertinence, prix, nouveauté
- Pagination

### **📦 Panier d'Achat**
- Ajout/suppression d'articles
- Modification des quantités
- Calcul automatique du total
- Bouton de commande

### **🎛️ Dashboard Admin**
- **Dashboard** : Statistiques (produits, commandes, utilisateurs)
- **Produits** : CRUD complet avec upload d'images
- **Catégories** : Gestion avec images
- **Commandes** : Visualisation et changement de statut
- **Utilisateurs** : Liste et gestion des rôles

---

## 🎨 Design & UI/UX

### **Palette de Couleurs**

```css
/* Couleurs Principales */
--slate-900: #0f172a    /* Dark Background */
--slate-700: #334155    /* Secondary Dark */
--emerald-700: #047857  /* Success Green */
--rose-700: #be123c     /* Error/Alert Red */
--amber-700: #b45309    /* Warning/Promo */
--violet-700: #6d28d9   /* Accent Purple */
```

### **Composants UI**
- ✅ Boutons avec gradients et hover effects
- ✅ Cards avec ombres et transitions
- ✅ Modals stylisés
- ✅ Formulaires modernes
- ✅ Badges et tags
- ✅ Toasts notifications

---

## 🔒 Sécurité

### **Mesures Implémentées**

✅ **Authentification**
- ASP.NET Core Identity
- Hachage BCrypt pour les mots de passe
- Cookies sécurisés (HttpOnly, Secure)

✅ **Autorisation**
- Rôles (Admin, User)
- `[Authorize]` attributes
- Vérification des permissions

✅ **Protection CSRF**
- Anti-forgery tokens sur tous les formulaires POST
- `@Html.AntiForgeryToken()`

✅ **Validation**
- Validation côté serveur (Data Annotations)
- Validation côté client (JavaScript)
- Protection XSS

✅ **HTTPS**
- Redirection automatique HTTPS
- HSTS activé en production

---

## 📸 Captures d'Écran

### **Page d'Accueil**
![Home Page](https://via.placeholder.com/800x400/0f172a/ffffff?text=Home+Page)

### **Catalogue Produits**
![Products](https://via.placeholder.com/800x400/334155/ffffff?text=Products+Catalog)

### **Dashboard Admin**
![Admin Dashboard](https://via.placeholder.com/800x400/0f172a/ffffff?text=Admin+Dashboard)

### **Gestion des Produits**
![Product Management](https://via.placeholder.com/800x400/334155/ffffff?text=Product+Management)

---

## 🤝 Contribution

Les contributions sont les bienvenues ! Pour contribuer :

1. **Fork** le projet
2. **Créez** une branche pour votre fonctionnalité (`git checkout -b feature/AmazingFeature`)
3. **Committez** vos changements (`git commit -m 'Add some AmazingFeature'`)
4. **Push** vers la branche (`git push origin feature/AmazingFeature`)
5. **Ouvrez** une Pull Request

---

## 📄 Licence

Ce projet est sous licence **MIT** - voir le fichier [LICENSE](LICENSE) pour plus de détails.

---

## 📞 Contact

**Développeur** : Votre Nom  
**Email** : contact@multishop.com  
**GitHub** : [@mako-yel](https://github.com/mako-yel)  


---

## 🙏 Remerciements

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Tailwind CSS](https://tailwindcss.com/)
- [Font Awesome](https://fontawesome.com/)
- [Unsplash](https://unsplash.com/) pour les images

---

**⭐ Si ce projet vous a aidé, n'oubliez pas de lui donner une étoile ! ⭐**

Made with ❤️ by [kouda]
