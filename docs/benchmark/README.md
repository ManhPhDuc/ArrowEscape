# Benchmark: does the structural score predict losing?

This page describes how the 200-level benchmark works and what it measured. Regenerate both files with:

	dotnet run -c Release --project dotnet/Cli -- benchmark --out docs/benchmark

- `benchmark.csv` has one row per level.
- `results.txt` has the summary below in full.

## Method

1. The generator builds 200 levels from seeds 1000 to 1199. They cover 8 board sizes and 5 fill styles. No level is dropped because of its score.
2. Every level gets 4 seconds per arrow, so the clock does not carry hidden information about difficulty.
3. A simulated player plays each level 400 times through the real `GameSession`. It looks at an arrow, follows its exit path, and taps if the path looks clear. It overlooks an obstacle with a chance of 3% plus 1.5% for each free cell before it. After it sees an obstacle, it looks at that arrow next 60% of the time.
4. The simulated player never reads the structural score, the label, the waves or the solution. It uses no hints and no freeze.

## Result

| Spearman correlation with the loss rate | |
|---|---|
| Structural score | +0.95 |
| Arrow count alone | +0.91 |
| Structural score, with arrow count held fixed (partial) | +0.83 |

Inside four groups of 50 levels with similar arrow counts, the correlation is +0.80 to +0.91.

## What this does and does not show

- Arrow count alone is already a strong predictor. The score adds information on top of it, which is what the partial correlation and the four groups check.
- The simulated player is simple, so a high correlation is expected. A blocked arrow is a chance to make a mistake, and a tight board makes the player look at more blocked arrows. The benchmark shows that the score captures this exposure. It does not show that people find the same levels hard. That needs real players.
- The simulated player never ran out of time, so this benchmark says nothing about the time pressure number.
- The overlook chances changed once. The first values were 1% plus 0.5% per cell. With them the median loss rate was 0.8% and 54 levels were never lost, which is too close to zero to rank levels. The correlation was +0.88 (arrow count +0.87, partial +0.58) with those values. The analyzer formula and its limits were fixed before the first run and did not change.
