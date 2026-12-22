//+------------------------------------------------------------------+
//|                                       GQ_Position_Sizer_Core.mqh |
//|                                                      Gueta Quant |
//|                                             https://guetaquant.com|
//|                                                                  |
//|  Pure calculation core shared by MT4, MT5, and automated tests.  |
//|  Aviso de Riesgo: Fines netamente educativos. Decreto 2555/2010. |
//+------------------------------------------------------------------+
#ifndef GQ_POSITION_SIZER_CORE_MQH
#define GQ_POSITION_SIZER_CORE_MQH

struct GQSizeResult
{
   bool   valid;
   bool   belowMin;
   bool   aboveMax;
   double riskMoney;
   double rawLots;
   double recommendedLots;
   double effectiveRisk;
   double minLotRisk;
   double excessRisk;
};

GQSizeResult GQCalculatePositionSize(
   double balance,
   double riskPercent,
   double stopTicks,
   double tickValue,
   double minLot,
   double maxLot,
   double lotStep
)
{
   GQSizeResult res;
   res.valid = false;
   res.belowMin = false;
   res.aboveMax = false;
   res.riskMoney = 0.0;
   res.rawLots = 0.0;
   res.recommendedLots = 0.0;
   res.effectiveRisk = 0.0;
   res.minLotRisk = 0.0;
   res.excessRisk = 0.0;

   if(!MathIsValidNumber(balance) || !MathIsValidNumber(riskPercent) || !MathIsValidNumber(stopTicks) ||
      !MathIsValidNumber(tickValue) || !MathIsValidNumber(minLot) || !MathIsValidNumber(maxLot) ||
      !MathIsValidNumber(lotStep))
      return res;

   if(balance <= 0.0 || riskPercent <= 0.0 || riskPercent > 100.0 || stopTicks <= 0.0 ||
      tickValue <= 0.0 || minLot <= 0.0 || maxLot < minLot)
      return res;

   if(lotStep <= 0.0) lotStep = 0.01;

   res.riskMoney = balance * (riskPercent / 100.0);
   double riskPerLot = stopTicks * tickValue;
   if(riskPerLot <= 0.0) return res;

   res.valid = true;
   res.rawLots = res.riskMoney / riskPerLot;
   double flooredLots = MathFloor((res.rawLots / lotStep) + 1e-9) * lotStep;
   res.minLotRisk = minLot * riskPerLot;
   res.excessRisk = res.minLotRisk - res.riskMoney;

   // Never clamp UP to minLot when budget is below broker minimum.
   if(flooredLots < minLot)
   {
      res.belowMin = true;
      res.recommendedLots = 0.0;
      res.effectiveRisk = 0.0;
      return res;
   }

   if(flooredLots > maxLot)
   {
      res.aboveMax = true;
      res.recommendedLots = MathFloor((maxLot / lotStep) + 1e-9) * lotStep;
   }
   else
   {
      res.recommendedLots = flooredLots;
   }
   res.effectiveRisk = res.recommendedLots * riskPerLot;
   return res;
}

string GQFormatPositionReport(
   string title,
   string symbol,
   string acctCurrency,
   double balance,
   double riskPercent,
   double stopDistance,
   double pointSize,
   int    digits,
   double minLot,
   const GQSizeResult &res
)
{
   string curr = (acctCurrency == "") ? "CUENTA" : acctCurrency;
   string lotLine;
   string comparisonLine = "";
   if(res.belowMin)
   {
      lotLine = "LOTAJE RECOMENDADO: 0.00 (NO OPERABLE dentro del presupuesto)\n";
      comparisonLine = "Solo comparacion: min. " + DoubleToString(minLot, 2) + " lotes = " +
                       DoubleToString(res.minLotRisk, 2) + " " + curr +
                       " (+" + DoubleToString(res.excessRisk, 2) + " " + curr + " sobre presupuesto)\n";
   }
   else
   {
      lotLine = "LOTAJE RECOMENDADO: " + DoubleToString(res.recommendedLots, 2) + " Lotes\n" +
                "Riesgo efectivo estimado: " + DoubleToString(res.effectiveRisk, 2) + " " + curr + "\n";
   }
   double stopPts = (pointSize > 0.0) ? (stopDistance / pointSize) : 0.0;
   return "=========================================\n" +
          "   " + title + "\n" +
          "=========================================\n" +
          "Instrumento: " + symbol + "\n" +
          "Capital de Cuenta: " + DoubleToString(balance, 2) + " " + curr + "\n" +
          "Riesgo Maximo (" + DoubleToString(riskPercent, 1) + "%): " + DoubleToString(res.riskMoney, 2) + " " + curr + "\n" +
          "Distancia Stop: " + DoubleToString(stopDistance, digits) + " (Equiv: " + DoubleToString(stopPts, 1) + " pips/puntos)\n" +
          "-----------------------------------------\n" +
          lotLine + comparisonLine +
          "=========================================\n" +
          "Aviso: Solo calculo y pantalla. Fines educativos.";
}

#endif
