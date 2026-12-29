import http from 'k6/http';
import { check } from 'k6';

// 1) options: how much load, for how long, and how to report it.
export const options = {
  vus: 10,
  duration: '15s',
  summaryTrendStats: ['avg', 'med', 'p(95)', 'p(99)', 'max'],
};

// 2) default function: what ONE virtual user does, again and again until time is up.
export default function () {
  const res = http.get(`${__ENV.BASE_URL}/lab/fast`);

  // 3) check: was the answer correct? A fast error is not a good result.
  check(res, { 'status is 200': (r) => r.status === 200 });
}
