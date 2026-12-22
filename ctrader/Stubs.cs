// Stub de la API de cTrader Automate para el gate de sintaxis en CI (dotnet build).
// La compilación ALGO real solo ocurre dentro de cTrader Automate (SDK propietario).
// Este archivo permite validar sintaxis/tipos de nuestros cBots sin el SDK.
// NO incluir en releases ni afirmar que es la API oficial.

using System;
using System.Collections.Generic;
using System.Linq;

namespace cAlgo.API
{
    public enum TradeType { Buy, Sell }

    public class TimeFrame
    {
        public static TimeFrame Minute { get; } = new TimeFrame();
        public static TimeFrame Minute1 { get; } = new TimeFrame();
        public static TimeFrame Minute5 { get; } = new TimeFrame();
        public static TimeFrame Minute15 { get; } = new TimeFrame();
        public static TimeFrame Minute30 { get; } = new TimeFrame();
        public static TimeFrame Hour { get; } = new TimeFrame();
        public static TimeFrame Hour1 { get; } = new TimeFrame();
        public static TimeFrame Hour4 { get; } = new TimeFrame();
        public static TimeFrame Daily { get; } = new TimeFrame();
        public static TimeFrame Day { get; } = new TimeFrame();
        public static TimeFrame Weekly { get; } = new TimeFrame();
        public static TimeFrame Week { get; } = new TimeFrame();
    }

    public class Series
    {
        public double Last(int index) => 0;
        public double this[int i] => 0;
        public int Count => 0;
        public double Maximum(int count) => 0;
        public double Minimum(int count) => 0;
    }

    public class Symbol
    {
        public double Bid { get; set; }
        public double Ask { get; set; }
        public double PipSize { get; set; }
        public double PipValue { get; set; }
        public double PointSize { get; set; }
        public double TickSize { get; set; }
        public double TickValue { get; set; }
        public double LotSize { get; set; }
        public double VolumeInUnitsMin { get; set; }
        public double VolumeInUnitsMax { get; set; }
        public double VolumeInUnitsStep { get; set; }
        public string Name { get; set; }
        public double NormalizeVolumeInUnits(double v) => v;
        public double NormalizeVolume(double v) => v;
        public double VolumeInUnitsToQuantity(double volumeInUnits) => LotSize > 0 ? volumeInUnits / LotSize : volumeInUnits;
    }

    public class Symbols
    {
        public Symbol GetSymbol(string name) => new Symbol();
    }

    public class Bars
    {
        public Series ClosePrices { get; set; } = new Series();
        public Series HighPrices { get; set; } = new Series();
        public Series LowPrices { get; set; } = new Series();
        public Series OpenPrices { get; set; } = new Series();
        public Series TickVolume { get; set; } = new Series();
        public Series TickVolumes => TickVolume;
        public int Count => 0;
        public double Last(int index) => 0;
    }

    public class Position
    {
        public long Id { get; set; }
        public string Label { get; set; }
        public string SymbolName { get; set; }
        public TradeType TradeType { get; set; }
        public double EntryPrice { get; set; }
        public double VolumeInUnits { get; set; }
        public double NetProfit { get; set; }
        public double GrossProfit { get; set; }
        public double Pips { get; set; }
        public double? StopLoss { get; set; }
        public double? TakeProfit { get; set; }
    }

    public class Positions : IEnumerable<Position>
    {
        public int Count => 0;
        public IEnumerator<Position> GetEnumerator() => Enumerable.Empty<Position>().GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class PendingOrder
    {
        public long Id { get; set; }
        public string Label { get; set; }
        public string SymbolName { get; set; }
        public TradeType TradeType { get; set; }
        public double EntryPrice { get; set; }
        public double TargetPrice { get; set; }
    }

    public class PendingOrders : IEnumerable<PendingOrder>
    {
        public int Count => 0;
        public IEnumerator<PendingOrder> GetEnumerator() => Enumerable.Empty<PendingOrder>().GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class TradeResult
    {
        public bool IsSuccessful { get; set; }
        public object Error { get; set; }
    }

    public class MarketOrderRequest
    {
        public MarketOrderRequest() { }
        public MarketOrderRequest(TradeType tradeType, double volume) { }
        public TradeType TradeType { get; set; }
        public string SymbolName { get; set; }
        public double Volume { get; set; }
        public string Label { get; set; }
        public double? StopLoss { get; set; }
        public double? TakeProfit { get; set; }
        public double? StopLossPips { get; set; }
        public double? TakeProfitPips { get; set; }
        public string Comment { get; set; }
    }

    public class Robot : IDisposable
    {
        public Symbol Symbol { get; set; }
        public string SymbolName { get; set; }
        public Symbols Symbols { get; set; } = new Symbols();
        public Bars Bars { get; set; }
        public TimeFrame TimeFrame { get; set; } = TimeFrame.Minute;
        public Server Server { get; set; }
        public Positions Positions { get; set; } = new Positions();
        public PendingOrders PendingOrders { get; set; } = new PendingOrders();
        public MarketData MarketData { get; set; }
        public Chart Chart { get; set; } = new Chart();
        public IndicatorsApi Indicators { get; set; }
        public Account Account { get; set; }

