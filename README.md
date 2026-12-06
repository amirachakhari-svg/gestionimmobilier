# Gestion des biens immobiliers

Application de gestion de biens immobiliers (localisations, biens, locataires,
contrats, loyers, maintenance). Projet de Programmation avancée, 2ème année GSIL,
ENICarthage.

## Technologies
- C# / .NET (WinForms)
- Entity Framework Core, approche Code First
- SQLite (fichier `immobilier.db`), migrations dans `Migrations/`

## Prérequis
- Windows (WinForms)
- SDK .NET 11

## Lancer l'application
```
git clone https://github.com/amirachakhari-svg/gestionimmobilier.git
cd gestionimmobilier
dotnet run
```

La base `immobilier.db` est incluse avec des données de démonstration.
Si elle est absente, elle est recréée automatiquement par les migrations.

## Fonctionnalités
Sept onglets : Tableau de bord, Localisations, Biens, Locataires, Contrats,
Loyers, Maintenance. Chaque onglet permet de créer, modifier, supprimer et
rechercher les données.

## Binôme
- Amira Chakhari
- Yasmine Mbarek

## Rapport
[Rapport](Rapport%20-%20Gestion%20des%20biens%20immobiliers.pdf)
