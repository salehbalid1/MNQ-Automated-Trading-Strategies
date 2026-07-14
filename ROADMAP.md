# Roadmap

This roadmap favors traceability and risk validation over rapid strategy volume. Priorities may change through public issues and pull requests, but material changes should remain documented and reviewable.

## Phase 0 — Repository foundation

- [x] Establish platform-specific source directories
- [x] Add licensing, contribution standards, and risk disclosures
- [x] Add Pine Script v6 and NinjaTrader 8 starter templates
- [x] Define a location and minimum metadata standard for backtest results
- [ ] Add issue and pull-request templates
- [ ] Add automated formatting and static checks where platform tooling permits

## Phase 1 — Strategy development

- [ ] Define a plain-language strategy specification format
- [ ] Build reusable session, position-sizing, and trade-count components
- [ ] Define stop-loss, take-profit, and breakeven state transitions
- [ ] Add tests or documented scenarios for session boundaries and daily resets
- [ ] Publish the first original strategy specification before implementation

## Phase 2 — TradingView backtesting

- [ ] Implement the first specification in Pine Script v6
- [ ] Validate order timing and multi-timeframe behavior, if used
- [ ] Test multiple date ranges and market regimes
- [ ] Record symbol, chart, session, commission, slippage, and parameter settings
- [ ] Publish reproducible results, including unfavorable or inconclusive runs

## Phase 3 — NinjaTrader conversion

- [ ] Convert the reviewed strategy rules to NinjaTrader 8 / NinjaScript
- [ ] Compile inside a supported NinjaTrader 8 installation
- [ ] Validate historical and real-time state transitions
- [ ] Exercise order rejection, partial-fill, disconnect, and restart scenarios
- [ ] Document platform-required differences without changing trading intent

## Phase 4 — Cross-platform comparison

- [ ] Create a shared signal and trade-comparison format
- [ ] Compare timestamps, session eligibility, entries, exits, and quantities
- [ ] Explain discrepancies caused by data feeds, bars, fill models, or time zones
- [ ] Add regression cases for resolved differences

## Phase 5 — Execution-cost testing

- [ ] Test realistic commissions and exchange fees
- [ ] Run multiple slippage assumptions instead of a single favorable value
- [ ] Evaluate spread and liquidity sensitivity by time of day
- [ ] Document contract rollover and continuous-data effects

## Phase 6 — Risk-control validation

- [ ] Test maximum trades per day and session lockout behavior
- [ ] Test daily loss and profit thresholds around open positions
- [ ] Validate stop-loss, take-profit, and breakeven order interactions
- [ ] Test gaps, fast markets, rejected orders, and connection interruptions
- [ ] Define fail-safe and operator-intervention procedures

## Phase 7 — Paper trading

- [ ] Establish a versioned paper-trading test plan
- [ ] Record configuration, uptime, errors, and execution differences
- [ ] Compare paper fills with the corresponding historical assumptions
- [ ] Require a documented review before any live-use consideration

## Phase 8 — Documentation and releases

- [ ] Maintain setup and testing guides for both platforms
- [ ] Publish strategy specifications and known limitations
- [ ] Use semantic versioning for reusable strategy releases
- [ ] Provide changelogs and reproducible release artifacts
- [ ] Keep releases open source and free of private data or proprietary logic

Completion of a roadmap item means the artifact and its verification evidence are available for review. It does not imply profitability or suitability for live trading.
