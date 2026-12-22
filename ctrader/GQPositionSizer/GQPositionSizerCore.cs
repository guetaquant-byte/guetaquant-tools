//+------------------------------------------------------------------+
//|                                       GQPositionSizerCore.cs     |
//|                                                      Gueta Quant |
//|                                             https://guetaquant.com|
//|                                                                  |
//|  Pure calculation core shared by the cBot and .NET 8 tests.      |
//|  Aviso de Riesgo: Fines netamente educativos. Decreto 2555/2010. |
//+------------------------------------------------------------------+
using System;

namespace GuetaQuant.PositionSizer
{
    public sealed class SizeResult
    {
        public bool Valid { get; set; }
        public bool BelowMin { get; set; }
        public bool AboveMax { get; set; }
        public double RiskMoney { get; set; }
        public double RawUnits { get; set; }
        public double RecommendedUnits { get; set; }
        public double RecommendedLots { get; set; }
        public double EffectiveRisk { get; set; }
        public double MinUnitsRisk { get; set; }
        public double ExcessRisk { get; set; }
        public string AccountCurrency { get; set; } = "ACCOUNT";
    }

    public static class GQPositionSizerCore
    {
        private static bool IsFinite(double v) => !double.IsNaN(v) && !double.IsInfinity(v);

        /// <summary>
        /// Computes simple ATR average over the latest completed bar values.
        /// Caller passes the newest `period` closed TrueRange values.
        /// </summary>
        public static double CalculateSmaFromRecent(double[] recentValues, int period)
        {
            if (recentValues == null || period <= 0 || recentValues.Length < period)
                return 0.0;
            double sum = 0.0;
            for (int i = 0; i < period; i++)
            {
                double v = recentValues[i];
                if (!IsFinite(v) || v < 0.0) return 0.0;
                sum += v;
            }
            return sum / period;
        }

        /// <summary>
        /// Calculates position size in units without ever clamping UP to minUnits.
        /// </summary>
        public static SizeResult Calculate(
            double balance,
            double riskPercent,
            double stopTicks,
            double tickValuePerUnit,
            double minUnits,
            double maxUnits,
            double unitStep,
            double unitsPerLot,
            string accountCurrency)
        {
            var curr = string.IsNullOrWhiteSpace(accountCurrency) ? "ACCOUNT" : accountCurrency.Trim();
            var res = new SizeResult { AccountCurrency = curr };

            if (!IsFinite(balance) || !IsFinite(riskPercent) || !IsFinite(stopTicks) ||
                !IsFinite(tickValuePerUnit) || !IsFinite(minUnits) || !IsFinite(maxUnits) ||
                !IsFinite(unitStep) || !IsFinite(unitsPerLot))
                return res;
            if (balance <= 0 || riskPercent <= 0 || riskPercent > 100.0 ||
                stopTicks <= 0 || tickValuePerUnit <= 0 || unitsPerLot <= 0 ||
                minUnits <= 0 || maxUnits < minUnits)
                return res;
            if (unitStep <= 0) unitStep = 1;

            res.RiskMoney = balance * (riskPercent / 100.0);
            double riskPerUnit = stopTicks * tickValuePerUnit;
            if (!IsFinite(res.RiskMoney) || !IsFinite(riskPerUnit) || riskPerUnit <= 0) return res;

            res.Valid = true;
            res.RawUnits = res.RiskMoney / riskPerUnit;
            if (!IsFinite(res.RawUnits)) { res.Valid = false; return res; }
            double flooredUnits = Math.Floor((res.RawUnits / unitStep) + 1e-9) * unitStep;
            res.MinUnitsRisk = minUnits * riskPerUnit;
            res.ExcessRisk = res.MinUnitsRisk - res.RiskMoney;

            if (flooredUnits < minUnits)
            {
                res.BelowMin = true;
                res.RecommendedUnits = 0;
                res.RecommendedLots = 0;
                res.EffectiveRisk = 0;
                return res;
            }

            if (flooredUnits > maxUnits)
            {
                res.AboveMax = true;
                res.RecommendedUnits = Math.Floor((maxUnits / unitStep) + 1e-9) * unitStep;
            }
            else
            {
                res.RecommendedUnits = flooredUnits;
            }

            res.RecommendedLots = res.RecommendedUnits / unitsPerLot;
            res.EffectiveRisk = res.RecommendedUnits * riskPerUnit;
            return res;
        }
    }
}
