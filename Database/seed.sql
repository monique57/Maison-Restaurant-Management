INSERT OR IGNORE INTO Categories(Name) VALUES ('Starters'),('Main courses'),('Drinks'),('Desserts');
INSERT OR IGNORE INTO DiningTables(Name,Capacity) VALUES ('Table 1',2),('Table 2',4),('Table 3',4),('Table 4',6);
INSERT OR IGNORE INTO MenuItems(CategoryId,Name,PriceCents) VALUES
 ((SELECT Id FROM Categories WHERE Name='Starters'),'Lentil soup',8500),
 ((SELECT Id FROM Categories WHERE Name='Main courses'),'Grilled chicken',24500),
 ((SELECT Id FROM Categories WHERE Name='Drinks'),'Lemonade',6500);
