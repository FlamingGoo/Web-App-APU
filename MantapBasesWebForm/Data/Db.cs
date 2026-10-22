using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MantapBasesWebForm
{
    /// <summary>
    /// Small ADO.NET helper. Parameters are positional: use @p0, @p1, ... in the SQL
    /// and pass the values in the same order. A null value is sent as DBNull.
    /// </summary>
    public static class Db
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString; }
        }

        public static SqlConnection Open()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static SqlCommand Command(SqlConnection conn, string sql, object[] args)
        {
            var cmd = new SqlCommand(sql, conn);
            AddParameters(cmd, args);
            return cmd;
        }

        public static void AddParameters(SqlCommand cmd, object[] args)
        {
            if (args == null) return;
            for (int i = 0; i < args.Length; i++)
            {
                object value = args[i];
                var p = new SqlParameter("@p" + i, value ?? DBNull.Value);
                if (value is DateTime) p.SqlDbType = SqlDbType.DateTime2;
                cmd.Parameters.Add(p);
            }
        }

        /// <summary>Runs a SELECT and maps every row with the supplied function.</summary>
        public static List<T> Query<T>(string sql, Func<IDataRecord, T> map, params object[] args)
        {
            var list = new List<T>();
            using (var conn = Open())
            using (var cmd = Command(conn, sql, args))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) list.Add(map(reader));
            }
            return list;
        }

        /// <summary>Returns the first row, or the default value (null) when there is none.</summary>
        public static T QueryOne<T>(string sql, Func<IDataRecord, T> map, params object[] args) where T : class
        {
            using (var conn = Open())
            using (var cmd = Command(conn, sql, args))
            using (var reader = cmd.ExecuteReader())
            {
                return reader.Read() ? map(reader) : null;
            }
        }

        public static object Scalar(string sql, params object[] args)
        {
            using (var conn = Open())
            using (var cmd = Command(conn, sql, args))
            {
                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        public static int Count(string sql, params object[] args)
        {
            object result = Scalar(sql, args);
            return result == null ? 0 : Convert.ToInt32(result);
        }

        /// <summary>Average of a numeric column; 0 when there are no rows.</summary>
        public static double Average(string sql, params object[] args)
        {
            object result = Scalar(sql, args);
            return result == null ? 0 : Convert.ToDouble(result);
        }

        public static int Execute(string sql, params object[] args)
        {
            using (var conn = Open())
            using (var cmd = Command(conn, sql, args))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs an INSERT ... OUTPUT INSERTED.Id statement and returns the new id.</summary>
        public static int InsertReturnId(string sql, params object[] args)
        {
            return Convert.ToInt32(Scalar(sql, args));
        }

        // ---------- IDataRecord helpers ----------
        public static string Str(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : Convert.ToString(r.GetValue(i));
        }

        public static string StrOrEmpty(this IDataRecord r, string column)
        {
            return r.Str(column) ?? "";
        }

        public static int Int(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        public static int? IntOrNull(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            if (r.IsDBNull(i)) return null;
            return Convert.ToInt32(r.GetValue(i));
        }

        public static bool Bool(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return !r.IsDBNull(i) && Convert.ToBoolean(r.GetValue(i));
        }

        public static DateTime Date(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? DateTime.MinValue : Convert.ToDateTime(r.GetValue(i));
        }

        public static double Dbl(this IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? 0 : Convert.ToDouble(r.GetValue(i));
        }
    }
}
