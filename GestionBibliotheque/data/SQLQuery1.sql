-- 1. Créer la base de données
IF DB_ID('GestionBibliotheque') IS NULL
BEGIN
    CREATE DATABASE GestionBibliotheque;
END;
GO

USE GestionBibliotheque;
GO

-- 2. Créer la table
IF OBJECT_ID('dbo.Livres', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Livres
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,

        Titre NVARCHAR(200) NOT NULL,
        Auteur NVARCHAR(150) NOT NULL,
        Annee INT NOT NULL CHECK (Annee >= 1450),
        Categorie INT NOT NULL CHECK (Categorie BETWEEN 0 AND 5),
        TypeLivre INT NOT NULL CHECK (TypeLivre IN (0, 1)),

        NombrePages INT NULL,
        Etat INT NULL,

        Format NVARCHAR(4) NULL,
        TailleMo DECIMAL(18,2) NULL
    );
END;
GO

-- 3. Insérer les données de test
IF NOT EXISTS (SELECT 1 FROM dbo.Livres)
BEGIN
    INSERT INTO dbo.Livres
    (Titre, Auteur, Annee, Categorie, TypeLivre,
     NombrePages, Etat, Format, TailleMo)
    VALUES
    (N'Programmation C#', N'Ahmed', 2024, 0, 0, 350, 0, NULL, NULL),
    (N'Algèbre linéaire', N'Karim', 2020, 2, 0, 420, 1, NULL, NULL),
    (N'Introduction à Python', N'Sara', 2025, 0, 1, NULL, NULL, 'PDF', 12.50),
    (N'Physique générale', N'Ali', 2022, 3, 1, NULL, NULL, 'EPUB', 8.50);
END;
GO

-- 4. Afficher les données
SELECT * FROM dbo.Livres
ORDER BY Id;