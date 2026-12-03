// Optional: phone-width check of the built site with Playwright (node check-mobile.cjs dist <screenshot-dir>).
const { chromium, devices } = require('playwright');
const http = require('http'), fs = require('fs'), path = require('path');
const root = process.argv[2];
const srv = http.createServer((req, res) => {
  let p = path.join(root, decodeURIComponent(req.url.split('?')[0]));
  if (fs.existsSync(p) && fs.statSync(p).isDirectory()) p = path.join(p, 'index.html');
  if (!fs.existsSync(p)) { res.writeHead(404); return res.end('nf'); }
  const ct = p.endsWith('.css') ? 'text/css' : p.endsWith('.js') ? 'text/javascript' : p.endsWith('.json') ? 'application/json' : 'text/html; charset=utf-8';
  res.writeHead(200, { 'content-type': ct }); fs.createReadStream(p).pipe(res);
}).listen(8765, async () => {
  const browser = await chromium.launch();
  const ctx = await browser.newContext({ ...devices['iPhone 13'] });
  const page = await ctx.newPage();
  const errors = []; page.on('pageerror', e => errors.push(e.message));
  const urls = [];
  for (const lang of ['en', 'es']) {
    const walk = d => fs.readdirSync(d).forEach(f => { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) walk(p); else if (f === 'index.html') urls.push('/' + path.relative(root, path.dirname(p)) + '/'); });
    walk(path.join(root, lang));
  }
  let overflow = [];
  for (const u of urls) {
    await page.goto('http://localhost:8765' + u);
    // Compare with the device width, not innerWidth: a too-wide page makes a phone zoom out, so innerWidth grows with it.
    const w = await page.evaluate(() => document.documentElement.scrollWidth);
    const device = devices['iPhone 13'].viewport.width;
    if (w > device + 1) overflow.push(`${u} ${w}>${device}`);
  }
  // toggle works
  await page.goto('http://localhost:8765/en/modules/06-gateway-core/');
  await page.click('.lang-switch a');
  const afterToggle = page.url();
  const h1 = await page.textContent('h1');
  // root redirect remembers es
  await page.goto('http://localhost:8765/');
  await page.waitForURL(/\/(en|es)\/$/);
  const remembered = page.url();
  // quiz click works
  await page.goto('http://localhost:8765/es/modules/06-gateway-core/quiz/');
  await page.click('.study-actions .btn, .opt >> nth=0');
  const fb = await page.textContent('.qcard .feedback');
  // flashcards
  await page.goto('http://localhost:8765/es/flashcards/');
  await page.click('.cards .flip');
  const back = await page.isVisible('.flip.is-flipped');
  // mermaid render (needs CDN)
  await page.goto('http://localhost:8765/en/modules/04-tool-calling/');
  await page.waitForTimeout(3000);
  const svg = await page.locator('pre.mermaid svg').count();
  await page.screenshot({ path: process.argv[3] + '/mobile-es-module.png' });
  console.log(JSON.stringify({ pages: urls.length, overflow, afterToggle, h1, remembered, fb, back, mermaidSvgs: svg, errors }, null, 1));
  await browser.close(); srv.close();
});
