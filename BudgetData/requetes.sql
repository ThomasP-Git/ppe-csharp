-- SQLite
SELECT * FROM Depenses;

SELECT Notes, Montant
FROM Depenses
WHERE CAST(Montant AS REAL) > 10
ORDER BY CAST(Montant AS REAL) DESC;

SELECT Depenses.Notes, Depenses.Montant, Categories.Nom
FROM Depenses
JOIN Categories ON Depenses.CategorieId = Categories.Id;

SELECT Categories.Nom, SUM(CAST(Depenses.Montant AS REAL)) AS Total
FROM Categories
JOIN Depenses ON Depenses.CategorieId = Categories.Id
GROUP BY Categories.Nom;