        protected void Print(string msg) { }
        protected TradeResult ClosePosition(Position pos) => new TradeResult { IsSuccessful = true };
        protected TradeResult ClosePosition(Position pos, double volume) => new TradeResult { IsSuccessful = true };
        protected TradeResult CancelPendingOrder(PendingOrder order) => new TradeResult { IsSuccessful = true };
        protected TradeResult ModifyPosition(Position pos, double? sl, double? tp) => new TradeResult { IsSuccessful = true };
        protected TradeResult PlaceStopOrder(TradeType t, double volume, double price, string label, double? sl, double? tp) => new TradeResult { IsSuccessful = true };
        protected TradeResult PlaceLimitOrder(TradeType t, double volume, double price, string label, double? sl, double? tp) => new TradeResult { IsSuccessful = true };
        protected TradeResult PlaceMarketOrder(TradeType t, double volume, string label, double? sl, double? tp) => new TradeResult { IsSuccessful = true };
        protected TradeResult ExecuteMarketOrder(TradeType t, string symbol, double volume, string label = "", double? slPips = null, double? tpPips = null, string comment = "") => new TradeResult { IsSuccessful = true };
        protected TradeResult ExecuteMarketOrder(MarketOrderRequest request) => new TradeResult { IsSuccessful = true };
        protected TradeResult ExecuteStopOrder(StopOrderRequest request) => new TradeResult { IsSuccessful = true };
        protected TradeResult ExecuteLimitOrder(LimitOrderRequest request) => new TradeResult { IsSuccessful = true };

        protected virtual void OnStart() { }
        protected virtual void OnTick() { }
        protected virtual void OnBar() { }
        protected virtual void OnBarClosed() { }
        protected virtual void OnStop() { }
        protected virtual void OnPositionOpened(Position pos) { }
        protected virtual void OnPositionClosed(Position pos) { }
        protected virtual void OnPositionModified(Position pos) { }
        protected virtual void OnPendingOrderOpened(PendingOrder order) { }
        protected virtual void OnPendingOrderClosed(PendingOrder order) { }

        public virtual void Dispose() { }
    }

    public class Server
    {
        public DateTime Time { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
    }

    public class Asset
    {
        public string Name { get; set; }
    }

    public class Account
    {
        public double Equity { get; set; }
        public double Balance { get; set; }
        public string Currency { get; set; }
        public Asset Asset { get; set; }
    }

    public class MarketData
    {
        public Series GetSeries(string symbol, TimeFrame tf) => new Series();
        public Bars GetBars(string symbol, TimeFrame tf) => new Bars();
        public Bars GetBars(TimeFrame tf) => new Bars();
        public Series GetTicks(string symbol) => new Series();
    }

    public class IndicatorsApi
    {
        public AverageTrueRange AverageTrueRange(int period, MovingAverageType maType = MovingAverageType.Simple) => new AverageTrueRange();
        public ExponentialMovingAverage ExponentialMovingAverage(Series src, int period) => new ExponentialMovingAverage();
        public SimpleMovingAverage SimpleMovingAverage(Series src, int period) => new SimpleMovingAverage();
        public RelativeStrengthIndex RelativeStrengthIndex(Series src, int period) => new RelativeStrengthIndex();
        public Momentum Momentum(Series src, int period) => new Momentum();
        public BollingerBands BollingerBands(Series src, int period, double dev, MovingAverageType maType = MovingAverageType.Simple) => new BollingerBands();
        public MacdHistogram MacdHistogram(Series src, int fast, int slow, int signal) => new MacdHistogram();
        public TrueRange TrueRange() => new TrueRange();
        public TrueRange TrueRange(Series src) => new TrueRange();
        public ParabolicSAR ParabolicSAR(double step, double max) => new ParabolicSAR();
        public Supertrend Supertrend(int period, double multiplier) => new Supertrend();
        public Supertrend SuperTrend(int period, double multiplier, Series h, Series l, Series c) => new Supertrend();
    }

    public enum MovingAverageType { Simple, Exponential, Weighted, Smoothed }

