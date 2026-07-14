// EDUCATIONAL STARTER TEMPLATE ONLY.
// This strategy contains no entry signal and makes no performance claim.
// It must be compiled and tested inside the intended NinjaTrader 8 installation
// before simulation, paper trading, or any consideration of live use.

using System;
using System.ComponentModel.DataAnnotations;
using NinjaTrader.Cbi;
using NinjaTrader.Gui.Tools;
using NinjaTrader.NinjaScript;

namespace NinjaTrader.NinjaScript.Strategies
{
    public class MNQStrategyTemplate : Strategy
    {
        private int tradesToday;
        private double sessionStartCumProfit;
        private bool sessionStateInitialized;
        private bool dailyRiskLimitReached;

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Inert MNQ strategy scaffold for documented, original trading rules.";
                Name = "MNQStrategyTemplate";
                Calculate = Calculate.OnBarClose;
                EntriesPerDirection = 1;
                EntryHandling = EntryHandling.AllEntries;
                IsExitOnSessionCloseStrategy = true;
                ExitOnSessionCloseSeconds = 30;
                IsFillLimitOnTouch = false;
                MaximumBarsLookBack = MaximumBarsLookBack.TwoHundredFiftySix;
                OrderFillResolution = OrderFillResolution.Standard;
                Slippage = 0;
                IncludeCommission = true;
                StartBehavior = StartBehavior.WaitUntilFlat;
                TimeInForce = TimeInForce.Gtc;
                TraceOrders = false;
                RealtimeErrorHandling = RealtimeErrorHandling.StopCancelClose;
                StopTargetHandling = StopTargetHandling.PerEntryExecution;
                BarsRequiredToTrade = 20;
                IsInstantiatedOnEachOptimizationIteration = true;

                Contracts = 1;
                SessionStart = new DateTime(2000, 1, 1, 9, 30, 0);
                SessionEnd = new DateTime(2000, 1, 1, 16, 0, 0);
                MaxTradesPerDay = 2;
                DailyLossLimit = 0;
                DailyProfitTarget = 0;
                StopLossTicks = 40;
                TakeProfitTicks = 80;
            }
            else if (State == State.Configure)
            {
                // Required because the daily realized-P/L placeholder reads
                // SystemPerformance.AllTrades. Configure a commission template
                // and realistic slippage in NinjaTrader for each test.
                IncludeTradeHistoryInBacktest = true;
                SetStopLoss(CalculationMode.Ticks, StopLossTicks);
                SetProfitTarget(CalculationMode.Ticks, TakeProfitTicks);
            }
            else if (State == State.DataLoaded)
            {
                sessionStateInitialized = false;
            }
        }

        protected override void OnBarUpdate()
        {
            if (CurrentBar < BarsRequiredToTrade)
                return;

            // The data series Trading Hours template defines the session boundary
            // used for daily counters. Confirm that template in every backtest.
            if (!sessionStateInitialized || Bars.IsFirstBarOfSession)
                ResetDailyState();

            double dailyPnL = GetDailyPnLPlaceholder();
            bool dailyLossReached = DailyLossLimit > 0 && dailyPnL <= -DailyLossLimit;
            bool dailyProfitReached = DailyProfitTarget > 0 && dailyPnL >= DailyProfitTarget;

            if (dailyLossReached || dailyProfitReached)
            {
                dailyRiskLimitReached = true;
                ExitOpenPositionForDailyLimit();
            }

            if (dailyRiskLimitReached
                || !IsWithinConfiguredSession()
                || tradesToday >= MaxTradesPerDay
                || Position.MarketPosition != MarketPosition.Flat)
            {
                return;
            }

            // Replace these inert methods with original, documented entry rules.
            // Conservatively count each submitted entry against the daily maximum,
            // even if a downstream venue later rejects or cancels it.
            if (LongEntryCondition())
            {
                EnterLong(Contracts, "Long");
                tradesToday++;
            }
            else if (ShortEntryCondition())
            {
                EnterShort(Contracts, "Short");
                tradesToday++;
            }
        }

        private void ResetDailyState()
        {
            tradesToday = 0;
            dailyRiskLimitReached = false;
            sessionStartCumProfit = SystemPerformance.AllTrades.TradesPerformance.Currency.CumProfit;
            sessionStateInitialized = true;
        }

        private double GetDailyPnLPlaceholder()
        {
            double realizedPnL = SystemPerformance.AllTrades.TradesPerformance.Currency.CumProfit
                - sessionStartCumProfit;
            double unrealizedPnL = Position.MarketPosition == MarketPosition.Flat
                ? 0
                : Position.GetUnrealizedProfitLoss(PerformanceUnit.Currency, Close[0]);

            // Strategy performance and broker/account P/L can differ. Validate
            // commission handling and live account safeguards independently.
            return realizedPnL + unrealizedPnL;
        }

        private bool IsWithinConfiguredSession()
        {
            TimeSpan currentTime = Time[0].TimeOfDay;
            TimeSpan start = SessionStart.TimeOfDay;
            TimeSpan end = SessionEnd.TimeOfDay;

            // Support both same-day windows and windows that cross midnight.
            return start <= end
                ? currentTime >= start && currentTime <= end
                : currentTime >= start || currentTime <= end;
        }

        private void ExitOpenPositionForDailyLimit()
        {
            if (Position.MarketPosition == MarketPosition.Long)
                ExitLong("DailyRiskExit", "Long");
            else if (Position.MarketPosition == MarketPosition.Short)
                ExitShort("DailyRiskExit", "Short");
        }

        private bool LongEntryCondition()
        {
            return false;
        }

        private bool ShortEntryCondition()
        {
            return false;
        }

        #region Inputs

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Contract quantity", GroupName = "Execution", Order = 0)]
        public int Contracts { get; set; }

        [NinjaScriptProperty]
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")]
        [Display(Name = "Session start", GroupName = "Trading session", Order = 0)]
        public DateTime SessionStart { get; set; }

        [NinjaScriptProperty]
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")]
        [Display(Name = "Session end", GroupName = "Trading session", Order = 1)]
        public DateTime SessionEnd { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Maximum trades per day", GroupName = "Daily controls", Order = 0)]
        public int MaxTradesPerDay { get; set; }

        [NinjaScriptProperty]
        [Range(0, double.MaxValue)]
        [Display(Name = "Daily loss limit (0 = disabled)", GroupName = "Daily controls", Order = 1)]
        public double DailyLossLimit { get; set; }

        [NinjaScriptProperty]
        [Range(0, double.MaxValue)]
        [Display(Name = "Daily profit target (0 = disabled)", GroupName = "Daily controls", Order = 2)]
        public double DailyProfitTarget { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Stop-loss distance (ticks)", GroupName = "Protective exits", Order = 0)]
        public int StopLossTicks { get; set; }

        [NinjaScriptProperty]
        [Range(1, int.MaxValue)]
        [Display(Name = "Take-profit distance (ticks)", GroupName = "Protective exits", Order = 1)]
        public int TakeProfitTicks { get; set; }

        #endregion
    }
}
