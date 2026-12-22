//+------------------------------------------------------------------+
//|                                           GQ_Position_Sizer_cBot.cs |
//|                                                      Gueta Quant |
//|                                             https://guetaquant.com|
//|                                                                  |
//|  Aviso de Riesgo: Fines netamente educativos. Decreto 2555/2010. |
//+------------------------------------------------------------------+
using System;
using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using GuetaQuant.PositionSizer;

namespace cAlgo.Robots
{
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class GQPositionSizerCBot : Robot
    {
        [Parameter("Risk %", DefaultValue = 2.0, MinValue = 0.1, MaxValue = 10.0)]
        public double RiskPercent { get; set; }

        [Parameter("ATR Period", DefaultValue = 14, MinValue = 5)]
        public int AtrPeriod { get; set; }

        [Parameter("ATR Multiplier", DefaultValue = 2.5, MinValue = 0.5)]
        public double AtrMultiplier { get; set; }

        [Parameter("Fixed Stop (points, 0 = use ATR)", DefaultValue = 0.0, MinValue = 0)]
        public double FixedStopPoints { get; set; }

        [Parameter("Show Panel", DefaultValue = true)]
        public bool ShowPanel { get; set; }

        private TrueRange _tr;
        private int _lastAtrBarIndex = -1;
        private double _cachedAtr = 0.0;
        private TextBlock _panelText;

        protected override void OnStart()
        {
            _tr = Indicators.TrueRange();
            if (ShowPanel) CreatePanel();
            Print("GQ Position Sizer cBot initialized.");
        }

        protected override void OnTick()
        {
            if (Bars.Count < AtrPeriod + 2)
            {
                ClearPanel($"Insufficient bars ({Bars.Count} < {AtrPeriod + 2})");
                return;
            }

            // Do NOT return early on same bar: account balance, tick specs, or input validity
            // may change intrabar. Only ATR (computed from closed bars) is cached per bar.
            double stopDistance = GetStopDistance();
            if (!IsPositiveFinite(stopDistance))
            {
                ClearPanel("Invalid stop distance / ATR");
                return;
            }

            double balance = Account.Balance;
            if (!IsPositiveFinite(balance) || !IsPositiveFinite(RiskPercent) || RiskPercent > 100.0)
            {
                ClearPanel("Invalid balance or risk %");
                return;
            }

            double tickSize = Symbol.TickSize;
            double tickValue = Symbol.TickValue;
            string acctCurrency = (Account.Asset != null && !string.IsNullOrEmpty(Account.Asset.Name))
                ? Account.Asset.Name
                : "ACCOUNT";

            if (!IsPositiveFinite(tickSize) || !IsPositiveFinite(tickValue))
            {
                ClearPanel("Invalid symbol tick specification");
                return;
            }

            double stopTicks = stopDistance / tickSize;
            if (!IsPositiveFinite(stopTicks))
            {
                ClearPanel("Invalid stop distance in ticks");
                return;
            }

            // Symbol.TickValue is in account currency per 1 unit of volume.
            double unitsPerLot = IsPositiveFinite(Symbol.LotSize) ? Symbol.LotSize : 100000.0;
            var res = GQPositionSizerCore.Calculate(
                balance,
                RiskPercent,
                stopTicks,
                tickValue,
                Symbol.VolumeInUnitsMin,
                Symbol.VolumeInUnitsMax,
                Symbol.VolumeInUnitsStep,
                unitsPerLot,
                acctCurrency);
            if (!res.Valid)
            {
                ClearPanel("Sizing inputs invalid or volume bounds inconsistent");
                return;
            }

            UpdatePanel(balance, res, stopDistance, Symbol.VolumeInUnitsMin);
        }

        private static bool IsPositiveFinite(double v) => !double.IsNaN(v) && !double.IsInfinity(v) && v > 0.0;

        private double GetStopDistance()
        {
            if (FixedStopPoints > 0)
                return FixedStopPoints * Symbol.TickSize;

            double atr = CalculateAtr();
            return IsPositiveFinite(atr) ? atr * AtrMultiplier : 0;
        }

        private double CalculateAtr()
        {
            if (_tr == null || _tr.Result == null || AtrPeriod <= 0) return 0;
            // Read the LAST completed AtrPeriod bars from the end of the series (never index from 0).
            if (_tr.Result.Count < AtrPeriod + 2) return 0;
            if (_lastAtrBarIndex == Bars.Count && IsPositiveFinite(_cachedAtr))
                return _cachedAtr;
            double[] recent = new double[AtrPeriod];
            for (int i = 0; i < AtrPeriod; i++)
            {
                // Last(1) = last closed bar, ..., Last(AtrPeriod) = oldest bar in the window
                recent[i] = _tr.Result.Last(i + 1);
            }
            _cachedAtr = GQPositionSizerCore.CalculateSmaFromRecent(recent, AtrPeriod);
            _lastAtrBarIndex = Bars.Count;
            return _cachedAtr;
        }

        private void ClearPanel(string reason)
        {
            if (!ShowPanel || _panelText == null) return;
            _panelText.Text =
                "GUETA QUANT - POSITION SIZER\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"Symbol: {Symbol.Name}\n" +
                "LOT SIZE: -- (no valid sizing)\n" +
                $"Reason: {reason}\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                "Calc & display only. No orders placed.";
        }

        private void CreatePanel()
        {
            _panelText = new TextBlock
            {
                Text = "",
                ForegroundColor = Color.White,
                BackgroundColor = Color.FromArgb(200, 20, 20, 20),
                FontSize = 12,
                Padding = new Thickness(8, 6, 8, 6),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };
            Chart.AddControl(_panelText);
        }

        private void UpdatePanel(double balance, SizeResult res, double stopDist, double minUnits)
        {
            if (!ShowPanel || _panelText == null) return;
            double recommendedLots = Symbol.VolumeInUnitsToQuantity(res.RecommendedUnits);
            double minLots = Symbol.VolumeInUnitsToQuantity(minUnits);
            string sizeBlock = res.BelowMin
                ? $"LOT SIZE: 0.00 lots / 0 units (NO OPERABLE)\n" +
                  $"Comparison only: min {minLots:F2} lots ({minUnits:N0} units)\n" +
                  $"Min risk: {res.MinUnitsRisk:F2} {res.AccountCurrency} (+{res.ExcessRisk:F2} {res.AccountCurrency} over budget)\n"
                : $"LOT SIZE: {recommendedLots:F2} lots\n" +
                  $"Units: {res.RecommendedUnits:N0}\n" +
                  $"Effective Risk: {res.EffectiveRisk:F2} {res.AccountCurrency}\n";

            _panelText.Text =
                "GUETA QUANT - POSITION SIZER\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"Symbol: {Symbol.Name}\n" +
                $"Balance: {balance:F2} {res.AccountCurrency}\n" +
                $"Risk ({RiskPercent:F1}%): {res.RiskMoney:F2} {res.AccountCurrency}\n" +
                $"Stop Dist: {stopDist / Symbol.TickSize:F1} pts\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                sizeBlock +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                "Calc & display only. No orders placed.";
        }

        protected override void OnStop()
        {
            Print("GQ Position Sizer cBot stopped.");
        }
    }
}
