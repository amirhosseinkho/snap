const apiBase = '';

function $(q, r=document){ return r.querySelector(q); }
function $all(q, r=document){ return [...r.querySelectorAll(q)]; }

function saveToken(t){ localStorage.setItem('jwt', t); }
function getToken(){ return localStorage.getItem('jwt'); }
function clearToken(){ localStorage.removeItem('jwt'); }

async function api(path, opts={}){
  const headers = opts.headers || {}; headers['Content-Type']='application/json';
  const t = getToken(); if (t) headers['Authorization'] = 'Bearer ' + t;
  const res = await fetch(apiBase + path, { ...opts, headers });
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}

function setStatus(el, msg, cls='muted'){ el.textContent = msg; el.className = cls; showToast(msg, cls); }

function showToast(msg, cls='muted'){
  let toast = $('.toast');
  if(!toast){ toast = document.createElement('div'); toast.className='toast'; document.body.appendChild(toast); }
  toast.textContent = msg; toast.className='toast show '+cls;
  setTimeout(()=>{ toast.className='toast'; }, 2500);
}
