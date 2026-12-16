# Windows acceptance tests and defense preparation

These are manual tests to perform, not a claim that they have passed.

| Test | Expected result |
|---|---|
| First launch | Administrator setup opens, database created with sample data |
| Short password | Setup rejects passwords shorter than 10 characters |
| Wrong password | Login rejected |
| Username containing SQL punctuation | Treated as a literal, not SQL |
| Add/edit/delete a new category and dish | Grid updates and changes persist after restart |
| Add and edit a table | Name and seating capacity displayed |
| Add two dishes to an order | Total equals sum of quantity times price |
| Create order on occupied table | Not offered in selector; unique index prevents duplicate open order |
| Mark paid | Order status changes, table becomes available, report includes revenue |
| Cancel another open order | Table available; no paid revenue from cancelled order |
| Delete a previously ordered dish | Foreign key blocks deletion; deactivate instead |
| Run date-filtered report and export CSV | Correct date range, quantities and totals; CSV opens in Excel |
| Create Staff account, sign out and sign in as staff | Staff accounts page and menu/table editing unavailable |
| Close and restart | Orders, staff and menu changes persist |

## 10-minute defense plan

1. (1 min) Explain problem and intended users.
2. (1 min) Explain login and roles; show invalid credentials.
3. (2 min) Demonstrate menu and dining table CRUD.
4. (2 min) Create a multi-item order and mark paid.
5. (1 min) Show date filters, best sellers and CSV export.
6. (2 min) Explain ER diagram, parameterized SQL, PBKDF2, and transaction rollback.
7. (1 min) Explain limitations and potential enhancements.

Questions to study: Why use SQLite? What is a foreign key? Why store order item prices? How do parameterized statements prevent SQL injection? What is the role of a transaction? Why hash passwords with salts? How are occupied tables derived? Why does a cancelled order not contribute to revenue? Where are classes, methods and encapsulation used? Why is a referenced item deactivated rather than deleted?
