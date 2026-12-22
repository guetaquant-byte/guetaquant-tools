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
        private int _lastBarIndex = -1;
        private TextBlock _panelText;

        protected override void OnStart()
        {
            _tr = Indicators.TrueRange();
            if (ShowPanel) CreatePanel();
            Print("GQ Position Sizer cBot initialized.");
        }

        protected override void OnTick()
        {
            if (Bars.Count < AtrPeriod + 1) return;
            if (Bars.Count == _lastBarIndex) return;
            _lastBarIndex = Bars.Count;

            double stopDistance = GetStopDistance();
            if (stopDistance <= 0) return;

            double balance = Account.Balance;
            double riskMoney = balance * (RiskPercent / 100.0);

            double tickSize = Symbol.TickSize;
            double tickValue = Symbol.TickValue;
            string acctCurrency = (Account.Asset != null && !string.IsNullOrEmpty(Account.Asset.Name))
                ? Account.Asset.Name
                : "ACCOUNT";

            if (tickSize <= 0 || tickValue <= 0) return;

            double stopTicks = stopDistance / tickSize;
            if (stopTicks <= 0) return;

            // Symbol.TickValue is in account currency per 1 unit of volume.
            double riskPerUnit = stopTicks * tickValue;
            double rawUnits = riskPerUnit > 0 ? riskMoney / riskPerUnit : 0;

            double minUnits = Symbol.VolumeInUnitsMin;
            double maxUnits = Symbol.VolumeInUnitsMax;
            double unitStep = Symbol.VolumeInUnitsStep;
            if (unitStep <= 0) unitStep = 1;

            double flooredUnits = Math.Floor((rawUnits / unitStep) + 1e-9) * unitStep;
            bool belowMin = flooredUnits < minUnits;
            double recommendedUnits = belowMin ? 0 : Math.Min(flooredUnits, maxUnits);
            double minUnitsRisk = minUnits * riskPerUnit;
            double excessRisk = minUnitsRisk - riskMoney;
            double effectiveRisk = recommendedUnits * riskPerUnit;

            UpdatePanel(balance, riskMoney, acctCurrency, stopDistance, recommendedUnits, effectiveRisk, belowMin, minUnits, minUnitsRisk, excessRisk);
        }

        private double GetStopDistance()
        {
            if (FixedStopPoints > 0)
                return FixedStopPoints * Symbol.PointSize;

            double atr = CalculateAtr();
            return atr > 0 ? atr * AtrMultiplier : 0;
        }

        private double CalculateAtr()
        {
            double sum = 0;
            for (int i = 0; i < AtrPeriod; i++)
                sum += _tr.Result[i];
            return sum / AtrPeriod;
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

        private void UpdatePanel(
            double balance,
            double riskMoney,
            string acctCurrency,
            double stopDist,
            double recommendedUnits,
            double effectiveRisk,
            bool belowMin,
            double minUnits,
            double minUnitsRisk,
            double excessRisk)
        {
            if (!ShowPanel || _panelText == null) return;
            double recommendedLots = Symbol.VolumeInUnitsToQuantity(recommendedUnits);
            double minLots = Symbol.VolumeInUnitsToQuantity(minUnits);
            string sizeBlock = belowMin
                ? $"LOT SIZE: 0.00 lots / 0 units (NO OPERABLE)\n" +
                  $"Comparison only: min {minLots:F2} lots ({minUnits:N0} units)\n" +
                  $"Min risk: {minUnitsRisk:F2} {acctCurrency} (+{excessRisk:F2} {acctCurrency} over budget)\n"
                : $"LOT SIZE: {recommendedLots:F2} lots\n" +
                  $"Units: {recommendedUnits:N0}\n" +
                  $"Effective Risk: {effectiveRisk:F2} {acctCurrency}\n";

            _panelText.Text =
                "GUETA QUANT - POSITION SIZER\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                $"Symbol: {Symbol.Name}\n" +
                $"Balance: {balance:F2} {acctCurrency}\n" +
                $"Risk ({RiskPercent:F1}%): {riskMoney:F2} {acctCurrency}\n" +
                $"Stop Dist: {stopDist / Symbol.PointSize:F1} pts\n" +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                sizeBlock +
                "━━━━━━━━━━━━━━━━━━━━━━\n" +
                "Demo use only. Educational.";
        }

        protected override void OnStop()
        {
            Print("GQ Position Sizer cBot stopped.");
        }
    }
}