    public class AverageTrueRange
    {
        public Series Result { get; set; } = new Series();
    }
    public class ExponentialMovingAverage
    {
        public Series Result { get; set; } = new Series();
    }
    public class SimpleMovingAverage
    {
        public Series Result { get; set; } = new Series();
    }
    public class RelativeStrengthIndex
    {
        public Series Result { get; set; } = new Series();
    }
    public class Momentum
    {
        public Series Result { get; set; } = new Series();
    }
    public class SuperTrend
    {
        public Series UpTrend { get; set; } = new Series();
        public Series DownTrend { get; set; } = new Series();
        public Series Result { get; set; } = new Series();
    }
    public class Supertrend : SuperTrend { }   // API de cTrader devuelve Supertrend; GQ_Trend_Follower lo asigna a SuperTrend
    public class BollingerBands
    {
        public Series Result { get; set; } = new Series();
        public Series Upper { get; set; } = new Series();
        public Series Lower { get; set; } = new Series();
        public Series Middle { get; set; } = new Series();
        public Series Top => Upper;
        public Series Bottom => Lower;
    }
    public class MacdHistogram
    {
        public Series Result { get; set; } = new Series();
        public Series Histogram { get; set; } = new Series();
        public Series Signal { get; set; } = new Series();
    }
    public class TrueRange
    {
        public Series Result { get; set; } = new Series();
    }
    public class ParabolicSAR
    {
        public Series Result { get; set; } = new Series();
    }
    public class Control { }

    public class TextBlock : Control
    {
        public Thickness Padding { get; set; }
        public string Text { get; set; }
        public Color ForegroundColor { get; set; }
        public Color BackgroundColor { get; set; }
        public double FontSize { get; set; }
        public HorizontalAlignment HorizontalAlignment { get; set; }
        public VerticalAlignment VerticalAlignment { get; set; }
    }

    public struct Thickness
    {
        public Thickness(double uniform) { }
        public Thickness(double left, double top, double right, double bottom) { }
    }

    public enum HorizontalAlignment { Left, Center, Right }
    public enum VerticalAlignment { Top, Center, Bottom }
    public enum StaticPosition { TopLeft, TopRight, BottomLeft, BottomRight, Center }

    public class Chart
    {
        public void DrawText(string id, string text, int x, int y, Color color) { }
        public void DrawText(string id, string text, VerticalAlignment v, HorizontalAlignment h, Color color) { }
        public void DrawStaticText(string id, string text, VerticalAlignment v, HorizontalAlignment h, Color color) { }
        public void AddControl(Control control) { }
    }

    public enum TimeZones { UTC }
    public enum AccessRights { None, FileSystem }

    public struct Color
    {
        public static readonly Color Red = new Color();
        public static readonly Color Lime = new Color();
        public static readonly Color Green = new Color();
        public static readonly Color Blue = new Color();
        public static readonly Color Gold = new Color();
        public static readonly Color Orange = new Color();
        public static readonly Color White = new Color();
        public static readonly Color Black = new Color();
        public static readonly Color RoyalBlue = new Color();
        public static readonly Color DodgerBlue = new Color();
        public static readonly Color Yellow = new Color();
        public static readonly Color Cyan = new Color();
        public static readonly Color Gray = new Color();
        public static readonly Color DarkGray = new Color();
        public static readonly Color Magenta = new Color();

        public static Color FromArgb(int a, int r, int g, int b) => new Color();
        public static Color FromArgb(int r, int g, int b) => new Color();
    }

    public class ParameterAttribute : Attribute
    {
        public ParameterAttribute(string name = "") { }
        public string Group { get; set; }
        public object DefaultValue { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public double Step { get; set; }
    }

    public class RobotAttribute : Attribute
    {
        public TimeZones TimeZone { get; set; }
        public AccessRights AccessRights { get; set; }
    }

    public class IndicatorAttribute : Attribute
    {
        public string Name { get; set; }
        public string Group { get; set; }
    }
    public class StopOrderRequest
    {
        public StopOrderRequest() { }
        public StopOrderRequest(TradeType tradeType, double volume, double price) { }
        public TradeType TradeType { get; set; }
        public double Volume { get; set; }
        public double Price { get; set; }
        public string Label { get; set; }
        public double? StopLoss { get; set; }
        public double? TakeProfit { get; set; }
        public double? StopLossPips { get; set; }
        public double? TakeProfitPips { get; set; }
        public string Comment { get; set; }
        public DateTime? ExpirationTime { get; set; }
    }

    public class LimitOrderRequest
    {
        public LimitOrderRequest() { }
        public LimitOrderRequest(TradeType tradeType, double volume, double price) { }
        public TradeType TradeType { get; set; }
        public double Volume { get; set; }
        public double Price { get; set; }
        public string Label { get; set; }
        public double? StopLossPips { get; set; }
        public double? TakeProfitPips { get; set; }
        public string Comment { get; set; }
        public DateTime? ExpirationTime { get; set; }
    }
}

namespace cAlgo.API.Indicators
{
    using cAlgo.API;
    public class RelativeStrengthIndex2 : Indicator { }   // reservado
    public class Indicator { public Series Result { get; set; } = new Series(); }
}

namespace cAlgo.API.Requests
{
    using cAlgo.API;
}

namespace cAlgo.API.Internals
{
    using cAlgo.API;
    public class Broker : IDisposable
    {
        public virtual void Dispose() { }
    }
}
