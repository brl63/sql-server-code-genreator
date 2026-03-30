using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Genrator_business
{
    public class genrator_business
    {


        private string buildAggregation(string Query, string Aggr)
        {
            if (string.IsNullOrEmpty(Aggr) || Aggr == "None") return Query;

    
            string modified = Query.Replace("SELECT ", $"SELECT {Aggr}(");

            modified = modified.Replace(" FROM", ") FROM");

            return modified;
        }
        private string GenerateFullConnectionCode(string op, string theQuery, string theParams, bool isAggregate,string ConnString)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("try");
            sb.AppendLine("{");
            sb.AppendLine($"    string connString = {ConnString};");
            sb.AppendLine("    using (SqlConnection conn = new SqlConnection(connString))");
            sb.AppendLine("    {");
            sb.AppendLine($"        string sql = @\"{theQuery}\";");
            sb.AppendLine("        using (SqlCommand cmd = new SqlCommand(sql, conn))");
            sb.AppendLine("        {");

            if (!string.IsNullOrEmpty(theParams))
            {
                sb.AppendLine(theParams);
            }

            sb.AppendLine("            conn.Open();");

            // 3.(Execute Type)
            switch (op.ToLower())
            {
                case "select":
                    if (isAggregate) // SUM, COUNT, AVG
                    {
                        sb.AppendLine("            object result = cmd.ExecuteScalar();");
                    }
                    else 
                    {
                        sb.AppendLine("            SqlDataReader dr = cmd.ExecuteReader();");
                        sb.AppendLine("            while (dr.Read())");
                        sb.AppendLine("            {");
                        sb.AppendLine("                // put what u want to do while reading here");
                        sb.AppendLine("            }");
                        sb.AppendLine("            dr.Close();");
                    }
                    break;

                case "insert":
                case "update":
                case "delete":
                    sb.AppendLine("            int rowsAffected = cmd.ExecuteNonQuery();");
                    sb.AppendLine("          //Do What u Want To Do With The RowsAffected here );");
                    break;

                default:
                    sb.AppendLine("            cmd.ExecuteNonQuery();");
                    break;
            }

            sb.AppendLine("            conn.Close();");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("}");
            sb.AppendLine("catch (Exception ex)");
            sb.AppendLine("{");
         //   sb.AppendLine("    MessageBox.Show(\"Error: \" + ex.Message);");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string BuildGroupBy(string Query, string GroupByColumn)
        {
            if (string.IsNullOrEmpty(GroupByColumn)) return Query;
            if (Query.Contains("WHERE"))
            {
                return $"{Query} GROUP BY {GroupByColumn}";
            }
            else
            {
                return $"{Query} GROUP BY {GroupByColumn}";
            }
        }
        public string GetFullCode(string op, string tableName, string columns, string condition,string ConnString,string Aggrigate, string GroupBy="",bool Distinct=false)
        {
            var baseResult = BuildBaseQuery(op, tableName, columns);

            string fullSql = baseResult.SqlQuery;
            string finalParamCode = baseResult.ParamCode;

            if (op.ToLower() != "insert" && !string.IsNullOrWhiteSpace(condition))
            {
                var conditionResult = ProcessCondition(condition, baseResult.ParamCode);

                fullSql = $"{fullSql} {conditionResult.SqlWhere}".Trim();

                finalParamCode += conditionResult.ParamCode;
            }

            if (Distinct && op.ToLower() == "select")
            {
                fullSql = BuildSelectWithDistinct(fullSql);
            }
            if (!string.IsNullOrEmpty(Aggrigate) && Aggrigate != "None")
            {
                fullSql = buildAggregation(fullSql, Aggrigate);
            }
            if (GroupBy!="")
            {
                fullSql = BuildGroupBy(fullSql, GroupBy);
            }
            

            //   StringBuilder finalResult = new StringBuilder();
            //   finalResult.AppendLine($"string sql = @\"{fullSql}\";");
            //   finalResult.AppendLine();
            //   finalResult.AppendLine("// --- All Parameters ---");
            //   finalResult.Append(finalParamCode);
            //

            bool isAggregate = (Aggrigate != "None" && !string.IsNullOrEmpty(Aggrigate));

            return GenerateFullConnectionCode(op, fullSql, finalParamCode, isAggregate, ConnString);
        }
        private string BuildSelectWithDistinct(string Query)
        {
            Query = Query.Replace("SELECT ", "SELECT DISTINCT ");
            return Query;
        }
        private (string SqlQuery, string ParamCode) BuildBaseQuery(string op, string tableName, string columns)
        {
            string sql = "";
            StringBuilder pCode = new StringBuilder();

            string[] cols = columns.Split(',')
                .Select(c => c.Trim())
                .Where(c => !string.IsNullOrEmpty(c))
                .ToArray();

            string tempcols = columns;
            if (tempcols == string.Empty)
            {
                tempcols = " * ";
            }

            switch (op)
            {
                case "Insert":
                    string paramsName = "@" + string.Join(", @", cols);
                    sql = $"INSERT INTO {tableName} ({string.Join(", ", cols)}) VALUES ({paramsName})";
                    foreach (var c in cols)
                    {
                        pCode.AppendLine($"cmd.Parameters.AddWithValue(\"@{c}\", {c});");
                    }
                    break;

                case "Update":
                    string updates = string.Join(", ", cols.Select(c => $"{c} = @{c}"));
                    sql = $"UPDATE {tableName} SET {updates}";
                    foreach (var c in cols)
                    {
                        pCode.AppendLine($"cmd.Parameters.AddWithValue(\"@{c}\", {c});");
                    }
                    break;

                case "Select":

                    sql = $"SELECT {tempcols} FROM {tableName}";
                    break;

                case "Delete":
                    sql = $"DELETE FROM {tableName}";
                    break;
            }
            return (sql, pCode.ToString());
        }

        private (string SqlWhere, string ParamCode) ProcessCondition(string rawCondition, string existingParamsCode)
        {
            if (string.IsNullOrWhiteSpace(rawCondition)) return ("", "");

            List<string> sqlParts = new List<string>();
            StringBuilder paramCode = new StringBuilder();

            string[] parts = rawCondition.Split(',');
            int paramCounter = 1;

            foreach (var part in parts)
            {
                var match = Regex.Match(part.Trim(), @"(\w+)\s*([<>=!]+)\s*(.+)");

                if (match.Success)
                {
                    string col = match.Groups[1].Value;
                    string op = match.Groups[2].Value;
                    string val = match.Groups[3].Value;

                    string paramName = "@" + col;


                    if (existingParamsCode.Contains($"\"{paramName}\"") || paramCode.ToString().Contains($"\"{paramName}\""))
                    {
                        paramName = $"@{col}_{paramCounter++}";
                    }

                    sqlParts.Add($"{col} {op} {paramName}");

                    paramCode.AppendLine($"cmd.Parameters.AddWithValue(\"{paramName}\", {val});");
                }
            }

            string fullWhere = sqlParts.Count > 0 ? " WHERE " + string.Join(" AND ", sqlParts) : "";

            return (fullWhere, paramCode.ToString());
        }
    }
}
