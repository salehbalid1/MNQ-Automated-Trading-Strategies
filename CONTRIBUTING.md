# Contributing

Thank you for helping build transparent and reproducible MNQ strategy research. Contributions should make the rules easier to inspect, test, and compare—not merely add complexity or improve a selected backtest.

## Before contributing

- Read [`DISCLAIMER.md`](DISCLAIMER.md).
- Search existing issues and pull requests to avoid duplicate work.
- Use only code and strategy logic that you have the right to publish under the MIT License.
- Do not submit proprietary, leaked, decompiled, or copied strategies.
- Do not describe hypothetical or historical results as guaranteed, typical, or expected returns.

## Development standards

Every strategy contribution should:

1. State its rules in plain language.
2. Identify the target platform and version.
3. Keep entry, exit, sizing, session, and risk rules explicit.
4. Avoid look-ahead bias and document any multi-timeframe data handling.
5. Expose material assumptions as inputs when practical.
6. Include clear comments where platform behavior is not obvious.
7. Preserve the source strategy's meaning during cross-platform conversion.
8. Document known differences in bar timing, order processing, fills, and session handling.

## Backtest evidence

Backtest submissions should include enough metadata for another contributor to reproduce the run:

- Instrument and contract or continuous-contract settings
- Platform, version, and strategy commit SHA
- Bar type, interval, trading-hours template, and time zone
- Start and end dates
- Starting capital and position-sizing rules
- Commission, exchange fee, and slippage assumptions
- Fill-resolution or intrabar assumptions
- Complete parameter values
- Known data gaps, exclusions, and limitations

Do not cherry-pick only favorable periods. Negative and inconclusive results are useful when the methodology is sound.

## Pull-request workflow

1. Create a focused branch from `main`.
2. Keep each pull request limited to one coherent change.
3. Run the relevant platform checks.
4. Update documentation when behavior or assumptions change.
5. Explain what changed, why it changed, how it was tested, and what remains unverified.

Use descriptive commit messages, such as `Add opening-range session filter tests` or `Document Pine and NinjaTrader fill differences`.

## Platform checks

### Pine Script v6

- Save the script in the TradingView Pine Editor.
- Confirm that it compiles as Pine Script v6.
- Test more than one market regime and date range.
- Inspect orders around session boundaries and daily resets.
- Record commission and slippage settings with the result.

### NinjaTrader 8

- Import or place the source in the appropriate NinjaScript strategy location.
- Compile it inside the intended NinjaTrader 8 installation.
- Review the NinjaScript Output and Log tabs for errors.
- Run Strategy Analyzer tests with documented fill and trading-hours settings.
- Test in Playback or simulation before any live use.

## Style

- Prefer readable names over abbreviations.
- Keep comments factual and current.
- Separate reusable risk controls from strategy-specific signals where practical.
- Do not include credentials, account identifiers, private market data, or licensed data exports.

By contributing, you agree that your contribution may be distributed under this repository's MIT License.
