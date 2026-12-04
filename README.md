# 🛒 BoutiquePOS

### Application de gestion de caisse et de boutique

**BoutiquePOS** est une application desktop de gestion commerciale développée en **C# Windows Forms (.NET Framework)** avec **SQL Server**.

Le projet a pour objectif de faciliter la gestion quotidienne d'une boutique en regroupant les ventes, les produits, les stocks, les clients et les fournisseurs dans une interface graphique simple et intuitive.

---

## 🖥️ Présentation

BoutiquePOS propose une interface centralisée permettant de gérer les principales opérations commerciales d'une boutique.

L'application intègre un système d'authentification avec gestion des rôles afin de contrôler les accès aux différentes fonctionnalités.

---

## ✨ Fonctionnalités

### 📊 Tableau de bord
- Affichage des statistiques commerciales.
- Nombre de ventes.
- Recettes.
- Nombre de clients.
- Quantité de produits en stock.
- Graphique des ventes et des achats.

### 🛒 Gestion des ventes
- Affichage des produits sous forme de cartes.
- Recherche des produits.
- Ajout automatique des produits au panier.
- Gestion des quantités.
- Calcul automatique du montant total.
- Gestion du montant reçu et de la monnaie.
- Impression des tickets de caisse.

### 📦 Gestion des produits
- Ajouter un produit.
- Modifier les informations.
- Supprimer ou désactiver un produit.
- Gestion des prix d'achat et de vente.
- Gestion des quantités en stock.
- Gestion des codes-barres.
- Classification par catégorie.

### 📂 Gestion des catégories
- Ajouter une catégorie.
- Modifier une catégorie.
- Supprimer une catégorie.
- Organisation des produits.

### 📊 Gestion des stocks
- Consultation des stocks.
- Suivi des entrées et sorties.
- Détection des stocks faibles.
- Alertes de rupture de stock.

### 📥 Gestion des achats
- Enregistrement des achats.
- Gestion des fournisseurs.
- Suivi des produits achetés.

### 👥 Gestion des clients
- Enregistrement des clients.
- Modification des informations.
- Consultation des clients.
- Gestion des coordonnées.

### 🏢 Gestion des fournisseurs
- Ajouter des fournisseurs.
- Modifier leurs informations.
- Consulter les fournisseurs.

### 👤 Gestion des utilisateurs
- Création des comptes utilisateurs.
- Modification des informations.
- Gestion des rôles (Admin et User).
- Contrôle des autorisations.
- Authentification.

### ⚙️ Paramètres
- Configuration de la boutique.
- Gestion des paramètres de l'application.
- Gestion du compte utilisateur.

### 📈 Rapports
- Consultation des statistiques.
- Suivi des ventes et des recettes.
- Analyse des performances commerciales.
- Impression des rapports.

---

## 🛠️ Technologies utilisées

| Technologie | Utilisation |
|---|---|
| C# | Langage de programmation |
| Windows Forms | Interface graphique |
| .NET Framework | Environnement de développement |
| SQL Server | Gestion de la base de données |
| ADO.NET | Communication avec SQL Server |
| Visual Studio | Environnement de développement |

---

## 🎨 Interface utilisateur

BoutiquePOS utilise une interface graphique organisée autour d'un menu latéral et d'un espace de travail central.

Palette de couleurs principale :

- 🔵 Bleu foncé : navigation et identité visuelle.
- ⚪ Blanc : arrière-plan et contenu.
- 🟢 Vert : validation et confirmation.
- 🔴 Rouge : suppression et erreurs.
- 🟡 Orange : alertes et avertissements.

---

## 🗄️ Base de données

Le projet utilise SQL Server pour stocker les informations commerciales.

Exemple de structure de la table `Produits` :

| Champ | Type | Description |
|---|---|---|
| IdProduit | INT | Identifiant du produit |
| Nom | NVARCHAR | Nom du produit |
| PrixAchat | DECIMAL | Prix d'achat |
| PrixVente | DECIMAL | Prix de vente |
| Quantite | INT | Quantité disponible |
| CodeBarre | NVARCHAR | Code-barres |
| IdCategorie | INT | Identifiant de la catégorie |

