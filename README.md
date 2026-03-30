o ensure the generated SQL code is syntactically valid, the tool applies the following business rules:

Select Operations:

Distinct: Can be toggled on/off to filter unique records.

Aggregates: Supports SUM, COUNT, AVG, etc. When active, the generated C# code automatically switches to cmd.ExecuteScalar().

Group By: If a column is provided in the "Group By" field, it is appended to the query. Note: Best used with an Aggregate function.

Default Columns: If "Columns Names" is left empty, the tool defaults to SELECT *.

Insert Operations:

Parameters: Automatically maps all provided columns to @Parameters.

Restrictions: Where, Distinct, and Aggregate functions are automatically disabled for Insert tasks.

Update & Delete Operations:

Where Clause: Required for safe data manipulation. The tool handles parameter mapping for conditions (e.g., ID=10 becomes @ID).

Restrictions: Distinct and Aggregation are not applicable here.

Connection Handling:

The tool wraps all generated code in using blocks to ensure connections are properly closed and disposed of, preventing memory leaks.

💡 Why this tool?
Unlike basic generators, this tool understands the context of your SQL. It doesn't just concatenate strings; it builds a functional C# block that includes:

Try-Catch blocks for error handling.

Verbatim Strings (@) to handle multi-line queries safely.

Command Parameters to prevent SQL Injection out of the box.
