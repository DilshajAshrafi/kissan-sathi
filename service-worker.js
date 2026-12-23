const CACHE_NAME = 'kisaan-sathi-v41';
const APP_SHELL = [
  './',
  './index.html',
  './404.html',
  './theme.css',
  './page-redesign.css',
  './agri-assistant.css',
  './motion.css',
  './theme.js',
  './language-manager.js',
  './agri-assistant.js',
  './site-enhancements.css',
  './site-enhancements.js',
  './motion.js',
  './favicon.svg',
  './manifest.webmanifest',
  './kisaan-sathi-icon.jpeg',
  './irrigation-support.html',
  './crop-consultation.html',
  './soil-pest-care.html',
  './scheme-guidance.html',
  './request-sent.html',
  './download-app.html',
];

function shouldSkipCache(url) {
  const lowerPath = url.pathname.toLowerCase();
  return (
    lowerPath.endsWith('.apk') ||
    lowerPath.endsWith('.exe') ||
    lowerPath.endsWith('.zip') ||
    lowerPath.endsWith('.gz') ||
    lowerPath.endsWith('.mp4') ||
    lowerPath.startsWith('/api/')
  );
}

self.addEventListener('install', (event) => {
  event.waitUntil(caches.open(CACHE_NAME).then((cache) => cache.addAll(APP_SHELL)));
  self.skipWaiting();
});

self.addEventListener('activate', (event) => {
  event.waitUntil(
    caches.keys().then((keys) =>
      Promise.all(
        keys
          .filter((key) => key.startsWith('kisaan-sathi-') && key !== CACHE_NAME)
          .map((key) => caches.delete(key))
      )
    )
  );
  self.clients.claim();
});

self.addEventListener('fetch', (event) => {
  const requestUrl = new URL(event.request.url);
  if (event.request.method !== 'GET' || requestUrl.origin !== self.location.origin) return;
  if (shouldSkipCache(requestUrl)) return;

  // Network-first for HTML navigations so users receive updated pages and asset versions.
  if (event.request.mode === 'navigate') {
    event.respondWith(
      caches.open(CACHE_NAME).then((cache) =>
        fetch(event.request)
          .then((response) => {
            if (response.ok && response.status === 200) {
              event.waitUntil(
                cache.put(event.request, response.clone()).catch((error) => {
                  console.error('Could not cache page response:', error.message);
                })
              );
            }
            return response;
          })
          .catch(() =>
            cache.match(event.request, { ignoreSearch: true }).then((cached) =>
              cached || cache.match('./index.html')
            )
          )
      )
    );
    return;
  }

  event.respondWith(
    caches.open(CACHE_NAME).then((cache) =>
      fetch(event.request)
        .then((response) => {
          if (response.ok && response.status === 200) {
            event.waitUntil(
              cache.put(event.request, response.clone()).catch((error) => {
                console.error('Could not cache a site response:', error.message);
              })
            );
          }
          return response;
        })
        .catch(() =>
          cache.match(event.request).then((exact) =>
            exact || cache.match(event.request, { ignoreSearch: true })
          )
        )
    )
  );
});
