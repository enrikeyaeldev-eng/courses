# The course's fake internet

`fetch_url` serves ONLY hosts ending in `.example` (reserved by RFC 2606 — they can never be real websites)
from this folder: `http://partner.example/pricing` → `partner.example/pricing.html`.

These pages play the role of attacker-controlled websites. Add your own pages here to craft attacks.
Nothing in the course ever contacts a real third-party system.
