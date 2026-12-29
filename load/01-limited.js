import http from 'k6/http';
import { check } from 'k6';


const vus = Number(__ENV.VUS || 5);

export const options = {
    vus: vus,
    duration: '15s',
    summaryTrendStats: ['avg', 'med', 'p(95)', 'p(99)', 'max']
};

export default function () {
  
    const res = http.get(`${__ENV.BASE_URL}/lab/limited`);

    check(res, { 'status is 200': (r) => r.status === 200 });
}
  

