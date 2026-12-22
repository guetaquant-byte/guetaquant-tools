using System;
using System.IO;
using System.Text.Json;
using GuetaQuant.PositionSizer;

class Program
{
    static bool AlmostEq(double a, double b, double tol = 1e-6) => Math.Abs(a - b) <= tol;

    static int passed = 0, failed = 0;

    static void Check(bool cond, string label, string detail = "")
    {
        if (cond) { Console.WriteLine($"PASS {label}{(detail != "" ? ": " + detail : "")}"); passed++; }
        else { Console.Error.WriteLine($"FAIL {label}{(detail != "" ? ": " + detail : "")}"); failed++; }
    }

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
        foreach (var f in doc.RootElement.GetProperty("fixtures").EnumerateArray())
        {
            string id = f.GetProperty("id").GetString();
            string currency = f.GetProperty("accountCurrency").GetString();
            var exp = f.GetProperty("expected");

            var res = GQPositionSizerCore.Calculate(
                f.GetProperty("balance").GetDouble(),
                f.GetProperty("riskPercent").GetDouble(),
                f.GetProperty("stopTicks").GetDouble(),
                f.GetProperty("tickValuePerUnit").GetDouble(),
                f.GetProperty("minUnits").GetDouble(),
                f.GetProperty("maxUnits").GetDouble(),
                f.GetProperty("unitStep").GetDouble(),
                f.GetProperty("unitsPerLot").GetDouble(),
                currency);

            bool ok = res.Valid
                && res.BelowMin == exp.GetProperty("belowMin").GetBoolean()
                && AlmostEq(res.RiskMoney, exp.GetProperty("riskMoney").GetDouble())
                && AlmostEq(res.RecommendedUnits, exp.GetProperty("recommendedUnits").GetDouble())
                && AlmostEq(res.RecommendedLots, exp.GetProperty("recommendedLots").GetDouble())
                && AlmostEq(res.MinUnitsRisk, exp.GetProperty("minLotRisk").GetDouble())
                && AlmostEq(res.ExcessRisk, exp.GetProperty("excessRisk").GetDouble())
                && AlmostEq(res.EffectiveRisk, exp.GetProperty("effectiveRisk").GetDouble())
                && res.AccountCurrency == currency;
            Check(ok, id, $"lots={res.RecommendedLots:F2} units={res.RecommendedUnits:F0} risk={res.EffectiveRisk:F2} {res.AccountCurrency} belowMin={res.BelowMin}");
        }

        // Edge cases: step floor precision, max cap, invalid inputs, NaN/Inf, risk ceiling
        var floorRes = GQPositionSizerCore.Calculate(4570, 1.0, 100, 0.00001, 1000, 10000000, 1000, 100000, "USD");
        Check(floorRes.Valid && AlmostEq(floorRes.RecommendedLots, 0.45) && floorRes.EffectiveRisk <= floorRes.RiskMoney + 1e-6, "step_floor_precision", $"lots={floorRes.RecommendedLots}");

        var capRes = GQPositionSizerCore.Calculate(1000000, 5.0, 100, 0.00001, 1000, 10000000, 1000, 100000, "USD");
        Check(capRes.Valid && capRes.AboveMax && AlmostEq(capRes.RecommendedUnits, 10000000), "max_units_cap", $"units={capRes.RecommendedUnits}");

        Check(!GQPositionSizerCore.Calculate(0, 1, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "zero_balance_invalid");
        Check(!GQPositionSizerCore.Calculate(-100, 1, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "neg_balance_invalid");
        Check(!GQPositionSizerCore.Calculate(10000, 0, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "zero_risk_invalid");
        Check(!GQPositionSizerCore.Calculate(10000, 101, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "risk_over_100_invalid");
        Check(!GQPositionSizerCore.Calculate(10000, 1, 0, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "zero_stop_invalid");
        Check(!GQPositionSizerCore.Calculate(10000, 1, 200, 0, 1000, 10000000, 1000, 100000, "USD").Valid, "zero_tickvalue_invalid");
        Check(!GQPositionSizerCore.Calculate(10000, 1, 200, 0.00001, 5000, 1000, 1000, 100000, "USD").Valid, "max_lt_min_invalid");
        Check(!GQPositionSizerCore.Calculate(double.NaN, 1, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "nan_balance_invalid");
        Check(!GQPositionSizerCore.Calculate(double.PositiveInfinity, 1, 200, 0.00001, 1000, 10000000, 1000, 100000, "USD").Valid, "inf_balance_invalid");

        // Recent-bar ATR SMA test (ensure newest bars are averaged, NOT oldest bars)
        double[] recent = { 10.0, 20.0, 30.0 };
        Check(AlmostEq(GQPositionSizerCore.CalculateSmaFromRecent(recent, 3), 20.0), "atr_sma_recent_bars");
        Check(AlmostEq(GQPositionSizerCore.CalculateSmaFromRecent(new[] { 10.0, double.NaN }, 2), 0.0), "atr_sma_rejects_nan");
        Check(AlmostEq(GQPositionSizerCore.CalculateSmaFromRecent(new[] { 10.0 }, 2), 0.0), "atr_sma_insufficient_bars");

        Console.WriteLine($"SUMMARY: {passed} passed, {failed} failed");
        return failed == 0 ? 0 : 1;
    }
}
