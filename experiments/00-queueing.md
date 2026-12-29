# Experiment 00: Queueing

Question: why does latency grow while throughput stays the same?


## 1. Setup

| Item             | Value                        |
|------------------|------------------------------|
| Endpoint         | GET /lab/limited             |
| Slots            | 10 requests at the same time |
| Work per request | 100 ms                       |
| Test duration    | 15 s                         |
| Acts like        | A DB connection pool         |


## 2. Throughput (req/s)

| VUs | Expected | Actual | Failed    |
|-----|----------|--------|-----------|
| 5   | 50       | 50     | 0 of 740  |
| 10  | 100      | 100    | 0 of 1500 |
| 50  | 100      | 100    | 0 of 1540 |
| 500 | 100      | 100    | 0 of 1980 |


## 3. Latency (ms)

| VUs | Expected median | Actual median | P99      | Correct? |
|-----|-----------------|---------------|----------|----------|
| 5   | 100             | 100           | 110      | Yes      |
| 10  | 100             | 100           | 101      | Yes      |
| 50  | 300             | 500           | 510      | No       |
| 500 | 2550            | 5020          | 5050 (?) | No       |

(?) I first wrote 1.05 s. P99 can't be lower than the median.
    TODO: confirm this number from the k6 output.


## 4. Why was my latency guess wrong?

|                  | My guess             | What k6 does                   |
|------------------|----------------------|--------------------------------|
| Load             | One burst, then stop | Constant load                  |
| After a response | The user leaves      | The user joins the queue again |
| Average wait     | Half of the queue    | The whole queue                |

Little's Law: latency = VUs / throughput

| VUs | Formula   | Latency |
|-----|-----------|---------|
| 50  | 50 / 100  | 0.5 s   |
| 500 | 500 / 100 | 5 s     |


## 5. Explanation

| Point    | Answer                                                 |
|----------|--------------------------------------------------------|
| Problem  | Only 10 slots, so extra requests wait in a queue       |
| Evidence | 50 -> 500 VUs: same throughput, 10x the median latency |
| Cause    | The work is still 100 ms. The rest is waiting          |


## 6. Solutions

| Solution                 | What it does                | Cost                     |
|--------------------------|-----------------------------|--------------------------|
| Faster work (index)      | Frees each slot sooner      | More disk, slower writes |
| Fewer requests (cache)   | Less traffic reaches the DB | Data can be stale        |
| More slots               | More requests run together  | More pressure on the DB  |
| Reject early (429 / 503) | Keeps the queue short       | Some users get an error  |


## 7. Why not scale first?

| Type       | Why it is not the first fix here                   |
|------------|----------------------------------------------------|
| Vertical   | Requests wait for a slot, not for CPU              |
| Horizontal | All servers share one DB, so the queue moves there |
