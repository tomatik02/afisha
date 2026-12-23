const API = 'http://localhost:5080/api';
export async function request(path, options={}) {
  const res = await fetch(API + path, {headers:{'Content-Type':'application/json',...(options.headers||{})},...options});
  if (!res.ok) { let msg='Ошибка запроса'; try { msg=(await res.json()).message || msg; } catch {} throw new Error(msg); }
  if (res.status===204) return null;
  return res.json();
}
export const adminHeaders = {'X-Admin-Token':'admin-secret'};
