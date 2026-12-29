# URL Shortener Lab

A hands-on system design lab: build a small URL shortener in .NET 10, put it
under load with k6, and measure what each design change really does.

For every experiment: write down a prediction, run the test, compare, and
explain the difference.

## Experiments

Each experiment lives on its own branch and is merged through a pull request.

| #  | Topic                                        | Branch                  | Status  |
|----|----------------------------------------------|-------------------------|---------|
| 00 | Queueing and Little's Law                    | exp/00-queueing         | In PR   |
| 01 | Index on 10 million rows                     | exp/01-index            | Planned |
| 02 | Redis cache-aside, even vs skewed traffic    | exp/02-cache-aside      | Planned |
| 03 | Cache stampede, TTL jitter, coalescing       | exp/03-cache-stampede   | Planned |
| 04 | Read replica and read-after-write            | exp/04-read-replica     | Planned |
| 05 | Scaling out and connection limits            | exp/05-scale-out        | Planned |

## Run

Requires Docker Desktop. The code arrives with experiment 00.

    docker compose up -d --build api
    docker compose run --rm k6 run /scripts/00-first-test.js
    docker compose run --rm -e VUS=50 k6 run /scripts/01-limited.js

Notes for each experiment are in the `experiments` folder.
