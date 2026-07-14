# MNQ Automated Trading Strategies

An open-source research repository for developing, testing, and documenting transparent, rule-based strategies for Micro E-mini Nasdaq-100 (MNQ) futures.

> [!IMPORTANT]
> This project is educational software, not financial advice. No strategy guarantees profitability, and historical backtests do not guarantee future results.

## Purpose

The project converts discretionary trading ideas into automated systems whose rules can be tested, reviewed, and audited. Strategies are developed for:

- TradingView using Pine Script v6
- NinjaTrader 8 using C# and NinjaScript

The repository is intended to make every material strategy decision visible: market-session eligibility, entry criteria, position sizing, stop-loss behavior, take-profit behavior, breakeven management, daily safeguards, and backtest assumptions.

## Planned components

- Reusable risk-management modules
- Exchange and user-defined session filters
- Explicit long and short entry logic
- Stop-loss and take-profit logic
- Breakeven and trade-management rules
- Maximum-trade and daily P/L controls
- Backtesting methodology and result documentation
- Cross-platform implementation comparisons

## Repository layout

| Path | Purpose |
| --- | --- |
| [`pine-script/`](pine-script/) | TradingView Pine Script v6 strategies and templates |
| [`ninjatrader-8/`](ninjatrader-8/) | NinjaTrader 8 C# / NinjaScript strategies and templates |
| [`docs/`](docs/) | Design notes, testing methods, assumptions, and platform differences |
| [`examples/`](examples/) | Educational configuration and usage examples |
| [`backtest-results/`](backtest-results/) | Reproducible backtest reports and their required metadata |

## Starter templates

- [`pine-script/MNQ_Strategy_Template.pine`](pine-script/MNQ_Strategy_Template.pine) provides Pine Script v6 scaffolding for quantity, session filtering, daily trade limits, optional daily P/L thresholds, and tick-based protective exits.
- [`ninjatrader-8/MNQStrategyTemplate.cs`](ninjatrader-8/MNQStrategyTemplate.cs) provides the corresponding NinjaTrader 8 strategy structure and risk-control placeholders.

Both templates intentionally contain no trading signal. Their long and short entry conditions are hard-coded to `false` until original, documented rules are supplied. Default input values are examples for software testing, not recommendations or performance claims.

## Research workflow

1. Write the strategy rules in plain language, including timing, order type, and risk assumptions.
2. Implement and review the Pine Script version.
3. Backtest with documented symbol, data range, chart settings, commissions, and slippage.
4. Port the same rules to NinjaTrader 8 without silently changing their meaning.
5. Compile and test the NinjaScript inside NinjaTrader 8.
6. Compare signals, fills, session boundaries, and P/L calculations across platforms.
7. Validate risk controls under adverse and edge-case scenarios.
8. Paper trade before considering any live deployment.

See [`ROADMAP.md`](ROADMAP.md) for planned milestones and [`CONTRIBUTING.md`](CONTRIBUTING.md) for submission standards.

## Risk and testing notice

MNQ futures are leveraged instruments and can produce losses rapidly. Backtests can be distorted by data quality, bar construction, fill assumptions, look-ahead bias, overfitting, commissions, slippage, latency, and platform-specific behavior. Every strategy and risk control must be independently reviewed and tested in its target platform before use.

Read the full [`DISCLAIMER.md`](DISCLAIMER.md) before using any material in this repository.

## Contributing

Contributions are welcome when they are transparent, reproducible, appropriately licensed, and free of proprietary or copied strategy logic. Please read [`CONTRIBUTING.md`](CONTRIBUTING.md) before opening a pull request.

## License

Source code and documentation are available under the [MIT License](LICENSE). The license does not alter or replace the risk disclosures in [`DISCLAIMER.md`](DISCLAIMER.md).
