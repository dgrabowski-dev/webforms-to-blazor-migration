using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web;
using System.Web.Caching;

namespace RiversideGym.Legacy.Data
{
    /// <summary>
    /// The legacy half of the strangler-fig switch.
    /// Reads app.ModuleCutover, a table owned by the modern app's EF Core migrations,
    /// to decide whether a module is still served here or has moved to the Blazor app.
    /// </summary>
    public static class ModuleRouting
    {
        private const string CacheKey = "ModuleRouting.Targets";

        public static bool IsOnModern(string moduleKey)
        {
            string target;
            return LoadTargets().TryGetValue(moduleKey, out target)
                && string.Equals(target, "Modern", StringComparison.OrdinalIgnoreCase);
        }

        public static string ModernUrl(string relativePath)
        {
            var baseUrl = ConfigurationManager.AppSettings["ModernApp.BaseUrl"].TrimEnd('/');
            return baseUrl + "/" + relativePath.TrimStart('/');
        }

        private static Dictionary<string, string> LoadTargets()
        {
            var cached = HttpRuntime.Cache[CacheKey] as Dictionary<string, string>;
            if (cached != null)
            {
                return cached;
            }

            var targets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var table = Db.QueryText("SELECT ModuleKey, Target FROM app.ModuleCutover");
                foreach (DataRow row in table.Rows)
                {
                    targets[(string)row["ModuleKey"]] = (string)row["Target"];
                }
            }
            catch (SqlException ex)
            {
                // Before the modern app's first migration the table does not exist.
                // Fail safe: every module stays on the legacy app.
                Trace.TraceWarning("Could not read app.ModuleCutover, serving all modules from legacy: {0}", ex.Message);
            }

            var seconds = int.Parse(ConfigurationManager.AppSettings["ModuleRouting.CacheSeconds"] ?? "30");
            HttpRuntime.Cache.Insert(CacheKey, targets, null, DateTime.UtcNow.AddSeconds(seconds), Cache.NoSlidingExpiration);
            return targets;
        }
    }
}
