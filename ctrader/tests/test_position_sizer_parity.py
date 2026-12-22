"""
Regression & parity tests for Position Sizer across MT4, MT5, and cTrader.

Verifies the three shared benchmarks without placing real orders:
1. Gold (XAUUSD): $4 budget, $5 min-lot risk -> recommended volume = 0 (no silent clamp-up),
   comparison-only minimum lot with $1 excess warning.
2. EURUSD: site sample input ($10,000, 1%, 20 pips) -> 0.50 lots = 50,000 units.
3. Non-USD account: amounts displayed in the actual account currency (never hardcoded USD).
"""

import math
from pathlib import Path

TOOLS_DIR = Path(__file__).resolve().parent.parent.parent
MQ4_PATH = TOOLS_DIR / "mql" / "GQ_Position_Sizer.mq4"
MQ5_PATH = TOOLS_DIR / "mql" / "GQ_Position_Sizer.mq5"
MQH_PATH = TOOLS_DIR / "mql" / "GQ_Position_Sizer_Core.mqh"
CTRADER_PATH = TOOLS_DIR / "ctrader" / "GQ_Position_Sizer_cBot.cs"
CTRADER_CORE_PATH = TOOLS_DIR / "ctrader" / "GQPositionSizer" / "GQPositionSizerCore.cs"


def size_lots_model(balance, risk_pct, stop_ticks, tick_value, min_lot=0.01, max_lot=100.0, lot_step=0.01):
    risk_money = balance * (risk_pct / 100.0)
    risk_per_lot = stop_ticks * tick_value
    raw = risk_money / risk_per_lot
    floored = math.floor((raw / lot_step) + 1e-9) * lot_step
    below_min = floored < min_lot
    recommended = 0.0 if below_min else min(floored, max_lot)
    min_risk = min_lot * risk_per_lot
    return {
        "risk_money": risk_money,
        "recommended_lots": round(recommended, 6),
        "below_min": below_min,
        "min_risk": round(min_risk, 6),
        "excess_risk": round(min_risk - risk_money, 6),
        "effective_risk": round(recommended * risk_per_lot, 6),
    }


def size_ctrader_units_model(balance, risk_pct, stop_ticks, tick_value_per_unit, min_units=1000, max_units=10000000, unit_step=1000, units_per_lot=100000):
    risk_money = balance * (risk_pct / 100.0)
    risk_per_unit = stop_ticks * tick_value_per_unit
    raw_units = risk_money / risk_per_unit
    floored_units = math.floor((raw_units / unit_step) + 1e-9) * unit_step
    below_min = floored_units < min_units
    recommended_units = 0 if below_min else min(floored_units, max_units)
    min_risk = min_units * risk_per_unit
    return {
        "risk_money": risk_money,
        "recommended_units": recommended_units,
        "recommended_lots": recommended_units / units_per_lot,
        "below_min": below_min,
        "min_units_risk": round(min_risk, 6),
        "excess_risk": round(min_risk - risk_money, 6),
    }


def test_benchmark_1_gold_no_clamp_up():
    mql = size_lots_model(balance=400.0, risk_pct=1.0, stop_ticks=500.0, tick_value=1.0)
    assert mql["recommended_lots"] == 0.0
    assert mql["below_min"] is True
    assert mql["min_risk"] == 5.0
    assert mql["excess_risk"] == 1.0

    ct = size_ctrader_units_model(
        balance=400.0, risk_pct=1.0, stop_ticks=500.0, tick_value_per_unit=0.01,
        min_units=1, max_units=10000, unit_step=1, units_per_lot=100,
    )
    assert ct["recommended_units"] == 0
    assert ct["recommended_lots"] == 0.0
    assert ct["below_min"] is True
    assert ct["min_units_risk"] == 5.0
    assert ct["excess_risk"] == 1.0


def test_benchmark_2_eurusd_lots_and_units():
    mql = size_lots_model(balance=10000.0, risk_pct=1.0, stop_ticks=200.0, tick_value=1.0)
    assert mql["recommended_lots"] == 0.50
    assert mql["effective_risk"] == 100.0

    ct = size_ctrader_units_model(
        balance=10000.0, risk_pct=1.0, stop_ticks=200.0, tick_value_per_unit=0.00001,
        min_units=1000, max_units=10000000, unit_step=1000, units_per_lot=100000,
    )
    assert ct["recommended_units"] == 50000
    assert ct["recommended_lots"] == 0.50


def test_sources_never_clamp_up_to_min_lot():
    mq4 = MQ4_PATH.read_text(encoding="utf-8")
    mq5 = MQ5_PATH.read_text(encoding="utf-8")
    mqh = MQH_PATH.read_text(encoding="utf-8")
    cs = CTRADER_PATH.read_text(encoding="utf-8")
    cs_core = CTRADER_CORE_PATH.read_text(encoding="utf-8")

    assert "if(calculatedLots < minLot) calculatedLots = minLot;" not in mq4
    assert "if(calculatedLots < minLot) calculatedLots = minLot;" not in mq5
    assert "Math.Max(calculatedLots, minLot)" not in cs
    assert '#include "GQ_Position_Sizer_Core.mqh"' in mq4
    assert '#include "GQ_Position_Sizer_Core.mqh"' in mq5
    assert "GQCalculatePositionSize(" in mq4
    assert "GQCalculatePositionSize(" in mq5
    assert "NO OPERABLE" in mqh
    assert "GQPositionSizerCore.Calculate(" in cs
    assert "res.RecommendedUnits = 0;" in cs_core
    assert "NO OPERABLE" in cs


def test_sources_use_actual_account_currency():
    mq4 = MQ4_PATH.read_text(encoding="utf-8")
    mq5 = MQ5_PATH.read_text(encoding="utf-8")
    cs = CTRADER_PATH.read_text(encoding="utf-8")

    assert "AccountCurrency()" in mq4
    assert "AccountInfoString(ACCOUNT_CURRENCY)" in mq5
    assert "Account.Asset.Name" in cs
    assert '+ " USD"' not in mq4
    assert '+ " USD"' not in mq5
    assert ":F2} USD" not in cs


def test_ctrader_uses_volume_units_to_quantity_and_no_double_step_multiplication():
    cs = CTRADER_PATH.read_text(encoding="utf-8")
    assert "VolumeInUnitsToQuantity(" in cs
    assert "lots * Symbol.VolumeInUnitsStep" not in cs
    assert "if (Bars.Count == _lastBarIndex) return;" not in cs
    assert "ClearPanel(" in cs
    assert "_tr.Result.Last(i + 1)" in cs
