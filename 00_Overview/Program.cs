/**
  Understanding SQL Databases - Slide Generator
 */

using System;
using System.IO;

class Program
{
    static void Main()
    {
/*=================================
   Introduction to SQL 
==================================
SQL (Structured Query Language) is the standard language for managing and querying relational databases.
- Used by MySQL, PostgreSQL, SQLite, SQL Server, Oracle.
- Enables CRUD operations: Create, Read, Update, Delete.


=======================
   Database Basics 
=======================

- Data is stored in tables (rows & columns).
- Each table represents an entity.
- Columns define attributes, rows define records.
- Relationships connect tables.

==================================
Core SQL Commands
===================================
- `SELECT`: Retrieve data.
- `INSERT`: Add records.
- `UPDATE`: Modify data.
- `DELETE`: Remove records.
- `CREATE TABLE`, `ALTER TABLE`, `DROP TABLE`: Manage schema.

==================================
Filtering and Sorting 
=======================================
- Use `WHERE` to filter data.
- Combine with `AND`, `OR`, `NOT`.
- `ORDER BY` sorts results.
- `LIMIT` or `TOP` restricts output.

===================================
 Joins and Relationships 
 ===================================

- `INNER JOIN`: Match in both tables.
- `LEFT JOIN`: Keep all from left table.
- `RIGHT JOIN`: Keep all from right table.
- `FULL JOIN`: Combine both.
- Use foreign keys to connect tables.

===========================================
 Aggregations and Grouping 
==============================================
- `COUNT()`, `SUM()`, `AVG()`, `MAX()`, `MIN()`.
- Use `GROUP BY` to group data.
- Filter groups using `HAVING`.

==========================================
 Indexes and Optimization 
============================================
- Indexes improve query speed.
- Avoid over-indexing (slows inserts/updates).
- Use `EXPLAIN` to check performance.
- Denormalize for heavy reads.

==========================================
 SQLite Overview 
==============================================
- Lightweight, serverless SQL engine.
- Data stored in a single file.
- Ideal for local apps and mobile.
- Syntax is similar to standard SQL.

===================================
 Advanced Concepts 
 =================================
- Views: virtual tables based on queries.
- Transactions ensure data integrity.
- Stored Procedures: reusable SQL code.
- Security: use roles, permissions, parameterized queries.

*/

    }
}