La base de données permet également de gérer les utilisateurs, les clients, les fournisseurs, les ventes, les achats et les catégories.

---

## 🚀 Installation

### Prérequis

- Windows 10 ou Windows 11.
- Visual Studio 2019 ou version ultérieure.
- .NET Framework (version compatible avec le projet).
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

### 1. Cloner le projet

```bash
git clone https://github.com/lelackwarren-ui/BoutiquePOS.git
```

### 2. Ouvrir le projet

Ouvrir le fichier de solution `.sln` avec Visual Studio.

### 3. Configurer SQL Server

- Démarrer SQL Server.
- Créer la base de données BoutiquePOS.
- Exécuter les scripts SQL de création des tables.
- Configurer la chaîne de connexion dans le projet.

Exemple :

```csharp
public static class Connexion
{
    public static string Chaine =
        @"Data Source=localhost;
          Initial Catalog=BoutiquePOS;
          Integrated Security=True;";
}
```

Adapter `Data Source` selon la configuration de ton serveur SQL.

### 4. Compiler et exécuter

- Restaurer les packages NuGet si nécessaire.
- Compiler la solution.
- Appuyer sur `F5` pour lancer l'application.

---

## 📁 Organisation du projet

```text
BoutiquePOS/
│
├── Properties/
│
├── Resources/
│
├── Classes/
│   ├── Produits.cs
│   ├── Session.cs
│   └── Connexion.cs
│
├── Forms/
│   ├── Login.cs
│   ├── Dashboard.cs
│   ├── Vente.cs
│   ├── Produits.cs
│   ├── Categories.cs
│   ├── Stock.cs
│   ├── Clients.cs
│   ├── Fournisseurs.cs
│   ├── Achats.cs
│   ├── Rapports.cs
│   ├── Utilisateurs.cs
│   └── Parametres.cs
│
├── Images/
│
├── Database/
│   └── BoutiquePOS.sql
│
├── Program.cs
└── README.md
```

*Cette arborescence est indicative et peut être adaptée à l'organisation réelle de la solution.*

---

## 🔐 Gestion des accès

BoutiquePOS utilise deux rôles principaux :

| Fonctionnalité | Admin | User |
|---|:---:|:---:|
| Tableau de bord | ✅ | ✅ |
| Vente | ✅ | ✅ |
| Produits | ✅ | ✅ |
| Catégories | ✅ | ✅ |
| Stock | ✅ | ✅ |
| Achats | ✅ | ❌ |
| Clients | ✅ | ✅ |
| Fournisseurs | ✅ | ❌ |
| Rapports | ✅ | ❌ |
| Utilisateurs | ✅ | ❌ |
| Paramètres | ✅ | ❌ |

---

## 📌 État du projet

**BoutiquePOS est un projet de développement personnel en cours de réalisation.**

De nouvelles fonctionnalités et améliorations pourront être ajoutées progressivement.

---

## 🎯 Objectifs du projet

- Mettre en pratique la programmation orientée objet avec C#.
- Développer une application Windows Forms.
- Approfondir l'utilisation de SQL Server et ADO.NET.
- Apprendre à gérer les opérations commerciales.
- Concevoir une interface graphique de gestion.
- Améliorer mes compétences en développement logiciel.

---

## 👨‍💻 Auteur

**LELACK Warren Kenji**

**W-Tech** 💻🌐

- GitHub : [@lelackwarren-ui](https://github.com/lelackwarren-ui)
- YouTube : [W-Tech](https://www.youtube.com/@w-tech-h6u)
- TikTok : [@cybercenter_11](https://www.tiktok.com/@cybercenter_11)

---

## 📄 Licence

Projet développé dans un cadre personnel et éducatif.

© 2026 W-Tech. Tous droits réservés.
