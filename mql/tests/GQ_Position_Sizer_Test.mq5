//+------------------------------------------------------------------+
//|                                       GQ_Position_Sizer_Test.mq5 |
//|                                                      Gueta Quant |
//|  Deterministic self-test calling GQCalculatePositionSize()       |
//|  directly from GQ_Position_Sizer_Core.mqh (no real orders).      |
//+------------------------------------------------------------------+
#property copyright "Gueta Quant"
#property link      "https://guetaquant.com"
#property version   "1.10"

#include "../GQ_Position_Sizer_Core.mqh"

bool AlmostEq(double a, double b, double tol = 1e-6)
{
   return MathAbs(a - b) <= tol;
}

bool Check(bool cond, string label, string &summary)
{
   if(cond) { summary += "PASS " + label + "\n"; return true; }
   summary += "FAIL " + label + "\n";
   return false;
}

bool RunAllTests(string &summary)
{
   bool ok = true;
   summary = "";

   // 1. Gold ($4 budget, $5 min-lot risk -> 0.00 lots, +$1.00 excess)
   GQSizeResult g = GQCalculatePositionSize(400.0, 1.0, 500.0, 1.0, 0.01, 100.0, 0.01);
   ok &= Check(g.valid && g.belowMin && AlmostEq(g.recommendedLots, 0.0) && AlmostEq(g.riskMoney, 4.0) && AlmostEq(g.minLotRisk, 5.0) && AlmostEq(g.excessRisk, 1.0), "gold_below_min", summary);

   // 2. EURUSD ($10k, 1%, 200 ticks, $1/tick/lot -> 0.50 lots, $100 risk)
   GQSizeResult e = GQCalculatePositionSize(10000.0, 1.0, 200.0, 1.0, 0.01, 100.0, 0.01);
   ok &= Check(e.valid && !e.belowMin && AlmostEq(e.recommendedLots, 0.50) && AlmostEq(e.effectiveRisk, 100.0), "eurusd_default", summary);

   // 3. Non-USD account currency label propagation (EUR)
   string report = GQFormatPositionReport("TEST", "EURUSD", "EUR", 10000.0, 1.0, 0.0020, 0.00001, 5, 0.01, e);
   ok &= Check(StringFind(report, "10000.00 EUR") >= 0 && StringFind(report, "100.00 EUR") >= 0 && StringFind(report, "USD") < 0, "non_usd_eur", summary);

   // 4. Step floor precision (raw 0.457 -> 0.45, NEVER 0.46)
   GQSizeResult s = GQCalculatePositionSize(4570.0, 1.0, 100.0, 1.0, 0.01, 100.0, 0.01);
   ok &= Check(s.valid && AlmostEq(s.recommendedLots, 0.45) && s.effectiveRisk <= s.riskMoney + 1e-6, "step_floor_precision", summary);

   // 5. Max lot cap (raw 500 -> capped at maxLot=100)
   GQSizeResult m = GQCalculatePositionSize(1000000.0, 5.0, 100.0, 1.0, 0.01, 100.0, 0.01);
   ok &= Check(m.valid && m.aboveMax && AlmostEq(m.recommendedLots, 100.0), "max_lot_cap", summary);

   // 6. Zero / negative / out-of-range inputs rejected
   ok &= Check(!GQCalculatePositionSize(0.0, 1.0, 200.0, 1.0, 0.01, 100.0, 0.01).valid, "zero_balance_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(-100.0, 1.0, 200.0, 1.0, 0.01, 100.0, 0.01).valid, "neg_balance_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(10000.0, 0.0, 200.0, 1.0, 0.01, 100.0, 0.01).valid, "zero_risk_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(10000.0, 101.0, 200.0, 1.0, 0.01, 100.0, 0.01).valid, "risk_over_100_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(10000.0, 1.0, 0.0, 1.0, 0.01, 100.0, 0.01).valid, "zero_stop_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(10000.0, 1.0, 200.0, 0.0, 0.01, 100.0, 0.01).valid, "zero_tickvalue_invalid", summary);
   ok &= Check(!GQCalculatePositionSize(10000.0, 1.0, 200.0, 1.0, 1.0, 0.5, 0.01).valid, "max_lt_min_invalid", summary);

   int fh = FileOpen("gq_position_sizer_test_result.txt", FILE_WRITE | FILE_TXT | FILE_ANSI | FILE_COMMON);
   if(fh != INVALID_HANDLE)
   {
      FileWriteString(fh, (ok ? "ALL_PASS\n" : "SOME_FAIL\n") + summary);
      FileClose(fh);
   }
   int fh2 = FileOpen("gq_position_sizer_test_result.txt", FILE_WRITE | FILE_TXT | FILE_ANSI);
   if(fh2 != INVALID_HANDLE)
   {
      FileWriteString(fh2, (ok ? "ALL_PASS\n" : "SOME_FAIL\n") + summary);
      FileClose(fh2);
   }
   Print(ok ? "ALL_PASS\n" : "SOME_FAIL\n", summary);
   return ok;
}

int OnInit()
{
   string summary = "";
   bool ok = RunAllTests(summary);
   return ok ? INIT_SUCCEEDED : INIT_FAILED;
}

void OnTick()
{
   // No orders placed; test executes deterministically in OnInit / OnTester.
}

double OnTester()
{
   string summary = "";
   return RunAllTests(summary) ? 1.0 : -1.0;
}
//+------------------------------------------------------------------+
