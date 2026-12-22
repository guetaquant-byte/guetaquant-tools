using System;
using System.IO;
using System.Text.Json;
using GuetaQuant.PositionSizer;

class Program
{
    static bool AlmostEq(double a, double b, double tol = 1e-6) => Math.Abs(a - b) <= tol;

    static int Main(string[] args)
    {
        var fixturesPath = args.Length > 0
            ? args[0]
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../fixtures/position_sizer_fixtures.json"));

        if (!File.Exists(fixturesPath))
        {
            Console.Error.WriteLine($"Fixtures not found: {fixturesPath}");
            return 2;
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(fixturesPath));
        int passed = 0, failed = 0;

        foreach (var f in doc.RootElement.GetProperty("fixtures").EnumerateArray())
        {
            string id = f.GetProperty("id").GetString();
            string currency = f.GetProperty("accountCurrency").GetString();
            double balance = f.GetProperty("balance").GetDouble();
            double riskPct = f.GetProperty("riskPercent").GetDouble();
            double stopTicks = f.GetProperty("stopTicks").GetDouble();
            double tvUnit = f.GetProperty("tickValuePerUnit").GetDouble();
            double minUnits = f.GetProperty("minUnits").GetDouble();
            double maxUnits = f.GetProperty("maxUnits").GetDouble();
            double unitStep = f.GetProperty("unitStep").GetDouble();
            double unitsPerLot = f.GetProperty("unitsPerLot").GetDouble();
            var exp = f.GetProperty("expected");

            var res = GQPositionSizerCore.Calculate(
                balance, riskPct, stopTicks, tvUnit, minUnits, maxUnits, unitStep, unitsPerLot, currency);

            bool ok = res.Valid
                && res.BelowMin == exp.GetProperty("belowMin").GetBoolean()
                && AlmostEq(res.RiskMoney, exp.GetProperty("riskMoney").GetDouble())
                && AlmostEq(res.RecommendedUnits, exp.GetProperty("recommendedUnits").GetDouble())
                && AlmostEq(res.RecommendedLots, exp.GetProperty("recommendedLots").GetDouble())
                && AlmostEq(res.MinUnitsRisk, exp.GetProperty("minLotRisk").GetDouble())
                && AlmostEq(res.ExcessRisk, exp.GetProperty("excessRisk").GetDouble())
                && AlmostEq(res.EffectiveRisk, exp.GetProperty("effectiveRisk").GetDouble())
                && res.AccountCurrency == currency;

            if (ok)
            {
                Console.WriteLine($"PASS {id}: lots={res.RecommendedLots:F2} units={res.RecommendedUnits:F0} risk={res.EffectiveRisk:F2} {res.AccountCurrency} belowMin={res.BelowMin} minRisk={res.MinUnitsRisk:F2} excess={res.ExcessRisk:F2}");
                passed++;
            }
            else
            {
                Console.Error.WriteLine($"FAIL {id}: lots={res.RecommendedLots} units={res.RecommendedUnits} belowMin={res.BelowMin} minRisk={res.MinUnitsRisk} excess={res.ExcessRisk} curr={res.AccountCurrency}");
                failed++;
            }
        }

        Console.WriteLine($"SUMMARY: {passed} passed, {failed} failed");
        return failed == 0 ? 0 : 1;
    }
}
